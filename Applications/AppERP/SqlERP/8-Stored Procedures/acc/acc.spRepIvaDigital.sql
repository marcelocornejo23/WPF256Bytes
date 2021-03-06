Create or Alter Procedure [acc].[uspRepIvaDigitalVentas]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocDate,RegDate=a.DocDate,a.DueDate,
			a.CbteTipo,a.Doc,a.DocLet,a.DocPto,a.DocNum,
			IvaTasas=case when a.IvaTasas=0 then 1 else a.IvaTasas end,
			Cuit=isnull(b.Cuit,''),TaxName=isnull(b.Name,''),
			a.Amount,a.AmountGrav,a.AmountNGra,a.AmountIva,
			a.AmountOTri,a.AmountIInt,
			a.AmountPIBr,a.AmountPIva,a.AmountPMun,
			AmountExe=a.Amount-a.AmountOTri-a.AmountIInt-
				a.AmountPMun-a.AmountPIBr-a.AmountPIva-
				a.AmountNGra-a.AmountGrav-a.AmountIva,
			a.DocID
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
		Select a.CbteTipo,a.DocPto,a.DocNum,
			AmountGrav=isnull(c.AmountGrav,0),
			AmountTax=isnull(c.AmountTax,0),
			IvaCodigo=isnull(z.ID,3),Cuit=isnull(b.Cuit,''),
			RegDate=a.DocDate,a.DocID
		From [sal].[Invoices] a
		Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
		Left Outer Join [acc].[vTaxBook] c On a.DocID=c.DocID
			and c.TaxGroupID=1 and c.TaxTypeID=1
		Left Outer Join [afi].[IvaAlicuotas] z On isnull(c.Tasa,0)=z.Tasa
		Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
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
			a.CbteTipo,a.Doc,a.DocLet,a.DocPto,a.DocNum,
			IvaTasas=case when a.IvaTasas=0 then 1 else a.IvaTasas end,
			Cuit=isnull(b.Cuit,''),TaxName=isnull(b.Name,''),
			a.Amount,a.AmountGrav,a.AmountIva,
			a.AmountOTri,a.AmountIInt,
			a.AmountPIBr,a.AmountPIva,a.AmountPMun,
			AmountNGra=case when a.DocLet='A' then a.AmountNGra
				else a.Amount-a.AmountOTri-a.AmountIInt-
				a.AmountPMun-a.AmountPIBr-a.AmountPIva-
				a.AmountNGra-a.AmountGrav-a.AmountIva end,
			AmountExe=case when a.DocLet='A' then 
				a.Amount-a.AmountOTri-a.AmountIInt-
				a.AmountPMun-a.AmountPIBr-a.AmountPIva-
				a.AmountNGra-a.AmountGrav-a.AmountIva else 0 end,
			a.DocID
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
		Select a.CbteTipo,a.DocPto,a.DocNum,
			AmountGrav=isnull(c.AmountGrav,0),
			AmountTax=isnull(c.AmountTax,0),
			IvaCodigo=isnull(z.ID,3),Cuit=isnull(b.Cuit,''),
			a.RegDate,a.DocID
		From [pur].[Invoices] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [acc].[vTaxBook] c On a.DocID=c.DocID
			and c.TaxGroupID=1 and c.TaxTypeID=1
		Left Outer Join [afi].[IvaAlicuotas] z On c.Tasa=z.Tasa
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

