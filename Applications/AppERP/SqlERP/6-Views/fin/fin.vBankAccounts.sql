IF EXISTS(SELECT 1 from sys.views where name='vBankAccounts' and type='v')
	DROP VIEW [fin].[vBankAccounts]
GO

Create View [fin].[vBankAccounts]
As
	Select a.BankID,a.Name,a.Active,a.Enabled,a.Cbu,
		a.AliasCbu,a.BankAccount,
		a.currencyid,currencyname=isnull(b.name,''),
		currency=isnull(b.currency,''),a.cityid,
		ProvCode=isnull(d.ProvCode,''),
		ProvinceName=isnull(d.ProvinceName,''),
		CityName=isnull(d.name,''),
		CityPostalCode=isnull(d.PostalCode,''),
		a.btypeid,btypename=isnull(c.name,''),a.hsa,a.idc,a.sircreb,
		a.accountid,AccountName=isnull(e.Name,''),
		a.accpdebid,AccPDebName=isnull(f.Name,''),
		a.accpcreid,AccPCreName=isnull(g.Name,''),
		a.accptraid,AccPTraName=isnull(h.Name,''),
		a.accptreid,AccPTreName=isnull(i.Name,''),
		a.upduser,a.upddate,a.creuser,a.credate
		From [fin].[BankAccounts] a
		Left Outer Join [fin].[Currencies] b On a.currencyid=b.currencyid
		Left Outer Join [fin].[BankAccountTypes] c On a.btypeid=c.btypeid
		Left Outer Join [gen].[vCities] d On a.CityID=d.CityID
		Left Outer Join [acc].[Accounts] e On a.AccountID=e.AccountID
		Left Outer Join [acc].[Accounts] f On a.AccPDebID=f.AccountID
		Left Outer Join [acc].[Accounts] g On a.AccPCreID=g.AccountID
		Left Outer Join [acc].[Accounts] h On a.AccPTraID=h.AccountID
		Left Outer Join [acc].[Accounts] i On a.AccPTreID=i.AccountID
GO