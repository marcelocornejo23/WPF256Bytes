IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoMovements_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoMovements]'))
	DROP INDEX [IX_stoMovements_ID_PERIOD_COLUMNS] ON [his].[stoMovements]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Movements' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[Movements] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[Movements]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoMovements' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoMovements]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Movements' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[Movements]
GO
