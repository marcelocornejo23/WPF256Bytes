IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[fin].[ufnGetGroupAccess]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [fin].[ufnGetGroupAccess]
GO

Create Function [fin].[ufnGetGroupAccess]
	(
		@UserGroupID int,@UserProfileID int
	)
Returns Table
As
Return
(	
	Select UserGroupID=@UserGroupID,UserProfileID=@UserProfileID,
		GroupName='TIPOS DE CUENTAS',
		EntityID=a.BTypeID,EntityName=a.Name,
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [fin].[BankAccountTypes] a
		Left Outer Join [fin].[GroupAccess] b On b.GroupName='TIPOS DE CUENTAS'
			and b.UserGroupID=@UserGroupID 
			and b.UserProfileID=@UserProfileID
			and a.BTypeID=b.EntityID
	Union
	Select UserGroupID=@UserGroupID,UserProfileID=@UserProfileID,
		GroupName='CUENTAS BANCARIAS',
		EntityID=a.BankID,EntityName=rtrim(a.Name)+' '+rtrim(d.Name)+' ('+rtrim(c.name)+')',
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [fin].[BankAccounts] a
		Left Outer Join [fin].[GroupAccess] b On b.GroupName='CUENTAS BANCARIAS'
			and b.UserGroupID=@UserGroupID 
			and b.UserProfileID=@UserProfileID
			and a.BankID=b.EntityID
		Left Outer Join [fin].[Currencies] c On a.CurrencyID=c.CurrencyID
		Left Outer Join [fin].[BankAccountTypes] d On a.BTypeID=d.BTypeID
		
	Union
	Select UserGroupID=@UserGroupID,UserProfileID=@UserProfileID,
		GroupName='EFECTIVO',
		EntityID=a.CashID,EntityName=rtrim(a.Name)+' ('+rtrim(c.name)+')',
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [fin].[Cash] a
		Left Outer Join [fin].[GroupAccess] b On b.GroupName='EFECTIVO'
			and b.UserGroupID=@UserGroupID 
			and b.UserProfileID=@UserProfileID
			and a.CashID=b.EntityID
		Left Outer Join [fin].[Currencies] c On a.CurrencyID=c.CurrencyID
)
GO



