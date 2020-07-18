Insert Into [pro].[ProdDrugs]
	(DrugID,DosageID,MUnitID,Power)
	Select DrugID,DosageID,MUnitID,Power
		From [pro].[Products]
		Group By DrugID,DosageID,MUnitID,Power
GO
		
Update [alf].[Drugs]
	Set Name='ACIDO OMEGA 3-ESTERES ETILICOS A'
	From [alf].[Drugs] Where DrugID=11236
Update [alf].[Drugs]
	Set Name='ACIDOS GRASOS ESENCIALES OMEGA 3'
	From [alf].[Drugs] Where DrugID=11233
GO	