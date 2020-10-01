Update [ERPBosch].[Sales].[Devolutions] 
	Set UpdDate='20120521 05:35:31.440'
	From [ERPBosch].[Sales].[Devolutions] 
	Where DocID=4
Update [ERPBosch].[Sales].[DevolutionDetails]
	Set QtyDev=1
	From [ERPBosch].[Sales].[DevolutionDetails]
	Where ItemID>0 and
		QtyDev+QtyCli+QtyMan+QtySeg+QtyDes+QtyVal+QtyPsc=0
Update [ERPBosch].[Sales].[InvoiceDetails]
	Set RemID=6
	From [ERPBosch].[Sales].[InvoiceDetails]
	Where DocID=94 and ItemID=100010703
GO

Delete From ERPBosch.Products.StockBatchs
Where Doc='TP'
Update ERPBosch.Products.StockBatchs
	Set ProductID=39616
	From ERPBosch.Products.StockBatchs
	Where ProductID=54285 and BatchID=11431
Update ERPBosch.Products.ProdItems
	Set ProductID=39616
	From ERPBosch.Products.ProdItems
	Where ProductID=54285 and BatchID=11431
Update ERPBosch.Sales.RemitDetails
	Set ProductID=39616
	From ERPBosch.Sales.RemitDetails
	Where ProductID=54285 and BatchID=11431
Update MTSBosch.Trace.AnmatTransc
	Set ProductID=39616
	From MTSBosch.Trace.AnmatTransc
	Where ProductID=54285 and BatchID=11431
Update [ERPBosch].[Sales].[OrderDetails] 
	Set ProductID=39616
	From [ERPBosch].[Sales].[OrderDetails]
	Where DocID In (38512,38641,38737,39275,39569,39694,39872,40088,40234)
		and ProductID=54285
GO

Update [ERPBosch].[Products].[Products]
	Set PShapeID=0
	From [ERPBosch].[Products].[Products]
	Where PShapeID=9999
GO
