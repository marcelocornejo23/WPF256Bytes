Delete From sto.AdjustmentsNeg
GO
Set Identity_Insert sto.AdjustmentsNeg On
Insert Into sto.AdjustmentsNeg
	(DocID,DocDate,StockID,Note,DocCauseID,State,SttCauseID,SttNote,UpdUser,UpdDate,CreUser,CreDate)
	Select DocID=a.DocNo,a.DocDate,a.StockID,a.Note,a.CauseID,a.State,a.AnnCauseID,a.AnnNote,
		UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end,
		UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
		CreUser=a.UpdUser,
		CreDate=case when a.DocDate<a.UpdDate then a.DocDate else a.UpdDate end
		From WS02.ERPBosch.Products.StockAdjNeg a
Set Identity_Insert sto.AdjustmentsNeg Off
GO

Insert Into sto.AdjustmentsNegDetail
	(DocID,ProductID,BatchID,SerialID,WarehID,QtyNeg,QtyPos)
	Select DocID=b.DocNo,a.ProductID,a.BatchID,
		SerialID=case when c.ItemID is null then 0 else c.ItemID end,
		WarehID=a.SDepID,QtyNeg=a.Quantity,QtyPos=0
		From WS02.ERPBosch.Products.StockAdjNegDetails a
		Left Outer Join WS02.ERPBosch.Products.StockAdjNeg b On a.DocID=b.DocID
		Left Outer Join WS02.ERPBosch.Products.vStockItems c On c.Doc='AN'
			and a.DocID=c.DocID and a.SDepID=c.SDepID
			and a.ProductID=c.ProductID
			and a.BatchID=c.BatchID
GO