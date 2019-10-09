IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdFacTypes]'))
	Drop Trigger [pur].[fdFacTypes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuFacTypes]'))
	Drop Trigger [pur].[fuFacTypes]
GO

Create Trigger [pur].[fuFacTypes] On [pur].[FacTypes] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(Active)
			Begin
				Update [pur].[FacTypesEnt]
					Set Active=0
					From [pur].[FacTypesEnt]
					Where FacTypeID In
						(Select FacTypeID From Inserted Where Active=0)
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

Create Trigger [pur].[fdFacTypes] On [pur].[FacTypes] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[FacTypesEnt] Where FacTypeID In 
			(Select FacTypeID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
