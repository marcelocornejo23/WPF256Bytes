Create Or Alter View [pro].[vProdSerials]
As
Select a.SerialID,a.Active,a.Enabled,a.PackID,a.ProductID,
	ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
	a.BatchID,BatchName=isnull(c.Batch,''),c.VtoDate,
	a.SerieLength,BatchLength=len(Rtrim(c.Batch)),
	a.StockID,StockName=d.Name,a.WarehID,WarehName=e.Name,
	a.TraceCode,a.LabelCode,a.SNTInf,a.Labelled,a.Doc,a.IngID,
	c.Gtin,c.Troquel,c.BarCode,a.UnitItem,b.UnitPack,
	a.CreUser,a.CreDate,a.UpdUser,a.UpdDate,
	LaboratoryName=ISNULL(f.Name,''),DrugName=ISNULL(g.Name,''),
	CTempID=isnull(b.CTempID,0),CTempName=isnull(h.Name,''),
	CTempNote=isnull(b.CTempNote,''),
	HTypeID=isnull(b.HTypeID,0),
	CTypeID=isnull(b.CTypeID,0),
	STypeID=isnull(b.STypeID,0)	
	From [pro].[ProdSerials] a
	Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
	Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
	Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
	Left Outer Join [sto].[Warehouses] e On a.WarehID=e.WarehID
	Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
	Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
	Left Outer Join [pro].[ConservationTemps] h On b.CTempID=h.CTempID
GO

Create Or Alter View [pro].[vProdSeries]
As
Select a.SerialID,a.SerieLength,a.UnitItem,a.ProductID,
	ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
	a.BatchID,BatchName=isnull(c.Batch,''),c.VtoDate,
	BatchLength=len(Rtrim(c.Batch)),c.Gtin,c.BarCode,
	a.TraceCode,a.LabelCode,a.SNTInf,a.Labelled,
	a.Active,a.Enabled,NumeroSerial=case 
		when substring(tracecode,1,3)='414' then 
			substring(tracecode,4,13)+SUBSTRING(tracecode,19,7) 
		else SUBSTRING(TraceCode,19,20) end,
	LaboratoryID=isnull(b.LaboratoryID,0),LaboratoryName=isnull(f.Name,''),
	CTempID=isnull(b.CTempID,0),CTempName=isnull(g.Name,''),
	CTempNote=isnull(b.CTempNote,''),
	HTypeID=isnull(b.HTypeID,0),
	CTypeID=isnull(b.CTypeID,0),
	STypeID=isnull(b.STypeID,0)	
	From [pro].[ProdSerials] a
	Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
	Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
	Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
	Left Outer Join [pro].[ConservationTemps] g On b.CTempID=g.CTempID
GO

Create Or Alter View [pro].[vProdSeriall]
As
Select a.SerialID,a.TraceCode,a.LabelCode,a.PackID,a.UnitItem,
	a.SerieLength,BatchLength=len(isnull(b.Batch,''))
	From [pro].[ProdSerials] a
	Left Outer Join [pro].[Batchs] b On a.BatchID=b.BatchID
GO



