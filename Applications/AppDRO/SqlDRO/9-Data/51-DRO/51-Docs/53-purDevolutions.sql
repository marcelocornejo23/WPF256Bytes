Delete From pur.Devolutions
GO
Set Identity_Insert pur.Devolutions On
Insert Into pur.Devolutions
	(DocID,StockID,DocPto,DocNum,DocDate,SupplierID,EventTypeID,LogAgentID,
		SignDispatchNotes,DeliveryPayment,Priority,NotDispatch,ColdType,
		LargeVolumes,FixCarrier,CarrierID,PackID,ShipID,Note,State,
		SttCauseID,SttNote,UpdUser,UpdDate,CreUser,CreDate)
	Select DocID=a.DocNo,a.StockID,DocPto=0,DocNum=0,a.DocDate,a.SupplierID,
		EventTypeID=b.EventCode,a.LogAgentID,SignDispatchNotes=0,DeliveryPayment=0,
		Priority=3,NotDispatch=0,ColdType=1,LargeVolume=0,
		FixCarrier=0,CarrierID=a.SCarrierID,PackID=a.SPackID,a.ShipID,
		a.Note,a.State,SttCauseID=a.AnnCauseID,SttNote=a.AnnNote,
		UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end,
		UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
		CreUser=a.UpdUser,
		CreDate=case when a.DocDate<a.UpdDate then a.DocDate else a.UpdDate end
		From WS02.ERPBosch.Purchasing.Devolutions a
		Left Outer Join WS02.MTSBosch.Trace.vEvents b On a.EventID=b.EventID
Set Identity_Insert pur.Devolutions Off
GO

Insert Into pur.DevolutionsDetail
	(DocID,ProductID,BatchID,SerialID,Quantity,OrdID)
	Select DocID=b.DocNo,a.ProductID,a.BatchID,SerialID=a.ItemID,
		Quantity=a.Quantity,a.OrdID
		From WS02.ERPBosch.Purchasing.DevOrdCancel a
		Left Outer Join WS02.ERPBosch.Purchasing.Devolutions b On a.DocID=b.DocID
	Union
	Select DocID=b.DocNo,a.ProductID,a.BatchID,SerialID=a.ItemID,
		Quantity=a.QtyDev,OrdID=0
		From WS02.ERPBosch.Purchasing.DevolutionDetails a
		Left Outer Join WS02.ERPBosch.Purchasing.Devolutions b On a.DocID=b.DocID
		Left Outer Join WS02.ERPBosch.Purchasing.DevOrdCancel c On a.DocID=c.DocID
			and a.ProductID=c.ProductID and a.BatchID=c.BatchID
			and a.ItemID=c.ItemID
		Where c.DocID is null
GO