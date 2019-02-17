Declare @WareHIDS tinyint=3 -- SERIALIZACION
Declare @WareHIDD tinyint=7 -- DISTRIBUCION
Declare @DateTop char(8)='20170301'
Delete From pur.Receivings
Set Identity_Insert pur.Receivings On
Insert Into pur.Receivings
	(DocID,RemLet,RemPto,RemNum,InvLet,InvPto,InvNum,StockID,InvTypeID,
		FacTypeID,DocDate,SupplierID,SuppPayID,LaboratoryID,
		Priority,CarrierID,LogAgentID,EventTypeID,DocCauseID,Note,StdID,
		StdCauseID,StdNote,UpdUser,UpdDate,CreUser,CreDate)
	Select a.DocNo,RemLet='R',a.RemSucNo,a.RemNo,a.InvL,a.InvSucNo,a.InvNo,
		a.StockID,InvTypeID=1,FacTypeID=1,a.DocDate,a.SupplierID,a.SuppInvID,
		LaboratoryID=0,Priority=3,CarrierID=0,a.LogAgentID,EventTypeID=2,
		DocCauseID=0,a.Note,StdID=a.State,SdtCauseID=a.AnnCauseID,SdtNote=a.AnnNote,
		UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end,
		UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
		CreUser=a.UpdUser,
		CreDate=case when a.DocDate<a.UpdDate then a.DocDate else a.UpdDate end
		From WS02.ERPBosch.Purchasing.Receivings a
		Where a.DocID In (select z.docid
							from (Select a.DocID,c.LaboratoryID
										From WS02.ERPBosch.Purchasing.Receivings a
										Left Outer Join WS02.ERPBosch.Purchasing.ReceivingDetails b On a.DocID=b.DocID
										Left Outer Join WS02.ERPBosch.Products.Products c On b.ProductID=c.ProductID
										Group By a.DocID,c.LaboratoryID
								) z
					group by z.docid 
					having count(z.docid)>1)
	Union
	Select a.DocNo,RemLet='R',a.RemSucNo,a.RemNo,a.InvL,a.InvSucNo,a.InvNo,
		a.StockID,InvTypeID=1,FacTypeID=1,a.DocDate,a.SupplierID,a.SuppInvID,
		c.LaboratoryID,Priority=3,CarrierID=0,a.LogAgentID,EventTypeID=2,
		DocCauseID=0,a.Note,StdID=a.State,SdtCauseID=a.AnnCauseID,SdtNote=a.AnnNote,
		UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end,
		UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
		CreUser=a.UpdUser,
		CreDate=case when a.DocDate<a.UpdDate then a.DocDate else a.UpdDate end
		From WS02.ERPBosch.Purchasing.Receivings a
		Left Outer Join WS02.ERPBosch.Purchasing.ReceivingDetails b On a.DocID=b.DocID
		Left Outer Join WS02.ERPBosch.Products.Products c On b.ProductID=c.ProductID
		Where a.DocID not In (select z.docid
							from (Select a.DocID,c.LaboratoryID
										From WS02.ERPBosch.Purchasing.Receivings a
										Left Outer Join WS02.ERPBosch.Purchasing.ReceivingDetails b On a.DocID=b.DocID
										Left Outer Join WS02.ERPBosch.Products.Products c On b.ProductID=c.ProductID
										Group By a.DocID,c.LaboratoryID
								) z
					group by z.docid 
					having count(z.docid)>1)
		Group By a.DocNo,a.RemSucNo,a.RemNo,a.InvL,a.InvSucNo,a.InvNo,
			a.StockID,a.DocDate,a.SupplierID,a.SuppInvID,
			c.LaboratoryID,a.LogAgentID,a.EventID,
			a.Note,a.State,a.AnnCauseID,a.AnnNote,a.AnnUser,a.AnnDate,
			a.AppUser,a.AppDate,a.UpdDate,a.UpdUser,a.UpdDate,a.UpdUser
Set Identity_Insert pur.Receivings Off
Insert Into pur.ReceivingsDetail
	(DocID,ProductID,BatchID,WareHID,Item,QtyRem,QtyIng,SNTInf,Serialized)
	Select a.DocNo,b.ProductID,b.BatchID,
		WareHID=case when c.ProductID is not null then 3 
			when a.upddate<@DateTop then 7 
			when z.Serialized=0 then 7 else 3 end,
		Item=0,b.QtyRem,b.QtyIng,
		SNTInf=case when c.ProductID is not null then 1 
			when a.upddate<@DateTop then 0 else z.SNTInf end,
		Serialized=case when c.ProductID is not null then 1 
			when a.upddate<@DateTop then 0 else z.Serialized end
		From WS02.ERPBosch.Purchasing.Receivings a
		Left Outer Join WS02.ERPBosch.Purchasing.ReceivingDetails b On a.DocID=b.DocID
		Left Outer Join WS02.ERPBosch.Products.vStockItems c On c.Doc='IC'
			and a.DocID=c.DocID and b.ProductID=c.ProductID and b.BatchID=c.BatchID
		Left Outer Join pro.Products z On b.ProductID=z.ProductID
		Group By a.DocNo,b.ProductID,b.BatchID,b.QtyRem,b.QtyIng,
			c.ProductID,z.SNTInf,z.Serialized,a.upddate
GO

Update pur.ReceivingsDetail
	Set ConUser=z.ConUser,ConDate=z.ConDate,Controlled=1,Retained=z.Retained
	From pur.ReceivingsDetail y,
	(Select DocID=b.DocNo,a.ProductID,a.BatchID,Retained=a.ConRet,
		a.ConUser,ConDate=SUBSTRING(CONVERT(varchar,a.ConDate,121),1,17)+'00.000'
		From WS02.ERPBosch.Purchasing.ReceivingDetails a
		Left Outer Join WS02.ERPBosch.Purchasing.Receivings b On a.DocID=b.DocID
		Where Control=1) z
	Where y.DocID=z.DocID and y.ProductID=z.ProductID
		and y.BatchID=z.BatchID
GO

Insert Into pur.FacTypeSupp
	(SupplierID,FacTypeID,Active)
	Select a.SupplierID,a.FacTypeID,1
		From pur.Receivings a
		Left Outer Join pur.FacTypeSupp b On a.SupplierID=b.SupplierID
			and a.FacTypeID=b.FacTypeID
		Where b.SupplierID is null
		Group By a.SupplierID,a.FacTypeID
GO