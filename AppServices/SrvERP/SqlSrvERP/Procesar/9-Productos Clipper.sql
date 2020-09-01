Select ClipProductID=a.ProductID,ClipDescription=a.ProdDesc,
	ClipLaboratoryID=a.LaboratoryID,ClipLaboratoryName=a.LaboratoryName,
	ClipDrugID=a.DrugID,ClipDrugName=y.DrugName,
	CodAlfaBeta=isnull(b.AlfaBetaID,0),
	ProductName=isnull(b.Name,''),ProductDetail=isnull(b.detail,''),
	Unidades=isnull(b.Units,0),Medidas=isnull(g.Name,''),
	FormaFarmaceutica=isnull(e.name,''),
	Potencia=isnull(b.Power,''),Medida=isnull(f.Name,''),
	LaboratoryID=isnull(b.LaboratoryID,0),LaboratoryName=isnull(c.name,''),
	DrugID=isnull(b.DrugID,0),DrugName=isnull(d.Name,''),
	CodBarras=isnull(b.BarCode,''),GTIN=isnull(b.Gtin,''),
	Troquel=isnull(b.Troquel,'')
From [256DRO].[sal].[InvDesProds] a
Left Outer Join (Select ProductID,DrugID,DrugName,row_number() 
	over (partition by DrugID Order By DrugName Desc) as rn 
	From [256DRO].[sal].[InvDesProds] as x) as y On a.ProductID=y.ProductID
	and a.DrugID=y.DrugID
Left Outer Join [256DRO].[pro].[Products] b On a.ProductID=b.ProductID
Left Outer Join [256DRO].[alf].[Laboratories] c On b.LaboratoryID=c.LaboratoryID
Left Outer Join [256DRO].[alf].[Drugs] d On b.DrugID=d.DrugID
Left Outer Join [256DRO].[alf].[DosageForms] e On b.DosageID=e.DosageID
Left Outer Join [256DRO].[alf].[UnitsOfMeasurement] f On b.MUnitID=f.MUnitID
Left Outer Join [256DRO].[alf].[UnitTypes] g On b.UTypeID=g.UTypeID
Where y.rn=1 
Group By a.ProductID,a.ProdDesc,a.LaboratoryID,a.LaboratoryName,
	a.DrugID,y.DrugName,b.AlfaBetaID,b.Name,b.Detail,
	b.LaboratoryID,b.DrugID,b.Units,c.Name,d.Name,b.Power,e.Name,
	f.Name,g.Name,b.Troquel,b.BarCode,b.Gtin
Order By a.ProductID
