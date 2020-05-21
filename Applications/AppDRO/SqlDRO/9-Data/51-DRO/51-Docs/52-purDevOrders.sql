Delete From pur.DevOrders 
GO
Set Identity_Insert pur.DevOrders On
Insert Into pur.DevOrders 
	(DocID,StockID,DocDate,SupplierID,DOrdTypeID,EventTypeID,DocCauseID,SignDispatchNotes,
		DeliveryPayment,Priority,NotDispatch,ColdType,LargeVolumes,FixCarrier,CarrierID,IngDoc,IngID,
		Note,State,SttCauseID,SttNote,UpdUser,UpdDate,CreUser,CreDate)
	Select a.DocNo,a.StockID,a.DocDate,a.SupplierID,
		DOrdTypeID=case when a.DOrdTypeID=0 then 3 else a.DOrdTypeID end,
		EventTypeID=case when d.EventCode is null or d.EventCode=0 then 5 else d.EventCode end,
		DocCauseID=case when a.CauseID>90 then a.CauseID-90 else a.CauseID end,
		SignDispatchNotes=0,DeliveryPayment=0,Priority=3,NotDispatch=0,ColdType=1,LargeVolume=0,
		FixCarrier=0,CarrierID=case when c.SCarrierID is null then 0 else c.SCarrierID end,
		IngDoc=case when a.IngID=0 then '' else 'IC' end,
		IngID=case when e.DocNo is null then 0 else e.DocNo end,a.Note,a.State,
		SttCauseID=case when a.AnnCauseID>90 then a.AnnCauseID-90 else a.AnnCauseID end,
		STTNote=a.AnnNote,
		UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end,
		UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
		CreUser=a.UpdUser,
		CreDate=case when a.DocDate<a.UpdDate then a.DocDate else a.UpdDate end
		From WS02.ERPBosch.Purchasing.DevOrders a
		Left Outer Join WS02.ERPBosch.Purchasing.DevOrdCancel b On a.DocID=b.OrdID
		Left Outer Join WS02.ERPBosch.Purchasing.Devolutions c On b.DocID=c.DocID
		Left Outer Join WS02.MTSBosch.Trace.vEvents d On c.EventID=d.EventID
		Left Outer Join WS02.ERPBosch.Purchasing.Receivings e On a.IngID=e.DocID
		Group By a.DocNo,a.StockID,a.DocDate,a.SupplierID,a.DOrdTypeID,d.EventCode,a.CauseID,
			c.SCarrierID,a.IngID,e.DocNo,a.Note,a.State,a.AnnCauseID,a.AnnNote,
			a.UpdUser,a.UpdDate
Set Identity_Insert pur.DevOrders Off
GO

Insert Into pur.DevOrdersDetail
	(DocID,ProductID,BatchID,SerialID,WareHID,QtyDev,QtyDes)
	Select DocID=b.DocNo,a.ProductID,a.BatchID,SerialID=a.ItemID,
		WareHID=case when a.SDepID=6 then 9 
			when a.SDepID=11 then 6
			when a.SDepID=1 then 1 else 7 end,
		a.QtyDev,a.QtyDes
		From WS02.ERPBosch.Purchasing.DevOrderDetails a
		Left Outer Join WS02.ERPBosch.Purchasing.DevOrders b On a.DocID=b.DocID
GO
