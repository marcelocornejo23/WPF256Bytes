IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdCustomers]'))
	Drop Trigger [sal].[fdCustomers]
GO

Create Trigger [sal].[fdCustomers] On [sal].[Customers] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[FacTypeCust] Where CustomerID In 
			(Select CustomerID From Deleted)
		Delete From [sal].[AdmDocCust] Where CustomerID In 
			(Select CustomerID From Deleted)
		Delete From [acc].[PercepcionesIBCust] Where CustomerID In 
			(Select CustomerID From Deleted)
		Delete From [acc].[TaxesCust] Where CustomerID In 
			(Select CustomerID From Deleted)
		Delete From [sal].[SubAccounts] Where CustomerID In 
			(Select CustomerID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
