IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdInvTypes]'))
	Drop Trigger [pur].[fdInvTypes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[idInvTypes]'))
	Drop Trigger [pur].[idInvTypes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiInvTypes]'))
	Drop Trigger [pur].[fiInvTypes]
GO

Create Trigger [pur].[fiInvTypes] On [pur].[InvTypes] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [pur].[FacTypes]
			(Name,InvTypeID,Active,UpdUser,UpdDate)
			Select rtrim(Name)+' GENERAL',InvTypeID,Active,CreUser,CreDate
				From Inserted
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[idInvTypes] On [pur].[InvTypes] Instead Of Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If (Select IsNull(Count(InvTypeID),0) From [pur].[Orders]
				Where InvTypeID In (Select InvTypeID From Deleted))=0
			and
			(Select IsNull(Count(InvTypeID),0) From [pur].[Receivings]
				Where InvTypeID In (Select InvTypeID From Deleted))=0
			and
			(Select IsNull(Count(InvTypeID),0) From [pur].[Invoices]
				Where InvTypeID In (Select InvTypeID From Deleted))=0
			Delete [pur].[InvTypes] Where InvTypeID In
				(Select InvTypeID From Deleted)
		Else
			RaisError('No Pueden Eliminarse Tipos de Compras Que Hayan Sido Utilizados',12,1)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fdInvTypes] On [pur].[InvTypes] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[FacTypes] Where InvTypeID In 
			(Select InvTypeID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO