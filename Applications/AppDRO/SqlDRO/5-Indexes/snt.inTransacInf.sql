IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_snt.TransacInf_Err' 
    AND object_id = OBJECT_ID(' [snt].[TransacInf]'))
	DROP INDEX [IN_snt.TransacInf_Err] ON [snt].[TransacInf]
CREATE NONCLUSTERED INDEX [IN_snt.TransacInf_Err] 
	ON [snt].[TransacInf] ([Doc],[State])
	INCLUDE ([TransNum],[gtin],[numero_serial],[f_evento],[h_evento],[gln_origen],[cuit_origen],[n_remito],[n_factura],[vencimiento],[lote],[id_evento],[ErrMsg])
GO
