Create Or Alter View [pur].[vWorkOrdersDev]
As
	Select a.DocID,a.DocDate,a.DocCauseID,DocCauseName=isnull(j.Name,''),
		a.SupplierID,SupplierName=c.Name,CityName=c.CityName,
		Address=c.AddressStreet,PostalCode=c.PostalCode,
		Cuit=c.Cuit,IvaName=c.IvaName,a.Priority,a.Recall,
		a.StockID,a.DOrdTypeID,DOrdTypeName=isnull(d.Name,''),
		b.WarehID,b.PackID,LabelPack=isnull(e.LabelCode,''),
		b.ProductID,ProductName=isnull(f.Name,''),
		Detail=isnull(f.Detail,''),BarCode=isnull(f.BarCode,''),
		b.BatchID,BatchName=isnull(g.Batch,''),g.VtoDate,
		b.SerialID,TraceCode=isnull(h.TraceCode,''),
		SerieLength=isnull(h.SerieLength,0),
		UnitItem=isnull(h.UnitItem,0),
		LabelCode=isnull(h.LabelCode,''),
		SNTInf=isnull(h.SNTInf,0),f.CTempID,
		CTempName=ISNULL(i.Name,''),CTempNote=isnull(f.CTempNote,''),
		QtyOrd=b.QtyDev-b.QtyDes
	From [pur].[DevOrders] a
	Left Outer Join [pur].[DevOrdersDetail] b On a.DocID=b.DocID
	Left Outer Join [pur].[vSuppliers] c On a.SupplierID=c.SupplierID
	Left Outer Join [pur].[DevOrderTypes] d On a.DOrdTypeID=d.DOrdTypeID
	Left Outer Join [pro].[ProdPacks] e On b.PackID=e.PackID
	Left Outer Join [pro].[Products] f On b.ProductID=f.ProductID
	Left Outer Join [pro].[Batchs] g On b.BatchID=g.BatchID
	Left Outer Join [pro].[ProdSerials] h On b.SerialID=h.SerialID
	Left Outer Join [pro].[ConservationTemps] i On f.CTempID=i.CTempID
	Left Outer Join [gen].[StdCauses] j On a.DocCauseID=j.StdCauseID
	Where a.StdID='' and b.QtyDev>b.QtyDes
GO

Create Or Alter Procedure [pur].[uspGetWorkOrdersDev] 
(
	@DocID int,@SupplierID int,
	@StockID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select * From [pur].[vWorkOrdersDev]
			Where (SupplierID=@SupplierID and StockID=@StockID)
				or DocID=@DocID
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

