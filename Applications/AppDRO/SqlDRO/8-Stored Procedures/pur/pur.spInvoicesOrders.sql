Create or Alter Procedure [pur].[uspGetInvoicesOrdersSum]
(
	@SupplierID int,@UserLog varchar(20)
)
As
--Exec [pur].[uspGetInvoicesOrdersSum] 231,'MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.DocDate,a.DaysDel,
			a.SupplierID,a.SupplierName,a.SuppPayID,
			a.TemplateID,a.DesTyp,a.DesID,a.DiscountG,
			a.PayTypeID,a.DaysDue,a.PayMethID,a.DaysVal
		From [pur].[vOrders] a
		Where a.SupplierID=@SupplierID and a.StdID=''
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO


Create or Alter Procedure [pur].[uspGetInvoicesOrdersDet]
(
	@OrdID int,@UserLog varchar(20)
)
As
--Exec [pur].[uspGetInvoicesOrdersDet] 39711,'MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.detail,''),
			a.ExpDate,a.UnitPrice,a.Disc1,a.Disc2,a.DecPrice,a.PriceUnit,
			Quantity=a.QtyRep+a.QtySeg-isnull(z.Quantity,0)
			From [pur].[OrdersDetail] a
			Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
			Left Outer Join [pur].[vInvoicesOrders] z On a.DocID=z.OrdID
				and a.ProductID=z.ProductID and a.ExpDate=z.ExpDate
			Where a.DocID=@OrdID 
				and a.QtyRep+a.QtySeg-isnull(z.Quantity,0)>0
				and a.Canceled=0
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

