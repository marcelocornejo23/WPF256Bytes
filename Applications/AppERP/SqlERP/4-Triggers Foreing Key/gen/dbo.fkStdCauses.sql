IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboStdCauseDocs_dboStdCauses_Cascade')
	ALTER TABLE [dbo].[StdCauseDocs] DROP CONSTRAINT [FK_dboStdCauseDocs_dboStdCauses_Cascade]	
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboStdCauseDocs_dboAppDocs_Cascade')
	ALTER TABLE [dbo].[StdCauseDocs] DROP CONSTRAINT [FK_dboStdCauseDocs_dboAppDocs_Cascade]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'StdCauses' AND TABLE_SCHEMA = 'dbo') and
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'StdCauseDocs' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[StdCauseDocs]
		   ADD CONSTRAINT FK_dboStdCauseDocs_dboStdCauses_Cascade
		   FOREIGN KEY (StdCauseID) REFERENCES [dbo].[StdCauses](StdCauseID) ON DELETE CASCADE
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AppDocs' AND TABLE_SCHEMA = 'dbo') and
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'StdCauseDocs' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[StdCauseDocs]
		   ADD CONSTRAINT FK_dboStdCauseDocs_dboAppDocs_Cascade
		   FOREIGN KEY (DocTyp) REFERENCES [dbo].[AppDocs](DocTyp) ON DELETE CASCADE
	END
GO
