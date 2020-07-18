--Select *
--From sal.Orders

--Select *
--From WS02.ERPBOSCH.SALES.ORDERS

Delete From sal.Orders
GO
Set Identity_Insert sal.Orders On
Insert Into sal.Orders
	(DocID,InvTypeID,FacTypeID,DocTypeID,CustomerID,CustInvID,CustPayID,LogAgentID,Note,
		PurchaseOrder,DeliveryPayment,DesID,PayTypeID,DaysExp,Priority,ColdType,CarrierID,
		PrepType,PrepMan,ResID,WorkID,UpdDate,UpdUser,CreDate,CreUser,StdID,StdCauseID,StdNote)
	Select
		DocID,InvTypeID=invtype,FacTypeID=Invtypeid,DocTypeID=doctype,CustomerID,CustInvID,CustPayID,LogAgentID,Note,
		PurchaseOrder=POrder,DeliveryPayment=conreem,DesID,PayTypeID,DaysExp,Priority,ColdType=coltype,CarrierID=scarrierid,
		PrepType=pretype,PrepMan,ResID,WorkID=jobid,UpdDate,UpdUser,CreDate,CreUser,
		StdID=state,StdCauseID=anncauseid,StdNote=annnote
		From WS02.ERPBOSCH.SALES.ORDERS
Set Identity_Insert sal.Orders Off
GO


--Select *
--From sal.OrdersDetail
--Select *
--From WS02.ERPBOSCH.SALES.ORDERdetailS

Insert Into sal.OrdersDetail
	(DocID,ProductID,ExpDate,Item,QtyOrd,QtyRes,QtyPro,QtyInv,FixPrice,UnitPrice,Disc1,Disc2,AverageCost,LastCost)
	Select DocID,ProductID,ExpDate,Item=linno,QtyOrd,QtyRes,QtyPro,QtyInv,FixPrice=setprice,UnitPrice,Disc1,Disc2,AverageCost=acost,LastCost=lcost
		From WS02.ERPBOSCH.SALES.ORDERdetailS
		WHERE DOCID IN (SELECT docid from sal.Orders)
GO
