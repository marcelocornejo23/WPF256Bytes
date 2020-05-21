Delete From sal.WorkOrders
Set Identity_Insert sal.WorkOrders On
Insert Into sal.WorkOrders
	(WorkID,CustomerID,InvTypeID,FacTypeID,StockID,LogAgentID,PrepType,PreUser,PreDate,
		Fragile,SignDispatchNotes,DeliveryPayment,Priority,NotDispatch,ColdType,LargeVolumes,
		FixCarrier,CarrierID,PackID,ResID,ResUser,ResDate,PrnID,PrnUser,PrnDate,
		UpdUser,UpdDate,CreUser,CreDate)
	Select JobID,CustomerID,InvTypeID=invtype,FacTypeID=InvType,StockID=1,LogAgentID,
		pretype,preuser,predate,Fragile=0,SignDispatchNotes=0,DeliveryPayment=ConReem,
		Priority,NotDispatch=0,ColType,LargeVolume=0,FixCarrier=0,SCarrierID,SPackID,
		ResID,ResUser,ResDate,PrnID,PrnUser,PrnDate,UpdUser,UpdDate,PreUser,PreDate
	From WS02.ERPBOSCH.Sales.JobOrders
Set Identity_Insert sal.WorkOrders Off
GO