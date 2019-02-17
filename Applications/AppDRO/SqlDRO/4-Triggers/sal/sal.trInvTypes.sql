IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdInvTypes]'))
	Drop Trigger [sal].[fdInvTypes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[idInvTypes]'))
	Drop Trigger [sal].[idInvTypes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiInvTypes]'))
	Drop Trigger [sal].[fiInvTypes]
GO

--Create Trigger [sal].[fiInvTypes] On [sal].[InvTypes] For Insert
--As
--Begin
--	Set Xact_Abort, NoCount On
--	Begin Try
--		Insert Into [sal].[FacTypes]
--			(Name,InvTypeID,Active,UpdUser,UpdDate)
--			Select rtrim(Name)+' GENERAL',InvTypeID,Active,CreUser,CreDate
--				From Inserted
--	End Try
--	Begin Catch
--		If @@Trancount>0 Rollback Transaction
--		Declare @ErrorID int,@RaisError bit=0
--		Exec [dbo].[uspErrorLog] @ErrorID Output
--		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
--	End Catch
--End
--GO

Create Trigger [sal].[idInvTypes] On [sal].[InvTypes] Instead Of Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If (Select IsNull(Count(InvTypeID),0) From [sal].[Orders]
				Where InvTypeID In (Select InvTypeID From Deleted))=0
			and
			(Select IsNull(Count(InvTypeID),0) From [sal].[Invoices]
				Where InvTypeID In (Select InvTypeID From Deleted))=0
			Delete [sal].[InvTypes] Where InvTypeID In
				(Select InvTypeID From Deleted)
		Else
			RaisError('No Pueden Eliminarse Tipos de Ventas Que Hayan Sido Utilizados',12,1)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fdInvTypes] On [sal].[InvTypes] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[FacTypes] Where InvTypeID In 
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