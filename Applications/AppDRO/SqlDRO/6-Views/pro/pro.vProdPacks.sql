IF EXISTS(SELECT 1 from sys.views where name='vProdPacks' and type='v')
	DROP VIEW [pro].[vProdPacks]
GO

Create View [pro].[vProdPacks]
As
	Select a.PackID,a.Active,a.Enabled,a.ProductID,
		ProductName=b.Name,b.Detail,a.Cancel,
		a.LabelCode,a.BatchID,
		BatchName=isnull(c.Batch,''),BarCode=isnull(c.BarCode,''),
		c.VtoDate,a.UnitPack,
		a.StockID,StockName=d.Name,
		a.WarehID,WarehName=e.Name
		From [pro].[ProdPacks] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
		Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
		Left Outer Join [sto].[Warehouses] e On a.WarehID=e.WarehID
GO