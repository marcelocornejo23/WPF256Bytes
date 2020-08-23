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
GO
