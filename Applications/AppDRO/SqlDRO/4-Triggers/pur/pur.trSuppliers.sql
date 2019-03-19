IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiSuppliers]'))
	Drop Trigger [pur].[fiSuppliers]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuSuppliers]'))
	Drop Trigger [pur].[fuSuppliers]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdSuppliers]'))
	Drop Trigger [pur].[fdSuppliers]
GO

Create Trigger [pur].[fiSuppliers] On [pur].[Suppliers] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [pur].[SubAccounts]
			(SuppPayID,SuppInvID,InvTypeID,CreUser)
			Select SuppPayID,SupplierID,0,CreUser 
				From Inserted i
				Where i.SuppPayID<>0 and i.SuppPayID<>i.SupplierID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fuSuppliers] On [pur].[Suppliers] For UpDate As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete y From [pur].[SubAccounts] y,
			(Select d.SupplierID,d.SuppPayID
				From Inserted i
				Left Outer Join Deleted d On i.SupplierID=d.SupplierID
				Where i.SuppPayID<>d.SuppPayID) z
			Where y.SuppPayID=z.SuppPayID
				and y.SuppInvID=z.SupplierID
		Insert Into [pur].[SubAccounts]
			(SuppPayID,SuppInvID,InvTypeID,CreUser)
			Select i.SuppPayID,i.SupplierID,0,i.CreUser
				From Inserted i
				Left Outer Join Deleted d On i.SupplierID=d.SupplierID
				Left Outer Join [pur].[SubAccounts] z On i.SupplierID=z.SuppInvID
				Where i.SuppPayID<>d.SuppPayID 
					and i.SuppPayID<>0 and i.SuppPayID<>i.SupplierID
					and z.SuppInvID is null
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
		Delete From [pur].[SubAccounts] Where 
			SuppInvID In (Select SupplierID From Deleted) Or 
			SuppPayID In (Select SupplierID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO