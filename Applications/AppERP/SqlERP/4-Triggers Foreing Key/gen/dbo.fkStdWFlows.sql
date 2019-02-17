IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboStdWFlows_dboAppDocs_Cascade')
	ALTER TABLE [dbo].[StdWFlows] DROP CONSTRAINT [FK_dboStdWFlows_dboAppDocs_Cascade]	
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AppDocs' AND TABLE_SCHEMA = 'dbo') and
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'StdWFlows' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[StdWFlows]
		   ADD CONSTRAINT FK_dboStdWFlows_dboAppDocs_Cascade
		   FOREIGN KEY (DocTyp) REFERENCES [dbo].[StdWFlows](DocTyp) ON DELETE CASCADE
	END
GO
