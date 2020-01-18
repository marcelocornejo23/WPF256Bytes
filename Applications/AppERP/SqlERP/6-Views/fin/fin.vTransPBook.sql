IF EXISTS(SELECT 1 from sys.views where name='vTransPBook' and type='v')
	DROP VIEW [fin].[vTransPBook]
GO

Create View [fin].[vTransPBook]
As
	Select a.BankID,BankName=isnull(b.Name,''),b.CurrencyID,d.Currency,
		a.BankDate,a.DocIDB,a.Amount,a.TTypeID,TTypeName=isnull(c.Name,''),
		a.TBankID,a.DocDate,c.BExpID,c.Idc,Doc=isnull(z.Doc,''),a.DocID,
		AccountID=isnull(b.AccPTreID,''),AccountName=isnull(e.Name,'')
		From [fin].[TransPBook] a
		Left Outer Join [fin].[BankAccounts] b On a.BankID=b.BankID
		Left Outer Join [fin].[TransfTypes] c On a.TTypeID=c.TTypeID
		Left Outer Join [fin].[Currencies] d On b.CurrencyID=d.CurrencyID
		Left Outer Join [acc].[Accounts] e On b.AccPTreID=e.AccountID
		Left Outer Join [gen].[Documents] z On a.DocID=z.DocID
GO
