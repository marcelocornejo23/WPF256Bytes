IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspRepIvaSiap]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspRepIvaSiap]
GO

Create Procedure [acc].[uspRepIvaSiap]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Declare @Periodo char(6),@TasaIva money,@Orden tinyint,@Tipo varchar(10),
			@Concepto varchar(20),@Importe money,@Iva money,@Total money,@Saldo money
		Declare @AFavor money=0,@PerAnt char(6),@IvaVenta money=0,@IvaCompra money=0,
			@TotPer money=0,@FlagV bit=0,@FlagC bit=0
		If @AFavor=0
			Begin
				Declare @FechAnt date=dateadd(dd,-1,dateadd(mm,1,@DateIni))
				Declare @DateAnt char(8)=str(year(@FechAnt),4)+
					Right('00'+Convert(varchar(2),month(@FechAnt)),2)+
					Right('00'+Convert(varchar(2),day(@FechAnt)),2)
				Declare C_IVAANT Cursor Static For
					Select Periodo,Orden,Iva
						From [acc].[ufnRepIvaSiap]('19000101',@DateAnt)
						Order By Periodo,Orden
				Open C_IVAANT
				Fetch Next From C_IVAANT Into @Periodo,@Orden,@Iva
				Set @PerAnt=@Periodo
				Set @IvaCompra=0
				Set @IvaVenta=0
				While @@FETCH_STATUS<>-1
					Begin
						If @Orden=1
							Set @IvaVenta=@IvaVenta+@Iva
						Else
							Set @IvaCompra=@IvaCompra+@Iva
						Fetch Next From C_IVAANT Into @Periodo,@Orden,@Iva
						If @PerAnt<>@Periodo
							Begin
								Set @AFavor=case when @IvaVenta>@IvaCompra+@AFavor then 0
									else @IvaCompra+@AFavor-@IvaVenta end
								Set @PerAnt=@Periodo
								Set @IvaCompra=0
								Set @IvaVenta=0
							End
					End
				Close C_IVAANT
				Deallocate C_IVAANT
			End
		Create Table #IvaSiap (Periodo char(6),TasaIva money,Orden tinyint,Tipo varchar(10),
			Concepto varchar(20),Facturado money,Iva money,Total money,Saldo money)
		Declare C_IVA Cursor Static For
			Select a.Periodo,a.TasaIva,a.Orden,a.Tipo,a.Concepto,a.Importe,a.Iva,
				Total=(Select SUM(Iva) From [acc].[ufnRepIvaSiap](@DateIni,@DateEnd)
					Where Periodo=a.Periodo and Tipo=a.Tipo)
				From [acc].[ufnRepIvaSiap](@DateIni,@DateEnd) a
				Order By a.Periodo,a.Orden,a.TasaIva,a.Tipo,a.Concepto
		Open C_IVA
		Fetch Next From C_IVA Into @Periodo,@TasaIva,@Orden,@Tipo,@Concepto,@Importe,@Iva,@Total
		Set @PerAnt=@Periodo
		Set @IvaCompra=0
		Set @IvaVenta=0
		While @@FETCH_STATUS<>-1
			Begin
				If @Orden=1
					Begin
						If @FlagV=0
							Begin
								Set @FlagV=1
								Set @TotPer=@Total
							End
						Else Set @TotPer=0
					End
				If @Orden=2
					Begin
						If @FlagC=0
							Begin
								Set @FlagC=1
								Set @TotPer=@Total
							End
						Else Set @TotPer=0
					End
				Insert Into #IvaSiap (Periodo,TasaIva,Orden,Tipo,Concepto,Facturado,Iva,Total,Saldo)
					Values (@Periodo,@TasaIva,@Orden,@Tipo,@Concepto,@Importe,@Iva,@TotPer,0)
				If @Orden=1
					Set @IvaVenta=@IvaVenta+@Iva
				Else
					Set @IvaCompra=@IvaCompra+@Iva
				Fetch Next From C_IVA Into @Periodo,@TasaIva,@Orden,@Tipo,@Concepto,@Importe,@Iva,@Total
				If @PerAnt<>@Periodo
					Begin
						Insert Into #IvaSiap (Periodo,TasaIva,Orden,Tipo,Concepto,Facturado,Iva,Total,Saldo)
							Values (@PerAnt,0,3,'','PERIODO ANTERIOR',0,0, @AFavor,@IvaVenta-@IvaCompra-@AFavor)
						Set @AFavor=case when @IvaVenta>@IvaCompra+@AFavor then 0 else @IvaCompra+@AFavor-@IvaVenta end
						Set @PerAnt=@Periodo
						Set @IvaCompra=0
						Set @IvaVenta=0
						Set @FlagC=0
						Set @FlagV=0
					End
			End
		Insert Into #IvaSiap (Periodo,TasaIva,Orden,Tipo,Concepto,Facturado,Iva,Total,Saldo)
			Values (@PerAnt,0,3,'','PERIODO ANTERIOR',@IvaVenta,@IvaCompra,@AFavor,@IvaVenta-@IvaCompra-@AFavor)
		Close C_IVA
		Deallocate C_IVA
		Select Periodo,TasaIva,Tipo,Concepto,Facturado,Iva,Total,Saldo,
			GravIb=case when Tipo='VENTAS' then Facturado-Iva else 0 end
			From #IvaSiap
			Order By Periodo,Orden,TasaIva,Tipo,Concepto
		Drop Table #IvaSiap
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
