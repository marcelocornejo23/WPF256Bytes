IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purDevolutions_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purDevolutions]'))
	DROP INDEX [IX_purDevolutions_ID_PERIOD_COLUMNS] ON [his].[purDevolutions]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purDevolutionsDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purDevolutionsDetail]'))
	DROP INDEX [IX_purDevolutionsDetail_ID_PERIOD_COLUMNS] ON [his].[purDevolutionsDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevolutionsDetail' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[DevolutionsDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Devolutions' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[Devolutions] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purDevolutionsDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purDevolutionsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purDevolutions' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purDevolutions]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purDevOrders_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purDevOrders]'))
	DROP INDEX [IX_purDevOrders_ID_PERIOD_COLUMNS] ON [his].[purDevOrders]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purDevOrdersDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purDevOrdersDetail]'))
	DROP INDEX [IX_purDevOrdersDetail_ID_PERIOD_COLUMNS] ON [his].[purDevOrdersDetail]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purDevOrdersCancel_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purDevOrdersCancel]'))
	DROP INDEX [IX_purDevOrdersCancel_ID_PERIOD_COLUMNS] ON [his].[purDevOrdersCancel]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrdersCancel' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[DevOrdersCancel] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrdersDetail' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[DevOrdersDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrders' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[DevOrders] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purDevOrdersCancel' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purDevOrdersCancel]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purDevOrdersDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purDevOrdersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purDevOrders' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purDevOrders]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purReceivings_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purReceivings]'))
	DROP INDEX [IX_purReceivings_ID_PERIOD_COLUMNS] ON [his].[purReceivings]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purReceivingsDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purReceivingsDetail]'))
	DROP INDEX [IX_purReceivingsDetail_ID_PERIOD_COLUMNS] ON [his].[purReceivingsDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ReceivingsDetail' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[ReceivingsDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Receivings' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[Receivings] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purReceivingsDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purReceivingsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purReceivings' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purReceivings]
GO