IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiAccRel]'))
	Drop Trigger [pur].[fiAccRel]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdAccRel]'))
	Drop Trigger [pur].[fdAccRel]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuAccRel]'))
	Drop Trigger [pur].[fuAccRel]
GO


Create Trigger [pur].[fiAccRel] On [pur].[AccRel] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[Accounts]
			Set AmountPay=a.AmountPay+b.AmountPay
			From [pur].[Accounts] a,(Select DocIDD,SUM(Amount) as AmountPay
				From inserted Group By DocIDD) b
			Where a.DocID=b.DocIDD	
		Update [pur].[Accounts]
			Set AmountPay=a.AmountPay+b.AmountPay
			From [pur].[Accounts] a,(Select DocIDC,SUM(Amount) as AmountPay
				From inserted Group By DocIDC) b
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

Create Trigger [pur].[fdAccRel] On [pur].[AccRel] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[Accounts]
			Set AmountPay=a.AmountPay-b.AmountPay
			From [pur].[Accounts] a,(Select DocIDD,SUM(Amount) as AmountPay
				From Deleted Group By DocIDD) b
			Where a.DocID=b.DocIDD	
		Update [pur].[Accounts]
			Set AmountPay=a.AmountPay-b.AmountPay
			From [pur].[Accounts] a,(Select DocIDC,SUM(Amount) as AmountPay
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

Create Trigger [pur].[fuAccRel] On [pur].[AccRel] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[Accounts]
			Set AmountPay=a.AmountPay+b.AmountPay
			From [pur].[Accounts] a,
			(Select d.DocIDD,SUM(i.Amount-d.Amount) as AmountPay
				From Deleted d 
				Left Outer Join Inserted i On d.DocIDD=i.DocIDD
				Group By d.DocIDD) b
			Where a.DocID=b.DocIDD	
		Update [pur].[Accounts]
			Set AmountPay=a.AmountPay+b.AmountPay
			From [pur].[Accounts] a,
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
