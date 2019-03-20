
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdSuppliers]'))
	Drop Trigger [pur].[fdSuppliers]
GO

Create Trigger [pur].[fdSuppliers] On [pur].[Suppliers] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[FacTypeSupp] Where SupplierID In 
			(Select SupplierID From Deleted)
		Delete From [pur].[AdmDocSupp] Where SupplierID In 
			(Select SupplierID From Deleted)
		Delete From [acc].[RetencionesIBSupp] Where SupplierID In 
			(Select SupplierID From Deleted)
		Delete From [acc].[TaxesSupp] Where SupplierID In 
			(Select SupplierID From Deleted)
		Delete From [pur].[SubAccounts] Where SupplierID In 
			(Select SupplierID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
