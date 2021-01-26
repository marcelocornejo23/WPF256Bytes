Create Or Alter Procedure [pur].[uspGetDocsDispatchNotesDetail]
(
	@DocID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,c.ProductID,ProductName=isnull(d.Name,''),
			Detail=isnull(d.detail,''),BarCode=isnull(d.BarCode,''),
			c.BatchID,Batch=isnull(e.Batch,''),VtoDate=e.VtoDate,
			c.SNTInf,Quantity=sum(c.QtyIng+c.QtyDev)
			From [pur].[DispatchNotes] a
			Left Outer Join [pur].[Receivings] b On a.SupplierID=b.SupplierID
				and a.DocLet=b.RemLet and a.DocPto=b.RemPto and a.DocNum=b.RemNum
			Left Outer Join [pur].[ReceivingsDetail] c On b.DocID=c.DocID
			Left Outer Join [pro].[Products] d On c.ProductID=d.ProductID
			Left Outer Join [pro].[Batchs] e On c.BatchID=e.BatchID
			Where a.DocID=@DocID
			Group By a.DocID,b.StockID,c.WarehID,d.Name,
				c.ProductID,d.Name,d.Detail,d.BarCode,
				c.BatchID,e.Batch,e.VtoDate,c.SNTInf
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


Create Or Alter Procedure [pur].[uspGetDocsDispatchNotes] 
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Souser varchar(100),
			@Sql varchar(1000),@Index int=0
		Set @Source='[pur].[vDocDispatchNotes]'
		Set @Sql='Select * From '+@Source+' Where '+@Condition
		Exec(@Sql)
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
