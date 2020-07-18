-- VER INVTYPE=255 SON TODAS ORDENES DE TRABAJO QUE NO ESTAN RELACIONADAS CON PEDIDOS

--Select *
--From sal.WorkOrders

--Select *
--From WS02.ERPBOSCH.SALES.jobORDERS

Delete From sal.WorkOrders
GO
Set Identity_Insert sal.WorkOrders On
Insert Into sal.WorkOrders
	(WorkID,CustomerID,InvTypeID,FacTypeID,LogAgentID,PrepType,Fragile,
		ShipTypeID,SignDispatchNotes,DeliveryPayment,Priority,NotDispatch,
		ColdType,LargeVolumes,FixCarrier,CarrierID,PackID,ShipID,ShipDate,
		ResID,ResUser,ResDate,PrnID,PrnUser,PrnDate,PreUser,PreDate,
		UpdUser,UpdDate,CreUser,CreDate)
	Select WorkID=a.jobid,a.CustomerID,InvTypeID=a.invtype,FacTypeID=a.InvType,
		a.LogAgentID,PrepType=a.pretype,Fragile=0,
		ShipTypeID=a.shiptype,SignDispatchNotes=a.remconf,DeliveryPayment=a.conreem,a.Priority,NotDispatch=0,
		ColdType=coltype,LargeVolume=0,FixCarrier=0,CarrierID=a.scarrierid,PackID=a.spackid,a.ShipID,ShipDate=b.upddate,
		a.ResID,a.ResUser,a.ResDate,a.PrnID,a.PrnUser,a.PrnDate,a.PreUser,a.PreDate,
		a.UpdUser,a.UpdDate,CreUser=a.resuser,CreDate=a.resdate
		From WS02.ERPBOSCH.SALES.jobORDERS a
		left outer join ws02.erpbosch.logistics.shipments b on a.shipid=b.shipid
		where a.jobid in (select jobid From WS02.ERPBOSCH.SALES.ORDERS)
Set Identity_Insert sal.WorkOrders Off
GO