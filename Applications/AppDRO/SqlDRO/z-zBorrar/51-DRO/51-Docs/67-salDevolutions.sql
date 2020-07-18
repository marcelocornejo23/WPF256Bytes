Delete From sal.Devolutions
GO
Set Identity_Insert sal.Devolutions On
Insert Into sal.Devolutions
	(DocID,OrdID,DocDate,StockID,CustomerID,DOrdTypeID,
		EventTypeID,LogAgentID,DocCauseID,Note,State,SttCauseID,
		SttNote,UpdUser,UpdDate,CreUser,CreDate)
	Select a.DocID,a.OrdID,DocDate=a.UpdDate,a.StockID,a.CustomerID,
		c.DOrdTypeID,EventTypeID=b.EventCode,DocCauseID=a.CauseID,
		a.Note,a.State,SttCauseID=a.AnnCauseID,SttNote=a.AnnNote,
		UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end,
		UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
		CreUser=a.UpdUser,CreDate=a.UpdDate
		From WS02.ERPBosch.Sales.Devolutions a
		Left outer Join WS02.MTSBosch.Trace.vEvents b On a.EventID=b.EventID
		Left Outer Join WS02.ERPBosch.Sales.DevOrders c On a.OrdID=c.DocID
Set Identity_Insert sal.Devolutions Off
GO

Insert Into sal.DevolutionsDetail
	(DocID,ProductID,BatchID,SerialID,QtyDev,QtyApp,QtyRev,QtyRdv,SerialPD)
	Select a.DocID,a.ProductID,a.BatchID,SerialID=a.ItemID,
		QtyDev=1,QtyApp=case when a.QtySeg=1 then 0 else 1 end,
		QtyRev=a.QtySeg,QtyRdv=0,SerialPD=a.ItemID
		From WS02.ERPBosch.Sales.DevolutionDetails a
GO