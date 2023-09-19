IF EXISTS(SELECT 1 from sys.views where name='vNCMaxInvoice' and type='v')
	DROP VIEW [sal].[vNCMaxInvoice]
GO

Create View [sal].[vNCMaxInvoice]
As
	Select y.DocIDC,z.CbteTipo,z.Doc,z.DocLet,z.DocPto,z.DocNum
		From (Select DocIDC,MaxScore=max(Amount)
			From [sal].[AccRel]
			Where substring(DocC,1,2)='NC'
			Group By DocIDC) x
		Join [sal].[AccRel] y On y.DocIDC=x.DocIDC
			and y.Amount=x.MaxScore
		Join [sal].[Invoices] z On y.DocIDD=z.DocID
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspRepPercepcionesPasivo]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspRepPercepcionesPasivo]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspRepPercepcionesActivo]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspRepPercepcionesActivo]
GO

Create Procedure [acc].[uspRepPercepcionesPasivo]
(
	@DateIni char(8),@DateEnd char(8),
	@ProvinceID int,@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select c.Doc,c.CbteTipo,c.DocLet,c.DocPto,c.DocNum,Cuit=isnull(d.Cuit,''),
			c.DocDate,RegDate=c.DocDate,Tasa,e.AfipCode,
			AmountGrav=case when c.Doc='NC' then a.AmountGrav*-1 else a.AmountGrav end,
			AmountTax=case when c.Doc='NC' then a.AmountTax*-1 else a.AmountTax end,
			d.IvaID,d.IngBTypeID,d.IngBInsc,
			Frecuencia=z.FrePerPas,Aplicativo=z.AppPerPas,
			AsoCbteTipo=isnull(y.CbteTipo,0),
			AsoDoc=isnull(y.Doc,'  '),AsoLet=isnull(y.DocLet,' '),
			AsoPto=isnull(y.DocPto,0),AsoNum=isnull(y.DocNum,0),
			CodRegPer=z.CodRegPer,CodOpePer=z.CodOpePer
		From [acc].[TaxBook] a
		Left Outer Join [acc].[Taxes] b On a.TaxID=b.TaxID
		Left Outer Join [sal].[Invoices] c On a.DocID=c.DocID
		Left Outer Join [sal].[Customers] d On c.CustomerID=d.CustomerID
		Left Outer Join [gen].[Provinces] e On b.ProvinceID=e.ProvinceID
		Left Outer Join [sal].[vNCMaxInvoice] y On c.DocID=y.DocIDC
		Left Outer Join [acc].[ParIngBrutos] z On e.ProvinceID=z.ProvinceID
		Where b.TaxGroupID=1 and b.TaxTypeID=3
			and c.DocDate>=@DateIni and c.DocDate<dateadd(dd,1,@DateEnd)
			and (@ProvinceID=0 or b.ProvinceID=@ProvinceID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [acc].[uspRepPercepcionesActivo]
(
	@DateIni char(8),@DateEnd char(8),
	@ProvinceID int,@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select c.Doc,c.DocLet,c.DocPto,c.DocNum,Cuit=isnull(d.Cuit,''),
			c.DocDate,c.RegDate,e.AfipCode,
			AmountTax=case when c.Doc='NC' then a.AmountTax*-1 else a.AmountTax end,
			d.IvaID,d.IngBTypeID,d.IngBInsc,
			Frecuencia=z.FrePerAct,Aplicativo=z.AppPerAct,
			CodRegPer=z.CodRegPer,CodOpePer=z.CodOpePer
		From [acc].[TaxBook] a
		Left Outer Join [acc].[Taxes] b On a.TaxID=b.TaxID
		Left Outer Join [pur].[Invoices] c On a.DocID=c.DocID
		Left Outer Join [pur].[Suppliers] d On c.SupplierID=d.SupplierID
		Left Outer Join [gen].[Provinces] e On b.ProvinceID=e.ProvinceID
		Left Outer Join [acc].[ParIngBrutos] z On e.ProvinceID=z.ProvinceID
		Where b.TaxGroupID=2 and b.TaxTypeID=3
			and c.RegDate>=@DateIni and c.RegDate<dateadd(dd,1,@DateEnd)
			and (@ProvinceID=0 or b.ProvinceID=@ProvinceID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspRepRetencionesPasivo]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspRepRetencionesPasivo]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspRepRetencionesActivo]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspRepRetencionesActivo]
GO

Create or Alter Procedure [acc].[uspRepRetencionesPasivo]
(
	@DateIni char(8),@DateEnd char(8),
	@ProvinceID int,@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select Doc=c.DocTyp,c.DocLet,
			DocPto=case when e.ProvCode='MI' then 0 else c.DocPto end,
			DocNum=case when e.ProvCode='MI' then 0 else c.DocNum end,
			Cuit=isnull(d.Cuit,''),
			c.DocDate,RegDate=c.DocDate,a.AmountGrav,a.Tasa,a.AmountTax,e.AfipCode,
			d.IvaID,d.IngBTypeID,d.IngBInsc,
			Frecuencia=z.FreRetPas,Aplicativo=z.AppRetPas,
			CerPto=isnull(f.DocPto,0),
			CerNum=isnull(f.DocNum,0),
			CodRegRet=z.CodRegRet,CodOpeRet=z.CodOpeRet
		From [acc].[TaxBook] a
		Left Outer Join [acc].[Taxes] b On a.TaxID=b.TaxID
		Left Outer Join [pur].[Payments] c On a.DocID=c.DocID
		Left Outer Join [pur].[Suppliers] d On c.SupplierID=d.SupplierID
		Left Outer Join [gen].[Provinces] e On b.ProvinceID=e.ProvinceID
		Left Outer Join [acc].[RetPasIngBrutos] f On a.DocID=f.DocID
			and a.TaxID=f.TaxID and f.StdID<>'A'
		Left Outer Join [acc].[ParIngBrutos] z On e.ProvinceID=z.ProvinceID
		Where b.TaxGroupID=4 and b.TaxTypeID=10
			and c.DocDate>=@DateIni and c.DocDate<dateadd(dd,1,@DateEnd)
			and (@ProvinceID=0 or b.ProvinceID=@ProvinceID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [acc].[uspRepRetencionesActivo]
(
	@DateIni char(8),@DateEnd char(8),
	@ProvinceID int,@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select Doc=c.DocTyp,c.DocLet,c.DocPto,c.DocNum,Cuit=isnull(d.Cuit,''),
			c.DocDate,RegDate=c.DocDate,AmountTax=a.Amount,e.AfipCode,
			d.IvaID,d.IngBTypeID,d.IngBInsc,
			Frecuencia=z.FreRetAct,Aplicativo=z.AppRetAct,
			CerPto=a.DocPto,CerNum=a.DocNum,
			CodRegRet=z.CodRegRet,CodOpeRet=z.CodOpeRet
		From [acc].[RetencionesAct] a
		Left Outer Join [acc].[Taxes] b On a.TaxID=b.TaxID
		Left Outer Join [sal].[Payments] c On a.DocID=c.DocID
		Left Outer Join [sal].[Customers] d On c.CustomerID=d.CustomerID
		Left Outer Join [gen].[Provinces] e On b.ProvinceID=e.ProvinceID
		Left Outer Join [acc].[TaxBook] f On a.DocID=f.DocID
			and a.TaxID=f.TaxID
		Left Outer Join [acc].[ParIngBrutos] z On e.ProvinceID=z.ProvinceID
		Where b.TaxGroupID=3 and b.TaxTypeID=10
			and c.DocDate>=@DateIni and c.DocDate<dateadd(dd,1,@DateEnd)
			and (@ProvinceID=0 or b.ProvinceID=@ProvinceID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO


Create Or Alter Procedure [acc].[uspRepRetencionesGcias]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Declare @TaxID int=(Select Top 1 TaxID From [acc].[Taxes]
			Where TaxGroupID=4 and TaxTypeID=9)
		Select Doc=c.DocTyp,c.DocLet,c.DocPto,c.DocNum,Cuit=isnull(d.Cuit,''),
			c.DocDate,RegDate=c.DocDate,b.AmountGrav,a.Tasa,
			AmountTax=a.AmountRet,AfipCode='',
			d.IvaID,a.GciaTypeID,a.GciaInscID,d.GciaInsc,
			Frecuencia='M',Aplicativo='Sicore',
			CerPto=a.DocPto,CerNum=a.DocNum,a.AutoRetencion
		From [acc].[RetPasGanancias] a
		Left Outer Join [acc].[TaxBook] b On a.DocID=b.DocID
			and b.TaxID=@TaxID
		Left Outer Join [pur].[Payments] c On a.DocID=c.DocID
		Left Outer Join [pur].[Suppliers] d On c.SupplierID=d.SupplierID
		Where c.DocDate>=@DateIni and c.DocDate<dateadd(dd,1,@DateEnd)
			and c.StdID<>'A'
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
