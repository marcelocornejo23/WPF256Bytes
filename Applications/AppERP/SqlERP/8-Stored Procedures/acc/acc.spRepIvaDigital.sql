Create or Alter Procedure [acc].[uspRepIvaDigitalVentas]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocDate,RegDate=a.DocDate,a.DueDate,
			a.CbteTipo,a.DocPto,a.DocNum,a.IvaTasas,
			Cuit=isnull(b.Cuit,''),RazonSocial=isnull(b.Name,''),
			a.Amount,a.AmountGrav,a.AmountNGra,a.AmountIva,
			a.AmountOTri,a.AmountIInt,
			a.AmountPIBr,a.AmountPIva,a.AmountPMun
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

Create or Alter Procedure [acc].[uspRepIvaDigitalCompras]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocDate,a.RegDate,a.DueDate,
			a.CbteTipo,a.DocPto,a.DocNum,a.IvaTasas,
			Cuit=isnull(b.Cuit,''),RazonSocial=isnull(b.Name,''),
			a.Amount,a.AmountGrav,a.AmountNGra,a.AmountIva,
			a.AmountOTri,a.AmountIInt,
			a.AmountPIBr,a.AmountPIva,a.AmountPMun
		From [pur].[Invoices] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
			and a.StdID<>'A'
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
