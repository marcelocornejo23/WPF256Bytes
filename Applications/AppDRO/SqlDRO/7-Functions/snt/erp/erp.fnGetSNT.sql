IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[erp].[ufnGetSNTInf]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [erp].[ufnGetSNTInf]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[erp].[ufnGetSNTErr]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [erp].[ufnGetSNTErr]
GO

Create Function [erp].[ufnGetSNTInf]
	(
		@DateIni char(8),@DateEnd char(8),@Doc char(2)
	)
Returns Table
As
Return
(	
	Select a.DocID,DocTyp=a.Doc,b.ProductID,b.BatchID,SerialID=a.ItemID,a.UpdDate,b.TraceCode,
		ProductName=c.name,c.Detail,d.Batch,
		VtoDate=case when b.VtoDate='' then d.ExpDate+'28' else b.VtoDate end,
		Gtin=case when SUBSTRING(b.TraceCode,1,2)='01' then SUBSTRING(b.TraceCode,3,14) else c.gtin end,
		SerialNum=case when substring(b.TraceCode,1,3)='414' then 
				substring(b.TraceCode,4,13)+SUBSTRING(b.TraceCode,19,7) else SUBSTRING(b.TraceCode,19,20) end
		From [ERPBosch].[Products].[StockItems] a
		Left Outer Join [ERPBosch].[Products].[ProdItems] b On a.ItemID=b.ItemID
		Left Outer Join [ERPBosch].[Products].[Products] c On b.ProductID=c.ProductID
		Left Outer Join [ERPBosch].[Products].[Batchs] d On b.BatchID=d.BatchID
		Left Outer Join [snt].[TransacInf] x On a.Doc=x.Doc
			and a.DocID=x.DocID and a.ItemID=x.SerialID
			--and x.State<>'A'
		Where a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)
			and a.Doc=@Doc 
			and a.InfAnmat=0 and b.Anmat=1
			and x.DocID is null
)
GO

-- Las transacciones que se deben reinformar deben ser aquellas que no fueron aprobadas o aquellas aprobadas que luego fueron anuladas
-- tengo que ver si les hago una marca state='R' que indique que debo reinformarla, la cual luego de reinformarse deberia a pasar
-- a un estado cancelado state='C'
Create Function [erp].[ufnGetSNTErr]
	(
		@DateIni char(8),@DateEnd char(8),@Doc char(2)
	)
Returns Table
As
Return
(	
	Select VtoDate=case when b.VtoDate='' then d.ExpDate+'28' else b.VtoDate end,	  
		--vencimiento=case when b.VtoDate<>'' then dbo.ufnXtoDD_MM_YYYY(b.VtoDate) else dbo.ufnEtoDD_MM_YYYY(d.ExpDate) end,
		GTIN=case when SUBSTRING(b.TraceCode,1,2)='01' then SUBSTRING(b.TraceCode,3,14) else c.gtin end,
		lote=d.batch,
		numero_serial=case when substring(b.TraceCode,1,3)='414' then 
				substring(b.TraceCode,4,13)+SUBSTRING(b.TraceCode,19,7) else SUBSTRING(b.TraceCode,19,20) end,
		a.Doc,a.DocID,b.ProductID,b.BatchID,a.ItemID,a.UpdDate,b.TraceCode	
		From [ERPBosch].[Products].[StockItems] a
		Left Outer Join [ERPBosch].[Products].[ProdItems] b On a.ItemID=b.ItemID
		Left Outer Join [ERPBosch].[Products].[Products] c On b.ProductID=c.ProductID
		Left Outer Join [ERPBosch].[Products].[Batchs] d On b.BatchID=d.BatchID
		Left Outer Join [snt].[TransacInf] x On a.Doc=x.Doc
			and a.DocID=x.DocID and a.ItemID=x.SerialID
			and ((x.TransNum=0 and x.State=' ') or (x.TransNum<>0 and x.ErrMsg<>'' and x.State<>'A'))
		--Left Outer Join [Trace].[vSNTAnn] y On a.Doc=y.Doc
		--	and a.DocID=y.DocID and a.ItemID=y.ItemID 
		Where a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)
			and a.Doc=@Doc and a.InfAnmat=0 and b.Anmat=1
			and x.DocID is null
			--and y.docid is not null	
)
GO

--ALTER View [Trace].[vSNTAnn]
--As
--      Select Doc,DocID,ItemID
--            From [Trace].[AnmatTransc]
--            Where State='A' and ((AnnTransNo=0)
--                  Or (AnnTransNo<>0 and ErrMsg<>'')
--                  OR (AnnTransNo<>0 and RTRIM(ErrMsg)='REINFORMA TRANSACCION APROBADA QUE FUE ANULADA'))
--            Group By Doc,DocID,ItemID          
--GO