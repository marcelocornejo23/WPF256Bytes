IF EXISTS(SELECT 1 from sys.views where name='vTaxes' and type='v')
	DROP VIEW [acc].[vTaxes]
GO

Create View [acc].[vTaxes]
As
	Select a.TaxID,a.name,a.shortname,a.active,a.enabled,a.general,
		a.taxtypeid,a.axgroupid,a.accountid,accountname=isnull(b.name,''),
		a.upduser,a.upddate,a.creuser,a.credate
		From [acc].[Taxes] a
		Left Outer Join [acc].[Accounts] b On a.AccountID=b.AccountID
GO

