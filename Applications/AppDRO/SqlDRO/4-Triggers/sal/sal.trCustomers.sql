IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiCustomers]'))
	Drop Trigger [sal].[fiCustomers]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuCustomers]'))
	Drop Trigger [sal].[fuCustomers]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdCustomers]'))
	Drop Trigger [sal].[fdCustomers]
GO


Create Trigger [sal].[fiCustomers] On [sal].[Customers] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sal].[SubAccounts]
			(CustPayID,CustInvID,InvTypeID,CreUser)
			Select CustPayID,CustomerID,0,CreUser
				From Inserted i
				Where i.CustPayID<>0 and i.CustPayID<>i.CustomerID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fuCustomers] On [sal].[Customers] For UpDate As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete y From [sal].[SubAccounts] y,
			(Select d.CustomerID,d.CustPayID
				From Inserted i
				Left Outer Join Deleted d On i.CustomerID=d.CustomerID
				Where i.CustPayID<>d.CustPayID) z
			Where y.CustPayID=z.CustPayID
				and y.CustInvID=z.CustomerID
		Insert Into [sal].[SubAccounts]
			(CustPayID,CustInvID,InvTypeID,CreUser)
			Select i.CustPayID,i.CustomerID,0,i.UpdUser 
				From Inserted i
				Left Outer Join Deleted d On i.CustomerID=d.CustomerID
				Left Outer Join [sal].[SubAccounts] z On i.CustomerID=z.CustInvID
				Where i.CustPayID<>d.CustPayID 
					and i.CustPayID<>0 and i.CustPayID<>i.CustomerID
					and z.CustInvID is null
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
		Delete From [sal].[FacTypeCust] Where CustomerID In 
			(Select CustomerID From Deleted)
		Delete From [sal].[AdmDocCust] Where CustomerID In 
			(Select CustomerID From Deleted)
		Delete From [acc].[PercepcionesIBCust] Where CustomerID In 
			(Select CustomerID From Deleted)
		Delete From [acc].[TaxesCust] Where CustomerID In 
			(Select CustomerID From Deleted)
		Delete From [sal].[SubAccounts] Where 
			CustInvID In (Select CustomerID From Deleted) Or 
			CustPayID In (Select CustomerID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO