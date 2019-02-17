IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_pro.Products_Drg' 
    AND object_id = OBJECT_ID('[pro].[Products]'))
	DROP INDEX [IN_pro.Products_Drg] ON [pro].[Products]
CREATE NONCLUSTERED INDEX [IN_pro.Products_Drg]
	ON [pro].[Products] ([Enabled],[DrugID],[DosageID],[MUnitID])
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_pro.Products_AlfaBetaID' 
    AND object_id = OBJECT_ID('[pro].[Products]'))
	DROP INDEX [IN_pro.Products_AlfaBetaID] ON [pro].[Products]
CREATE NONCLUSTERED INDEX [IN_pro.Products_AlfaBetaID]
	ON [pro].[Products] ([AlfaBetaID])
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_pro.Products_BarCode' 
    AND object_id = OBJECT_ID('[pro].[Products]'))
	DROP INDEX [IN_pro.Products_BarCode] ON [pro].[Products]
CREATE NONCLUSTERED INDEX [IN_pro.Products_BarCode]
	ON [pro].[Products] ([BarCode])
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_pro.Products_Troquel' 
    AND object_id = OBJECT_ID('[pro].[Products]'))
	DROP INDEX [IN_pro.Products_Troquel] ON [pro].[Products]
CREATE NONCLUSTERED INDEX [IN_pro.Products_Troquel]
	ON [pro].[Products] ([Troquel])
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_pro.Products_Gtin' 
    AND object_id = OBJECT_ID('[pro].[Products]'))
	DROP INDEX [IN_pro.Products_Gtin] ON [pro].[Products]
CREATE NONCLUSTERED INDEX [IN_pro.Products_Gtin]
	ON [pro].[Products] ([Gtin])
GO
