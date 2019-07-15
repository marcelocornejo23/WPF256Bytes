IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuSuppliers]'))
	Drop Trigger [pur].[fuSuppliers]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdSuppliers]'))
	Drop Trigger [pur].[fdSuppliers]
GO

Create Trigger [pur].[fuSuppliers] On [pur].[Suppliers] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(SuppPayID)
			Begin
				Update [pur].[Invoices] 
					Set SuppPayID=z.SuppPayID
					From [pur].[Invoices] y,
					(Select a.DocID,
						SuppPayID=case when i.SuppPayID=0 then i.SupplierID
							else i.SuppPayID end
						From [pur].[Invoices] a
						Left Outer Join [pur].[Accounts] b On a.DocID=b.DocID
						Left Outer Join Inserted i On a.SupplierID=i.SupplierID
						Where a.SupplierID In (Select i.SupplierID 
							From Inserted i
							Left Outer Join Deleted d On i.SupplierID=d.SupplierID
							Where i.SuppPayID<>d.SuppPayID)
							and b.AmountPay=0) z
					Where y.DocID=z.DocID
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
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
		Update [pur].[Suppliers] Set SuppPayID=0
			From [pur].[Suppliers] Where SuppPayID In 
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
