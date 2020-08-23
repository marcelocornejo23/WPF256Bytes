Delete From sal.Invoices
GO
Set Identity_Insert sal.Invoices On
Insert Into sal.Invoices
	(DocID,InvTypeID,FacTypeID,DocTypeID,DocLet,DocPto,DocNum,Trans,
		DocDate,DueDate,CustomerID,CustPayID,PayTypeID,WorkID,StockID,
		LogAgentID,EventTypeID,Amount,AmountGrav,AmountNGra,IvaTasas,
		AmountPIva,AmountPIbr,AmountPMun,AmountIInt,AmountOTri,
		AmountIFac,Discount1,Discount2,DiscFinc,Cai,CaiExp,State,
		SttCauseID,SttNote,Note,Copies,SignDispatchNotes,
		CarUser,CarDate,UpdUser,UpdDate,CreUser,CreDate)
	Select a.DocID,InvTypeID=1,FacTypeID=1,DocTypeID=a.DocType,
		DocLet=a.DocL,DocPto=a.SucNo,DocNum=a.DocNo,a.Trans,
		a.DocDate,DueDate=a.DocVto,a.CustomerID,a.CustPayID,a.PayTypeID,
		WorkID=a.JobID,a.StockID,a.LogAgentID,EventTypeID=1,
		a.Amount,a.AmountGrav,AmountNGra=0,IvaTasas=0,AmountPIva=0,
		AmountPIbr=0,AmountPMun=0,AmountIInt=0,AmountOTri=0,
		AmountIFac=0,Discount1=0,Discount2=0,DiscFinc=0,
		a.Cai,a.CaiExp,a.State,
		SttCauseID=a.AnnCauseID,SttNote=a.AnnNote,a.Note,Copies=a.InvCop,
		SignDispatchNotes=0,
		CarUser=a.PhaUser,CarDate=a.PhaDate,
		UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end,
		UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
		CreUser=a.UpdUser,
		CreDate=case when a.DocDate<a.UpdDate then a.DocDate else a.UpdDate end
		From WS02.ERPBosch.Sales.Invoices a
		Where a.DocID In (Select DocID From WS02.ERPBosch.Products.StockItems
			Where Doc='FV')
Set Identity_Insert sal.Invoices Off
GO

Insert Into sal.InvoicesDetail
	(DocID,OrdID,DisID,ProductID,BatchID,SerialID,WarehID,
		Quantity,UnitPrice,Disc1,Disc2,AverageCost,LastCost)
	Select a.DocID,a.OrdID,a.DisID,a.ProductID,a.BatchID,
		SerialID=a.ItemID,WarehID=7,
		a.Quantity,a.UnitPrice,a.Disc1,a.Disc2,a.AverageCost,a.LastCost
		From WS02.ERPBosch.Sales.InvoiceDetails a
		Where a.DocID In (Select DocID From WS02.ERPBosch.Products.StockItems
			Where Doc='FV')
GO