Create Or Alter Trigger [pro].[fdDosageComps] On [pro].[DosageComps] For Delete
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete [pro].[DosageCompForms] Where DosageCompID In
			(Select DosageCompID From Deleted)
		Update [alf].[DosageForms] 
			Set DosageComps=z.DosageComps
			From [alf].[DosageForms] y,
			(Select a.DosageID,DosageComps=isnull(b.DosageComps,'')
				From Deleted a
				Outer Apply [pro].[ufnGetDosageComps](a.DosageID) b) z
			Where y.DosageID=z.DosageID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Or Alter Trigger [pro].[fiDosageCompForms] On [pro].[DosageCompForms] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [alf].[DosageForms] 
			Set DosageComp=z.DosageComp
			From [alf].[DosageForms] y,
			(Select a.DosageID,DosageComp=isnull(b.DosageComp,'')
				From Inserted a
				Outer Apply [pro].[ufnGetDosageComps](a.DosageID) b) z
			Where y.DosageID=z.DosageID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Or Alter Trigger [pro].[fdDosageCompForms] On [pro].[DosageCompForms] For Delete
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [alf].[DosageForms] 
			Set DosageComp=z.DosageComp
			From [alf].[DosageForms] y,
			(Select a.DosageID,DosageComp=isnull(b.DosageComp,'')
				From Deleted a
				Outer Apply [pro].[ufnGetDosageComps](a.DosageID) b) z
			Where y.DosageID=z.DosageID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
