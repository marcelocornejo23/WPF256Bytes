IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[log].[fdCarriers]'))
	Drop Trigger [log].[fdCarriers]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[log].[fiCarriers]'))
	Drop Trigger [log].[fiCarriers]
GO

Create Trigger [log].[fiCarriers] On [log].[Carriers] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [log].[CarrierZones]
			(Name,Active,ZonDefault,CarrierID,PickupTime,UpdUser,UpdDate)
			Select 'GENERAL',1,1,CarrierID,PickupTime,CreUser,CreDate
				From Inserted
				Where CarrierID<998
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [log].[fdCarriers] On [log].[Carriers] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [log].[CarrierZones] Where CarrierID In 
			(Select CarrierID From Deleted)
		Delete From [log].[DestinationsLis] Where CarrierID In 
			(Select CarrierID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO