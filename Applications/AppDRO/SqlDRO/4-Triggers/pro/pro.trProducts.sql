Create Or Alter Trigger [pro].[fiProducts] On [pro].[Products] For Insert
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

Create Or Alter Trigger [pro].[fuProducts] On [pro].[Products] For Update
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(Discontinued)
			Update [pro].[Products]
				Set Active=z.Active
				From [pro].[Products] y,
				(Select i.ProductID,Active=case when i.Active=1 and i.Discontinued=1 then 0 else i.Active end
					From Inserted i 
					Left Outer Join Deleted d On i.ProductID=d.ProductID
					Where i.Discontinued=1 and d.Discontinued=0
						and i.Active=1) z
				Where y.ProductID=z.ProductID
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
