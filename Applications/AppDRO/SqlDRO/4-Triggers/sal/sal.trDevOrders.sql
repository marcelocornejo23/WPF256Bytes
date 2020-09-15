Create Or Alter Trigger [sal].[fdDevOrders] On [sal].[DevOrders] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[DevOrdersDetail] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[DevOrdersCancel] Where DocID In 
			(Select docid From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Trigger [sal].[fuDevOrdersDetail] On [sal].[DevOrdersDetail] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(QtyIng)
			Begin
				Update [sal].[DevOrders] 
					Set StdID=z.StdID
					From [sal].[DevOrders] y,
					(Select DocID,StdID=case when sum(QtyOrd)>sum(QtyIng) then ' ' 
						else 'X' end
						From [sal].[DevOrdersDetail] 
						Where DocID In (Select DocID From Inserted Group By DocID)
						Group By DocID) z
					Where y.DocID=z.DocID and y.StdID<>'A'
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Trigger [sal].[fiDevOrdersCancel] On [sal].[DevOrdersCancel] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[DevOrdersDetail]
			Set QtyIng=y.QtyIng+z.Quantity
			From [sal].[DevOrdersDetail] y,Inserted z
			Where y.DocID=z.OrdID and y.ProductID=z.ProductID
				and y.BatchID=z.BatchID and y.SerialID=z.SerialID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Trigger [sal].[fdDevOrdersCancel] On [sal].[DevOrdersCancel] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[DevOrdersDetail]
			Set QtyIng=y.QtyIng-z.Quantity
			From [sal].[DevOrdersDetail] y,Deleted z
			Where y.DocID=z.OrdID and y.ProductID=z.ProductID
				and y.BatchID=z.BatchID and y.SerialID=z.SerialID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
