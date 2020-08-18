Create Schema pro
GO
Create Schema sto
GO

IF EXISTS(SELECT 1 from sys.views where name='vproBatchs' and type='v')
	DROP VIEW [pro].[vproBatchs]
GO
Create View [pro].[vproBatchs]
As
	Select a.BatchID,a.ProductID,b.Active,b.Batch,
		Troquel=case when c.Troquel=0 then '' else convert(char(7),c.Troquel) end,
		GTIN=substring(a.TraceCode,3,14),BarCode=substring(a.TraceCode,4,13),
		VtoDate=case when rtrim(a.VtoDate)<>'' then convert(date,a.VtoDate) else 
			convert(date,b.ExpDate+case when substring(b.ExpDate,3,2) 
				in ('01','03','05','07','08','10','12') then '31'
				when substring(b.ExpDate,3,2)='02' then '28' else '30' end) end,
		z.CreUser,z.CreDate
	From [ERPBosch].[Products].[ProdItems] a
	Left Outer Join [ERPBosch].[Products].[Batchs] b On a.BatchID=b.BatchID
	Left Outer Join [ERPBosch].[Products].[Products] c On a.ProductID=c.ProductID
	Left Outer Join (Select a.BatchID,a.VtoDate,CreDate=a.PrintDate,CreUser=a.PrintUser,
			row_number() over (partition by a.BatchID order by a.VtoDate Desc,a.PrintDate,a.PrintUser) as rn
			From [ERPBosch].[Products].[ProdItems] a
			Left Outer Join [ERPBosch].[Products].[Batchs] b On a.BatchID=b.BatchID
			Group By a.BatchID,a.VtoDate,a.PrintDate,a.PrintUser) z On a.BatchID=z.BatchID
				and a.VtoDate=z.VtoDate
	Where z.rn=1 
	Group By a.BatchID,a.ProductID,b.Active,b.Batch,c.Troquel,substring(a.TraceCode,3,14),
		substring(a.TraceCode,4,13),a.VtoDate,b.ExpDate,z.CreUser,z.CreDate
GO

IF EXISTS(SELECT 1 from sys.views where name='vProdItemsIng' and type='v')
	DROP VIEW [pro].[vProdItemsIng]
GO
-- esta vista muestra el primer movimiento de una serie
Create View [pro].[vProdItemsIng]
As
Select z.ItemID,z.Doc,IngID=case when z.Doc='IN' then a.DocNo else b.DocNo end
From
(
	Select a.ItemID,a.Doc,a.DocID,
		ROW_NUMBER() Over (Partition by a.ItemID order by a.UpdDate) y
		From [ERPBosch].[Products].[StockItems] a
		Left Outer Join [ERPBosch].[Products].[ProdItems]  b On a.ItemID=b.ItemID
		Where a.doc in ('IC','IN')
) z
Left Outer Join WS02.ERPBosch.Products.StockInv a On z.DocID=a.DocID
Left Outer Join WS02.ERPBosch.Purchasing.Receivings b On z.DocID=b.DocID
Where y=1
GO
