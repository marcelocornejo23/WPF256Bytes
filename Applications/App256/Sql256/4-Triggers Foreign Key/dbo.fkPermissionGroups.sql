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
	WHERE TABLE_NAME = 'MenuUsers' AND TABLE_SCHEMA = 'dbo') and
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