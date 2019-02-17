
Insert Into [pro].[ProdLaboratories]
	(LaboratoryID,Name,DrugID,DosageID,MUnitID,Power)
	Select LaboratoryID,'',DrugID,DosageID,MUnitID,Power
		From [pro].[Products]
		Group By LaboratoryID,DrugID,DosageID,MUnitID,Power
GO
Update [pro].[ProdLaboratories]
	Set Name=z.Name
	From [pro].[ProdLaboratories] x,
	(Select LaboratoryID,Name,DrugID,DosageID,MUnitID,Power
		From [pro].[Products]
		Group By LaboratoryID,Name,DrugID,DosageID,MUnitID,Power) z
	Where x.LaboratoryID=z.LaboratoryID
		and x.DrugID=z.DrugID
		and x.DosageID=z.DosageID
		and x.MUnitID=z.MUnitID
		and x.Power=z.Power	
GO