Delete From sal.DispatchNotes
GO
Set Identity_Insert sal.DispatchNotes On
Insert Into sal.DispatchNotes
	(DocID,DocDate,InvTypeID,FacTypeID,DocTypeID,DocPto,DocNum,Trans,
		CustomerID,CustInvID,CustPayID,PayTypeID,WorkID,StockID,
		EventTypeID,LogAgentID,Cai,CaiExp,State,SttCauseID,SttNote,
		Note,Copies,SignDispatchNotes,
		CarUser,CarDate,UpdUser,UpdDate,CreUser,CreDate)
	Select a.DocID,a.DocDate,InvTypeID=1,FacTypeID=1,DocTypeID=a.DocType,
		DocPto=a.SucNo,DocNum=a.DocNo,a.Trans,a.CustomerID,
		a.CustInvID,a.CustPayID,a.PayTypeID,WorkID=a.JobID,a.StockID,
		EventTypeID=1,a.LogAgentID,a.Cai,a.CaiExp,a.State,
		SttCauseID=a.AnnCauseID,SttNote=a.AnnNote,a.Note,Copies=a.RemCop,
		SignDispatchNotes=0,
		CarUser=a.PhaUser,CarDate=a.PhaDate,
		UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end,
		UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
		CreUser=a.UpdUser,
		CreDate=case when a.DocDate<a.UpdDate then a.DocDate else a.UpdDate end
		From WS02.ERPBosch.Sales.Remits a
Set Identity_Insert sal.DispatchNotes Off
GO

Insert Into sal.DispatchNotesDetail
	(DocID,OrdID,ProductID,BatchID,SerialID,WarehID,
		Quantity,UnitPrice,Disc1,Disc2,AverageCost,LastCost)
	Select a.DocID,a.OrdID,a.ProductID,a.BatchID,SerialID=a.ItemID,WarehID=7,
		a.Quantity,a.UnitPrice,a.Disc1,a.Disc2,a.AverageCost,a.LastCost
		From WS02.ERPBosch.Sales.RemitDetails a
GO