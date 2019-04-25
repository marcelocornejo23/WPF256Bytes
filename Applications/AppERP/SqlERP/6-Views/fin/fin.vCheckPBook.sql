IF EXISTS(SELECT 1 from sys.views where name='vCheckPBook' and type='v')
	DROP VIEW [fin].[vCheckPBook]
GO

Create View [fin].[vCheckPBook]
As
	Select a.TBankID,a.bankid,bankname=isnull(b.name,''),
		a.checknum,a.checkdate,a.depodate,a.bankdate,
		b.currencyid,b.currency,checktype='P',
		b.cityID,b.cityname,b.provinceid,
		b.provincename,b.citypostalcode,b.bankaccount,
		AccountID=b.AccPDebID,AccountName=isnull(c.name,''),
		a.hsa,a.amount,a.doc,a.docid,a.stdid,a.docidb,
		a.upduser,a.upddate,a.creuser,a.credate
		From [fin].[CheckPBook] a
		Left Outer Join [fin].[vBankAccounts] b On a.bankid=b.bankid
		Left Outer Join [acc].[Accounts] c On b.AccPDebID=c.AccountID
GO
