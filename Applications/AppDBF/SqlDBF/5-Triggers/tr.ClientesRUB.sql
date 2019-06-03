IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbf].[ficliRubBos]'))
	Drop Trigger [dbf].[ficliRubBos]
GO

Create Trigger [dbf].[ficliRubBos] On [dbf].[cliRubBOS] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [256DRO].[sal].[CustomerTypes]
			Set Name=z.nom
			From [256DRO].[sal].[CustomerTypes] y,
			(Select cod,nom From Inserted) z
			Where y.CustTypeID=z.cod
		Set Identity_Insert [256DRO].[sal].[CustomerTypes] On
		Insert Into [256DRO].[sal].[CustomerTypes]
			(CustTypeID,Name)
			Select cod,nom
				From Inserted y
				Left Outer Join [256DRO].[sal].[CustomerTypes] z
					On y.cod=z.CustTypeID
				Where y.cod<>39 and z.CustTypeID is null
		Set Identity_Insert [256DRO].[sal].[CustomerTypes] Off	
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
