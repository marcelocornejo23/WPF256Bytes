Create Or Alter Procedure [alf].[uspGetDrugDosagePower]
(
	@DrugID int,@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DrugID,DrugName=isnull(d.Name,''),a.Power,
			a.MUnitID,MUnitName=ISNULL(b.Name,''),
			a.DosageID,DosageName=ISNULL(c.Name,''),
			DosageComp=case when isnull(c.DosageComp,'')='' then 
				Right('000'+Convert(varchar(3),a.DosageID),3) else c.DosageComp end
			From [pro].[Products] a
			Left Outer Join [alf].[UnitsOfMeasurement] b On a.MUnitID=b.MUnitID
			Left Outer Join [alf].[DosageForms] c On a.DosageID=c.DosageID
			Left Outer Join [alf].[Drugs] d On a.DrugID=d.DrugID
			Where a.DrugID=@DrugID 
				and a.MUnitID>1 and a.DosageID<>0 and a.Enabled=1 
			Group By a.DrugID,a.Power,a.MUnitID,b.Name,a.DosageID,
				c.Name,c.DosageComp,d.Name
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO