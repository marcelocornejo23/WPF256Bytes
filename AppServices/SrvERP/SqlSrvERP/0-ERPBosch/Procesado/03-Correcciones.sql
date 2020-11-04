Update [ERPBosch].[Purchasing].[ReceivingDetails]
	Set ConDate=printdate,conuser=printuser,control=1
	From [ERPBosch].[Purchasing].[ReceivingDetails]
	Where Control=0 and Printed=1
GO
Update [ERPBosch].[Products].[ProdItems]
	Set Active=0
	From [ERPBosch].[Products].[ProdItems]
	Where ItemID in (100458610,100458611,100458612,100458613,100571420,100571436,100458574,100571416,100571423,100335984,
		100335985,100335981,100335983,100335986,100571427,100571429,100571430,100458616,100458570,100458571,100458572,
		100458573,100458575,100458614,100458615,100458617,100458618,100458619,100571417,100571418,100571419,100571421,
		100571422,100571424,100571425,100571426,100571428,100571431,100571432,100571433,100571434,100571435,100571437,100434463)
		and Active=1
GO

Insert Into ERPBosch.Products.StockItems
	(StockID,ItemID,Doc,DocID,UpdDate,SDepID,InfAnmat)
	Select a.StockID,b.ItemID,Doc='RV',a.DocID,a.UpdDate,SDepID=3,
		InfAnmat=case when e.itemid is null then 0 else 1 end
		From ERPBosch.Sales.Remits a
		Left Outer Join ERPBosch.Sales.RemitDetails b On a.docid=b.DocID
		Left Outer Join ERPBosch.Products.StockItems c On c.Doc='RV'
			and b.DocID=c.DocID and b.ItemID=c.ItemID
		Left Outer Join ERPBosch.Products.ProdItems d On b.ItemID=d.ItemID
		Left Outer Join MTSBosch.Trace.AnmatTransc e On e.Doc='RV'
			and b.DocID=e.DocID and b.ItemID=e.ItemID 
			and e.TransNo>0 and e.ErrMsg=''
		Where a.State<>'A' and b.ItemID>0 and c.ItemID is null
GO

Insert Into ERPBosch.Products.StockItems
	(StockID,ItemID,Doc,DocID,UpdDate,SDepID,InfAnmat)
	Select a.StockID,b.ItemID,Doc='FV',a.DocID,a.UpdDate,SDepID=3,
		InfAnmat=case when e.itemid is null then 0 else 1 end
		From ERPBosch.Sales.Invoices a
		Left Outer Join ERPBosch.Sales.InvoiceDetails b On a.docid=b.DocID
		Left Outer Join ERPBosch.Products.StockItems c On c.Doc='FV'
			and b.DocID=c.DocID and b.ItemID=c.ItemID
		Left Outer Join ERPBosch.Products.ProdItems d On b.ItemID=d.ItemID
		Left Outer Join MTSBosch.Trace.AnmatTransc e On e.Doc='FV'
			and b.DocID=e.DocID and b.ItemID=e.ItemID 
			and e.TransNo>0 and e.ErrMsg=''
		Where a.doc='FC' and a.DocType<3  and a.State<>'A' 
			and b.ItemID>0 and c.ItemID is null
GO

Update ERPBosch.Products.proditems
	Set Active=0
	From ERPBosch.Products.proditems
	Where ItemID in (100502324,100502418,100502414,100502353,100502399,100502403,100502356,100502419)
		and Active=1
GO
Update Erpbosch.sales.InvoiceDetails 
	Set RemID=0
	From erpbosch.sales.InvoiceDetails 
	Where docid=94 and itemid=100010703
GO
