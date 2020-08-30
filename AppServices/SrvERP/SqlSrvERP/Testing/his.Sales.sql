IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevOrders_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevOrders]'))
	DROP INDEX [IX_salDevOrders_ID_PERIOD_COLUMNS] ON [his].[salDevOrders]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevOrdersDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevOrdersDetail]'))
	DROP INDEX [IX_salDevOrdersDetail_ID_PERIOD_COLUMNS] ON [his].[salDevOrdersDetail]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevOrdersCancel_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevOrdersCancel]'))
	DROP INDEX [IX_salDevOrdersCancel_ID_PERIOD_COLUMNS] ON [his].[salDevOrdersCancel]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrdersCancel' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DevOrdersCancel] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrdersDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DevOrdersDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrders' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DevOrders] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salDevOrdersCancel' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salDevOrdersCancel]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salDevOrdersDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salDevOrdersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salDevOrders' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salDevOrders]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevReceivings_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevReceivings]'))
	DROP INDEX [IX_salDevReceivings_ID_PERIOD_COLUMNS] ON [his].[salDevReceivings]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevReceivingsDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevReceivingsDetail]'))
	DROP INDEX [IX_salDevReceivingsDetail_ID_PERIOD_COLUMNS] ON [his].[salDevReceivingsDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevReceivingsDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DevReceivingsDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevReceivings' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DevReceivings] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salDevReceivingsDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salDevReceivingsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salDevReceivings' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salDevReceivings]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevRejected_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevRejected]'))
	DROP INDEX [IX_salDevRejected_ID_PERIOD_COLUMNS] ON [his].[salDevRejected]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevRejectedDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevRejectedDetail]'))
	DROP INDEX [IX_salDevRejectedDetail_ID_PERIOD_COLUMNS] ON [his].[salDevRejectedDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevRejectedDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DevRejectedDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevRejected' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DevRejected] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salDevRejectedDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salDevRejectedDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salDevRejected' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salDevRejected]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDispatchNotes_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDispatchNotes]'))
	DROP INDEX [IX_salDispatchNotes_ID_PERIOD_COLUMNS] ON [his].[salDispatchNotes]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDispatchNotesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDispatchNotesDetail]'))
	DROP INDEX [IX_salDispatchNotesDetail_ID_PERIOD_COLUMNS] ON [his].[salDispatchNotesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DispatchNotesDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DispatchNotesDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DispatchNotes' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DispatchNotes] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salDispatchNotesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salDispatchNotesDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salDispatchNotes' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salDispatchNotes]
GO