IF EXISTS(SELECT 1 from sys.views where name='vBankBook' and type='v')
	DROP VIEW [fin].[vBankBook]
GO

Create View [fin].[vBankBook]
As
	Select a.DocID,a.TBankID,a.BankDate,a.BankID,a.Amount,a.IsDebit,
		BankName=isnull(c.Name,''),AccountID='',AccountName='',
		a.TypeID,TypeName=z.ShortName,Descrip=b.CheckNum+' '+b.BankName
		From [fin].[BankBook] a
		Left Outer Join [fin].[vCheckTBook] b On a.TBankID=b.TBankID
		Left Outer Join [fin].[BankAccounts] c On a.BankID=c.BankID
		Left Outer Join [fin].[BankBookTypes] z On a.TypeID=z.TypeID
		Where a.TypeID=1
	Union
	Select a.DocID,a.TBankID,a.BankDate,a.BankID,a.Amount,a.IsDebit,
		BankName=isnull(b.BankName,''),AccountID='',AccountName='',
		a.TypeID,TypeName=z.ShortName,Descrip=b.CheckNum
		From [fin].[BankBook] a
		Left Outer Join [fin].[vCheckPBook] b On a.TBankID=b.TBankID
		Left Outer Join [fin].[BankBookTypes] z On a.TypeID=z.TypeID
		Where a.TypeID=2
	Union
	Select a.DocID,a.TBankID,a.BankDate,a.BankID,a.Amount,a.IsDebit,
		BankName=isnull(b.BankName,''),AccountID='',AccountName='',
		a.TypeID,TypeName=z.ShortName,
		Descrip=rtrim(b.TTypeName)+' '+rtrim(b.Note)
		From [fin].[BankBook] a
		Left Outer Join [fin].[vTransTBook] b On a.TBankID=b.TBankID
		Left Outer Join [fin].[BankBookTypes] z On a.TypeID=z.TypeID
		Where a.TypeID=3
	Union
	Select a.DocID,a.TBankID,a.BankDate,a.BankID,a.Amount,a.IsDebit,
		BankName=isnull(b.BankName,''),AccountID='',AccountName='',
		a.TypeID,TypeName=z.ShortName,Descrip=b.TTypeName
		From [fin].[BankBook] a
		Left Outer Join [fin].[vTransPBook] b On a.TBankID=b.TBankID
		Left Outer Join [fin].[BankBookTypes] z On a.TypeID=z.TypeID
		Where a.TypeID=4
	Union
	Select a.DocID,a.TBankID,a.BankDate,a.BankID,a.Amount,a.IsDebit,
		BankName=isnull(c.Name,''),AccountID='',AccountName='',
		a.TypeID,TypeName=z.ShortName,Descrip=b.CashName
		From [fin].[BankBook] a
		Left Outer Join [fin].[vCashBook] b On a.TBankID=b.TBankID
		Left Outer Join [fin].[BankAccounts] c On a.BankID=c.BankID
		Left Outer Join [fin].[BankBookTypes] z On a.TypeID=z.TypeID
		Where a.TypeID=5
	Union
	Select a.DocID,a.TBankID,a.BankDate,a.BankID,a.Amount,a.IsDebit,
		BankName=isnull(c.Name,''),b.AccountID,AccountName=isnull(d.Name,''),
		a.TypeID,TypeName=z.ShortName,Descrip=b.Name
		From [fin].[BankBook] a
		Left Outer Join [fin].[BankExpenses] b On a.TBankID=b.BExpID
		Left Outer Join [fin].[BankAccounts] c On a.BankID=c.BankID
		Left Outer Join [acc].[Accounts] d On b.AccountID=d.AccountID
		Left Outer Join [fin].[BankBookTypes] z On a.TypeID=z.TypeID
		Where a.TypeID=6
	Union
	Select a.DocID,a.TBankID,a.BankDate,a.BankID,a.Amount,a.IsDebit,
		BankName=isnull(c.Name,''),AccountID='',AccountName='',
		a.TypeID,TypeName=z.ShortName,Descrip=b.Name
		From [fin].[BankBook] a
		Left Outer Join [fin].[BankExpenses] b On a.TBankID=b.BExpID
		Left Outer Join [fin].[BankAccounts] c On a.BankID=c.BankID
		Left Outer Join [fin].[BankBookTypes] z On a.TypeID=z.TypeID
		Where a.TypeID=7
	Union
	Select a.DocID,a.TBankID,a.BankDate,a.BankID,a.Amount,a.IsDebit,
		BankName=isnull(b.BankName,''),AccountID='',AccountName='',
		a.TypeID,TypeName=z.ShortName,Descrip=b.CheckNum+' '+b.BankName
		From [fin].[BankBook] a
		Left Outer Join [fin].[vCheckFBook] b On a.TBankID=b.TBankID
		Left Outer Join [fin].[BankBookTypes] z On a.TypeID=z.TypeID
		Where a.TypeID=8
	Union
	Select a.DocID,a.TBankID,a.BankDate,a.BankID,a.Amount,a.IsDebit,
		BankName=isnull(c.Name,''),AccountID='',AccountName='',
		a.TypeID,TypeName=z.ShortName,Descrip=b.TTypeName
		From [fin].[BankBook] a
		Left Outer Join [fin].[vTransFBook] b On a.TBankID=b.TBankID
		Left Outer Join [fin].[BankAccounts] c On a.BankID=c.BankID
		Left Outer Join [fin].[BankBookTypes] z On a.TypeID=z.TypeID
		Where a.TypeID=9
GO
