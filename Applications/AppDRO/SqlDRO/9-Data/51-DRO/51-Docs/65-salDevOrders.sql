Delete From sal.DevOrders
GO
Set Identity_Insert sal.DevOrders On
Insert Into sal.DevOrders
	(DocID,DevLet,DevID,StockID,DocDate,CustomerID,DOrdTypeID,
		EventTypeID,DocCauseID,FileName,Note,State,SttCauseID,
		SttNote,AppUser,AppDate,UpdUser,UpdDate,CreUser,CreDate)
	Select a.DocID,DevLet=a.DevL,a.StockID,a.DocDate,a.CustomerID,
		a.DOrdTypeID,EventTypeID=b.EventCode,DocCauseID=a.CauseID,
		FileName='',a.Note,a.State,SttCauseID=a.AnnCauseID,
		SttNote=a.AnnNote,a.AppUser,a.AppDate,
		UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end,
		UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
		CreUser=a.UpdUser,
		CreDate=case when a.DocDate<a.UpdDate then a.DocDate else a.UpdDate end
		From WS02.ERPBosch.Sales.DevOrders a
		Left outer Join WS02.MTSBosch.Trace.vEvents b On a.EventID=b.EventID
Set Identity_Insert sal.DevOrders Off
GO

Insert Into sal.DevOrdersDetail
	(DocID,ProductID,BatchID,SerialID,QtyOrd,QtyDev)
	Select DocID,ProductID,BatchID=0,SerialID=0,QtyOrd=QtyDev,QtyDev=QtyEnt
		From WS02.ERPBosch.Sales.DevOrderDetails
GO