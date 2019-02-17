IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspGetProductDrugs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspGetProductDrugs]
GO

Create Procedure [alf].[uspGetProductDrugs]
	(
		@DrugID int,@UserLog varchar(20)
	)
As
Begin
	Begin Try
		Select a.DrugID,DrugName=isnull(b.Name,''),a.Power,
			a.MUnitID,MUnitName=ISNULL(c.Name,''),
			a.DosageID,DosageName=ISNULL(d.Name,''),
			a.AMethID,AMethName=isnull(e.Name,''),f.PDrugID
			From [pro].[Products] a
			Left Outer Join [alf].[Drugs] b On a.DrugID=b.DrugID
			Left Outer Join [alf].[UnitsOfMeasurement] c On a.MUnitID=c.MUnitID
			Left Outer Join [alf].[DosageForms] d On a.DosageID=d.DosageID
			Left Outer Join [alf].[AdministrationMethods] e On a.AMethID=e.AMethID
			Left Outer Join [alf].[ProductDrugs] f On a.DrugID=f.DrugID
				and a.Power=f.Power and a.MUnitID=f.MUnitID
				and a.DosageID=f.DosageID and a.AMethID=f.AMethID
			Where a.DrugID=@DrugID 
				and a.MUnitID>1 and a.DosageID<>0 and a.Enabled=1 
			Group By a.DrugID,a.Power,a.MUnitID,b.Name,a.DosageID,
				a.AMethID,c.Name,d.Name,e.Name,f.PDrugID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO