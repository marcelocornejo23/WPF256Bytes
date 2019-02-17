IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdSegOrders]'))
	Drop Trigger [sal].[fdSegOrders]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuSegOrdersDetail]'))
	Drop Trigger [sal].[fuSegOrdersDetail]
GO

Create Trigger [sal].[fdSegOrders] On [sal].[SegOrders] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[SegOrdersDetail] Where DocID In 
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

Create Trigger [sal].[fuSegOrdersDetail] On [sal].[SegOrdersDetail] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(QtySeg)
			Begin
				Update [sal].[SegOrders] 
					Set StdID=z.StdID
					From [sal].[SegOrders] y,
					(Select DocID,StdID=case when sum(QtyOrd)>sum(QtySeg) then ' ' else 'X' end
						From [sal].[SegOrdersDetail] 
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

