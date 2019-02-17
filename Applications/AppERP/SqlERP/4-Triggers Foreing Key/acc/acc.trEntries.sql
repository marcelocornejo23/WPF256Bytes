IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[acc].[fuEntries]'))
	Drop Trigger [acc].[fuEntries]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[acc].[fdEntries]'))
	Drop Trigger [acc].[fdEntries]
GO

Create Trigger [acc].[fuEntries] On [acc].[Entries] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)		
			Delete From [acc].[EntriesDetail] Where EntryID In
				(Select i.EntryID From Inserted i
					Left Outer Join Deleted d On i.EntryID=d.EntryID
					Where i.StdID='A' and d.StdID<>'A')
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [acc].[fdEntries] On [acc].[Entries] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [acc].[EntriesDetail] Where EntryID In
			(Select EntryID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
