IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbf].[fiproRupBos]'))
	Drop Trigger [dbf].[fiproRupBos]
GO

Create Trigger [dbf].[fiproRupBos] On [dbf].[proRupBos] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [256DRO].[pur].[SupplierTypes]
			Set Name=z.nom
			From [256DRO].[pur].[SupplierTypes] y,
			(Select cod,nom From Inserted) z
			Where y.SuppTypeID=z.cod
		Set Identity_Insert [256DRO].[pur].[SupplierTypes] On
		Insert Into [256DRO].[pur].[SupplierTypes]
			(SuppTypeID,Name)
			Select cod,nom
				From Inserted y
				Left Outer Join [256DRO].[pur].[SupplierTypes] z
					On y.cod=z.SuppTypeID
				Where y.cod<>40 and z.SuppTypeID is null
		Set Identity_Insert [256DRO].[pur].[SupplierTypes] Off	
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
