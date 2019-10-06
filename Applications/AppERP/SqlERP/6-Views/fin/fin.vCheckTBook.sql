IF EXISTS(SELECT 1 from sys.views where name='vCheckTBook' and type='v')
	DROP VIEW [fin].[vCheckTBook]
GO

Create View [fin].[vCheckTBook]
As
	Select a.TBankID,a.bankid,bankname=isnull(b.name,''),
		a.checknum,a.checkdate,a.depodate,a.bankdate,a.docidb,
		a.currencyid,d.currency,currencyname=isnull(d.Name,''),
		checktype='T',a.cityID,CityName=isnull(c.Name,''),
		ProvCode=isnull(c.ProvCode,''),
		City=isnull(c.ProvCode,'')+' '+isnull(c.Name,''),
		ProvinceName=isnull(c.ProvinceName,''),
		CityPostalCode=isnull(c.PostalCode,''),
		AccountID=d.AccountID,d.AccountName,a.hsa,a.own,
		a.amount,a.stdid,a.customerid,
		DocI=isnull(y.doc,''),a.docidi,DocO=isnull(z.Doc,''),a.docido,
		a.upduser,a.upddate,a.creuser,a.credate
		From [fin].[CheckTBook] a
		Left Outer Join [fin].[Banks] b On a.bankid=b.bankid
		Left Outer Join [gen].[vCities] c On a.cityid=c.cityid
		Left Outer Join [fin].[vCurrencies] d On a.currencyid=d.currencyid
		Left Outer Join [gen].[Documents] y On a.DocIDI=y.DocID
		Left Outer Join [gen].[Documents] z On a.DocIDO=z.DocID
GO