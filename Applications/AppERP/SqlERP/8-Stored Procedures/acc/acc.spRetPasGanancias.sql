IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetParGanancias]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetParGanancias]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetRetPasGanancias]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetRetPasGanancias]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdRetPasGanancias]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdRetPasGanancias]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspRepRetGanancias]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspRepRetGanancias]
GO

Create Procedure [acc].[uspGetParGanancias] 
	(
		@EntityID int,@DocID int, 
		@DocDate char(8),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @DateFirstCurrMonth date,@DateFirstNextMonth date,
			@AmountPayM money,@AmountRetM money,
			@AmountPayMD money,@AmountPayMC money
		Set @DateFirstCurrMonth=DATEADD(MONTH, DATEDIFF(MONTH, 0,@DocDate), 0)
		Set @DateFirstNextMonth=dateadd(mm,1,@DateFirstCurrMonth)

		Select @AmountPayM=isnull(sum(case when b.AmountRetM=0 then b.AmountPayM+b.AmountPay else b.AmountPay end),0),
			@AmountRetM=isnull(sum(b.AmountRet),0)
			From [pur].[Payments] a
			Left Outer Join [acc].[RetPasGanancias] b On a.DocID=b.DocID and b.StdID<>'A'
			Where (a.SuppPayID=@EntityID or a.SuppPayID in 
				(Select SuppPayID From [pur].[SubAccounts] Where SupplierID=
					(Select SupplierID From [pur].[SubAccounts] Where SuppPayID=@EntityID)))
				and a.DocDate>=@DateFirstCurrMonth
				and a.DocDate<@DateFirstNextMonth
				and a.DocID<>@DocID
				and a.StdID<>'A'
		
		Select @AmountPayMD=sum(isnull(c.Amount-c.AmountPIbr-c.AmountPMun-c.AmountPIva-c.AmountIInt-c.AmountOTri-
			case when c.AmountIva>0 then c.AmountIva when c.AmountIFac>0 then c.AmountIFac else
				round(((c.Amount-c.AmountPIbr-c.AmountPMun-c.AmountPIva-c.AmountIInt-c.AmountOTri)/
					(1+(case when d.GciaIvaM>0 then d.GciaIvaM else d.GciaIvaE end/100)))
					*case when d.GciaIvaM>0 then d.GciaIvaM else d.GciaIvaE end/100,2) end,0)*
				(b.Amount*100/c.Amount)/100)
			From [pur].[Payments] a
			Left Outer Join [pur].[AccRel] b On a.DocID=b.DocID 
			Left Outer Join [pur].[Invoices] c On b.DocIDD=c.DocID
			Left Outer Join [pur].[Suppliers] d On a.SupplierID=d.SupplierID
			Left Outer Join [acc].[RetPasGanancias] z On a.DocID=z.DocID and z.StdID<>'A'
			Where (a.SuppPayID=@EntityID or a.SuppPayID in 
				(Select SuppPayID From [pur].[SubAccounts] Where SupplierID=
					(Select SupplierID From [pur].[SubAccounts] Where SuppPayID=@EntityID)))
				and a.DocDate>=@DateFirstCurrMonth
				and a.DocDate<@DateFirstNextMonth
				and a.DocID<>@DocID
				and z.DocID is null
		Select @AmountPayMC=sum(isnull(c.Amount-c.AmountPIbr-c.AmountPMun-c.AmountPIva-c.AmountIInt-c.AmountOTri-
			case when c.AmountIva>0 then c.AmountIva when c.AmountIFac>0 then c.AmountIFac else
				round(((c.Amount-c.AmountPIbr-c.AmountPMun-c.AmountPIva-c.AmountIInt-c.AmountOTri)/
					(1+(case when d.GciaIvaM>0 then d.GciaIvaM else d.GciaIvaE end/100)))
					*case when d.GciaIvaM>0 then d.GciaIvaM else d.GciaIvaE end/100,2) end,0)*
				(b.Amount*100/c.Amount)/100)
			From [pur].[Payments] a
			Left Outer Join [pur].[AccRel] b On a.DocID=b.DocID 
			Left Outer Join [pur].[Invoices] c On b.DocIDC=c.DocID
			Left Outer Join [pur].[Suppliers] d On a.SupplierID=d.SupplierID
			Left Outer Join [acc].[RetPasGanancias] z On a.DocID=z.DocID and z.StdID<>'A'
			Where (a.SuppPayID=@EntityID or a.SuppPayID in 
				(Select SuppPayID From [pur].[SubAccounts] Where SupplierID=
					(Select SupplierID From [pur].[SubAccounts] Where SuppPayID=@EntityID)))
				and a.DocDate>=@DateFirstCurrMonth
				and a.DocDate<@DateFirstNextMonth
				and a.DocID<>b.DocIDC
				and a.DocID<>@DocID
				and z.DocID is null


		Set @AmountPayM=@AmountPayM+isnull(@AmountPayMD,0)-isnull(@AmountPayMC,0)

		Select RetGciaID,GciaTypeID,GciaInscID,
			MinimoNoImponible,MinimoRetencion,Tasa,EscalaMinimo,EscalaMaximo,EscalaMontoFijo,
			AmountPayM=@AmountPayM,AmountRetM=@AmountRetM
			From [acc].[ParGanancias]
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


Create Procedure [acc].[uspGetRetPasGanancias] 
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocPto,a.DocNum,a.DocID,a.GciaComm,a.Tasa,
			a.GciaTypeID,GciaTypeName=b.Name,a.GciaInscID,GciaInscName=c.Name,
			a.MinimoNoImponible,a.EscalaMinimo,a.EscalaMaximo,
			a.EscalaMontoFijo,a.AmountPayM,a.AmountPay,a.AmountRetM,a.AmountRet,
			d.DocDate,PayPto=d.DocPto,PayNum=d.DocNum,d.SupplierID,
			SupplierName=e.Name,e.AddressStreet,e.Cuit,e.GciaInsc,
			CityName=isnull(f.Name,''),ProvCode=isnull(f.ProvCode,''),
			IvaName=isnull(g.Name,''),Comprobante=isnull(h.Comprobante,'')
			From [acc].[RetPasGanancias] a
			Left Outer Join [acc].[GciasRegimenes] b On a.GciaTypeID=b.GciaTypeID
			Left Outer Join [acc].[GciasInscTypes] c On a.GciaInscID=c.GciaInscID
			Left Outer Join [pur].[Payments] d On a.DocID=d.DocID
			Left Outer Join [pur].[Suppliers] e On d.SupplierID=e.SupplierID
			Left Outer Join [gen].[Cities] f On e.CityID=f.CityID
			Left Outer Join [acc].[Iva] g On e.IvaID=g.IvaID
			Left Outer Join [acc].[Taxes] h On h.TaxGroupID=4 
				and h.TaxTypeID=9
			Where a.DocID=@DocID and a.StdID<>'A'
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspUpdRetPasGanancias]
(
	@DocID int,@XmlPath varchar(100),
	@XmlCollection nvarchar(max),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc

			Update [acc].[RetPasGanacias]
				Set StdID='A'
				From [acc].[RetPasGanancias] y,
				(Select a.DocID,a.DocPto,a.DocNum
					From [acc].[RetPasGanancias] a
					Left Outer Join OpenXml (@iDoc,@XmlPath,2) 
					With (DocPto int,DocNum int) b
					On a.DocPto=b.DocPto and a.DocNum=b.DocNum
					Where a.DocID=@DocID and b.DocNum is null) z
				Where y.DocID=z.DocID
					and y.DocPto=z.DocPto and y.DocNum=z.DocNum

			Declare @DocTyp char(2)='RG',@DocLet char(1)='X',
				@DocPto int,@DocNum int
			Select Top 1 @DocPto=DocPto,@DocNum=DocNum
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocPto int,DocNum int)
			If @DocNum=0
				Begin
					Set @DocNum=(Select Top 1 DocNum From [gen].[DocNums] 
						Where DocTyp=@DocTyp and Active=1 and DocLet=@DocLet and DocPto=@DocPto)
					Update [gen].[DocNums] Set DocNum=DocNum+1
						From [gen].[DocNums] 
						Where DocTyp=@DocTyp and Active=1 
							and DocLet=@DocLet and DocPto=@DocPto
					Insert Into [acc].[RetPasGanancias]
						(DocID,DocPto,DocNum,GciaTypeID,GciaInscID,GciaComm,Tasa,
							MinimoNoImponible,EscalaMinimo,EscalaMaximo,EscalaMontoFijo,
							AmountPayM,AmountPay,AmountRetM,AmountRet,UpdUser)
						Select @DocID,DocPto,@DocNum,GciaTypeID,GciaInscID,GciaComm,Tasa,
							MinimoNoImponible,EscalaMinimo,EscalaMaximo,EscalaMontoFijo,
							AmountPayM,AmountPay,AmountRetM,AmountRet,@UserLog
							From OpenXml (@iDoc,@XmlPath,2) 
								With (DocPto int,GciaTypeID int,GciaInscID int,GciaComm smallmoney,
								MinimoNoImponible money,MinimoRetencion money,Tasa smallmoney,
								EscalaMinimo money,EscalaMaximo money,EscalaMontoFijo money,
								AmountPayM money,AmountPay money,AmountRetM money,AmountRet money)
				End
			Else
				Update [acc].[RetPasGanancias]
					Set GciaTypeID=z.GciaTypeID,GciaInscID=z.GciaInscID,
						GciaComm=z.GciaComm,Tasa=z.Tasa,MinimoNoImponible=z.MinimoNoImponible,
						EscalaMinimo=z.EscalaMinimo,EscalaMaximo=z.EscalaMaximo,
						EscalaMontoFijo=z.EscalaMontoFijo,AmountPayM=z.AmountPayM,
						AmountPay=z.AmountPay,AmountRetM=z.AmountRetM,AmountRet=z.AmountRet,
						UpdUser=@UserLog,UpdDate=getdate()
					From [acc].[RetPasGanancias] y,
					OpenXml (@iDoc,@XmlPath,2) 
						With (DocPto int,GciaTypeID int,GciaInscID int,GciaComm smallmoney,
						MinimoNoImponible money,MinimoRetencion money,Tasa smallmoney,
						EscalaMinimo money,EscalaMaximo money,EscalaMontoFijo money,
						AmountPayM money,AmountPay money,AmountRetM money,AmountRet money) z
					Where y.DocPto=z.DocPto and y.DocNum=@DocNum
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspRepRetGanancias]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Declare @TaxID int=(Select Top 1 TaxID From [acc].[Taxes]
			Where TaxGroupID=4 and TaxTypeID=9)
		Select Doc=c.DocTyp,c.DocLet,c.DocPto,c.DocNum,
			Cuit=isnull(d.Cuit,''),GciaTypeName=isnull(e.Name,''),
			c.DocDate,b.AmountGrav,a.Tasa,a.AmountRet,a.AmountRetM,
			a.AmountPay,a.AmountPayM,a.MinimoNoImponible,
			CerPto=a.DocPto,CerNum=a.DocNum
		From [acc].[RetPasGanancias] a
		Left Outer Join [acc].[TaxBook] b On a.DocID=b.DocID
			and b.TaxID=@TaxID
		Left Outer Join [pur].[Payments] c On a.DocID=c.DocID
		Left Outer Join [pur].[Suppliers] d On c.SupplierID=d.SupplierID
		Left Outer Join [acc].[GciasRegimenes] e On a.GciaTypeID=e.GciaTypeID
		Where c.DocDate>=@DateIni and c.DocDate<dateadd(dd,1,@DateEnd)
			and a.StdID<>'A'
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
