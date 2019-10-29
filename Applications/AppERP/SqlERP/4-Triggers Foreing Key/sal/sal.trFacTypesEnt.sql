IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiFacTypesEnt]'))
	Drop Trigger [sal].[fiFacTypesEnt]
GO

Create Trigger [sal].[fiFacTypesEnt] On [sal].[FacTypesEnt] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[FacTypesEnt] 
			Set FacItemID=z.FacItemID
			From [sal].[FacTypesEnt] y,
			(Select a.EntityID,a.FacTypeID,a.Description,
				row_number() over (partition by a.EntityID,a.FacTypeID Order By a.Description,a.OrdNum) FacItemID
				From Inserted i
				Left Outer Join [sal].[FacTypesEnt] a On i.EntityID=a.EntityID and i.FacTypeID=a.FacTypeID
				Group By a.EntityID,a.FacTypeID,a.Description,a.OrdNum) z
			Where y.EntityID=z.EntityID
				and y.FacTypeID=z.FacTypeID
				and y.Description=z.Description
				and y.FacItemID=0
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
