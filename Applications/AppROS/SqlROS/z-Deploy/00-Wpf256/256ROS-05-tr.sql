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
	-- RaisError=0 se usa en trigger y en stored que son llamados por otros
	-- entonces envia el error hasta la capa superior
    If @RaisError=1 
		Raiserror (@ErrorDetail,@ErrorSeverity,@ErrorState)		
	Else 
		Print @ErrorDetail	
End
GO

Create Procedure [dbo].[uspErrorLog] 
    @ErrorID int output,@UserLog varchar(20)='',@ErrorProcedure nvarchar(126)=''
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
				Case When ERROR_PROCEDURE() IS NULL OR ERROR_PROCEDURE()='uspErrorPrint' Then 
				Case When OBJECT_NAME(@@PROCID)='uspErrorLog' Then @ErrorProcedure else 
					OBJECT_NAME(@@PROCID) End Else ERROR_PROCEDURE() End,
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

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboMenuUsers_dboMenu_Cascade')
	ALTER TABLE [dbo].[MenuUsers] DROP CONSTRAINT [FK_dboMenuUsers_dboMenu_Cascade]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Menu' AND TABLE_SCHEMA = 'dbo') and
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'MenuUsers' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[MenuUsers]
		   ADD CONSTRAINT FK_dboMenuUsers_dboMenu_Cascade
		   FOREIGN KEY (MenuID) REFERENCES [dbo].[Menu](MenuID) ON DELETE CASCADE
   END
GO

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboPermissionGroups_dboUserLevels_Cascade')
	ALTER TABLE [dbo].[PermissionGroups] DROP CONSTRAINT [FK_dboPermissionGroups_dboUserLevels_Cascade]
GO

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboPermissionGroups_dboUserGroups_Cascade')
	ALTER TABLE [dbo].[PermissionGroups] DROP CONSTRAINT [FK_dboPermissionGroups_dboUserGroups_Cascade]	
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboPermissionGroups_dboUserProfiles_Cascade')
	ALTER TABLE [dbo].[PermissionGroups] DROP CONSTRAINT [FK_dboPermissionGroups_dboUserProfiles_Cascade]
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboPermissionGroups_dboMenu_Cascade')
	ALTER TABLE [dbo].[PermissionGroups] DROP CONSTRAINT [FK_dboPermissionGroups_dboMenu_Cascade]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'UserGroups' AND TABLE_SCHEMA = 'dbo') and 
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'UserProfiles' AND TABLE_SCHEMA = 'dbo') and
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PermissionGroups' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[PermissionGroups]
		   ADD CONSTRAINT FK_dboPermissionGroups_dboUserGroups_Cascade
		   FOREIGN KEY (UserGroupID) REFERENCES [dbo].[UserGroups](UserGroupID) ON DELETE CASCADE
		ALTER TABLE [dbo].[PermissionGroups]
		   ADD CONSTRAINT FK_dboPermissionGroups_dboUserProfiles_Cascade
		   FOREIGN KEY (UserProfileID) REFERENCES [dbo].[UserProfiles](UserProfileID) ON DELETE CASCADE
		ALTER TABLE [dbo].[PermissionGroups]
		   ADD CONSTRAINT FK_dboPermissionGroups_dboMenu_Cascade
		   FOREIGN KEY (MenuID) REFERENCES [dbo].[Menu](MenuID) ON DELETE CASCADE
	END
GO

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboPermissions_dboUsers_Cascade')
	ALTER TABLE [dbo].[Permissions] DROP CONSTRAINT [FK_dboPermissions_dboUsers_Cascade]	
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboPermissions_dboMenu_Cascade')
	ALTER TABLE [dbo].[Permissions] DROP CONSTRAINT [FK_dboPermissions_dboMenu_Cascade]	
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Users' AND TABLE_SCHEMA = 'dbo') and 
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Menu' AND TABLE_SCHEMA = 'dbo') and
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Permissions' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[Permissions]
		   ADD CONSTRAINT FK_dboPermissions_dboUsers_Cascade
		   FOREIGN KEY (UserID) REFERENCES [dbo].[Users](UserID) ON DELETE CASCADE
		ALTER TABLE [dbo].[Permissions]
		   ADD CONSTRAINT FK_dboPermissions_dboMenu_Cascade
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
	WHERE object_id = OBJECT_ID(N'[dbo].[fuPermissionGroups]'))
	Drop Trigger [dbo].[fuPermissionGroups]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbo].[fdPermissionGroups]'))
	Drop Trigger [dbo].[fdPermissionGroups]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbo].[fiPermissionGroups]'))
	Drop Trigger [dbo].[fiPermissionGroups]
GO

Create Trigger [dbo].[fiPermissionGroups] On [dbo].[PermissionGroups] For Insert As
Begin
	Set NoCount On
	Begin Try
		Insert Into [dbo].[Permissions]
			(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,
				TemplateID,IsEnabledQ,IsEnabledR,IsEnabledI,
				IsEnabledU,IsEnabledD,IsEnabledS)
			Select b.UserID,a.MenuID,a.IsVisible,a.IsEnabled,
				a.UserLevelID,a.TemplateID,a.IsEnabledQ,a.IsEnabledR,
				a.IsEnabledI,a.IsEnabledU,a.IsEnabledD,a.IsEnabledS
				From Inserted a
				Left Outer Join [dbo].[Users] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserProfileID=b.UserProfileID
				Left Outer Join [dbo].[Permissions] c On a.MenuID=c.MenuID
					and b.UserID=c.UserID
				Where b.UserID is not null
					and c.MenuID is null and a.IsVisible=1

		Update [dbo].[Permissions]
			Set IsVisible=z.IsVisible,IsEnabled=z.IsEnabled,
				UserLevelID=z.UserLevelID,TemplateID=z.TemplateID,
				IsEnabledQ=z.IsEnabledQ,IsEnabledR=z.IsEnabledR,
				IsEnabledI=z.IsEnabledI,IsEnabledU=z.IsEnabledU,
				IsEnabledD=z.IsEnabledD,IsEnabledS=z.IsEnabledS
			From [dbo].[Permissions] y,
			(Select b.UserID,a.MenuID,a.IsVisible,a.IsEnabled,
				a.UserLevelID,a.TemplateID,a.IsEnabledQ,a.IsEnabledR,
				a.IsEnabledI,a.IsEnabledU,a.IsEnabledD,a.IsEnabledS
				From Inserted a
				Left Outer Join [dbo].[Users] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserProfileID=b.UserProfileID
				Left Outer Join [dbo].[Permissions] c On a.MenuID=c.MenuID
					and b.UserID=c.UserID
				Where a.IsVisible=1	and c.IsCustom=0) z
			Where y.UserID=z.UserID and y.MenuID=z.MenuID

		Update [dbo].[Permissions]
			Set IsCustom=0
			From [dbo].[Permissions] y,
			(Select b.UserID,a.MenuID,a.IsVisible,a.IsEnabled,
				a.UserLevelID,a.TemplateID,a.IsEnabledQ,a.IsEnabledR,
				a.IsEnabledI,a.IsEnabledU,a.IsEnabledD,a.IsEnabledS
				From Inserted a
				Left Outer Join [dbo].[Users] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserProfileID=b.UserProfileID
				Left Outer Join [dbo].[Permissions] c On a.MenuID=c.MenuID
					and b.UserID=c.UserID
				Where a.IsVisible=1
					and c.IsCustom=1
					and a.IsVisible=c.IsVisible
					and a.IsEnabled=c.IsEnabled
					and a.UserLevelID=c.UserLevelID
					and a.TemplateID=c.TemplateID
					and a.IsEnabledQ=c.IsEnabledQ
					and a.IsEnabledR=c.IsEnabledR
					and a.IsEnabledI=c.IsEnabledI
					and a.IsEnabledU=c.IsEnabledU
					and a.IsEnabledD=c.IsEnabledD
					and a.IsEnabledS=c.IsEnabledS) z
			Where y.UserID=z.UserID and y.MenuID=z.MenuID

		Insert Into [dbo].[MenuUsers]
			(UserID,MenuID,OrdNum,IsOpen)
			Select b.UserID,a.MenuID,(e.OrdNum*1000)+d.OrdNum,0
				From Inserted a		
				Left Outer Join [dbo].[Users] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserProfileID=b.UserProfileID
				Left Outer Join [dbo].[MenuUsers] c On a.MenuID=c.MenuID
					and b.UserID=c.UserID
				Left Outer Join [dbo].[Menu] d On a.MenuID=d.MenuID
				Left Outer Join [dbo].[PadMenu] e On d.PadID=e.PadID
				Where b.UserID is not null
					and c.MenuID is null 
					and a.IsVisible=1				
					and a.IsShortCut=1
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError		
	End Catch
End
GO

Create Trigger [dbo].[fuPermissionGroups] On [dbo].[PermissionGroups] For Update As
Begin
	Set NoCount On
	Begin Try
		Delete a From [dbo].[Permissions] a,
			(Select b.UserID,a.MenuID
				From Deleted a
				Left Outer Join [dbo].[Users] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserProfileID=b.UserProfileID
				Left Outer Join [dbo].[Permissions] c On a.MenuID=c.MenuID
					and b.UserID=c.UserID
				Where a.IsVisible=0
					and c.MenuID is not null 
					and c.IsCustom=0) b
			Where a.UserID=b.UserID and a.MenuID=b.MenuID

		Update [dbo].[Permissions]
			Set IsVisible=z.IsVisible,IsEnabled=z.IsEnabled,
				UserLevelID=z.UserLevelID,TemplateID=z.TemplateID,
				IsEnabledQ=z.IsEnabledQ,IsEnabledR=z.IsEnabledR,
				IsEnabledI=z.IsEnabledI,IsEnabledU=z.IsEnabledU,
				IsEnabledD=z.IsEnabledD,IsEnabledS=z.IsEnabledS
			From [dbo].[Permissions] y,
			(Select b.UserID,a.MenuID,a.IsVisible,a.IsEnabled,
				a.UserLevelID,a.TemplateID,a.IsEnabledQ,a.IsEnabledR,
				a.IsEnabledI,a.IsEnabledU,a.IsEnabledD,a.IsEnabledS
				From Inserted a
				Left Outer Join [dbo].[Users] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserProfileID=b.UserProfileID
				Left Outer Join [dbo].[Permissions] c On a.MenuID=c.MenuID
					and b.UserID=c.UserID
				Where a.IsVisible=1	and c.IsCustom=0) z
			Where y.UserID=z.UserID and y.MenuID=z.MenuID

		Update [dbo].[Permissions]
			Set IsCustom=0
			From [dbo].[Permissions] y,
			(Select b.UserID,a.MenuID,a.IsVisible,a.IsEnabled,
				a.UserLevelID,a.TemplateID,a.IsEnabledQ,a.IsEnabledR,
				a.IsEnabledI,a.IsEnabledU,a.IsEnabledD,a.IsEnabledS
				From Inserted a
				Left Outer Join [dbo].[Users] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserProfileID=b.UserProfileID
				Left Outer Join [dbo].[Permissions] c On a.MenuID=c.MenuID
					and b.UserID=c.UserID
				Where c.MenuID is not null and a.IsVisible=1
					and c.IsCustom=1
					and a.IsVisible=c.IsVisible
					and a.IsEnabled=c.IsEnabled
					and a.UserLevelID=c.UserLevelID
					and a.TemplateID=c.TemplateID
					and a.IsEnabledQ=c.IsEnabledQ
					and a.IsEnabledR=c.IsEnabledR
					and a.IsEnabledI=c.IsEnabledI
					and a.IsEnabledU=c.IsEnabledU
					and a.IsEnabledD=c.IsEnabledD
					and a.IsEnabledS=c.IsEnabledS) z
			Where y.UserID=z.UserID and y.MenuID=z.MenuID

		Insert Into [dbo].[Permissions]
			(UserID,MenuID,IsVisible,IsEnabled,
				UserLevelID,TemplateID,IsEnabledQ,IsEnabledR,
				IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS)
			Select b.UserID,a.MenuID,a.IsVisible,a.IsEnabled,
				a.UserLevelID,a.TemplateID,a.IsEnabledQ,a.IsEnabledR,
				a.IsEnabledI,a.IsEnabledU,a.IsEnabledD,a.IsEnabledS
				From Inserted a
				Left Outer Join [dbo].[Users] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserProfileID=b.UserProfileID
				Left Outer Join [dbo].[Permissions] c On a.MenuID=c.MenuID
					and b.UserID=c.UserID
				Where c.MenuID is null and a.IsVisible=1
					and b.UserID is not null

		Insert Into [dbo].[MenuUsers]
			(UserID,MenuID,OrdNum,IsOpen)
			Select b.UserID,a.MenuID,(e.OrdNum*1000)+d.OrdNum,0
				From Inserted a		
				Left Outer Join [dbo].[Users] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserProfileID=b.UserProfileID
				Left Outer Join [dbo].[MenuUsers] c On a.MenuID=c.MenuID
					and b.UserID=c.UserID
				Left Outer Join [dbo].[Menu] d On a.MenuID=d.MenuID
				Left Outer Join [dbo].[PadMenu] e On d.PadID=e.PadID
				Where c.MenuID is null 
					and a.IsVisible=1				
					and a.IsShortCut=1
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError		
	End Catch
End
GO

Create Trigger [dbo].[fdPermissionGroups] On [dbo].[PermissionGroups] For Delete As
Begin
	Set NoCount On
	Begin Try
		Delete a From [dbo].[Permissions] a,
			(Select b.UserID,a.MenuID
				From Deleted a
				Left Outer Join [dbo].[Users] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserProfileID=b.UserProfileID
				Left Outer Join [dbo].[Permissions] c On a.MenuID=c.MenuID
					and b.UserID=c.UserID
				Where a.IsVisible=0
					and c.MenuID is not null 
					and c.IsCustom=0) b
			Where a.UserID=b.UserID and a.MenuID=b.MenuID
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
	WHERE object_id = OBJECT_ID(N'[dbo].[fdPermissions]'))
	Drop Trigger [dbo].[fdPermissions]
GO

Create Trigger [dbo].[fdPermissions] On [dbo].[Permissions] For Delete As
Begin
	Set NoCount On
	Begin Try
		Delete a From [dbo].[MenuUsers] a,
			(Select b.UserID,a.MenuID
				From Deleted a
				Left Outer Join [dbo].[MenuUsers] b 
					On a.UserID=b.UserID
						and a.MenuID=b.MenuID) b
			Where a.UserID=b.UserID and a.MenuID=b.MenuID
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
	WHERE object_id = OBJECT_ID(N'[dbo].[fuUsers]'))
	Drop Trigger [dbo].[fuUsers]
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
						and a.UserProfileID=b.UserProfileID
				Where b.MenuID is not null and b.IsVisible=1	
		Insert Into [dbo].[MenuUsers]
			(UserID,MenuID,OrdNum,IsOpen)
			Select a.UserID,b.MenuID,(d.OrdNum*1000)+c.OrdNum,0
				From Inserted a
				Left Outer Join [dbo].[PermissionGroups] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserProfileID=b.UserProfileID
				Left Outer Join [dbo].[Menu] c On b.MenuID=c.MenuID
				Left Outer Join [dbo].[PadMenu] d On c.PadID=d.PadID
				Where b.IsShortCut=1 and b.IsVisible=1						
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

Create Trigger [dbo].[fuUsers] On [dbo].[Users] For Update As
Begin
	Set NoCount On
	Begin Try
		If Update(UserProfileID)
			Begin
				Delete a From [dbo].[Permissions] a,
					(Select i.UserID,p.MenuID
						From Inserted i
						Left Outer Join Deleted d On i.UserID=d.UserID
						Left Outer Join [dbo].[Permissions] p On i.UserID=p.UserID
						Where i.UserProfileID<>d.UserProfileID
							and p.IsCustom=0) b
					Where a.UserID=b.UserID and a.MenuID=b.MenuID

				Delete a From [dbo].[MenuUsers] a,
					(Select i.UserID,p.MenuID
						From Inserted i
						Left Outer Join Deleted d On i.UserID=d.UserID
						Left Outer Join [dbo].[Permissions] p On i.UserID=p.UserID
						Where i.UserProfileID<>d.UserProfileID
							and p.IsCustom=0) b
					Where a.UserID=b.UserID and a.MenuID=b.MenuID

				Insert Into [dbo].[Permissions]
					(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,
						TemplateID,IsEnabledQ,IsEnabledR,IsEnabledI,
						IsEnabledU,IsEnabledD,IsEnabledS)
					Select i.UserID,b.MenuID,b.IsVisible,b.IsEnabled,
						b.UserLevelID,b.TemplateID,b.IsEnabledQ,b.IsEnabledR,
						b.IsEnabledI,b.IsEnabledU,b.IsEnabledD,b.IsEnabledS
						From Inserted i
						Left Outer Join Deleted d On i.UserID=d.UserID
						Left Outer Join [dbo].[PermissionGroups] b 
							On i.UserGroupID=b.UserGroupID 
								and i.UserProfileID=b.UserProfileID
						Left Outer Join [dbo].[Permissions] c On i.UserID=c.UserID
							and b.MenuID=c.MenuID
						Where i.UserProfileID<>d.UserProfileID
							and c.MenuID is null and b.IsVisible=1		

				Insert Into [dbo].[MenuUsers]
					(UserID,MenuID,OrdNum,IsOpen)
					Select i.UserID,b.MenuID,(p.OrdNum*1000)+c.OrdNum,0
						From Inserted i
						Left Outer Join Deleted d On i.UserID=d.UserID
						Left Outer Join [dbo].[PermissionGroups] b 
							On i.UserGroupID=b.UserGroupID 
								and i.UserProfileID=b.UserProfileID
						Left Outer Join [dbo].[Menu] c On b.MenuID=c.MenuID
						Left Outer Join [dbo].[PadMenu] p On c.PadID=p.PadID
						Left Outer Join [dbo].[MenuUsers] z On i.UserID=z.UserID
							and b.MenuID=z.MenuID
						Where i.UserProfileID<>d.UserProfileID
							and z.MenuID is null
							and b.IsShortCut=1 and b.IsVisible=1	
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
