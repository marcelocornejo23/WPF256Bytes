IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_sto.Transactions_SerialIDUpdDate' 
    AND object_id = OBJECT_ID('[sto].[Transactions]'))
	DROP INDEX [IN_sto.Transactions_SerialIDUpdDate] ON [sto].[Transactions]
CREATE NONCLUSTERED INDEX [IN_sto.Transactions_SerialIDUpdDate]
	ON [sto].[Transactions] ([SerialID]) INCLUDE ([UpdDate])		
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_sto_Transactions_DocTypSNTInf' 
    AND object_id = OBJECT_ID('[sto].[Transactions]'))
	DROP INDEX [IN_sto.Transactions_SerialIDUpdDate] ON [sto].[Transactions]
CREATE NONCLUSTERED INDEX [IN_sto_Transactions_DocTypSNTInf]
	ON [sto].[Transactions] ([DocTyp],[SNTInf],[SerialID],[UpdDate])	
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_pro.ProdSerials_ActivePBSWU' 
    AND object_id = OBJECT_ID('[pro].[ProdSerials]'))
	DROP INDEX [IN_pro.ProdSerials_ActivePBSWU] ON [pro].[ProdSerials]
CREATE NONCLUSTERED INDEX [IN_pro.ProdSerials_ActivePBSWU]
	ON [pro].[ProdSerials] ([Active],[BatchID])
	INCLUDE ([ProductID],[StockID],[WarehID],[UnitItem])
GO


