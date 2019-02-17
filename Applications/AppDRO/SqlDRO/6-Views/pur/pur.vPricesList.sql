IF EXISTS(SELECT 1 from sys.views where name='vPriceList' and type='v')
	DROP VIEW [pur].[vPriceList]
GO

Create View [pur].[vPriceList]
As
Select a.PListID,a.Name,a.Active,a.Enabled,a.ProcFile,a.Formula,
	a.UpdUser,a.UpdDate,a.CreUser,a.CreDate,
	a.LaboratoryID,LaboratoryName=ISNULL(b.Name,''),
	a.LTypeID,LTypeName=ISNULL(c.Name,''),
	a.CostID,CostName=isnull(d.Name,'')
	From [pur].[PriceList] a
	Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
	Left Outer Join [pur].[ListTypes] c On a.LTypeID=c.LTypeID
	Left Outer Join [pur].[Costs] d On a.CostID=d.CostID
GO

IF EXISTS(SELECT 1 from sys.views where name='vPricesList' and type='v')
	DROP VIEW [pur].[vPricesList]
GO

Create View [pur].[vPricesList]
As
Select a.*,LaboratoryName=ISNULL(b.Name,''),
	PTypeName=ISNULL(c.Name,''),
	PListName=ISNULL(d.Name,''),
	CostName=isnull(e.Name,'')
	From [pur].[PricesList] a
	Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
	Left Outer Join [pro].[ProductTypes] c On a.PTypeID=c.PTypeID
	Left Outer Join [pur].[PriceList] d On a.PListID=d.PListID
	Left Outer Join [pur].[Costs] e On a.CostID=e.CostID
GO

IF EXISTS(SELECT 1 from sys.views where name='vPricesListProducts' and type='v')
	DROP VIEW [pur].[vPricesListProducts]
GO

Create View [pur].[vPricesListProducts]
As
Select a.DocID,a.ProductID,a.LabProdID,a.AlfaBetaID,
	ProductName=ISNULL(b.Name,''),Detail=ISNULL(b.Detail,''),
	a.LabCode,a.DisCode,a.BarCode,a.Troquel,a.Gtin,
	a.Certificate,a.LabProduct,a.LabDetail,a.UnitPack,
	a.PriceDroSI,a.PriceDroCI,a.PricePubSI,a.PricePubCI,
	a.PricePurSI,a.PricePurCI,a.PriceUniSI,a.PriceUniCI,
	a.PriceUnlSI,a.PriceUnlCI,
	a.Iva,a.ImpInt,a.Note,
	a.Discontinued,a.TempLack,a.IvaExento,
	a.DatAdic,a.DatVar1,a.DatVar2,
	a.PPriceLis,a.PDisc1,a.PDisc2,a.PDisc3,a.PDisc4,
	a.PQtyIng,a.PQtyPay,a.PPriceFix,
	a.LPriceLis,a.LDisc1,a.LDisc2,a.LDisc3,a.LDisc4,
	a.LQtyIng,a.LQtyPay,a.LPriceFix,a.UpdPrice
	From [pur].[PricesListProducts] a
	Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
GO

