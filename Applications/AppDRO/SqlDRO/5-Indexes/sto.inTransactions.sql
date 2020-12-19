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

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_sto.ProductBatchs_Units' 
    AND object_id = OBJECT_ID('[sto].[ProductBatchs]'))
	DROP INDEX [IN_sto.ProductBatchs_Units] ON [sto].[ProductBatchs]
CREATE NONCLUSTERED INDEX [IN_sto.ProductBatchs_Units]
ON [sto].[ProductBatchs] ([StockID],[BatchID])
INCLUDE ([Units])
GO

