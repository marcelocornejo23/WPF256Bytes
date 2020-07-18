--procesar y controlar alfabeta

Select a.ProductID,a.Name,a.Detail,a.Units,a.Power,a.DrugID,a.MUnitID,a.DosageID,a.Units,a.LaboratoryID
From pro.Products a
Where a.ProductID<60000 And
	(a.DrugID=0 OR a.LaboratoryID=0 or a.MUnitID=0 or a.DosageID=0 or a.Units=0)
Select a.ProductID,a.Name,a.Detail,a.Units,a.Power,
	a.DrugID,b.Name,a.MUnitID,c.Name,
	a.DosageID,d.Name,a.LaboratoryID,e.Name
From pro.Products a
Left Outer Join alf.Drugs b On a.DrugID=b.DrugID 
Left Outer Join alf.UnitsOfMeasurement c On a.MUnitID=c.MUnitID
Left Outer Join alf.DosageForms d On a.DosageID=d.DosageID
Left Outer Join alf.Laboratories e On a.LaboratoryID=e.LaboratoryID
Where a.ProductID<60000 
	and (a.DrugID<>0 and a.MUnitID<>0 and a.DosageID<>0 and a.LaboratoryID<>0)
	And (b.DrugID Is Null or c.MUnitID is null or d.DosageID is null or e.LaboratoryID is null)
GO

Update pro.Products Set DrugID=11087
From pro.Products Where ProductID in (9000,9001,98935)
Delete From pro.Products Where productid in (10247,11472)
GO

