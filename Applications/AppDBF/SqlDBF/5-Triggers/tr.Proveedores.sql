IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbf].[fiproCtpBos]'))
	Drop Trigger [dbf].[fiproCtpBos]
GO

Create Trigger [dbf].[fiproCtpBos] On [dbf].[proCtpBOS] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Set Identity_Insert [256DRO].[pur].[Suppliers] On
		Insert Into [256DRO].[pur].[Suppliers]
			(SupplierID,Name,CreUser,CreDate)
			Select a.SupplierID,c.Nom,'CLIPPER',getdate()
				From [256DRO].[pur].[Invoices] a
				Left Outer Join [256DRO].[pur].[Suppliers] b On a.SupplierID=b.SupplierID
				Left Outer Join [dbf].[proProBos] c On a.SupplierID=c.Cod
				Where b.SupplierID Is Null and c.Nom Is Not Null
				Group By a.SupplierID,c.Nom
		Set Identity_Insert [256DRO].[pur].[Suppliers] Off
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
