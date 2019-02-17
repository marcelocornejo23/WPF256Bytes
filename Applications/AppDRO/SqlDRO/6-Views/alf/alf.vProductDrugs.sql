IF EXISTS(SELECT 1 from sys.views where name='vProductDrugs' and type='v')
	DROP VIEW [alf].[vProductDrugs]
GO

Create View [alf].[vProductDrugs]
As
	Select a.PDrugID,a.DrugID,a.Power,a.MUnitID,a.DosageID,a.AMethID,
		DrugName=ISNULL(b.Name,''),DosageName=ISNULL(c.Name,''),
		MUnitName=ISNULL(d.Name,''),AMethName=ISNULL(e.Name,'')
		From [alf].[ProductDrugs] a
		Left Outer Join [alf].[Drugs] b On a.DrugID=b.DrugID
		Left Outer Join [alf].[DosageForms] c On a.DosageID=c.DosageID
		Left Outer Join [alf].[UnitsOfMeasurement] d On a.MUnitID=d.MUnitID
		Left Outer Join [alf].[AdministrationMethods] e On a.AMethID=e.AMethID
GO
