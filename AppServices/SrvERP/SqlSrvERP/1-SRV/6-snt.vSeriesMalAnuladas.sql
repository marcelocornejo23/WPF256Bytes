Create or Alter View snt.SeriesMalInformadas
As--1192
	Select Distinct a.UpdDate,Doc=case when a.Doc='DV' then 'ID' else a.Doc end,
		f.ERPDocID,f.DocID,a.ItemID,c.Active,
		c.ProductID,ProductName=d.Name,Presentacion=d.Detail,
		Gtin=case when e.gtin is not null then e.gtin else d.gtin end,
		Serie=isnull(e.numero_serial,''),REMITO=isnull(e.n_remito,''),
		c.TraceCode
	From [ERPBosch].[Products].[StockItems] a
	Left Outer Join [MTSBosch].[Trace].[AnmatTransc] b On a.Doc=b.Doc
		and a.DocID=b.DocID and a.ItemID=b.ItemID
		and b.TransNo>0 and b.ErrMsg='' and b.State=''
	Left Outer Join [ERPBosch].[Products].[ProdItems] c On a.ItemID=c.ItemID
	Left Outer Join [ERPBosch].[Products].[Products] d On c.ProductID=d.ProductID
	Left Outer Join [MTSBosch].[Trace].[AnmatTransc] e On a.Doc=e.Doc
		and a.DocID=e.DocID and a.ItemID=e.ItemID
	Left Outer Join [erp].[vDocDocID] f On a.Doc=f.Doc and a.DocID=f.ERPDocID
	Where a.InfAnmat=1 and b.TransNo is null
GO

Create or Alter View snt.SeriesBienInformadas
As
	Select Distinct a.UpdDate,b.DocTyp,b.DocTypID,
		a.Doc,a.DocID,a.ItemID,c.Active,
		c.ProductID,ProductName=d.Name,Presentacion=d.Detail,
		Gtin=case when e.gtin is not null then e.gtin else d.gtin end,
		Serie=isnull(e.numero_serial,''),REMITO=isnull(e.n_remito,''),
		c.TraceCode,b.TransNo
	From [ERPBosch].[Products].[StockItems] a
	Left Outer Join [256SRV].[snt].[vAnmatTransc] b On a.Doc=b.Doc
		and a.DocID=b.DocID and a.ItemID=b.ItemID
		and b.TransNo>0 and b.ErrMsg='' and b.State=''
	Left Outer Join [ERPBosch].[Products].[ProdItems] c On a.ItemID=c.ItemID
	Left Outer Join [ERPBosch].[Products].[Products] d On c.ProductID=d.ProductID
	Left Outer Join [MTSBosch].[Trace].[AnmatTransc] e On a.Doc=e.Doc
		and a.DocID=e.DocID and a.ItemID=e.ItemID
	Left Outer Join [erp].[vDocDocID] f On a.Doc=f.Doc and a.DocID=f.ERPDocID
	Where a.InfAnmat=1 and b.TransNo is not null
GO

Create or Alter View snt.SeriesPendInformadas
As
	Select Distinct a.UpdDate,Doc=case when a.Doc='DV' then 'ID' else a.Doc end,
		f.ERPDocID,f.DocID,a.ItemID,c.Active,
		c.ProductID,ProductName=d.Name,Presentacion=d.Detail,d.gtin,
		c.TraceCode
	From [ERPBosch].[Products].[StockItems] a
	Left Outer Join [ERPBosch].[Products].[ProdItems] c On a.ItemID=c.ItemID
	Left Outer Join [ERPBosch].[Products].[Products] d On c.ProductID=d.ProductID
	Left Outer Join [erp].[vDocDocID] f On a.Doc=f.Doc and a.DocID=f.ERPDocID
	Left Outer Join [MTSBosch].[Trace].[AnmatTransc] x On a.Doc=x.Doc
		and a.DocID=x.DocID and a.ItemID=x.ItemID 
		and x.State<>'A'
	Where a.InfAnmat=0 and c.Anmat=1
		and a.Doc in ('IC','DE','DV','DC','RV','FV','PE')
		and c.ProductID is not null and f.DocID>0 and x.docid is null
GO

Create or Alter View snt.SeriesNPenInformadas
As
	Select Distinct a.UpdDate,Doc=case when a.Doc='DV' then 'ID' else a.Doc end,
		f.ERPDocID,f.DocID,a.ItemID,c.Active,
		c.ProductID,ProductName=d.Name,Presentacion=d.Detail,d.gtin,
		c.TraceCode
	From [ERPBosch].[Products].[StockItems] a
	Left Outer Join [ERPBosch].[Products].[ProdItems] c On a.ItemID=c.ItemID
	Left Outer Join [ERPBosch].[Products].[Products] d On c.ProductID=d.ProductID
	Left Outer Join [erp].[vDocDocID] f On a.Doc=f.Doc and a.DocID=f.ERPDocID
	Where a.InfAnmat=0 and c.Anmat=0 
		and a.Doc in ('IC','DE','DV','DC','RV','FV','PE')
		and c.ProductID is not null and f.DocID>0
GO
