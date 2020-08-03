Delete From sal.HeldCauses
Set Identity_Insert sal.HeldCauses On
Insert Into sal.HeldCauses
	(HeldID,Name,UpdUser,UpdDate,CreUser,CreDate)
	Select HeldID=delretid,name,upduser,upddate,
		upduser,upddate
		From ws02.erpbosch.logistics.deliveryret
Set Identity_Insert sal.HeldCauses Off
GO

Set Identity_Insert sal.Orders On
Insert Into sal.Orders
	(DocID,InvTypeID,FacTypeID,DocTypeID,CustomerID,CustPayID,
		StockID,EventTypeID,LogAgentID,PayTypeID,DaysDue,State,
		SttCauseID,SttNote,Note,Fragile,SignDispatchNotes,
		DeliveryPayment,Priority,NotDispatch,
		FixCarrier,CarrierID,PrepType,HeldID,ResID,
		ResUser,ResDate,WorkID,ProUser,ProDate,FileName,
		UpdUser,UpdDate,CreUser,CreDate)
	Select a.DocID,InvTypeID=1,FacTypeID=1,DocTypeID=a.DocType,
		a.CustomerID,a.CustPayID,a.StockID,EventTypeID=1,
		a.LogAgentID,a.PayTypeID,a.DaysDue,a.State,
		SttCauseID=a.AnnCauseID,SttNote=a.AnnNote,a.Note,Fragile=0,
		SignDispatchNotes=0,DeliveryPayment=0,a.Priority,NotDispatch=0,
		FixCarrier=0,CarrierID=a.SCarrierID,PrepType=0,HeldID=a.DelRetID,
		a.ResID,a.ResUser,a.ResDate,WorkID=a.JobID,a.ProUser,a.ProDate,
		a.FileName,
		UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end,
		UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
		a.CreUser,a.CreDate
		From WS02.ERPBosch.Sales.Orders a
Set Identity_Insert sal.Orders Off
GO

Insert Into sal.OrdersDetail
	(DocID,ProductID,ExpDate,QtyOrd,QtyRes,QtyPro,QtyInv)
	Select DocID,ProductID,ExpDate,QtyOrd,QtyRes,QtyPro,QtyInv
		From WS02.ERPBosch.Sales.OrderDetails 
GO