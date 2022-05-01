IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsNegCancel' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[AdjustmentsNegCancel] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsNegDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[AdjustmentsNegDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsNeg' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[AdjustmentsNeg] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoAdjustmentsNegCancel' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoAdjustmentsNegCancel]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoAdjustmentsNegDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoAdjustmentsNegDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoAdjustmentsNeg' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoAdjustmentsNeg]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsPosDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[AdjustmentsPosDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsPos' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[AdjustmentsPos] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoAdjustmentsPosDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoAdjustmentsPosDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoAdjustmentsPos' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoAdjustmentsPos]
GO
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoDesOrders_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoDesOrders]'))
	DROP INDEX [IX_stoDesOrders_ID_PERIOD_COLUMNS] ON [his].[stoDesOrders]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoDesOrdersDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoDesOrdersDetail]'))
	DROP INDEX [IX_stoDesOrdersDetail_ID_PERIOD_COLUMNS] ON [his].[stoDesOrdersDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DesOrdersDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[DesOrdersDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DesOrders' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[DesOrders] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoDesOrdersDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoDesOrdersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoDesOrders' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoDesOrders]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoDestructions_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoDestructions]'))
	DROP INDEX [IX_stoDestructions_ID_PERIOD_COLUMNS] ON [his].[stoDestructions]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoDestructionsDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoDestructionsDetail]'))
	DROP INDEX [IX_stoDestructionsDetail_ID_PERIOD_COLUMNS] ON [his].[stoDestructionsDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DestructionsDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[DestructionsDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Destructions' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[Destructions] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoDestructionsDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoDestructionsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoDestructions' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoDestructions]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoInventories_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoInventories]'))
	DROP INDEX [IX_stoInventories_ID_PERIOD_COLUMNS] ON [his].[stoInventories]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoInventoriesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoInventoriesDetail]'))
	DROP INDEX [IX_stoInventoriesDetail_ID_PERIOD_COLUMNS] ON [his].[stoInventoriesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InventoriesDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[InventoriesDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Inventories' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[Inventories] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoInventoriesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoInventoriesDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoInventories' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoInventories]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoLosses_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoLosses]'))
	DROP INDEX [IX_stoLosses_ID_PERIOD_COLUMNS] ON [his].[stoLosses]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoLossesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoLossesDetail]'))
	DROP INDEX [IX_stoLossesDetail_ID_PERIOD_COLUMNS] ON [his].[stoLossesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LossesDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[LossesDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Losses' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[Losses] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoLossesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoLossesDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoLosses' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoLosses]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoProdExpBatchs_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoProdExpBatchs]'))
	DROP INDEX [IX_stoProdExpBatchs_ID_PERIOD_COLUMNS] ON [his].[stoProdExpBatchs]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProdExpBatchs' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[ProdExpBatchs] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoProdExpBatchs' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoProdExpBatchs]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoProductBatchs_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoProductBatchs]'))
	DROP INDEX [IX_stoProductBatchs_ID_PERIOD_COLUMNS] ON [his].[stoProductBatchs]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductBatchs' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[ProductBatchs] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoProductBatchs' AND TABLE_SCHEMA = 'his')
    DROP TABLE [his].[stoProductBatchs]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoProductStock_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoProductStock]'))
	DROP INDEX [IX_stoProductStock_ID_PERIOD_COLUMNS] ON [his].[stoProductStock]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductStock' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[ProductStock] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoProductStock' AND TABLE_SCHEMA = 'his')
    DROP TABLE [his].[stoProductStock]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoIncomesControl_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoIncomesControl]'))
	DROP INDEX [IX_stoIncomesControl_ID_PERIOD_COLUMNS] ON [his].[stoIncomesControl]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'IncomesControl' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[IncomesControl] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoIncomesControl' AND TABLE_SCHEMA = 'his')
    DROP TABLE [his].[stoIncomesControl]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoTransfers_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoTransfers]'))
	DROP INDEX [IX_stoTransfers_ID_PERIOD_COLUMNS] ON [his].[stoTransfers]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoTransfersDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoTransfersDetail]'))
	DROP INDEX [IX_stoTransfersDetail_ID_PERIOD_COLUMNS] ON [his].[stoTransfersDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransfersDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[TransfersDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Transfers' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[Transfers] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoTransfersDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoTransfersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoTransfers' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoTransfers]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoTransactions_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoTransactions]'))
	DROP INDEX [IX_stoTransactions_ID_PERIOD_COLUMNS] ON [his].[stoTransactions]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Transactions' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[Transactions] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoTransactions' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoTransactions]
GO
