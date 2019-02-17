IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pro].[fiProducts]'))
	Drop Trigger [pro].[fiProducts]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pro].[fuProducts]'))
	Drop Trigger [pro].[fuProducts]
GO

Create Trigger [pro].[fiProducts] On [pro].[Products] For Update
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [alf].[ProductDrugs]
			(DrugID,Power,MUnitID,DosageID,AMethID)
			Select i.DrugID,i.Power,i.MUnitID,i.DosageID,i.AMethID
				From Inserted i
				Left Outer Join [alf].[ProductDrugs] z On i.DrugID=z.DrugID
					and i.Power=z.Power and i.MUnitID=z.MUnitID
					and i.DosageID=z.DosageID and i.AMethID=z.AMethID
					Where z.DrugID Is Null
				Group By i.DrugID,i.Power,i.MUnitID,i.DosageID,i.AMethID		
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pro].[fuProducts] On [pro].[Products] For Update
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(DrugID) or Update(Power) or Update(MUnitID) or Update(DosageID) or Update(AMethID)
			Insert Into [alf].[ProductDrugs]
				(DrugID,Power,MUnitID,DosageID,AMethID)
				Select i.DrugID,i.Power,i.MUnitID,i.DosageID,i.AMethID
					From Inserted i
					Left Outer Join [alf].[ProductDrugs] z On i.DrugID=z.DrugID
						and i.Power=z.Power and i.MUnitID=z.MUnitID
						and i.DosageID=z.DosageID and i.AMethID=z.AMethID
						Where z.DrugID Is Null
					Group By i.DrugID,i.Power,i.MUnitID,i.DosageID,i.AMethID		
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
