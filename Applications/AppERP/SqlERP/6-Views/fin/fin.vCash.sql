IF EXISTS(SELECT 1 from sys.views where name='vCash' and type='v')
	DROP VIEW [fin].[vCash]
GO

Create View [fin].[vCash]
As
	Select a.CashID,a.Name,a.ShortName,a.Active,a.Enabled,
		a.accountid,AccountName=isnull(c.Name,''),
		a.currencyid,currencyname=isnull(b.name,''),
		currency=isnull(b.currency,''),
		a.upduser,a.upddate,a.creuser,a.credate
		From [fin].[Cash] a
		Left Outer Join [fin].[Currencies] b On a.currencyid=b.currencyid
		Left Outer Join [acc].[Accounts] c On a.AccountID=c.AccountID
GO