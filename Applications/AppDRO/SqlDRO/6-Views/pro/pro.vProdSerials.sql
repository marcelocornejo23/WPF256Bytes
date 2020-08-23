IF EXISTS(SELECT 1 from sys.views where name='vProdSerials' and type='v')
	DROP VIEW [pro].[vProdSerials]
GO

Create View [pro].[vProdSerials]
As
Select a.SerialID,a.Active,a.Enabled,a.PackID,a.ProductID,
	ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
	a.BatchID,BatchName=isnull(c.Batch,''),c.VtoDate,
	a.SerieLength,BatchLength=len(Rtrim(c.Batch)),
	a.StockID,StockName=d.Name,a.WarehID,WarehName=e.Name,
	a.TraceCode,a.LabelCode,a.SNTInf,a.Labelled,a.Doc,a.IngID,
	c.Gtin,c.Troquel,c.BarCode,a.UnitItem,
	a.CreUser,a.CreDate,a.UpdUser,a.UpdDate,
	LaboratoryName=ISNULL(f.Name,''),DrugName=ISNULL(g.Name,'')
	From [pro].[ProdSerials] a
	Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
	Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
	Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
	Left Outer Join [sto].[Warehouses] e On a.WarehID=e.WarehID
	Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
	Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
GO

IF EXISTS(SELECT 1 from sys.views where name='vProdSeries' and type='v')
	DROP VIEW [pro].[vProdSeries]
GO

Create View [pro].[vProdSeries]
As
Select a.SerialID,a.SerieLength,a.UnitItem,a.ProductID,
	ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
	a.BatchID,BatchName=isnull(c.Batch,''),c.VtoDate,
	BatchLength=len(Rtrim(c.Batch)),c.Gtin,c.BarCode,
	a.TraceCode,a.LabelCode,a.SNTInf,a.Labelled,
	a.Active,a.Enabled
	From [pro].[ProdSerials] a
	Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
	Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
GO