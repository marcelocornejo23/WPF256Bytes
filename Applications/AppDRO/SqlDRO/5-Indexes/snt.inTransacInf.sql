IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_snt.TransacInf_Err' 
    AND object_id = OBJECT_ID(' [snt].[TransacInf]'))
	DROP INDEX [IN_snt.TransacInf_Err] ON [snt].[TransacInf]
CREATE NONCLUSTERED INDEX [IN_snt.TransacInf_Err] 
	ON [snt].[TransacInf] ([Doc],[State])
	INCLUDE ([TransNum],[gtin],[numero_serial],[f_evento],[h_evento],[gln_origen],[cuit_origen],[n_remito],[n_factura],[vencimiento],[lote],[id_evento],[ErrMsg])
GO



--ESTOS DOS INDICES MEJORAN [snt].[ufnGetSNTInf]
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

--VER MEJORA CON LOS INDICES
--Declare @DateIni char(8)='19000101',@DateEnd char(8)='20221231',@Doc char(2)='RV'

--	Select a.DocTypID,a.DocTyp,b.ProductID,b.BatchID,a.SerialID,a.UpdDate,b.TraceCode,
--		ProductName=c.name,c.Detail,d.Batch,d.VtoDate,
--		Gtin=case when SUBSTRING(b.TraceCode,1,2)='01' then SUBSTRING(b.TraceCode,3,14) else d.gtin end,
--		SerialNum=case when substring(b.TraceCode,1,3)='414' then 
--				substring(b.TraceCode,4,13)+SUBSTRING(b.TraceCode,19,7) else SUBSTRING(b.TraceCode,19,20) end
--		From [sto].[Transactions] a
--		Left Outer Join [pro].[ProdSerials] b On a.SerialID=b.SerialID
--		Left Outer Join [pro].[Products] c On b.ProductID=c.ProductID
--		Left Outer Join [pro].[Batchs] d On b.BatchID=d.BatchID
--		Left Outer Join [snt].[TransacInf] x On a.DocTyp=x.Doc
--			and a.DocTypID=x.DocID and a.SerialID=x.SerialID
--			and x.State<>'A'
--		Where a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)
--			and a.DocTyp=@Doc
--			and a.SerialID>0
--			and a.SNTInf=1
--			and a.TransNum=0 
--			and x.DocID is null