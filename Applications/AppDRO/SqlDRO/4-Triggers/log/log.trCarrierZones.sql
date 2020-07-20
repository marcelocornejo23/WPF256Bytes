IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[log].[fdCarrierZones]'))
	Drop Trigger [log].[fdCarrierZones]
GO

Create Trigger [log].[fdCarrierZones] On [log].[CarrierZones] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [log].[CarrierCoverage] Where CarrierZoneID In 
			(Select CarrierZoneID From Deleted)
		Delete From [pla].[OrdSchedulingDetail] Where CarrierZoneID In 
			(Select CarrierZoneID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO