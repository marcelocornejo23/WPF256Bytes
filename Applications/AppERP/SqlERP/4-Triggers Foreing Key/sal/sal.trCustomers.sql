IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiCustomers]'))
	Drop Trigger [sal].[fiCustomers]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdCustomers]'))
	Drop Trigger [sal].[fdCustomers]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuCustomers]'))
	Drop Trigger [sal].[fuCustomers]
GO

Create Trigger [sal].[fiCustomers] On [sal].[Customers] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [afi].[FCEPadron]
			(Cuit,Active)
			Select i.Cuit,i.Active
				From Inserted i				
				Left Outer Join [afi].[FCEPadron] a On i.Cuit=a.Cuit
				Where i.Active=1 and a.Cuit Is Null
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fuCustomers] On [sal].[Customers] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(CustPayID)
			Begin
				Update [sal].[Invoices] 
					Set CustPayID=z.CustPayID
					From [sal].[Invoices] y,
					(Select a.DocID,
						CustPayID=case when i.CustPayID=0 then i.CustomerID
							else i.CustPayID end
						From [sal].[Invoices] a
						Left Outer Join [sal].[Accounts] b On a.DocID=b.DocID
						Left Outer Join Inserted i On a.CustomerID=i.CustomerID
						Where a.CustomerID In (Select i.CustomerID 
							From Inserted i
							Left Outer Join Deleted d On i.CustomerID=d.CustomerID
							Where i.CustPayID<>d.CustPayID)
							and b.AmountPay=0) z
					Where y.DocID=z.DocID
			End
		If Update(FCE)
			Begin 
				Update [afi].[FCEPadron]
					Set Active=z.Active
					From [afi].[FCEPadron] y,
					(Select Cuit,Active From Inserted) z
					Where y.Cuit=z.Cuit
				Insert Into [afi].[FCEPadron]
					(Cuit,Active)
					Select i.Cuit,i.Active
						From Inserted i				
						Left Outer Join [afi].[FCEPadron] a On i.Cuit=a.Cuit
						Where i.Active=1 and a.Cuit Is Null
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

Create Trigger [sal].[fdCustomers] On [sal].[Customers] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[FacTypesEnt] Where EntityID In 
			(Select CustomerID From Deleted)
		Delete From [sal].[AdmDocCust] Where CustomerID In 
			(Select CustomerID From Deleted)
		Delete From [acc].[PercepcionesIBCust] Where CustomerID In 
			(Select CustomerID From Deleted)
		Delete From [acc].[TaxesCust] Where CustomerID In 
			(Select CustomerID From Deleted)
		Delete From [sal].[SubAccounts] Where CustomerID In 
			(Select CustomerID From Deleted)
		Update [sal].[Customers] Set CustPayID=0
			From [sal].[Customers] Where CustPayID In 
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
