IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiAccRel]'))
	Drop Trigger [sal].[fiAccRel]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdAccRel]'))
	Drop Trigger [sal].[fdAccRel]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuAccRel]'))
	Drop Trigger [sal].[fuAccRel]
GO

Create Trigger [sal].[fiAccRel] On [sal].[AccRel] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[Accounts]
			Set AmountPay=a.AmountPay+b.AmountPay
			From [sal].[Accounts] a,(Select DocIDD,SUM(Amount) as AmountPay
				From Inserted Group By DocIDD) b
			Where a.DocID=b.DocIDD	
		Update [sal].[Accounts]
			Set AmountPay=a.AmountPay+b.AmountPay
			From [sal].[Accounts] a,(Select DocIDC,SUM(Amount) as AmountPay
				From Inserted Group By DocIDC) b
			Where a.DocID=b.DocIDC				
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fdAccRel] On [sal].[AccRel] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[Accounts]
			Set AmountPay=a.AmountPay-b.AmountPay
			From [sal].[Accounts] a,(Select DocIDD,SUM(Amount) as AmountPay
				From Deleted Group By DocIDD) b
			Where a.DocID=b.DocIDD	
		Update [sal].[Accounts]
			Set AmountPay=a.AmountPay-b.AmountPay
			From [sal].[Accounts] a,(Select DocIDC,SUM(Amount) as AmountPay
				From Deleted Group By DocIDC) b
			Where a.DocID=b.DocIDC				
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fuAccRel] On [sal].[AccRel] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[Accounts]
			Set AmountPay=a.AmountPay+b.AmountPay
			From [sal].[Accounts] a,
			(Select d.DocIDD,SUM(i.Amount-d.Amount) as AmountPay
				From Deleted d 
				Left Outer Join Inserted i On d.DocIDD=i.DocIDD
				Group By d.DocIDD) b
			Where a.DocID=b.DocIDD	
		Update [sal].[Accounts]
			Set AmountPay=a.AmountPay+b.AmountPay
			From [sal].[Accounts] a,
			(Select d.DocIDC,SUM(i.Amount-d.Amount) as AmountPay
				From Deleted d 
				Left Outer Join Inserted i On d.DocIDC=i.DocIDC
				Group By d.DocIDC) b
			Where a.DocID=b.DocIDC
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
