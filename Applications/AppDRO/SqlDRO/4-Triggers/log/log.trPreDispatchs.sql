IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[log].[fiPreDispatchsBoxes]'))
	Drop Trigger [log].[fiPreDispatchsBoxes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[log].[fdPreDispatchsBoxes]'))
	Drop Trigger [log].[fdPreDispatchsBoxes]
GO

Create Trigger [log].[fiPreDispatchsBoxes] On [log].[PreDispatchsBoxes] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [log].[PackagesBoxes]
			Set ShipID=z.ShipID
			From [log].[PackagesBoxes] y,
			(Select ShipID=PackID,SendID,BoxNum
				From Inserted) z
			Where y.PackID=z.SendID and y.BoxNum=z.BoxNum
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [log].[fdPreDispatchsBoxes] On [log].[PreDispatchsBoxes] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [log].[PackagesBoxes]
			Set ShipID=0
			From [log].[PackagesBoxes] y,
			(Select SendID,BoxNum
				From Deleted) z
			Where y.PackID=z.SendID and y.BoxNum=z.BoxNum
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
