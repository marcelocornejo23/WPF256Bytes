Declare @OrdID int=15281,@RemPto int=2,@RemNum int=15631
Declare @SPackID int=14079,@NewJobID int=78913,@NewOrdID int
Update ERPBosch.Sales.Orders Set State='X'
	From ERPBosch.Sales.Orders Where DocID=@OrdID
Update ERPBosch.Sales.OrderDetails 
	Set QtyInv=QtyOrd
	From ERPBosch.Sales.OrderDetails Where DocID=@OrdID
Insert Into ERPBosch.Sales.JobOrders 
	(CustomerID,InvType,ResID,ResUser,ResDate,ShipType,ShipEntityID,ShipAddress,
		ShipCityID,ShipRouID,SCarrierID,DCarrierid,RemConf,Priority,ConReem,RetCust,
		PreUser,PreDate,PrcUser,PrcDate,UpdUser,UpdDate,SPackID,DPackID,ShipID,PrnID,
		PrnUser,PrnDate,ProUser,ProDate,PreType,LogAgentID,ColType,ShipNote)
	Select a.CustomerID,a.InvType,ResID,ResUser,ResDate,ShipType,ShipEntityID,a.ShipAddress,
		a.ShipCityID,a.ShipRouID,a.SCarrierID,DCarrierid,RemConf,Priority,ConReem,RetCust,
		b.UpdUser,b.UpdDate,b.UpdUser,b.UpdDate,b.UpdUser,b.UpdDate,SPackID,DPackID,ShipID,PrnID,
		PrnUser,PrnDate,ProUser,ProDate,PreType,a.LogAgentID,ColType,ShipNote
		From ERPBosch.Sales.JobOrders a
		Left Outer Join ERPBosch.Sales.Remits b On b.SucNo=@RemPto and b.DocNo=@RemNum
		Where a.JobID=(Select JobID From ERPBosch.Sales.Orders Where DocID=@OrdID)
Set @NewJobID=(Select Scope_Identity())
Insert Into ERPBosch.Sales.Orders 
	(JobID,Note,CustomerID,CustInvID,CustPayID,StockID,InvTypeID,InvType,DocType,POrder,
		DesID,Priority,PayTypeID,DaysExp,SalesPersonID,PerSale,PerPaid,ShipDate,ShipAddress,
		ShipCityID,ShipRouID,RemCop,InvCop,PFinal,State,AppUser,AppDate,ResUser,ResDate,
		AnnUser,AnnDate,UpdUser,UpdDate,RemConf,DtoFinc,ResID,SCarrierID,DCarrierID,AppType,
		Units,RetCust,ConReem,ShipType,ShipEntityID,FileName,DelDate,Glass,ResParc,ResFalt,
		InvParc,SelExpD,PreType,ColType,InvDate,DelRetID,ProUser,ProDate,EndDate,LogAgentID,
		PrepMan,ResType,EventID,FacParc,FacParID,FacType,AnnCauseID,AnnNote,ShipNote,CreUser,
		CreDate,RetUser,RetDate,RetCauseID,RetNote)
	Select @NewJobID,Note='FROM ERP PEDIDO ORIGINAL 15281 QUE FUE FACTURADO EN LOS REMITOS 15267 Y 15631',
		CustomerID,CustInvID,CustPayID,StockID,InvTypeID,InvType,DocType,POrder,
		DesID,Priority,PayTypeID,DaysExp,SalesPersonID,PerSale,PerPaid,ShipDate,ShipAddress,
		ShipCityID,ShipRouID,RemCop,InvCop,PFinal,State,AppUser,AppDate,ResUser,ResDate,
		AnnUser,AnnDate,UpdUser,UpdDate,RemConf,DtoFinc,ResID,SCarrierID,DCarrierID,AppType,
		Units,RetCust,ConReem,ShipType,ShipEntityID,FileName,DelDate,Glass,ResParc,ResFalt,
		InvParc,SelExpD,PreType,ColType,InvDate,DelRetID,ProUser,ProDate,EndDate,LogAgentID,
		PrepMan,ResType,EventID,FacParc,FacParID,FacType,AnnCauseID,AnnNote,ShipNote,CreUser,
		CreDate,RetUser,RetDate,RetCauseID,RetNote
		From ERPBosch.Sales.Orders Where DocID=@OrdID
Set @NewOrdID=(Select Scope_Identity())
Insert Into ERPBosch.Sales.OrderDetails
	(DocID,LinNo,ProductID,QtyOrd,QtyInv,QtyRes,QtyCus,MemberID,Units,QtyPro,SetPrice,UnitPrice,Disc1,Disc2,ACost,LCost)
	Select @NewOrdID,LinNo,ProductID,QtyOrd,QtyInv,QtyRes,QtyCus,MemberID,Units,QtyPro,SetPrice,UnitPrice,Disc1,Disc2,ACost,LCost
		From ERPBosch.Sales.OrderDetails Where DocID=@OrdID
Update ERPBosch.Sales.Remits Set JobID=@NewJobID 
	From ERPBosch.Sales.Remits Where SucNo=@RemPto and DocNo=@RemNum
Update ERPBosch.Sales.RemitDetails Set OrdID=@NewOrdID
	From ERPBosch.Sales.RemitDetails Where DocID=
	(Select DocID From ERPBosch.Sales.Remits Where SucNo=@RemPto and DocNo=@RemNum)
Insert Into ERPBosch.Logistics.ShipPackagingDet
	(ShipTypeID,SPackID,JobID) Values (1,@SPackID,@NewJobID)
GO


	