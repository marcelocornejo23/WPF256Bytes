-- 2590 CLIPPER CON NRO DE FACTURAS Y REMITOS
Select h.DocDate,h.Doc,h.DocPto,h.DocNum,
	h.CustomerID,Remito=isnull(i.DocNum,0),
	ClipProductID=a.ProductID,ClipDescription=a.ProdDesc,
	ClipLaboratoryID=a.LaboratoryID,ClipLaboratoryName=a.LaboratoryName,
	ClipDrugID=a.DrugID,ClipDrugName=isnull(y.DrugName,''),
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
Left Outer Join (Select ProductID,ProdDesc,DrugID,DrugName,row_number() 
	over (partition by DrugID Order By DrugName Desc) as rn 
	From [256DRO].[sal].[InvDesProds] as x Where DrugName<>'') as y 
		On a.ProductID=y.ProductID and a.ProdDesc=y.ProdDesc
			and a.DrugID=y.DrugID
Left Outer Join (Select DocID,ProductID,ProdDesc,row_number()
	over (partition by ProductID,ProdDesc Order By DocID Desc,DisID Desc) as rn
	From [256DRO].[sal].[InvDesProds] as x) as z On a.DocID=z.DocID 
		and a.ProductID=z.ProductID and a.ProdDesc=z.ProdDesc
Left Outer Join [256DRO].[pro].[Products] b On a.ProductID=b.ProductID
Left Outer Join [256DRO].[alf].[Laboratories] c On b.LaboratoryID=c.LaboratoryID
Left Outer Join [256DRO].[alf].[Drugs] d On b.DrugID=d.DrugID
Left Outer Join [256DRO].[alf].[DosageForms] e On b.DosageID=e.DosageID
Left Outer Join [256DRO].[alf].[UnitsOfMeasurement] f On b.MUnitID=f.MUnitID
Left Outer Join [256DRO].[alf].[UnitTypes] g On b.UTypeID=g.UTypeID
Left Outer Join [256DRO].[sal].[Invoices] h On a.DocID=h.DocID
Left Outer Join [256DRO].[sal].[DispatchNotes] i On a.DisID=i.DocID
Where (y.rn=1 or y.rn is null)
	and z.rn=1
Group By a.ProductID,a.ProdDesc,a.LaboratoryID,a.LaboratoryName,
	a.DrugID,y.DrugName,b.AlfaBetaID,b.Name,b.Detail,
	b.LaboratoryID,b.DrugID,b.Units,c.Name,d.Name,b.Power,e.Name,
	f.Name,g.Name,b.Troquel,b.BarCode,b.Gtin,
	h.DocDate,h.Doc,h.DocPto,h.DocNum,
	h.CustomerID,i.DocNum
Order By a.ProductID




--2371
Select 
	ClipProductID=a.ProductID,ClipDescription=a.ProdDesc,
	ClipLaboratoryID=a.LaboratoryID,ClipLaboratoryName=a.LaboratoryName,
	ClipDrugID=a.DrugID,ClipDrugName=isnull(y.DrugName,''),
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
	From [256DRO].[sal].[InvDesProds] as x Where DrugName<>'') as y 
		On a.ProductID=y.ProductID and a.DrugID=y.DrugID
Left Outer Join [256DRO].[pro].[Products] b On a.ProductID=b.ProductID
Left Outer Join [256DRO].[alf].[Laboratories] c On b.LaboratoryID=c.LaboratoryID
Left Outer Join [256DRO].[alf].[Drugs] d On b.DrugID=d.DrugID
Left Outer Join [256DRO].[alf].[DosageForms] e On b.DosageID=e.DosageID
Left Outer Join [256DRO].[alf].[UnitsOfMeasurement] f On b.MUnitID=f.MUnitID
Left Outer Join [256DRO].[alf].[UnitTypes] g On b.UTypeID=g.UTypeID
Where (y.rn=1 or y.rn is null)
Group By a.ProductID,a.ProdDesc,a.LaboratoryID,a.LaboratoryName,
	a.DrugID,y.DrugName,b.AlfaBetaID,b.Name,b.Detail,
	b.LaboratoryID,b.DrugID,b.Units,c.Name,d.Name,b.Power,e.Name,
	f.Name,g.Name,b.Troquel,b.BarCode,b.Gtin
Order By a.ProductID
