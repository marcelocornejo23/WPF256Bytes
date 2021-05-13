Create Or Alter Trigger [log].[fiCarriers] On [log].[Carriers] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [log].[CarrierZones]
			(Name,Active,ZonDefault,CarrierID,UpdUser,UpdDate)
			Select 'GENERAL',1,1,CarrierID,CreUser,CreDate
				From Inserted 
				Where CarrierID<>998
				Order By CarrierID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Or Alter Trigger [log].[fdCarriers] On [log].[Carriers] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [log].[CarrierZones] Where CarrierID In 
			(Select CarrierID From Deleted)
		Delete From [log].[CarrierCoverage] Where CarrierID In 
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