Declare @WareHIDC tinyint=1 -- CONTROL DE INGRESOS
Delete From sto.Inventories
Set Identity_Insert sto.Inventories On
Insert Into sto.Inventories
	(DocID,DocDate,StockID,StdID,LaboratoryID,
		StdCauseID,StdNote,UpdUser,UpdDate,CreUser,CreDate)
	Select DocID=a.DocNo,a.DocDate,a.StockID,StdID=a.State,c.LaboratoryID,
		a.AnnCauseID,a.AnnNote,
		UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end,
		UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
		CreUser=a.UpdUser,
		CreDate=case when a.DocDate<a.UpdDate then a.DocDate else a.UpdDate end
		From WS02.ERPBosch.Products.StockInv a
		Left Outer Join WS02.ERPBosch.Products.StockInvDetails b On a.DocID=b.DocID
		Left Outer Join WS02.ERPBosch.Products.Products c On b.ProductID=c.ProductID
		Group By a.DocNo,a.DocDate,a.StockID,a.State,a.AnnUser,a.UpdUser,
			a.AnnDate,a.UpdDate,a.AnnCauseID,a.AnnNote,c.LaboratoryID
Set Identity_Insert sto.Inventories Off
Insert Into sto.InventoriesDetail
	(DocID,ProductID,BatchID,WareHID,QtyInv,QtySer,SNTInf,Serialized)
	Select DocID=b.DocNo,a.ProductID,a.BatchID,@WareHIDC,a.Quantity,0,1,1
		From WS02.ERPBosch.Products.StockInvDetails a
		Left Outer Join WS02.ERPBosch.Products.StockInv b On a.DocID=b.DocID
		Left Outer Join pro.Products c On a.ProductID=c.ProductID
Update sto.InventoriesDetail
	Set ConUser=z.ConUser,ConDate=z.ConDate,Controlled=1
	From sto.InventoriesDetail y,
	(Select a.DocID,a.ProductID,a.BatchID,
		ConUser=b.CreUser,ConDate=dateadd(s,1,b.CreDate)
		From sto.InventoriesDetail a
		Left Outer Join sto.Inventories b On a.DocID=b.DocID) z
	Where y.DocID=z.DocID and y.ProductID=z.ProductID
		and y.BatchID=z.BatchID
GO