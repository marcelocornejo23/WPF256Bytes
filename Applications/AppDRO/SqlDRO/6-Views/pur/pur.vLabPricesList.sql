Create Or Alter View [pur].[vLabPriceList]
As
Select a.LListID,a.Name,a.Active,a.Enabled,a.ProcFile,a.Formula,a.Note,
	a.UpdUser,a.UpdDate,a.CreUser,a.CreDate,
	a.LaboratoryID,LaboratoryName=ISNULL(b.Name,''),
	a.LTypeID,LTypeName=ISNULL(c.Name,''),
	a.PListID,PListName=isnull(d.Name,'')
	From [pur].[LabPriceList] a
	Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
	Left Outer Join [pur].[LabListTypes] c On a.LTypeID=c.LTypeID
	Left Outer Join [pur].[PricesList] d On a.PListID=d.PListID
GO

Create Or Alter View [pur].[vLabPricesList]
As
Select a.*,
	LastRecord=case when row_number() over (partition by a.LaboratoryID,d.LTypeID
		order by a.laboratoryid,d.ltypeid,a.docdate desc)=1 then 1 else 0 end,
	LaboratoryName=ISNULL(b.Name,''),
	PTypeName=ISNULL(c.Name,''),
	LListName=ISNULL(d.Name,''),
	PListName=isnull(e.Name,''),
	LTypeName=ISNULL(f.Name,'')
	From [pur].[LabPricesList] a
	Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
	Left Outer Join [pro].[ProductTypes] c On a.PTypeID=c.PTypeID
	Left Outer Join [pur].[LabPriceList] d On a.LListID=d.LListID
	Left Outer Join [pur].[PricesList] e On a.PListID=e.PListID
	Left Outer Join [pur].[LabListTypes] f On d.LTypeID=f.LTypeID
GO


Create Or Alter View [pur].[vLabPricesListProducts]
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
	From [pur].[LabPricesListProducts] a
	Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
GO

