Delete From pur.Devolutions
Set Identity_Insert pur.Devolutions On
Insert Into pur.Devolutions
	(DocID,DocPto,DocNum,StockID,DocDate,SupplierID,EventID,LogAgentID,UpdDate,UpdUser,
		CreDate,CreUser,Priority,Note,CarrierID,ColdType,NotDispatch,LargeVolumes,
		FixCarrier,SttCauseID,SttNote,State,PackID)
	Select DocID,DocPto=0,DocNo,StockID,DocDate,SupplierID,EventID,LogAgentID,UpdDate,UpdUser,
		UpdDate,UpdUser,Priority=3,Note,SCarrierID,
		ColdType=case when cold=0 then 1 else 2 end,NotDispatch=0,LargeVolume=0,
		FixCarrier=0,CauseID,AnnNote,State,SPackID
	From WS02.ERPBOSCH.Purchasing.Devolutions
	Where spackid in (select packid from log.Packages where shiptypeid=2)
Set Identity_Insert pur.Devolutions Off
GO

Delete From log.DeliveryNotes
Set Identity_Insert log.DeliveryNotes On
Insert Into log.DeliveryNotes
	(DocID,Destination,AddressStreet,AddressNumber,AddressFloor,AddressNote,CityID,PostalCode,Note,
		State,SignDispatchNotes,DeliveryPayment,Priority,NotDispatch,ColdType,LargeVolumes,
		FixCarrier,CarrierID,PackID,SttCauseID,SttNote,UpdUser,UpdDate,CreUser,CreDate)
	Select DocID,EntityName,ShipAddress,AddressNumber='',AddressFloor=0,AddressNote='',ShipCityID,
		PostalCode='',ShipNote,State,SignDispathNotes=0,DeliveryPayment=0,Priority=3,
		NotDispatch=0,ColdType=1,LargeVolume=0,FixCarrier=0,SCarrierID,SPackID,AnnCauseID,AnnNote,
		UpdUser,UpdDate,UpdUser,UpdDate 
	From WS02.ERPBOSCH.Logistics.ShipVar
	Where spackid in (select packid from log.Packages where shiptypeid=5)
Set Identity_Insert log.DeliveryNotes Off
GO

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
	Where spackid in (select packid from log.Packages where shiptypeid=1)
Set Identity_Insert sal.WorkOrders Off
GO

Delete From sal.DispatchNotes
Set Identity_Insert sal.DispatchNotes On
Insert Into sal.DispatchNotes
	(DocID,InvTypeID,FacTypeID,DocTypeID,DocPto,DocNum,Trans,DocDate,
		CustomerID,CustInvID,CustPayID,PayTypeID,WorkID,EventID,LogAgentID,
		Cai,CaiExp,State,SttCauseID,SttNote,Copies,SignDispatchNotes,
		UpdUser,UpdDate,CreUser,CreDate)
	Select DocID,InvTypeID=invtype,FacTypeID=invtype,DocTypeID=doctype,
		DocPto=sucno,DocNum=docno,Trans,DocDate,CustomerID,CustInvID,CustPayID,PayTypeID,
		WorkID=jobid,EventID,LogAgentID,Cai,CaiExp,State,AnnCauseID,AnnNote,RemCop,
		SignDispatchNote=1,UpdUser,UpdDate,UpdUser,UpdDate
	From WS02.ERPBOSCH.Sales.Remits
	Where JobID in (select workid from sal.WorkOrders)
Set Identity_Insert sal.WorkOrders Off
GO
