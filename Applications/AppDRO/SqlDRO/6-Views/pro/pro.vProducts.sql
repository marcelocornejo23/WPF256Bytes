IF EXISTS(SELECT 1 from sys.views where name='vProducts' and type='v')
	DROP VIEW [pro].[vProducts]
GO

Create View [pro].[vProducts]
As
	Select a.*,
		LaboratoryName=isnull(b.name,''),
		DrugName=isnull(c.name,''),
		DosageName=isnull(d.name,''),
		DosageUnit=case when isnull(d.singular,'')='' then isnull(d.name,'') else d.singular end,
		MUnitName=isnull(e.name,'')
		From [pro].[Products] a
		Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
		Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
		Left Outer Join [alf].[DosageForms] d On a.DosageID=d.DosageID
		Left Outer Join [alf].[UnitsOfMeasurement] e On a.MUnitID=e.MUnitID
GO

