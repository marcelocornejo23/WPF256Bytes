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
