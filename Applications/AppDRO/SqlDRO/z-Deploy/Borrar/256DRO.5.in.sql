IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_log.Packages_State' 
    AND object_id = OBJECT_ID('[log].[Packages]'))
	DROP INDEX [IN_log.Packages_State] ON [log].[Packages]
CREATE NONCLUSTERED INDEX [IN_log.Packages_State]
ON [log].[Packages] ([State])
INCLUDE ([CarrierID])
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_sto.Movements_SerialIDUpdDate' 
    AND object_id = OBJECT_ID('[sto].[Movements]'))
	DROP INDEX [IN_sto.Movements_SerialIDUpdDate] ON [sto].[Movements]
CREATE NONCLUSTERED INDEX [IN_sto.Movements_SerialIDUpdDate]
	ON [sto].[Movements] ([SerialID]) INCLUDE ([UpdDate])		
GO


IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_pro.ProdSerials_ActivePBSWU' 
    AND object_id = OBJECT_ID('[pro].[ProdSerials]'))
	DROP INDEX [IN_pro.ProdSerials_ActivePBSWU] ON [pro].[ProdSerials]
CREATE NONCLUSTERED INDEX [IN_pro.ProdSerials_ActivePBSWU]
	ON [pro].[ProdSerials] ([Active],[BatchID])
	INCLUDE ([ProductID],[StockID],[WareHID],[UnitItem])
GO
