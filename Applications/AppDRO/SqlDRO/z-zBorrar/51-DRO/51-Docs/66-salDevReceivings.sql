Delete From sal.DevReceivings
GO
Set Identity_Insert sal.DevReceivings On
Insert Into sal.DevReceivings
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
Set Identity_Insert sal.DevReceivings Off
GO

Insert Into sal.DevReceivingsDetail
	(DocID,ProductID,BatchID,SerialID,QtyIng,QtyRdv,QtySnv,SerialID)
	Select a.DocID,a.ProductID,a.BatchID,SerialID=a.ItemID,
		QtyIng=1,QtyRdv=0,QtySnv=0,SerialID=a.ItemID
		From WS02.ERPBosch.Sales.DevolutionDetails a
GO