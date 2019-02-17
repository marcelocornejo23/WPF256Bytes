IF EXISTS(SELECT 1 from sys.views where name='vCurrencies' and type='v')
	DROP VIEW [fin].[vCurrencies]
GO

Create View [fin].[vCurrencies]
As
	Select a.CurrencyID,a.Name,a.Currency,
		a.AccountID,AccountName=isnull(b.name,''),
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [fin].[Currencies] a
		Left Outer Join [acc].[Accounts] b On a.AccountID=b.AccountID
GO