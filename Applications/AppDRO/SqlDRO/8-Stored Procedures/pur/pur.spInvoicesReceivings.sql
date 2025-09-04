Create or Alter Procedure [pur].[uspGetInvoicesReceivingsSum]
(
	@SupplierID int,@UserLog varchar(20)
)
As
--Exec [pur].[uspGetInvoicesReceivingsSum] 231,'MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.DocDate,
			a.SupplierID,a.SupplierName,a.SuppPayID,a.AgentID,a.AgentName,
			a.RemLet,a.RemPto,a.RemNum,a.InvLet,a.InvPto,a.InvNum
		From [pur].[vReceivings] a
		Where a.SupplierID=@SupplierID and a.StdID='X'
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO


Create or Alter Procedure [pur].[uspGetInvoicesReceivingsDet]
(
	@IngID int,@UserLog varchar(20)
)
As
--Exec [pur].[uspGetInvoicesReceivingsDet] 39711,'MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.detail,''),
			a.BatchID,Batch=isnull(c.Batch,''),ExpDate=c.ExpDate,
			Quantity=a.QtyIng-isnull(z.Quantity,0)
			From [pur].[ReceivingsDetail] a
			Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
			Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
			Left Outer Join [pur].[vInvoicesReceivings] z On a.DocID=z.IngID
				and a.ProductID=z.ProductID and a.BatchID=z.BatchID
			Where a.DocID=@IngID 
				and a.QtyIng-isnull(z.Quantity,0)>0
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

