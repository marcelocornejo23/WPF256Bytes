Create Or Alter View [pro].[vProducts]
As
	Select 
		a.Productid,a.Name,a.Detail,a.UnitName,a.Active,a.Enabled,a.Troquel,a.BarCode,a.Gtin,
		a.Certificate,a.AlfaBetaID,a.LaboratoryID,a.DrugID,a.DosageID,a.AMethID,
		a.TClassID,a.MUnitID,a.CTypeID,a.STypeID,a.UTypeID,a.ZTypeID,a.Power,a.CTempID,
		a.CTempNote,a.Units,a.UnitItem,a.UnitPack,a.DisposicionID,a.SNTInf,a.IvaTasaID,
		a.PriceList,a.PPrice,a.PPriceDate,a.UPrice,a.UPriceDate,a.UPriceUser,a.UPriceUpdID,
		a.LPrice,a.LPriceDate,a.UpdLPrice,a.LastCost,a.LastCostDate,a.AverageCost,
		a.BaseCost,a.BaseCostDate,a.ReplCostDate,a.ReplCostUser,a.ReplCostUpdID,
		ReplCost=convert(decimal(15,2),a.LPrice-round(a.LPrice*a.PDisc1/100,2)-
			round((a.LPrice-round(a.LPrice*a.PDisc1/100,2))*a.PDisc2/100,2)-
			round((a.LPrice-round(a.LPrice*a.PDisc1/100,2)-
			round((a.LPrice-round(a.LPrice*a.PDisc1/100,2))*a.PDisc2/100,2))*a.PDisc3/100,2)),
		a.CostCtrlNote,a.CostCtrlUser,a.CostCtrlDate,
		a.PAdjCost,a.PAdjPrec,a.PUtiCost,a.Discontinued,a.TempLack,
		a.Labelled,a.Serialized,a.PriceUnq,a.Imported,
		a.SizeHeight,a.SizeLength,a.SizeWeight,a.SizeWidth,
		a.PTypeID,a.CodeLab,a.CodeDis,a.Tasaiva,a.tasaimpint,a.HTypeID,a.ExpMinMonth,
		a.StockCri,a.StockMin,a.AllowChg,a.AllowDev,a.QuoteReq,a.Marketed,a.InPriceList,
		a.PDisc1,a.PDisc2,a.PDisc3,a.PDiscDate,
		a.InfNote,a.InfUser,a.InfDate,a.ProdFraID,
		a.UpdUPrice,a.UpdBaseCost,a.UpdReplCost,a.UpdReplCosN,
		a.alfuser,a.alfdate,a.upduser,a.upddate,a.creuser,a.credate,
		ProdDesc=rtrim(a.name)+' '+rtrim(a.detail),
		LaboratoryName=isnull(b.name,''),
		DrugName=isnull(c.name,''),
		PTypeName=isnull(f.name,''),
		HTypeName=isnull(l.name,''),
		DosageName=isnull(d.name,''),
		DosageUnit=case when isnull(d.unitname,'')='' then isnull(d.name,'') else d.unitname end,
		DosageComp=case when isnull(d.DosageComp,'')='' then 
			Right('000'+Convert(varchar(3),a.DosageID),3) else d.DosageComp end,
		MUnitName=isnull(e.name,''),
		CTempName=isnull(g.Name,''),
		UTypeName=isnull(i.Name,''),
		TClassName=isnull(j.Name,''),
		AMethName=isnull(k.Name,''),
		ProdFraName=case when h.ProductID is null then '' else
			rtrim(h.name)+' '+rtrim(h.detail) end,
		ProdCliID=isnull(z.ProdCliID,case when a.ProductID>80000 then 0 else a.ProductID end),
		a.UnitsCli,a.UCostCli,a.UNameCli,a.ProdClnID,
		CostCtrlDays=case when a.ReplCostUpdDays>0 then a.ReplCostUpdDays
			when a.HTypeID=1 and b.DaysUpdCostTroq>0 then b.DaysUpdCostTroq
			when a.HTypeID<>1 and b.DaysUpdCostHosp>0 then b.DaysUpdCostHosp
			when a.HTypeID=1 then p.DaysUpdCostTroq
			when a.HTypeID<>1 then p.DaysUpdCostHosp end
		From [pro].[Products] a
		Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
		Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
		Left Outer Join [alf].[DosageForms] d On a.DosageID=d.DosageID
		Left Outer Join [alf].[UnitsOfMeasurement] e On a.MUnitID=e.MUnitID
		Left Outer Join [pro].[ProductTypes] f On a.PTypeID=f.PTypeID
		Left Outer Join [pro].[ConservationTemps] g On a.CTempID=g.CTempID
		Left Outer Join [pro].[Products] h On a.ProdFraID=h.ProductID
		Left Outer Join [alf].[UnitTypes] i On a.UTypeID=i.UTypeID
		Left Outer Join [alf].[TherapeuticClass] j On a.TClassID=j.TClassID
		Left Outer Join [alf].[AdministrationMethods] k On a.AMethID=k.AMethID
		Left Outer Join [pro].[SaleTypes] l On l.HTypeID=a.HTypeID
		Left Outer Join [dbo].[Parameters] p On p.ParameterID=1
		Left Outer Join [pro].[ProductsErpHos] z On a.ProductID=z.ProductID
			and a.ProdCliID=z.ProdCliID
GO
Create Or Alter View [pro].[vProductsInf]
As
	Select a.ProductID,ProductName=a.Name,a.Detail,a.UnitName,a.Active,a.Enabled,
		a.BarCode,a.Troquel,a.Gtin,a.Certificate,
		a.UpdUPrice,a.UpdLPrice,a.UpdBaseCost,a.UpdReplCost,
		a.Units,a.Power,a.ExpMinMonth,a.PPrice,
		a.SNTInf,a.Serialized,a.Labelled,
		a.TempLack,a.Fragile,y.PDrugID,
		a.LaboratoryID,LaboratoryName=isnull(b.name,''),
		a.DrugID,DrugName=isnull(c.name,''),
		a.HTypeID,HTypeName=isnull(e.Name,''),
		a.CTempID,CTempName=isnull(d.Name,''),a.CTempNote,
		a.CTypeID,CTypeName=isnull(f.Name,''),
		a.STypeID,STypeName=isnull(g.Name,''),
		a.MUnitID,MUnitName=isnull(h.Name,''),
		a.DosageID,DosageName=isnull(i.Name,''),
		DosageUnit=case when isnull(i.unitname,'')='' 
			then isnull(i.name,'') else i.unitname end,
		DosageComp=case when isnull(i.DosageComp,'')='' then 
			Right('000'+Convert(varchar(3),a.DosageID),3) else i.DosageComp end,
		a.UTypeID,UTypeName=isnull(j.Name,''),
		UTypeUnit=isnull(j.unitname,''),
		a.UPrice,a.UPriceDate,a.LastCost,a.AverageCost,a.BaseCost,
		a.AllowChg,a.QuoteReq,a.Marketed,a.InfNote,a.PriceUnq,a.Discontinued
		From [pro].[Products] a
		Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
		Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
		Left Outer Join [pro].[SaleTypes] e On a.HTypeID=e.HTypeID
		Left Outer Join [pro].[ConservationTemps] d On a.CTempID=d.CTempID
		Left Outer Join [alf].[ControlTypes] f On a.CTypeID=f.CTypeID
		Left Outer Join [alf].[SaleTypes] g On a.STypeID=g.STypeID
		Left Outer Join [alf].[UnitsOfMeasurement] h On a.MUnitID=h.MUnitID
		Left Outer Join [alf].[DosageForms] i On a.DosageID=i.DosageID
		Left Outer Join [alf].[UnitTypes] j On a.UTypeID=j.UTypeID
		Left Outer Join [alf].[ProductDrugs] y On a.DrugID=y.DrugID
			and a.Power=y.Power and a.MUnitID=y.MUnitID
			and a.DosageID=y.DosageID and a.AMethID=y.AMethID
GO

