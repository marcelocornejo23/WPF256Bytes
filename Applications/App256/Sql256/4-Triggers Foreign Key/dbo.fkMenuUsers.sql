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