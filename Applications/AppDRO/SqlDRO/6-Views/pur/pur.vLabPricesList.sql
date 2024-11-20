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

Create or Alter View [pur].[vLabPricesListColsDefs]
As
Select a.DocID,a.ColID,a.ColNro,a.Colord,a.LabName,a.Note,
	Field=b.Name
	From [pur].[LabPricesListColsDefs] a
	Left Outer Join [pur].[LabPriceListCols] b On a.ColID=b.ColID
GO

Create or Alter View [pur].[vLabPriceListColumns]
As
Select a.LListID,a.ColID,a.ColNro,a.ColOrd,a.Note,a.LabName,
	Field=b.Name
From [pur].[LabPriceListColumns] a
Left Outer Join [pur].[LabPriceListCols] b On a.ColID=b.ColID
GO

Create or Alter View [pur].[vLabPriceListValues]
As
Select a.DocID,a.DocDate,a.ListNum,a.LastRecord,a.StdID,
	a.LListID,a.LListName,a.LListNote,a.Formula,
	a.LaboratoryID,a.LaboratoryName,
	a.PTypeName,a.LTypeName,a.PListName,a.Note,
	a.Disc1,a.Disc2,a.Disc3,
	b.IvaTasa,b.DiscDrog,b.PerVarPrice,b.DayVarPrice,
	PricePubCI=case when l0.ColID is null then 0 else 1 end,
	PricePubSI=case when l1.ColID is null then 0 else 1 end,
	PriceDroCI=case when l2.ColID is null then 0 else 1 end,
	PriceDroSI=case when l3.ColID is null then 0 else 1 end,
	PricePurCI=case when l4.ColID is null then 0 else 1 end,
	PricePurSI=case when l5.ColID is null then 0 else 1 end,
	PriceUniCI=case when l6.ColID is null then 0 else 1 end,
	PriceUniSI=case when l7.ColID is null then 0 else 1 end,
	PriceUnlCI=case when l8.ColID is null then 0 else 1 end,
	PriceUnlSI=case when l9.ColID is null then 0 else 1 end,
	LDisc1=case when d1.ColID is null then 0 else 1 end,
	LDisc2=case when d2.ColID is null then 0 else 1 end,
	LDisc3=case when d3.ColID is null then 0 else 1 end
From [pur].[vLabPricesList] a
Left Outer Join dbo.Parameters b On b.ParameterID=1
Left Outer Join [pur].[vLabPricesListColsDefs] l0 On a.DocID=l0.DocID
	and l0.Field='PricePubCI'
Left Outer Join [pur].[vLabPricesListColsDefs] l1 On a.DocID=l1.DocID
	and l1.Field='PricePubSI'
Left Outer Join [pur].[vLabPricesListColsDefs] l2 On a.DocID=l2.DocID
	and l2.Field='PriceDroCI'
Left Outer Join [pur].[vLabPricesListColsDefs] l3 On a.DocID=l3.DocID
	and l3.Field='PriceDroSI'
Left Outer Join [pur].[vLabPricesListColsDefs] l4 On a.DocID=l4.DocID
	and l4.Field='PricePurCI'
Left Outer Join [pur].[vLabPricesListColsDefs] l5 On a.DocID=l5.DocID
	and l5.Field='PricePurSI'
Left Outer Join [pur].[vLabPricesListColsDefs] l6 On a.DocID=l6.DocID
	and l6.Field='PriceUniCI'
Left Outer Join [pur].[vLabPricesListColsDefs] l7 On a.DocID=l7.DocID
	and l7.Field='PriceUniSI'
Left Outer Join [pur].[vLabPricesListColsDefs] l8 On a.DocID=l8.DocID
	and l8.Field='PriceUnlCI'
Left Outer Join [pur].[vLabPricesListColsDefs] l9 On a.DocID=l9.DocID
	and l9.Field='PriceUnlSI'
Left Outer Join [pur].[vLabPricesListColsDefs] d1 On a.DocID=d1.DocID
	and d1.Field='LDisc1'
Left Outer Join [pur].[vLabPricesListColsDefs] d2 On a.DocID=d2.DocID
	and d2.Field='LDisc2'
Left Outer Join [pur].[vLabPricesListColsDefs] d3 On a.DocID=d3.DocID
	and d3.Field='LDisc3'
Left Outer Join [pur].[vLabPricesListColsDefs] d4 On a.DocID=d4.DocID
	and d4.Field='LDisc4'
GO

Create or Alter View [pur].[vLabPricesListProducts]
As
Select a.DocID,b.DocDate,a.ProductID,a.LabProduct,a.LabDetail,
	b.PricePubCI,b.PricePubSi,b.PerVarPrice,b.DayVarPrice,
	LPriceBase=case 
		when b.PricePubCI=1 then round(a.PricePubCI,2)
		when b.PricePubSI=1 then round(a.PricePubSI+(a.PricePubSI*b.IvaTasa/100),2)
		--when b.PriceDROCI=1 then round(a.PriceDroCI*100/(100-b.DiscDrog),2)
		--when b.PriceDROSI=1 then round((a.PriceDroSI+(a.PriceDroSI*b.IvaTasa/100))*100/(100-b.DiscDrog),2)
		when b.PricePurCI=1 then round(a.PricePurCI,2)
		when b.PricePurSI=1 then round(a.PricePurSI+(a.PricePurSI*b.IvaTasa/100),2)
		when b.PriceUnlCI=1 then round(a.PriceUnlCI,2)
		when b.PriceUnlSI=1 then round(a.PriceUnlSI+(a.PriceUnlSI*b.IvaTasa/100),2)
		when b.PriceUniCI=1 then round(a.PriceUniCI*c.Units,2)
		when b.PriceUniSI=1 then round((a.PriceUniSI+(a.PriceUniSI*b.IvaTasa/100))*c.Units,2)
		when b.PriceDROCI=1 then round(a.PriceDroCI*100/(100-b.DiscDrog),2)
		when b.PriceDROSI=1 then round((a.PriceDroSI+(a.PriceDroSI*b.IvaTasa/100))*100/(100-b.DiscDrog),2)
		else c.LPrice end,
	Disc1=case when b.LDisc1=1 then a.LDisc1 else 0 end,
	Disc2=case when b.LDisc2=1 then a.LDisc2 else 0 end,
	Disc3=case when b.LDisc3=1 then a.LDisc3 else 0 end,
	a.LDisc1,a.LDisc2,a.LDisc3,
	ProductName=c.Name,c.Detail,c.Active,
	c.Units,c.HTypeID,c.AlfaBetaID,
	c.PPrice,c.PPriceDate,c.PAdjCost,c.PAdjPrec,
	c.UpdUPrice,c.UPrice,c.UPriceDate,UPriceUser,
	c.UpdLPrice,c.LPrice,c.LPriceDate,
	UPriceUpdID,UPriceType=isnull(e.Name,''),
	c.PDisc1,c.PDisc2,c.PDisc3,c.UCostCli,
	c.BaseCost,c.ReplCostDate,c.ReplCostUser,
	c.ReplCostUpdID,c.UpdReplCost,c.UpdBaseCost,
	ReplCostUpdType=isnull(d.Name,''),
	PrecioPub=case when b.PricePubCI=1 or b.PricePubSI=1 then 1 else 0 end,
	PrecioUni=case when b.PriceUniCI=1 or b.PriceUniSI=1 then 1 else 0 end,
	IvaExento=case when c.IvaTasaID>1 then 1 else 0 end
From [pur].[LabPricesListProducts] a
Left Outer Join [pur].[vLabPriceListValues] b On a.DocID=b.DocID
Left Outer Join [pro].[Products] c On a.ProductID=c.ProductID
Left Outer Join [pro].[ReplCostUpdTypes] d On c.ReplCostUpdID=d.ReplCostUpdID
Left Outer Join [pro].[ReplCostUpdTypes] e On c.UPriceUpdID=e.ReplCostUpdID
Where a.ProductID>0
GO


