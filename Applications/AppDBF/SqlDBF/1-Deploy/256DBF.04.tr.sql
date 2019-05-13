IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspErrorPrint]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspErrorPrint]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspErrorLog]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspErrorLog]
GO

Create Procedure [dbo].[uspErrorPrint]
	(@ErrorID int=0,@RaisError bit=0)
As
Begin
	Set NoCount On
	Declare @ErrorDetail varchar(1000),
		@ErrorSeverity Int=ERROR_SEVERITY(),
		@ErrorState Int=ERROR_STATE()
	Set @ErrorDetail=case when @ErrorID<>0 then 'Error Nº '+
			Right('00000000'+Convert(varchar(8),@ErrorID),8)+', '
			else '' end+
		'Message ' + error_message() +
		', Number '+CONVERT(varchar(50), ERROR_NUMBER())+
		', Severity ' + CONVERT(varchar(5), @ErrorSeverity) +
		', State ' + CONVERT(varchar(5), @ErrorState) + 
		', Procedure ' + ISNULL(ERROR_PROCEDURE(), '-') + 
		', Line ' + CONVERT(varchar(5), ERROR_LINE())	
    If @RaisError=1 
		Raiserror (@ErrorDetail,@ErrorSeverity,@ErrorState)		
	Else 
		Print @ErrorDetail	
End
GO

Create  Procedure [dbo].[uspErrorLog] 
    @ErrorID int output,@UserLog varchar(20)=''
As                               
Begin
	Set NoCount On
    Begin Try
        If ERROR_NUMBER() IS NULL
            Return	-- no exite error para informar
        If XACT_STATE() = -1
			Begin
				Print 'No Puede Informarse el Error Hasta que la Transaccion Actual se Anule'
				Return
			End
        Insert [dbo].[ErrorLog] 
            (UserLog,ErrorNumber,ErrorSeverity,ErrorState,ErrorProcedure,ErrorLine,ErrorMessage)
	        Values (@UserLog,ERROR_NUMBER(),ERROR_SEVERITY(),ERROR_STATE(),
				isnull(ERROR_PROCEDURE(),OBJECT_NAME(@@PROCID)),
				ERROR_LINE(),ERROR_MESSAGE())
		Set @ErrorID=@@IDENTITY
    End Try
    Begin Catch
        Print 'No Pudo Informarse el Error, Hubo Una Falla en dbo.ErrorLog: ';
        Execute [dbo].[uspErrorPrint] 
        Return -1;
    End Catch
End
GO

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboComputerForms_dboComputers_Cascade')
	ALTER TABLE [dbo].[ComputerForms] DROP CONSTRAINT [FK_dboComputerForms_dboComputers_Cascade]	
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Computers' AND TABLE_SCHEMA = 'dbo') and
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ComputerForms' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[ComputerForms]
		   ADD CONSTRAINT FK_dboComputerForms_dboComputers_Cascade
		   FOREIGN KEY (ComputerID) REFERENCES [dbo].[Computers](ComputerID) ON DELETE CASCADE
	END
GO

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboUserGroupForms_dboUserGroups_Cascade')
	ALTER TABLE [dbo].[UserGroupForms] DROP CONSTRAINT [FK_dboUserGroupForms_dboUserGroups_Cascade]	
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'UserGroups' AND TABLE_SCHEMA = 'dbo') and
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'UserGroupForms' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[UserGroupForms]
		   ADD CONSTRAINT FK_dboUserGroupForms_dboUserGroups_Cascade
		   FOREIGN KEY (UserGroupID) REFERENCES [dbo].[UserGroups](UserGroupID) ON DELETE CASCADE
	END
GO


IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboMenuUsers_dboUsers_Cascade')
	ALTER TABLE [dbo].[MenuUsers] DROP CONSTRAINT [FK_dboMenuUsers_dboUsers_Cascade]	
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboMenuUsers_dboMenu_Cascade')
	ALTER TABLE [dbo].[MenuUsers] DROP CONSTRAINT [FK_dboMenuUsers_dboMenu_Cascade]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Users' AND TABLE_SCHEMA = 'dbo') and 
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Menu' AND TABLE_SCHEMA = 'dbo') and
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'MenuUsers' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[MenuUsers]
		   ADD CONSTRAINT FK_dboMenuUsers_dboUsers_Cascade
		   FOREIGN KEY (UserID) REFERENCES [dbo].[Users](UserID) ON DELETE CASCADE
		ALTER TABLE [dbo].[MenuUsers]
		   ADD CONSTRAINT FK_dboMenuUsers_dboMenu_Cascade
		   FOREIGN KEY (MenuID) REFERENCES [dbo].[Menu](MenuID) ON DELETE CASCADE
   END
GO

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboPrinterTrays_dboPrinters_Cascade')
	ALTER TABLE [dbo].[PrinterTrays] DROP CONSTRAINT [FK_dboPrinterTrays_dboPrinters_Cascade]	
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Printers' AND TABLE_SCHEMA = 'dbo') and
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PrinterTrays' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[PrinterTrays]
		   ADD CONSTRAINT FK_dboPrinterTrays_dboPrinters_Cascade
		   FOREIGN KEY (PrinterID) REFERENCES [dbo].[Printers](PrinterID) ON DELETE CASCADE
	END
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbo].[fdUsers]'))
	Drop Trigger [dbo].[fdUsers]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbo].[fiUsers]'))
	Drop Trigger [dbo].[fiUsers]
GO

Create Trigger [dbo].[fiUsers] On [dbo].[Users] For Insert As
Begin
	Set NoCount On
	Begin Try
		Insert Into [dbo].[Permissions]
			(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,
				TemplateID,IsEnabledQ,IsEnabledR,IsEnabledI,
				IsEnabledU,IsEnabledD,IsEnabledS)
			Select a.UserID,b.MenuID,b.IsVisible,b.IsEnabled,
				b.UserLevelID,b.TemplateID,b.IsEnabledQ,b.IsEnabledR,
				b.IsEnabledI,b.IsEnabledU,b.IsEnabledD,b.IsEnabledS
				From Inserted a
				Left Outer Join [dbo].[PermissionGroups] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserLevelID=b.UserLevelID
				Where b.MenuID is not null	
		Insert Into [dbo].[MenuUsers]
			(UserID,MenuID,OrdNum,UserGroupID)
			Select a.UserID,b.MenuID,99,0
				From Inserted a
				Left Outer Join [dbo].[PermissionGroups] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserLevelID=b.UserLevelID
				Where b.IsShortCut=1					
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError		
	End Catch
End
GO

Create Trigger [dbo].[fdUsers] On [dbo].[Users] For Delete As
Begin
	Set NoCount On
	Begin Try
		Delete From [dbo].[Permissions]
			Where UserID In (Select UserID From Deleted)
		Delete From [dbo].[MenuUsers] 
			Where UserID In (Select UserID From Deleted)
		Delete From [dbo].[KeyBindings] 
			Where UserID In (Select UserID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError		
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbo].[fdUserGroups]'))
	Drop Trigger [dbo].[fdUserGroups]
GO

Create Trigger [dbo].[fdUserGroups] On [dbo].[UserGroups] For Delete As
Begin
	Set NoCount On
	Begin Try
		Delete From [dbo].[PermissionGroups]
			Where UserGroupID In (Select UserGroupID From Deleted)
		Delete From [dbo].[MenuUsers] 
			Where UserGroupID In (Select UserGroupID From Deleted)
				and UserID=0
		Delete From [dbo].[KeyBindings] 
			Where UserGroupID In (Select UserGroupID From Deleted)
				and UserID=0
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError		
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbo].[fdUserLevels]'))
	Drop Trigger [dbo].[fdUserLevels]
GO

Create Trigger [dbo].[fdUserLevels] On [dbo].[UserLevels] For Delete As
Begin
	Set NoCount On
	Begin Try
		Delete From [dbo].[PermissionGroups]
			Where UserLevelID In (Select UserLevelID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError		
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbo].[fdMenu]'))
	Drop Trigger [dbo].[fdMenu]
GO

Create Trigger [dbo].[fdMenu] On [dbo].[Menu] For Delete As
Begin
	Set NoCount On
	Begin Try
		Delete From [dbo].[Permissions]
			Where MenuID In (Select MenuID From Deleted)
		Delete From [dbo].[PermissionGroups]
			Where MenuID In (Select MenuID From Deleted)
		Delete From [dbo].[MenuUsers]
			Where MenuID In (Select MenuID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError		
	End Catch
End
GO