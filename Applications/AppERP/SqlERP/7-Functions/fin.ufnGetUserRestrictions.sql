IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[fin].[ufnGetUserBankRestrictions]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [fin].[ufnGetUserBankRestrictions]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[fin].[ufnGetUserCashRestrictions]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [fin].[ufnGetUserCashRestrictions]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[fin].[ufnGetUserBTypRestrictions]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [fin].[ufnGetUserBTypRestrictions]
GO


Create Function [fin].[ufnGetUserBankRestrictions]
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

Create Function [fin].[ufnGetUserCashRestrictions]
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

Create Function [fin].[ufnGetUserBTypRestrictions]
	(
		@UserLog varchar(20)
	)
Returns Table
As
Return
(	Select BTypeID From 
	(
		(Select BTypeID From [fin].[BankAccountTypes] a
			Left Outer Join [fin].[UserAccess] b On b.UserName=@UserLog
				and b.GroupName='TIPOS DE CUENTAS' 
				and a.BTypeID=b.EntityID
				and b.UnLocked=1
			Left Outer Join [fin].[UserAccess] c On c.UserName=@UserLog
				and c.GroupName='TIPOS DE CUENTAS' 
				and c.UnLocked=1
			Where b.UserName Is Null and c.UnLocked=1)
	) z
)
GO