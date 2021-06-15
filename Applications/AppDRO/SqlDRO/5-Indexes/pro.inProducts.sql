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

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_pro.Products_ActiveInf' 
    AND object_id = OBJECT_ID('[pro].[Products]'))
	DROP INDEX [IN_pro.Products_ActiveInf] ON [pro].[Products]
CREATE NONCLUSTERED INDEX [IN_pro.Products_ActiveInf]
ON [pro].[Products] ([Enabled])
INCLUDE ([Name],[Detail],[Active],[Troquel],[BarCode],[Gtin],[LaboratoryID],[DrugID],
	[CTypeID],[STypeID],[CTempID],[CTempNote],[SNTInf],[Labelled],[Serialized],[HTypeID],[ExpMinMonth])
GO


IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_pro.Products_Gtin' 
    AND object_id = OBJECT_ID('[pro].[Products]'))
	DROP INDEX [IN_pro.Products_Gtin] ON [pro].[Products]
CREATE NONCLUSTERED INDEX [IN_pro.Products_Gtin]
	ON [pro].[Products] ([Gtin])
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_pro.ProdSerials_Active' 
    AND object_id = OBJECT_ID('[pro].[ProdSerials]'))
	DROP INDEX [IN_pro.ProdSerials_Active] ON [pro].[ProdSerials] 
CREATE NONCLUSTERED INDEX [IN_pro.ProdSerials_Active]
ON [pro].[ProdSerials] ([Active],[ProductID])
INCLUDE ([BatchID],[StockID])
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_pro.ProdSerials_ActivePBSWU' 
    AND object_id = OBJECT_ID('[pro].[ProdSerials]'))
	DROP INDEX [IN_pro.ProdSerials_ActivePBSWU] ON [pro].[ProdSerials]
CREATE NONCLUSTERED INDEX [IN_pro.ProdSerials_ActivePBSWU]
	ON [pro].[ProdSerials] ([Active],[BatchID])
	INCLUDE ([ProductID],[StockID],[WarehID],[UnitItem])
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_pro.ProdPacks_LabelCode' 
    AND object_id = OBJECT_ID('[pro].[ProdPacks]'))
	DROP INDEX [IN_pro.ProdPacks_LabelCode] ON [pro].[ProdPacks]
CREATE NONCLUSTERED INDEX [IN_pro.ProdPacks_LabelCode]
	ON [pro].[ProdPacks] ([LabelCode])
GO