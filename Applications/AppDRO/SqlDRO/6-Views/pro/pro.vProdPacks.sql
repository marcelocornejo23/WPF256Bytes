Create Or Alter View [pro].[vProdPacks]
As
	Select a.PackID,a.Active,a.Enabled,a.ProductID,
		ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
		a.CreUser,a.CreDate,a.UpdUser,a.UpdDate,
		a.Cancel,a.LabelCode,a.BatchID,
		BatchName=isnull(c.Batch,''),BarCode=isnull(c.BarCode,''),
		c.VtoDate,a.UnitPack,
		a.StockID,StockName=isnull(d.Name,''),
		a.WarehID,WarehName=isnull(e.Name,''),
		LaboratoryID=isnull(b.LaboratoryID,0),LaboratoryName=isnull(f.Name,''),
		CTempID=isnull(b.CTempID,0),CTempName=isnull(g.Name,''),
		CTempNote=isnull(b.CTempNote,''),
		HTypeID=isnull(b.HTypeID,0),
		CTypeID=isnull(b.CTypeID,0),
		STypeID=isnull(b.STypeID,0)
		From [pro].[ProdPacks] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
		Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
		Left Outer Join [sto].[Warehouses] e On a.WarehID=e.WarehID
		Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
		Left Outer Join [pro].[ConservationTemps] g On b.CTempID=g.CTempID
GO

Create Or Alter View [pro].[vProdPackSerials]
As
	Select a.PackID,c.LabelCode
		From [pro].[ProdPacks] a
		Left Outer Join [pro].[ProdPackSerials] b On a.PackID=b.PackID
		Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
		Group By a.PackID,c.LabelCode
GO
