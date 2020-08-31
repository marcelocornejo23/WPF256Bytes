IF EXISTS(SELECT 1 from sys.views where name='vProdItemsIng' and type='v')
	DROP VIEW [tmp].[vProdItemsIng]
GO
-- esta vista muestra el primer movimiento de una serie
Create Or Alter View [tmp].[vProdItemsIng]
As
Select z.ItemID,z.Doc,IngID=case when z.Doc='IN' then a.DocNo else b.DocNo end
From
(
	Select a.ItemID,a.Doc,a.DocID,
		ROW_NUMBER() Over (Partition by a.ItemID order by a.UpdDate) y
		From WS02.ERPBosch.Products.StockItems a
		Left Outer Join WS02.ERPBosch.Products.ProdItems  b On a.ItemID=b.ItemID
		Where a.doc in ('IC','IN')
) z
Left Outer Join WS02.ERPBosch.Products.StockInv a On z.DocID=a.DocID
Left Outer Join WS02.ERPBosch.Purchasing.Receivings b On z.DocID=b.DocID
Where y=1
GO


Delete From pro.ProdSerials
Set Identity_Insert pro.ProdSerials On
Insert Into pro.ProdSerials
	(SerialID,Active,ProductID,BatchID,StockID,WarehID,Doc,IngID,
		SerieLength,TraceCode,LabelCode,PackID,SNTInf,CreUser,CreDate)
	Select a.ItemID,a.Active,a.ProductID,a.BatchID,a.StockID,
		--WarehID=[tmp].[ufnGetWarehID](SDepID),
		WarehID=case when c.SNTInf=1 then 4 else 7 end,
		b.Doc,b.IngID,SerieLength=len(rtrim(substring(a.TraceCode,19,len(a.TraceCode)-18))),
		a.TraceCode,case when a.LabelCode='' then a.TraceCode else a.LabelCode end,a.PackID,
		SNTInf=a.Anmat,CreUser=a.printuser,CreDate=a.printdate
		From WS02.ERPBosch.Products.ProdItems a
		Left Outer Join tmp.vProdItemsIng b On a.ItemID=b.ItemID
		Left Outer Join pur.ReceivingsDetail c On b.IngID=c.DocID
			and a.ProductID=c.ProductID and a.BatchID=c.BatchID
		Where b.Doc='IC'
	Union
	Select a.ItemID,a.Active,a.ProductID,a.BatchID,a.StockID,
		WarehID=case when c.SNTInf=1 then 4 else 7 end,
		b.Doc,b.IngID,SerieLength=len(rtrim(substring(a.TraceCode,19,len(a.TraceCode)-18))),
		a.TraceCode,case when a.LabelCode='' then a.TraceCode else a.LabelCode end,a.PackID,
		SNTInf=a.Anmat,CreUser=a.printuser,CreDate=a.printdate
		From WS02.ERPBosch.Products.ProdItems a
		Left Outer Join tmp.vProdItemsIng b On a.ItemID=b.ItemID
		Left Outer Join sto.InventoriesDetail c On b.IngID=c.DocID
			and a.ProductID=c.ProductID and a.BatchID=c.BatchID
		Where b.Doc='IN'
Set Identity_Insert pro.ProdSerials Off
GO

--las ochenta unidades se serialzan en 6 etapas 
--por eso debo agregar upddate en pk.movements 
--select * from sto.movements 
--where docid=123 and productid=16998 order by upddate 


select b.name,a.*
from [256DRO].sto.Transactions a
left outer join [256DRO].sto.Warehouses b on a.WarehID=b.WarehID
where (docid=123 or ingid=123) and a.productid=16998
order by a.upddate 
