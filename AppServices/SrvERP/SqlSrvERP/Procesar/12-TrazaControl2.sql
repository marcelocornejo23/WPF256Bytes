Select a.*
From [256DRO].[sto].[Transactions] a
Left Outer Join [256DRO].[pro].[ProdSerials] b On a.SerialID=b.SerialID
Where a.SerialID>0 and b.SerialID is null
GO

Declare @DateIni char(8)='20110101',@DateEnd char(8)='20201231',@Doc char(2)='RV'

	Select a.DocTypID,a.DocTyp,b.ProductID,b.BatchID,a.SerialID,a.UpdDate,b.TraceCode,
		ProductName=c.name,c.Detail,d.Batch,d.VtoDate,
		Gtin=case when SUBSTRING(b.TraceCode,1,2)='01' then SUBSTRING(b.TraceCode,3,14) else d.gtin end,
		SerialNum=case when substring(b.TraceCode,1,3)='414' then 
				substring(b.TraceCode,4,13)+SUBSTRING(b.TraceCode,19,7) else SUBSTRING(b.TraceCode,19,20) end
		From [256DRO].[sto].[Transactions] a
		Left Outer Join [256DRO].[pro].[ProdSerials] b On a.SerialID=b.SerialID
		Left Outer Join [256DRO].[pro].[Products] c On b.ProductID=c.ProductID
		Left Outer Join [256DRO].[pro].[Batchs] d On b.BatchID=d.BatchID
		Left Outer Join [256DRO].[snt].[TransacInf] z On a.DocTyp=z.Doc 
			and a.DocTypID=z.DocID 
			and a.SerialID=z.SerialID
		Where a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)
			and a.DocTyp=@Doc
			and a.SerialID>0
			and a.SNTInf=1
			and z.DocID is null

	Select  vencimiento=case when b.VtoDate<>'' then [MTSBosch].dbo.ufnXtoDD_MM_YYYY(b.VtoDate) else [MTSBosch].dbo.ufnEtoDD_MM_YYYY(d.ExpDate) end,
		GTIN=case when SUBSTRING(b.TraceCode,1,2)='01' then SUBSTRING(b.TraceCode,3,14) else c.gtin end,
		lote=d.batch,
		numero_serial=case when substring(b.TraceCode,1,3)='414' then 
				substring(b.TraceCode,4,13)+SUBSTRING(b.TraceCode,19,7) else SUBSTRING(b.TraceCode,19,20) end,
		a.Doc,a.DocID,b.ProductID,b.BatchID,a.ItemID,a.UpdDate,b.TraceCode	
		From [ERPBosch].[Products].[StockItems] a
		Left Outer Join [ERPBosch].[Products].[ProdItems] b On a.ItemID=b.ItemID
		Left Outer Join [ERPBosch].[Products].[Products] c On b.ProductID=c.ProductID
		Left Outer Join [ERPBosch].[Products].[Batchs] d On b.BatchID=d.BatchID
		Left Outer Join [MTSBosch].[Trace].[AnmatTransc] x On a.Doc=x.Doc
			and a.DocID=x.DocID and a.ItemID=x.ItemID 
			and x.State<>'A'	
		Where a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)
			and a.Doc=@Doc and a.InfAnmat=0 and b.Anmat=1
			and x.docid is null