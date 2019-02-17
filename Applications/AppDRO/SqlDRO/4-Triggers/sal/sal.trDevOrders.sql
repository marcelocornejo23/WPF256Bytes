IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiDevOrdersCancel]'))
	Drop Trigger [sal].[fiDevOrdersCancel]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdDevOrdersCancel]'))
	Drop Trigger [sal].[fdDevOrdersCancel]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuDevOrdersDetail]'))
	Drop Trigger [sal].[fuDevOrdersDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdDevOrders]'))
	Drop Trigger [sal].[fdDevOrders]
GO

Create Trigger [sal].[fdDevOrders] On [sal].[DevOrders] For Delete As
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

Create Trigger [sal].[fuDevOrdersDetail] On [sal].[DevOrdersDetail] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(QtyRdv) Or Update(QtySnv) or Update(QtyDev) or Update(QtyApp)
			Begin
				Update [sal].[DevOrders] 
					Set StdID=z.StdID
					From [sal].[DevOrders] y,
					(Select DocID,StdID=case when sum(QtyOrd)>sum(QtyRdv+QtySnv+QtyDev+QtyApp) then ' ' 
						when sum(QtyOrd)=sum(QtyRdv+QtySnv+QtyDev) then 'T'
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

Create Trigger [sal].[fiDevOrdersCancel] On [sal].[DevOrdersCancel] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[DevOrdersDetail]
			Set QtyRdv=y.QtyRdv+z.QtyRdv,QtySnv=y.QtySnv+z.QtySnv,
				QtyDev=y.QtyDev+z.QtyDev,QtyApp=y.QtyApp+z.QtyApp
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

Create Trigger [sal].[fdDevOrdersCancel] On [sal].[DevOrdersCancel] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[DevOrdersDetail]
			Set QtyRdv=y.QtyRdv-z.QtyRdv,QtySnv=y.QtySnv-z.QtySnv,
				QtyDev=y.QtyDev-z.QtyDev,QtyApp=y.QtyApp-z.QtyApp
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
