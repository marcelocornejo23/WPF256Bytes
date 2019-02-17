IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspRepIvaVenMen]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspRepIvaVenMen]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspRepIvaComMen]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspRepIvaComMen]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspRepIvaVenDet]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspRepIvaVenDet]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspRepIvaComDet]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspRepIvaComDet]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspRepIvaVenIns]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspRepIvaVenIns]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspRepIvaComIns]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspRepIvaComIns]
GO

Create Procedure [acc].[uspRepIvaVenDet]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select Periodo=convert(varchar(6),a.DocDate,112),
			RegDate=a.DocDate,a.DocDate,a.Doc,a.DocLet,a.DocPto,a.DocNum,
			Cuit=isnull(b.CUIT,''),TaxName=case when b.TaxName='' then b.Name else b.TaxName end,
			AmountExe=case when a.Doc='NC' then (a.Amount-a.AmountOTri-a.AmountIInt-
				a.AmountPMun-a.AmountPIBr-a.AmountPIva-a.AmountNGra-a.AmountGrav-a.AmountIva)*-1 
				else (a.Amount-a.AmountOTri-a.AmountIInt-a.AmountPMun-a.AmountPIBr-a.AmountPIva-
				a.AmountNGra-a.AmountGrav-a.AmountIva) end,
			AmountGrav=case when a.Doc='NC' then a.AmountGrav*-1 else a.AmountGrav end,
			AmountIva=case when a.Doc='NC' then a.AmountIva*-1 else a.AmountIva end,
			AmountNGra=case when a.Doc='NC' then a.AmountNGra*-1 else a.AmountNGra end,
			AmountOTri=case when a.Doc='NC' then a.AmountOtri*-1 else a.AmountOTri end,
			AmountIInt=case when a.Doc='NC' then a.AmountIInt*-1 else a.AmountIInt end,
			AmountPMun=case when a.Doc='NC' then a.AmountPMun*-1 else a.AmountPMun end,
			AmountPIBr=case when a.Doc='NC' then a.AmountPIBr*-1 else a.AmountPIBr end,
			AmountPIva=case when a.Doc='NC' then a.AmountPIva*-1 else a.AmountPIva end,
			Amount=case when a.Doc='NC' then a.Amount*-1 else a.Amount end
			From [sal].[Invoices] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [acc].[uspRepIvaVenIns]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Declare @TaxID int=(Select TaxID From [acc].[Taxes] Where TaxTypeID=1 and TaxGroupID=1)
		Select Periodo=convert(varchar(6),a.DocDate,112),
			RegDate=a.DocDate,a.DocDate,a.Doc,a.DocLet,a.DocPto,a.DocNum,
			Cuit=isnull(b.CUIT,''),TaxName=case when b.TaxName='' then b.Name else b.TaxName end,
			IvaTas1Grav=case when a.Doc='NC' then ISNULL(c.AmountGrav,0)*-1 else ISNULL(c.AmountGrav,0) end,
			IvaTas1Tax=case when a.Doc='NC' then ISNULL(c.AmountTax,0)*-1 else ISNULL(c.AmountTax,0) end,
			IvaTas2Grav=case when a.Doc='NC' then ISNULL(d.AmountGrav,0)*-1 else ISNULL(d.AmountGrav,0) end,
			IvaTas2Tax=case when a.Doc='NC' then ISNULL(d.AmountTax,0)*-1 else ISNULL(d.AmountTax,0) end,
			IvaTas3Grav=0,
			IvaTas3Tax=0,
			AmountExe=case when a.Doc='NC' then (a.Amount-a.AmountOTri-a.AmountIInt-
				a.AmountPMun-a.AmountPIBr-a.AmountPIva-a.AmountNGra-a.AmountGrav-a.AmountIva)*-1 
				else (a.Amount-a.AmountOTri-a.AmountIInt-a.AmountPMun-a.AmountPIBr-a.AmountPIva-
				a.AmountNGra-a.AmountGrav-a.AmountIva) end,
			AmountNGra=case when a.Doc='NC' then a.AmountNGra*-1 else a.AmountNGra end,
			AmountOTri=case when a.Doc='NC' then a.AmountOtri*-1 else a.AmountOTri end,
			AmountIInt=case when a.Doc='NC' then a.AmountIInt*-1 else a.AmountIInt end,
			AmountPMun=case when a.Doc='NC' then a.AmountPMun*-1 else a.AmountPMun end,
			AmountPIBr=case when a.Doc='NC' then a.AmountPIBr*-1 else a.AmountPIBr end,
			AmountPIva=case when a.Doc='NC' then a.AmountPIva*-1 else a.AmountPIva end,
			Amount=case when a.Doc='NC' then a.Amount*-1 else a.Amount end
			From [sal].[Invoices] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Left Outer Join [acc].[TaxBook] c On a.DocID=c.DocID and c.TaxID=@TaxID and c.Tasa=21
			Left Outer Join [acc].[TaxBook] d On a.DocID=d.DocID and d.TaxID=@TaxID and d.Tasa=10.50
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [acc].[uspRepIvaVenMen]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Declare @TaxID int=(Select TaxID From [acc].[Taxes] Where TaxTypeID=1 and TaxGroupID=1)
		Select Periodo,OrdNum,Concepto,
			ENE=case when [01] is null then 0 else [01] end,
			FEB=case when [02] is null then 0 else [02] end,
			MAR=case when [03] is null then 0 else [03] end,
			ABR=case when [04] is null then 0 else [04] end,
			MAY=case when [05] is null then 0 else [05] end,
			JUN=case when [06] is null then 0 else [06] end,
			JUL=case when [07] is null then 0 else [07] end,
			AGO=case when [08] is null then 0 else [08] end,
			SEP=case when [09] is null then 0 else [09] end,
			OCT=case when [10] is null then 0 else [10] end,
			NOV=case when [11] is null then 0 else [11] end,
			DIC=case when [12] is null then 0 else [12] end
			From (
			Select Periodo=DATEPART(YEAR,a.DocDate),MesNum=DATEPART(MONTH,a.DocDate),
				OrdNum=100,Concepto='Importe Exento',
				Total=sum(case when a.Doc='NC' then (a.Amount-a.AmountOTri-a.AmountIInt-
					a.AmountPMun-a.AmountPIBr-a.AmountPIva-a.AmountNGra-a.AmountGrav-a.AmountIva)*-1 
					else (a.Amount-a.AmountOTri-a.AmountIInt-a.AmountPMun-a.AmountPIBr-a.AmountPIva-
						a.AmountNGra-a.AmountGrav-a.AmountIva) end)
				From [sal].[Invoices] a
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				Group By DATEPART(YEAR,a.DocDate),DATEPART(MONTH,a.DocDate)
					) v PIVOT (Sum(Total) For MesNum
					In ([01],[02],[03],[04],[05],[06],
					[07],[08],[09],[10],[11],[12])) as PT
		Union
		Select Periodo,OrdNum,Concepto,
			ENE=case when [01] is null then 0 else [01] end,
			FEB=case when [02] is null then 0 else [02] end,
			MAR=case when [03] is null then 0 else [03] end,
			ABR=case when [04] is null then 0 else [04] end,
			MAY=case when [05] is null then 0 else [05] end,
			JUN=case when [06] is null then 0 else [06] end,
			JUL=case when [07] is null then 0 else [07] end,
			AGO=case when [08] is null then 0 else [08] end,
			SEP=case when [09] is null then 0 else [09] end,
			OCT=case when [10] is null then 0 else [10] end,
			NOV=case when [11] is null then 0 else [11] end,
			DIC=case when [12] is null then 0 else [12] end
			From (
			Select Periodo=DATEPART(YEAR,a.DocDate),MesNum=DATEPART(MONTH,a.DocDate),
				OrdNum=200+Convert(int,c.Tasa),Concepto='Gravado Iva ' + Convert(Char(5),c.Tasa) + '%',
				Total=sum(case when a.Doc='NC' then c.AmountGrav*-1 else c.AmountGrav end)
				From [sal].[Invoices] a
				Left Outer Join [acc].[TaxBook] c On a.DocID=c.DocID and c.TaxID=@TaxID
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				Group By DATEPART(YEAR,a.DocDate),DATEPART(MONTH,a.DocDate),c.Tasa
					) v PIVOT (Sum(Total) For MesNum
					In ([01],[02],[03],[04],[05],[06],
					[07],[08],[09],[10],[11],[12])) as PT
		Union
		Select Periodo,OrdNum,Concepto,
			ENE=case when [01] is null then 0 else [01] end,
			FEB=case when [02] is null then 0 else [02] end,
			MAR=case when [03] is null then 0 else [03] end,
			ABR=case when [04] is null then 0 else [04] end,
			MAY=case when [05] is null then 0 else [05] end,
			JUN=case when [06] is null then 0 else [06] end,
			JUL=case when [07] is null then 0 else [07] end,
			AGO=case when [08] is null then 0 else [08] end,
			SEP=case when [09] is null then 0 else [09] end,
			OCT=case when [10] is null then 0 else [10] end,
			NOV=case when [11] is null then 0 else [11] end,
			DIC=case when [12] is null then 0 else [12] end
			From (
			Select Periodo=DATEPART(YEAR,a.DocDate),MesNum=DATEPART(MONTH,a.DocDate),
				OrdNum=200+Convert(int,c.Tasa),Concepto='Importe Iva ' + Convert(Char(5),c.Tasa) + '%',
				Total=sum(case when a.Doc='NC' then c.AmountTax*-1 else c.AmountTax end)
				From [sal].[Invoices] a
				Left Outer Join [acc].[TaxBook] c On a.DocID=c.DocID and c.TaxID=@TaxID
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				Group By DATEPART(YEAR,a.DocDate),DATEPART(MONTH,a.DocDate),c.Tasa
					) v PIVOT (Sum(Total) For MesNum
					In ([01],[02],[03],[04],[05],[06],
					[07],[08],[09],[10],[11],[12])) as PT
		Union
		Select Periodo,OrdNum,Concepto,
			ENE=case when [01] is null then 0 else [01] end,
			FEB=case when [02] is null then 0 else [02] end,
			MAR=case when [03] is null then 0 else [03] end,
			ABR=case when [04] is null then 0 else [04] end,
			MAY=case when [05] is null then 0 else [05] end,
			JUN=case when [06] is null then 0 else [06] end,
			JUL=case when [07] is null then 0 else [07] end,
			AGO=case when [08] is null then 0 else [08] end,
			SEP=case when [09] is null then 0 else [09] end,
			OCT=case when [10] is null then 0 else [10] end,
			NOV=case when [11] is null then 0 else [11] end,
			DIC=case when [12] is null then 0 else [12] end
			From (
			Select Periodo=DATEPART(YEAR,a.DocDate),MesNum=DATEPART(MONTH,a.DocDate),
				OrdNum=300,Concepto='Importe No Gravado',
				Total=sum(case when a.Doc='NC' then a.AmountNGra*-1 else a.AmountNGra end)
				From [sal].[Invoices] a
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				Group By DATEPART(YEAR,a.DocDate),DATEPART(MONTH,a.DocDate)
					) v PIVOT (Sum(Total) For MesNum
					In ([01],[02],[03],[04],[05],[06],
					[07],[08],[09],[10],[11],[12])) as PT
		Union
		Select Periodo,OrdNum,Concepto,
			ENE=case when [01] is null then 0 else [01] end,
			FEB=case when [02] is null then 0 else [02] end,
			MAR=case when [03] is null then 0 else [03] end,
			ABR=case when [04] is null then 0 else [04] end,
			MAY=case when [05] is null then 0 else [05] end,
			JUN=case when [06] is null then 0 else [06] end,
			JUL=case when [07] is null then 0 else [07] end,
			AGO=case when [08] is null then 0 else [08] end,
			SEP=case when [09] is null then 0 else [09] end,
			OCT=case when [10] is null then 0 else [10] end,
			NOV=case when [11] is null then 0 else [11] end,
			DIC=case when [12] is null then 0 else [12] end
			From (
			Select Periodo=DATEPART(YEAR,a.DocDate),MesNum=DATEPART(MONTH,a.DocDate),
				OrdNum=400,Concepto='Percepciones IVA',
				Total=sum(case when a.Doc='NC' then a.AmountPIva*-1 else a.AmountPIva end)
				From [sal].[Invoices] a
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				Group By DATEPART(YEAR,a.DocDate),DATEPART(MONTH,a.DocDate)
					) v PIVOT (Sum(Total) For MesNum
					In ([01],[02],[03],[04],[05],[06],
					[07],[08],[09],[10],[11],[12])) as PT
		Union
		Select Periodo,OrdNum,Concepto,
			ENE=case when [01] is null then 0 else [01] end,
			FEB=case when [02] is null then 0 else [02] end,
			MAR=case when [03] is null then 0 else [03] end,
			ABR=case when [04] is null then 0 else [04] end,
			MAY=case when [05] is null then 0 else [05] end,
			JUN=case when [06] is null then 0 else [06] end,
			JUL=case when [07] is null then 0 else [07] end,
			AGO=case when [08] is null then 0 else [08] end,
			SEP=case when [09] is null then 0 else [09] end,
			OCT=case when [10] is null then 0 else [10] end,
			NOV=case when [11] is null then 0 else [11] end,
			DIC=case when [12] is null then 0 else [12] end
			From (
			Select Periodo=DATEPART(YEAR,a.DocDate),MesNum=DATEPART(MONTH,a.DocDate),
				OrdNum=420,Concepto='Percepciones Ing.Brutos',
				Total=sum(case when a.Doc='NC' then a.AmountPIBr*-1 else a.AmountPIBr end)
				From [sal].[Invoices] a
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				Group By DATEPART(YEAR,a.DocDate),DATEPART(MONTH,a.DocDate)
					) v PIVOT (Sum(Total) For MesNum
					In ([01],[02],[03],[04],[05],[06],
					[07],[08],[09],[10],[11],[12])) as PT
		Union
		Select Periodo,OrdNum,Concepto,
			ENE=case when [01] is null then 0 else [01] end,
			FEB=case when [02] is null then 0 else [02] end,
			MAR=case when [03] is null then 0 else [03] end,
			ABR=case when [04] is null then 0 else [04] end,
			MAY=case when [05] is null then 0 else [05] end,
			JUN=case when [06] is null then 0 else [06] end,
			JUL=case when [07] is null then 0 else [07] end,
			AGO=case when [08] is null then 0 else [08] end,
			SEP=case when [09] is null then 0 else [09] end,
			OCT=case when [10] is null then 0 else [10] end,
			NOV=case when [11] is null then 0 else [11] end,
			DIC=case when [12] is null then 0 else [12] end
			From (
			Select Periodo=DATEPART(YEAR,a.DocDate),MesNum=DATEPART(MONTH,a.DocDate),
				OrdNum=430,Concepto='Percepciones Municipales',
				Total=sum(case when a.Doc='NC' then a.AmountPMun*-1 else a.AmountPMun end)
				From [sal].[Invoices] a
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				Group By DATEPART(YEAR,a.DocDate),DATEPART(MONTH,a.DocDate)
					) v PIVOT (Sum(Total) For MesNum
					In ([01],[02],[03],[04],[05],[06],
					[07],[08],[09],[10],[11],[12])) as PT
		Union
		Select Periodo,OrdNum,Concepto,
			ENE=case when [01] is null then 0 else [01] end,
			FEB=case when [02] is null then 0 else [02] end,
			MAR=case when [03] is null then 0 else [03] end,
			ABR=case when [04] is null then 0 else [04] end,
			MAY=case when [05] is null then 0 else [05] end,
			JUN=case when [06] is null then 0 else [06] end,
			JUL=case when [07] is null then 0 else [07] end,
			AGO=case when [08] is null then 0 else [08] end,
			SEP=case when [09] is null then 0 else [09] end,
			OCT=case when [10] is null then 0 else [10] end,
			NOV=case when [11] is null then 0 else [11] end,
			DIC=case when [12] is null then 0 else [12] end
			From (
			Select Periodo=DATEPART(YEAR,a.DocDate),MesNum=DATEPART(MONTH,a.DocDate),
				OrdNum=510,Concepto='Impuestos Internos',
				Total=sum(case when a.Doc='NC' then a.AmountIInt*-1 else a.AmountIInt end)
				From [sal].[Invoices] a
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				Group By DATEPART(YEAR,a.DocDate),DATEPART(MONTH,a.DocDate)
					) v PIVOT (Sum(Total) For MesNum
					In ([01],[02],[03],[04],[05],[06],
					[07],[08],[09],[10],[11],[12])) as PT
		Union
		Select Periodo,OrdNum,Concepto,
			ENE=case when [01] is null then 0 else [01] end,
			FEB=case when [02] is null then 0 else [02] end,
			MAR=case when [03] is null then 0 else [03] end,
			ABR=case when [04] is null then 0 else [04] end,
			MAY=case when [05] is null then 0 else [05] end,
			JUN=case when [06] is null then 0 else [06] end,
			JUL=case when [07] is null then 0 else [07] end,
			AGO=case when [08] is null then 0 else [08] end,
			SEP=case when [09] is null then 0 else [09] end,
			OCT=case when [10] is null then 0 else [10] end,
			NOV=case when [11] is null then 0 else [11] end,
			DIC=case when [12] is null then 0 else [12] end
			From (
			Select Periodo=DATEPART(YEAR,a.DocDate),MesNum=DATEPART(MONTH,a.DocDate),
				OrdNum=520,Concepto='Otros Tributos',
				Total=sum(case when a.Doc='NC' then a.AmountOTri*-1 else a.AmountOTri end)
				From [sal].[Invoices] a
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				Group By DATEPART(YEAR,a.DocDate),DATEPART(MONTH,a.DocDate)
					) v PIVOT (Sum(Total) For MesNum
					In ([01],[02],[03],[04],[05],[06],
					[07],[08],[09],[10],[11],[12])) as PT
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [acc].[uspRepIvaComDet]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select Periodo=convert(varchar(6),a.RegDate,112),
			a.RegDate,a.DocDate,a.Doc,a.DocLet,a.DocPto,a.DocNum,
			Cuit=isnull(b.CUIT,''),TaxName=case when b.TaxName='' then b.Name else b.TaxName end,
			AmountExe=case when a.Doc='NC' then (a.Amount-a.AmountOTri-a.AmountIInt-
				a.AmountPMun-a.AmountPIBr-a.AmountPIva-a.AmountNGra-a.AmountGrav-a.AmountIva)*-1 
				else (a.Amount-a.AmountOTri-a.AmountIInt-a.AmountPMun-a.AmountPIBr-a.AmountPIva-
				a.AmountNGra-a.AmountGrav-a.AmountIva) end,
			AmountGrav=case when a.Doc='NC' then a.AmountGrav*-1 else a.AmountGrav end,
			AmountIva=case when a.Doc='NC' then a.AmountIva*-1 else a.AmountIva end,
			AmountNGra=case when a.Doc='NC' then a.AmountNGra*-1 else a.AmountNGra end,
			AmountOTri=case when a.Doc='NC' then a.AmountOtri*-1 else a.AmountOTri end,
			AmountIInt=case when a.Doc='NC' then a.AmountIInt*-1 else a.AmountIInt end,
			AmountPMun=case when a.Doc='NC' then a.AmountPMun*-1 else a.AmountPMun end,
			AmountPIBr=case when a.Doc='NC' then a.AmountPIBr*-1 else a.AmountPIBr end,
			AmountPIva=case when a.Doc='NC' then a.AmountPIva*-1 else a.AmountPIva end,
			Amount=case when a.Doc='NC' then a.Amount*-1 else a.Amount end
			From [pur].[Invoices] a
			Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
			Where a.RegDate>=@DateIni and a.RegDate<dateadd(dd,1,@DateEnd)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [acc].[uspRepIvaComIns]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Declare @TaxID int=(Select TaxID From [acc].[Taxes] Where TaxTypeID=1 and TaxGroupID=2)
		Select Periodo=convert(varchar(6),a.RegDate,112),
			a.RegDate,a.DocDate,a.Doc,a.DocLet,a.DocPto,a.DocNum,
			Cuit=isnull(b.CUIT,''),TaxName=case when b.TaxName='' then b.Name else b.TaxName end,
			IvaTas1Grav=case when a.Doc='NC' then ISNULL(c.AmountGrav,0)*-1 else ISNULL(c.AmountGrav,0) end,
			IvaTas1Tax=case when a.Doc='NC' then ISNULL(c.AmountTax,0)*-1 else ISNULL(c.AmountTax,0) end,
			IvaTas2Grav=case when a.Doc='NC' then ISNULL(d.AmountGrav,0)*-1 else ISNULL(d.AmountGrav,0) end,
			IvaTas2Tax=case when a.Doc='NC' then ISNULL(d.AmountTax,0)*-1 else ISNULL(d.AmountTax,0) end,
			IvaTas3Grav=case when a.Doc='NC' then ISNULL(e.AmountGrav,0)*-1 else ISNULL(e.AmountGrav,0) end,
			IvaTas3Tax=case when a.Doc='NC' then ISNULL(e.AmountTax,0)*-1 else ISNULL(e.AmountTax,0) end,
			AmountExe=case when a.Doc='NC' then (a.Amount-a.AmountOTri-a.AmountIInt-
				a.AmountPMun-a.AmountPIBr-a.AmountPIva-a.AmountNGra-a.AmountGrav-a.AmountIva)*-1 
				else (a.Amount-a.AmountOTri-a.AmountIInt-a.AmountPMun-a.AmountPIBr-a.AmountPIva-
				a.AmountNGra-a.AmountGrav-a.AmountIva) end,
			AmountNGra=case when a.Doc='NC' then a.AmountNGra*-1 else a.AmountNGra end,
			AmountOTri=case when a.Doc='NC' then a.AmountOtri*-1 else a.AmountOTri end,
			AmountIInt=case when a.Doc='NC' then a.AmountIInt*-1 else a.AmountIInt end,
			AmountPMun=case when a.Doc='NC' then a.AmountPMun*-1 else a.AmountPMun end,
			AmountPIBr=case when a.Doc='NC' then a.AmountPIBr*-1 else a.AmountPIBr end,
			AmountPIva=case when a.Doc='NC' then a.AmountPIva*-1 else a.AmountPIva end,
			Amount=case when a.Doc='NC' then a.Amount*-1 else a.Amount end
			From [pur].[Invoices] a
			Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
			Left Outer Join [acc].[TaxBook] c On a.DocID=c.DocID and c.TaxID=@TaxID and c.Tasa=21
			Left Outer Join [acc].[TaxBook] d On a.DocID=d.DocID and d.TaxID=@TaxID and d.Tasa=10.50
			Left Outer Join [acc].[TaxBook] e On a.DocID=e.DocID and e.TaxID=@TaxID and e.Tasa=27
			Where a.RegDate>=@DateIni and a.RegDate<dateadd(dd,1,@DateEnd)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [acc].[uspRepIvaComMen]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Declare @TaxID int=(Select TaxID From [acc].[Taxes] Where TaxTypeID=1 and TaxGroupID=2)
		Select Periodo,OrdNum,Concepto,
			ENE=case when [01] is null then 0 else [01] end,
			FEB=case when [02] is null then 0 else [02] end,
			MAR=case when [03] is null then 0 else [03] end,
			ABR=case when [04] is null then 0 else [04] end,
			MAY=case when [05] is null then 0 else [05] end,
			JUN=case when [06] is null then 0 else [06] end,
			JUL=case when [07] is null then 0 else [07] end,
			AGO=case when [08] is null then 0 else [08] end,
			SEP=case when [09] is null then 0 else [09] end,
			OCT=case when [10] is null then 0 else [10] end,
			NOV=case when [11] is null then 0 else [11] end,
			DIC=case when [12] is null then 0 else [12] end
			From (
			Select Periodo=DATEPART(YEAR,a.RegDate),MesNum=DATEPART(MONTH,a.RegDate),
				OrdNum=100,Concepto='Importe Exento',
				Total=sum(case when a.Doc='NC' then (a.Amount-a.AmountOTri-a.AmountIInt-
					a.AmountPMun-a.AmountPIBr-a.AmountPIva-a.AmountNGra-a.AmountGrav-a.AmountIva)*-1 
					else (a.Amount-a.AmountOTri-a.AmountIInt-a.AmountPMun-a.AmountPIBr-a.AmountPIva-
						a.AmountNGra-a.AmountGrav-a.AmountIva) end)
				From [pur].[Invoices] a
				Where a.RegDate>=@DateIni and a.RegDate<dateadd(dd,1,@DateEnd)
				Group By DATEPART(YEAR,a.RegDate),DATEPART(MONTH,a.RegDate)
					) v PIVOT (Sum(Total) For MesNum
					In ([01],[02],[03],[04],[05],[06],
					[07],[08],[09],[10],[11],[12])) as PT
		Union
		Select Periodo,OrdNum,Concepto,
			ENE=case when [01] is null then 0 else [01] end,
			FEB=case when [02] is null then 0 else [02] end,
			MAR=case when [03] is null then 0 else [03] end,
			ABR=case when [04] is null then 0 else [04] end,
			MAY=case when [05] is null then 0 else [05] end,
			JUN=case when [06] is null then 0 else [06] end,
			JUL=case when [07] is null then 0 else [07] end,
			AGO=case when [08] is null then 0 else [08] end,
			SEP=case when [09] is null then 0 else [09] end,
			OCT=case when [10] is null then 0 else [10] end,
			NOV=case when [11] is null then 0 else [11] end,
			DIC=case when [12] is null then 0 else [12] end
			From (
			Select Periodo=DATEPART(YEAR,a.RegDate),MesNum=DATEPART(MONTH,a.RegDate),
				OrdNum=200+Convert(int,c.Tasa),Concepto='Gravado Iva ' + Convert(Char(5),c.Tasa) + '%',
				Total=sum(case when a.Doc='NC' then c.AmountGrav*-1 else c.AmountGrav end)
				From [pur].[Invoices] a
				Left Outer Join [acc].[TaxBook] c On a.DocID=c.DocID and c.TaxID=@TaxID
				Where a.RegDate>=@DateIni and a.RegDate<dateadd(dd,1,@DateEnd)
					and c.Tasa is not null
				Group By DATEPART(YEAR,a.RegDate),DATEPART(MONTH,a.RegDate),c.Tasa
					) v PIVOT (Sum(Total) For MesNum
					In ([01],[02],[03],[04],[05],[06],
					[07],[08],[09],[10],[11],[12])) as PT
		Union
		Select Periodo,OrdNum,Concepto,
			ENE=case when [01] is null then 0 else [01] end,
			FEB=case when [02] is null then 0 else [02] end,
			MAR=case when [03] is null then 0 else [03] end,
			ABR=case when [04] is null then 0 else [04] end,
			MAY=case when [05] is null then 0 else [05] end,
			JUN=case when [06] is null then 0 else [06] end,
			JUL=case when [07] is null then 0 else [07] end,
			AGO=case when [08] is null then 0 else [08] end,
			SEP=case when [09] is null then 0 else [09] end,
			OCT=case when [10] is null then 0 else [10] end,
			NOV=case when [11] is null then 0 else [11] end,
			DIC=case when [12] is null then 0 else [12] end
			From (
			Select Periodo=DATEPART(YEAR,a.RegDate),MesNum=DATEPART(MONTH,a.RegDate),
				OrdNum=200+Convert(int,c.Tasa),Concepto='Importe Iva ' + Convert(Char(5),c.Tasa) + '%',
				Total=sum(case when a.Doc='NC' then c.AmountTax*-1 else c.AmountTax end)
				From [pur].[Invoices] a
				Left Outer Join [acc].[TaxBook] c On a.DocID=c.DocID and c.TaxID=@TaxID
				Where a.RegDate>=@DateIni and a.RegDate<dateadd(dd,1,@DateEnd)
					and c.Tasa is not null
				Group By DATEPART(YEAR,a.RegDate),DATEPART(MONTH,a.RegDate),c.Tasa
					) v PIVOT (Sum(Total) For MesNum
					In ([01],[02],[03],[04],[05],[06],
					[07],[08],[09],[10],[11],[12])) as PT
		Union
		Select Periodo,OrdNum,Concepto,
			ENE=case when [01] is null then 0 else [01] end,
			FEB=case when [02] is null then 0 else [02] end,
			MAR=case when [03] is null then 0 else [03] end,
			ABR=case when [04] is null then 0 else [04] end,
			MAY=case when [05] is null then 0 else [05] end,
			JUN=case when [06] is null then 0 else [06] end,
			JUL=case when [07] is null then 0 else [07] end,
			AGO=case when [08] is null then 0 else [08] end,
			SEP=case when [09] is null then 0 else [09] end,
			OCT=case when [10] is null then 0 else [10] end,
			NOV=case when [11] is null then 0 else [11] end,
			DIC=case when [12] is null then 0 else [12] end
			From (
			Select Periodo=DATEPART(YEAR,a.RegDate),MesNum=DATEPART(MONTH,a.RegDate),
				OrdNum=300,Concepto='Importe No Gravado',
				Total=sum(case when a.Doc='NC' then a.AmountNGra*-1 else a.AmountNGra end)
				From [pur].[Invoices] a
				Where a.RegDate>=@DateIni and a.RegDate<dateadd(dd,1,@DateEnd)
				Group By DATEPART(YEAR,a.RegDate),DATEPART(MONTH,a.RegDate)
					) v PIVOT (Sum(Total) For MesNum
					In ([01],[02],[03],[04],[05],[06],
					[07],[08],[09],[10],[11],[12])) as PT
		Union
		Select Periodo,OrdNum,Concepto,
			ENE=case when [01] is null then 0 else [01] end,
			FEB=case when [02] is null then 0 else [02] end,
			MAR=case when [03] is null then 0 else [03] end,
			ABR=case when [04] is null then 0 else [04] end,
			MAY=case when [05] is null then 0 else [05] end,
			JUN=case when [06] is null then 0 else [06] end,
			JUL=case when [07] is null then 0 else [07] end,
			AGO=case when [08] is null then 0 else [08] end,
			SEP=case when [09] is null then 0 else [09] end,
			OCT=case when [10] is null then 0 else [10] end,
			NOV=case when [11] is null then 0 else [11] end,
			DIC=case when [12] is null then 0 else [12] end
			From (
			Select Periodo=DATEPART(YEAR,a.RegDate),MesNum=DATEPART(MONTH,a.RegDate),
				OrdNum=400,Concepto='Percepciones IVA',
				Total=sum(case when a.Doc='NC' then a.AmountPIva*-1 else a.AmountPIva end)
				From [pur].[Invoices] a
				Where a.RegDate>=@DateIni and a.RegDate<dateadd(dd,1,@DateEnd)
				Group By DATEPART(YEAR,a.RegDate),DATEPART(MONTH,a.RegDate)
					) v PIVOT (Sum(Total) For MesNum
					In ([01],[02],[03],[04],[05],[06],
					[07],[08],[09],[10],[11],[12])) as PT
		Union
		Select Periodo,OrdNum,Concepto,
			ENE=case when [01] is null then 0 else [01] end,
			FEB=case when [02] is null then 0 else [02] end,
			MAR=case when [03] is null then 0 else [03] end,
			ABR=case when [04] is null then 0 else [04] end,
			MAY=case when [05] is null then 0 else [05] end,
			JUN=case when [06] is null then 0 else [06] end,
			JUL=case when [07] is null then 0 else [07] end,
			AGO=case when [08] is null then 0 else [08] end,
			SEP=case when [09] is null then 0 else [09] end,
			OCT=case when [10] is null then 0 else [10] end,
			NOV=case when [11] is null then 0 else [11] end,
			DIC=case when [12] is null then 0 else [12] end
			From (
			Select Periodo=DATEPART(YEAR,a.RegDate),MesNum=DATEPART(MONTH,a.RegDate),
				OrdNum=420,Concepto='Percepciones Ing.Brutos',
				Total=sum(case when a.Doc='NC' then a.AmountPIBr*-1 else a.AmountPIBr end)
				From [pur].[Invoices] a
				Where a.RegDate>=@DateIni and a.RegDate<dateadd(dd,1,@DateEnd)
				Group By DATEPART(YEAR,a.RegDate),DATEPART(MONTH,a.RegDate)
					) v PIVOT (Sum(Total) For MesNum
					In ([01],[02],[03],[04],[05],[06],
					[07],[08],[09],[10],[11],[12])) as PT
		Union
		Select Periodo,OrdNum,Concepto,
			ENE=case when [01] is null then 0 else [01] end,
			FEB=case when [02] is null then 0 else [02] end,
			MAR=case when [03] is null then 0 else [03] end,
			ABR=case when [04] is null then 0 else [04] end,
			MAY=case when [05] is null then 0 else [05] end,
			JUN=case when [06] is null then 0 else [06] end,
			JUL=case when [07] is null then 0 else [07] end,
			AGO=case when [08] is null then 0 else [08] end,
			SEP=case when [09] is null then 0 else [09] end,
			OCT=case when [10] is null then 0 else [10] end,
			NOV=case when [11] is null then 0 else [11] end,
			DIC=case when [12] is null then 0 else [12] end
			From (
			Select Periodo=DATEPART(YEAR,a.RegDate),MesNum=DATEPART(MONTH,a.RegDate),
				OrdNum=430,Concepto='Percepciones Municipales',
				Total=sum(case when a.Doc='NC' then a.AmountPMun*-1 else a.AmountPMun end)
				From [pur].[Invoices] a
				Where a.RegDate>=@DateIni and a.RegDate<dateadd(dd,1,@DateEnd)
				Group By DATEPART(YEAR,a.RegDate),DATEPART(MONTH,a.RegDate)
					) v PIVOT (Sum(Total) For MesNum
					In ([01],[02],[03],[04],[05],[06],
					[07],[08],[09],[10],[11],[12])) as PT
		Union
		Select Periodo,OrdNum,Concepto,
			ENE=case when [01] is null then 0 else [01] end,
			FEB=case when [02] is null then 0 else [02] end,
			MAR=case when [03] is null then 0 else [03] end,
			ABR=case when [04] is null then 0 else [04] end,
			MAY=case when [05] is null then 0 else [05] end,
			JUN=case when [06] is null then 0 else [06] end,
			JUL=case when [07] is null then 0 else [07] end,
			AGO=case when [08] is null then 0 else [08] end,
			SEP=case when [09] is null then 0 else [09] end,
			OCT=case when [10] is null then 0 else [10] end,
			NOV=case when [11] is null then 0 else [11] end,
			DIC=case when [12] is null then 0 else [12] end
			From (
			Select Periodo=DATEPART(YEAR,a.RegDate),MesNum=DATEPART(MONTH,a.RegDate),
				OrdNum=510,Concepto='Impuestos Internos',
				Total=sum(case when a.Doc='NC' then a.AmountIInt*-1 else a.AmountIInt end)
				From [pur].[Invoices] a
				Where a.RegDate>=@DateIni and a.RegDate<dateadd(dd,1,@DateEnd)
				Group By DATEPART(YEAR,a.RegDate),DATEPART(MONTH,a.RegDate)
					) v PIVOT (Sum(Total) For MesNum
					In ([01],[02],[03],[04],[05],[06],
					[07],[08],[09],[10],[11],[12])) as PT
		Union
		Select Periodo,OrdNum,Concepto,
			ENE=case when [01] is null then 0 else [01] end,
			FEB=case when [02] is null then 0 else [02] end,
			MAR=case when [03] is null then 0 else [03] end,
			ABR=case when [04] is null then 0 else [04] end,
			MAY=case when [05] is null then 0 else [05] end,
			JUN=case when [06] is null then 0 else [06] end,
			JUL=case when [07] is null then 0 else [07] end,
			AGO=case when [08] is null then 0 else [08] end,
			SEP=case when [09] is null then 0 else [09] end,
			OCT=case when [10] is null then 0 else [10] end,
			NOV=case when [11] is null then 0 else [11] end,
			DIC=case when [12] is null then 0 else [12] end
			From (
			Select Periodo=DATEPART(YEAR,a.RegDate),MesNum=DATEPART(MONTH,a.RegDate),
				OrdNum=520,Concepto='Otros Tributos',
				Total=sum(case when a.Doc='NC' then a.AmountOTri*-1 else a.AmountOTri end)
				From [pur].[Invoices] a
				Where a.RegDate>=@DateIni and a.RegDate<dateadd(dd,1,@DateEnd)
				Group By DATEPART(YEAR,a.RegDate),DATEPART(MONTH,a.RegDate)
					) v PIVOT (Sum(Total) For MesNum
					In ([01],[02],[03],[04],[05],[06],
					[07],[08],[09],[10],[11],[12])) as PT
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

