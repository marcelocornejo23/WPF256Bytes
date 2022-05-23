IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_snt.TransacInf_Err' 
    AND object_id = OBJECT_ID(' [snt].[TransacInf]'))
	DROP INDEX [IN_snt.TransacInf_Err] ON [snt].[TransacInf]
CREATE NONCLUSTERED INDEX [IN_snt.TransacInf_Err] 
	ON [snt].[TransacInf] ([Doc],[State])
	INCLUDE ([TransNum],[gtin],[numero_serial],[f_evento],[h_evento],[gln_origen],[cuit_origen],[n_remito],[n_factura],[vencimiento],[lote],[id_evento],[ErrMsg])
GO

GO


IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_sto.Transactions_Inf' 
    AND object_id = OBJECT_ID(' [sto].[Transactions]'))
	DROP INDEX [IN_snt.TransacInf_Err] ON [sto].[Transactions]
CREATE NONCLUSTERED INDEX [IN_sto.Transactions_Inf] 
	ON [sto].[Transactions] ([DocTyp],[SNTInf],[TransNum],[SerialID],[UpdDate])
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_snt.TransacInf_Inf' 
    AND object_id = OBJECT_ID(' [snt].[TransacInf]'))
	DROP INDEX [IN_snt.TransacInf_Err] ON [snt].[TransacInf]
CREATE NONCLUSTERED INDEX [IN_snt.TransacInf_Inf] 
	ON [snt].[TransacInf] ([Doc],[SerialID],[State])
GO
