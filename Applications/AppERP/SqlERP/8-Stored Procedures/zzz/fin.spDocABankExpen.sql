IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[fin].[ufnGetBSExpensesDocID]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [fin].[ufnGetBSExpensesDocID]
GO

Create Function [fin].[ufnGetBSExpensesDocID]
	(
		@DocID int
	)
Returns Table
As
Return
(	
	Select b.BExpID,a.BankDate,AmountGrav=a.Amount,AmountIva=0,a.Amount,
		BExpName=isnull(b.Name,''),b.AccountID,AccountName=isnull(d.Name,''),
		b.Cal,b.Iva,b.Ich,AmountExp=isnull(c.Amount,0)
		From [fin].[BankBook] a
		Left Outer Join [fin].[BankExpenses] b On a.TBankID=b.BExpID
		Left Outer Join [fin].[BankExpRel] c On a.BankID=c.BankID
			and b.BExpID=c.BExpID
		Left Outer Join [acc].[Accounts] d On b.AccountID=d.AccountID
		Where a.DocID=@DocID and a.TypeID=6
	Union
	Select b.BExpID,a.BankDate,AmountGrav=0,AmountIva=a.Amount,a.Amount,
		BExpName=isnull(b.Name,''),b.AccountID,AccountName=isnull(d.Name,''),
		b.Cal,b.Iva,b.Ich,AmountExp=isnull(c.Amount,0)
		From [fin].[BankBook] a
		Left Outer Join [fin].[BankExpenses] b On a.TBankID=b.BExpID
		Left Outer Join [fin].[BankExpRel] c On a.BankID=c.BankID
			and b.BExpID=c.BExpID
		Left Outer Join [acc].[Accounts] d On b.AccountID=d.AccountID
		Where a.DocID=@DocID and a.TypeID=7
	Union
	Select b.BExpID,BankDate=c.DocDate,AmountGrav=0,AmountIva=0,Amount=0,
		BExpName=isnull(b.Name,''),b.AccountID,AccountName=isnull(d.Name,''),
		b.Cal,b.Iva,b.Ich,AmountExp=a.Amount
		From [fin].[BankExpRel] a
		Left Outer Join [fin].[BankExpenses] b On a.BExpID=b.BExpID
		Left Outer Join [fin].[BankStatements] c On c.DocID=@DocID
		Left Outer Join [acc].[Accounts] d On b.AccountID=d.AccountID
		Where a.BankID=(Select BankID From [fin].[BankStatements] Where DocID=@DocID)
			and a.BExpID not in (Select b.BExpID From [fin].[BankBook] a
			Left Outer Join [fin].[BankExpenses] b On a.TBankID=b.BExpID
			Left Outer Join [fin].[BankStatements] c On c.DocID=@DocID
			Where a.DocID=@DocID and a.TypeID=6 and a.BankDate=c.DocDate)
			and b.Cal=0
)
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBSExpensesBankID]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetBSExpensesBankID]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBSExpensesDocID]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetBSExpensesDocID]
GO

Create Procedure [fin].[uspGetBSExpensesBankID] 
(
	@BankID int,@UserLog varchar(20)
)	
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.BExpID,BExpName=isnull(b.Name,''),
			b.AccountID,AccountName=isnull(c.Name,''),
			b.Cal,b.Ich,b.Iva,AmountExp=a.Amount
		From [fin].[BankExpRel] a
		Left Outer Join [fin].[BankExpenses] b On a.BExpID=b.BExpID
		Left Outer Join [acc].[Accounts] c On b.AccountID=c.AccountID
		Where a.BankID=@BankID
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspGetBSExpensesDocID] 
(
	@DocID int,@UserLog varchar(20)
)	
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select *
			From [fin].[ufnGetBSExpensesDocID](@DocID)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

