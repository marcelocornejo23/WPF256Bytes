IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[fin].[ufnGetUserAccess]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [fin].[ufnGetUserAccess]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[fin].[ufnGetUserRestrictions]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [fin].[ufnGetUserRestrictions]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[fin].[ufnGetCashRestrictions]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [fin].[ufnGetCashRestrictions]
GO

Create Function [fin].[ufnGetUserAccess]
	(
		@UserName varchar(20)
	)
Returns Table
As
Return
(	
	Select UserName=@UserName,GroupName='TIPOS DE CUENTAS',
		EntityID=a.BTypeID,EntityName=a.Name,
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [fin].[BankAccountTypes] a
		Left Outer Join [fin].[UserAccess] b On b.GroupName='TIPOS DE CUENTAS'
			and b.UserName=@UserName and a.BTypeID=b.EntityID
	Union
	Select UserName=@UserName,GroupName='CUENTAS BANCARIAS',
		EntityID=a.BankID,EntityName=rtrim(a.Name)+' '+rtrim(d.Name)+' ('+rtrim(c.name)+')',
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [fin].[BankAccounts] a
		Left Outer Join [fin].[UserAccess] b On b.GroupName='CUENTAS BANCARIAS'
			and b.UserName=@UserName and a.BankID=b.EntityID
		Left Outer Join [fin].[Currencies] c On a.CurrencyID=c.CurrencyID
		Left Outer Join [fin].[BankAccountTypes] d On a.BTypeID=d.BTypeID
		
	Union
	Select UserName=@UserName,GroupName='EFECTIVO',
		EntityID=a.CashID,EntityName=rtrim(a.Name)+' ('+rtrim(c.name)+')',
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [fin].[Cash] a
		Left Outer Join [fin].[UserAccess] b On b.GroupName='EFECTIVO'
			and b.UserName=@UserName and a.CashID=b.EntityID
		Left Outer Join [fin].[Currencies] c On a.CurrencyID=c.CurrencyID
)
GO

Create Function [fin].[ufnGetUserRestrictions]
	(
		@UserLog varchar(20)
	)
Returns Table
As
Return
(	Select BankID From 
	(
		Select Distinct BankID From [fin].[BankAccounts] Where BTypeID In 
			(Select BTypeID From [fin].[BankAccountTypes] a
				Left Outer Join [fin].[UserAccess] b On b.UserName=@UserLog
					and b.GroupName='TIPOS DE CUENTAS' 
					and a.BTypeID=b.EntityID
					and b.UnLocked=1
				Left Outer Join [fin].[UserAccess] c On c.UserName=@UserLog
					and c.GroupName='TIPOS DE CUENTAS' 
					and c.UnLocked=1
				Where b.UserName Is Null and c.UnLocked=1)
		Union
		Select BankID From [fin].[BankAccounts] a
			Left Outer Join [fin].[UserAccess] b On b.UserName=@UserLog
					and b.GroupName='CUENTAS BANCARIAS' 
					and a.BankID=b.EntityID
					and b.UnLocked=0
				Where b.UserName Is Not Null
	) z
	Where BankID Not In 
		(Select BankID From [fin].[BankAccounts] a
			Left Outer Join [fin].[UserAccess] b On b.UserName=@UserLog
					and b.GroupName='CUENTAS BANCARIAS' 
					and a.BankID=b.EntityID
					and b.UnLocked=1
				Where b.UserName Is Not Null)
)
GO

Create Function [fin].[ufnGetCashRestrictions]
	(
		@UserLog varchar(20)
	)
Returns Table
As
Return
(	Select CashID From 
	(
		Select CashID From [fin].[Cash] a
			Left Outer Join [fin].[UserAccess] b On b.UserName=@UserLog
					and b.GroupName='EFECTIVO' 
					and a.CashID=b.EntityID
					and b.UnLocked=0
				Where b.UserName Is Not Null
	) z
	Where CashID Not In 
		(Select CashID From [fin].[Cash] a
			Left Outer Join [fin].[UserAccess] b On b.UserName=@UserLog
					and b.GroupName='EFECTIVO' 
					and a.CashID=b.EntityID
					and b.UnLocked=1
				Where b.UserName Is Not Null)
)
GO

