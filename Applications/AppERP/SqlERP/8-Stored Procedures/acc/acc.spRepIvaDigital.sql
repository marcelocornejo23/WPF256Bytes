Create or Alter Procedure [acc].[uspRepIvaDigitalVentas]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocDate,RegDate=a.DocDate,a.DueDate,
			a.CbteTipo,a.Doc,a.DocLet,a.DocPto,a.DocNum,a.IvaTasas,
			Cuit=isnull(b.Cuit,''),TaxName=isnull(b.Name,''),
			a.Amount,a.AmountGrav,a.AmountNGra,a.AmountIva,
			a.AmountOTri,a.AmountIInt,
			a.AmountPIBr,a.AmountPIva,a.AmountPMun,
			AmountExe=a.Amount-a.AmountOTri-a.AmountIInt-
				a.AmountPMun-a.AmountPIBr-a.AmountPIva-
				a.AmountNGra-a.AmountGrav-a.AmountIva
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

Create or Alter Procedure [acc].[uspRepIvaDigitalVentasAlicuotas]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.CbteTipo,a.DocPto,a.DocNum,b.AmountGrav,b.AmountTax,
			IvaCodigo=isnull(z.ID,''),Cuit=isnull(d.Cuit,''),
			RegDate=a.DocDate
		From [sal].[Invoices] a
		Left Outer Join [acc].[TaxBook] b On a.DocID=b.DocID
		Left Outer Join [acc].[Taxes] c On b.TaxID=c.TaxID
		Left Outer Join [sal].[Customers] d On a.CustomerID=d.CustomerID
		Left Outer Join [afi].[IvaAlicuotas] z On b.Tasa=z.Tasa
		Where b.DocID Is Not Null 
			and c.TaxGroupID=1 and c.TaxTypeID=1
			and a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create or Alter Procedure [acc].[uspRepIvaDigitalCompras]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocDate,a.RegDate,a.DueDate,
			a.CbteTipo,a.Doc,a.DocLet,a.DocPto,a.DocNum,a.IvaTasas,
			Cuit=isnull(b.Cuit,''),TaxName=isnull(b.Name,''),
			a.Amount,a.AmountGrav,a.AmountNGra,a.AmountIva,
			a.AmountOTri,a.AmountIInt,
			a.AmountPIBr,a.AmountPIva,a.AmountPMun,
			AmountExe=a.Amount-a.AmountOTri-a.AmountIInt-
				a.AmountPMun-a.AmountPIBr-a.AmountPIva-
				a.AmountNGra-a.AmountGrav-a.AmountIva
		From [pur].[Invoices] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Where a.RegDate>=@DateIni and a.RegDate<dateadd(dd,1,@DateEnd)
			and a.StdID<>'A'
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create or Alter Procedure [acc].[uspRepIvaDigitalComprasAlicuotas]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.CbteTipo,a.DocPto,a.DocNum,b.AmountGrav,b.AmountTax,
			IvaCodigo=isnull(z.ID,''),Cuit=isnull(d.Cuit,''),a.RegDate
		From [pur].[Invoices] a
		Left Outer Join [acc].[TaxBook] b On a.DocID=b.DocID
		Left Outer Join [acc].[Taxes] c On b.TaxID=c.TaxID
		Left Outer Join [pur].[Suppliers] d On a.SupplierID=d.SupplierID
		Left Outer Join [afi].[IvaAlicuotas] z On b.Tasa=z.Tasa
		Where b.DocID Is Not Null 
			and c.TaxGroupID=2 and c.TaxTypeID=1
			and a.RegDate>=@DateIni and a.RegDate<dateadd(dd,1,@DateEnd)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

