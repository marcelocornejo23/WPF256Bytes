IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pro].[fuBatchs]'))
	Drop Trigger [pro].[fuBatchs]
GO

Create Trigger [pro].[fuBatchs] On [pro].[Batchs] For Update
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(Batch) or Update(VtoDate)
			Update [pro].[ProductBatchs]
				Set batch=i.batch,expdate=substring(i.expdate,1,4)
				From Inserted i
				Left Outer Join [pro].[ProductBatchs] x On i.batchid=x.batchid
				Where i.batchid=x.batchid
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
