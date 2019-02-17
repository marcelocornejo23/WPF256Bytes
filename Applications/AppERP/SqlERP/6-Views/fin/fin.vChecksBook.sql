IF EXISTS(SELECT 1 from sys.views where name='vChecksBook' and type='v')
	DROP VIEW [fin].[vChecksBook]
GO

Create View [fin].[vChecksBook]
As
	Select a.checkid,a.bankid,bankname=isnull(b.name,''),
		a.checknumi,a.checknume,a.checknumc,a.active,a.enabled,
		a.upduser,a.upddate,a.creuser,a.credate
		From [fin].[ChecksBook] a
		Left Outer Join [fin].[BankAccounts] b On a.bankid=b.bankid
GO