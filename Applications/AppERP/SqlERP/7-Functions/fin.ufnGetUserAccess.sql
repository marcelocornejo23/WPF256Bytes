IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[fin].[ufnGetUserAccess]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [fin].[ufnGetUserAccess]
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
		EntityID=a.BTypeID,EntityName=a.Name,IsCustom=isnull(b.IsCustom,0),
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [fin].[BankAccountTypes] a
		Left Outer Join [fin].[UserAccess] b On b.GroupName='TIPOS DE CUENTAS'
			and b.UserName=@UserName and a.BTypeID=b.EntityID
	Union
	Select UserName=@UserName,GroupName='CUENTAS BANCARIAS',
		EntityID=a.BankID,EntityName=rtrim(a.Name)+' '+rtrim(d.Name)+' ('+rtrim(c.name)+')',
		IsCustom=isnull(b.IsCustom,0),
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
		IsCustom=isnull(b.IsCustom,0),b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [fin].[Cash] a
		Left Outer Join [fin].[UserAccess] b On b.GroupName='EFECTIVO'
			and b.UserName=@UserName and a.CashID=b.EntityID
		Left Outer Join [fin].[Currencies] c On a.CurrencyID=c.CurrencyID
)
GO



