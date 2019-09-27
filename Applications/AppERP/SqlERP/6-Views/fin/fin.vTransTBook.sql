IF EXISTS(SELECT 1 from sys.views where name='vTransTBook' and type='v')
	DROP VIEW [fin].[vTransTBook]
GO

Create View [fin].[vTransTBook]
As
	Select a.BankID,BankName=isnull(b.Name,''),b.CurrencyID,d.Currency,
		a.BankDate,a.Amount,a.TTypeID,TTypeName=isnull(c.Name,''),
		a.TBankID,a.DocDate,c.BExpID,c.Idc,
		DocI=isnull(y.doc,''),a.docidi,DocO=isnull(z.Doc,''),a.docido,
		AccountID=isnull(b.AccPTraID,''),AccountName=isnull(e.Name,''),
		a.Note,a.Received
		From [fin].[TransTBook] a
		Left Outer Join [fin].[BankAccounts] b On a.BankID=b.BankID
		Left Outer Join [fin].[TransfTypes] c On a.TTypeID=c.TTypeID
		Left Outer Join [fin].[Currencies] d On b.CurrencyID=d.CurrencyID
		Left Outer Join [acc].[Accounts] e On b.AccPTraID=e.AccountID
		Left Outer Join [gen].[Documents] y On a.DocIDI=y.DocID
		Left Outer Join [gen].[Documents] z On a.DocIDO=z.DocID
GO
