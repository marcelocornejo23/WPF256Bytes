Delete From sto.AdjustmentsPos
GO
Set Identity_Insert sto.AdjustmentsPos On
Insert Into sto.AdjustmentsPos
	(DocID,DocDate,StockID,Note,DocCauseID,State,
		SttCauseID,SttNote,UpdUser,UpdDate,CreUser,CreDate)
	Select DocID=a.DocNo,a.DocDate,a.StockID,a.Note,
		a.CauseID,a.State,a.AnnCauseID,a.AnnNote,
		UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end,
		UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
		CreUser=a.UpdUser,
		CreDate=case when a.DocDate<a.UpdDate then a.DocDate else a.UpdDate end
		From WS02.ERPBosch.Products.StockAdjPos a
Set Identity_Insert sto.AdjustmentsPos Off
GO

Insert Into sto.AdjustmentsPosDetail
	(DocID,ProductID,BatchID,SerialID,WareHID,Quantity)
	Select DocID=b.DocNo,a.ProductID,a.BatchID,
		SerialID=case when c.ItemID is null then 0 else c.ItemID end,
		WareHID=a.SDepID,
		Quantity=case when c.ItemID is null then a.Quantity else 1 end
		From WS02.ERPBosch.Products.StockAdjPosDetails a
		Left Outer Join WS02.ERPBosch.Products.StockAdjPos b On a.DocID=b.DocID
		Left Outer Join WS02.ERPBosch.Products.vStockItems c On c.Doc='AP'
			and a.DocID=c.DocID and a.SDepID=c.SDepID
			and a.ProductID=c.ProductID
			and a.BatchID=c.BatchID
GO