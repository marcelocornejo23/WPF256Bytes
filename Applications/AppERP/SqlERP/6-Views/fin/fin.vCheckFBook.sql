IF EXISTS(SELECT 1 from sys.views where name='vCheckFBook' and type='v')
	DROP VIEW [fin].[vCheckFBook]
GO

Create View [fin].[vCheckFBook]
As
	Select a.BankID,BankName=isnull(b.Name,''),a.Hsa,a.Own,
		b.CurrencyID,c.Currency,CheckType='F',a.CheckNum,a.CheckDate,a.DepoDate,
		a.BankDate,a.DocIDB,a.Amount,a.TBankID,b.CityID,
		CityName=isnull(d.Name,''),ProvCode=isnull(d.ProvCode,''),
		City=isnull(d.ProvCode,'')+' '+isnull(d.Name,''),
		Doc=isnull(z.Doc,''),DocO=isnull(z.Doc,''),
		DocIDO=a.DocID,b.AccountID,AccountName=isnull(e.Name,'')
		From [fin].[CheckFBook] a
		Left Outer Join [fin].[BankAccounts] b On a.BankID=b.BankID
		Left Outer Join [fin].[Currencies] c On b.CurrencyID=c.CurrencyID
		Left Outer Join [gen].[Cities] d On b.CityID=d.CityID
		Left Outer Join [acc].[Accounts] e On b.AccountID=e.AccountID
		Left Outer Join [gen].[Documents] z On a.DocID=z.DocID
GO
