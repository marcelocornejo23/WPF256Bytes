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
