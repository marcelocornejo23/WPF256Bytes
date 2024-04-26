Create Or Alter View [pro].[vProducts]
As
	Select a.*,
		ProdDesc=rtrim(a.name)+' '+rtrim(a.detail),
		LaboratoryName=isnull(b.name,''),
		DrugName=isnull(c.name,''),
		PTypeName=isnull(f.name,''),
		DosageName=isnull(d.name,''),
		DosageUnit=case when isnull(d.unitname,'')='' then isnull(d.name,'') else d.unitname end,
		DosageComp=case when isnull(d.DosageComp,'')='' then 
			Right('000'+Convert(varchar(3),a.DosageID),3) else d.DosageComp end,
		MUnitName=isnull(e.name,''),
		CTempName=isnull(g.Name,''),
		ProdFraName=case when h.ProductID is null then '' else
			rtrim(h.name)+' '+rtrim(h.detail) end,
		InfDays=case when a.ReplCostUpdDays>0 then a.ReplCostUpdDays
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
		Left Outer Join [dbo].[Parameters] p On p.ParameterID=1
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
		a.UPrice,a.UPriceDate,a.LastCost,a.AverageCost,a.ReplCost,
		a.AllowChg,a.QuoteReq,a.InfNote,a.PriceUnq,a.Discontinued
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

