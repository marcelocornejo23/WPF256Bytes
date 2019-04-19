IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[fin].[ufnGetBSCheckTDocID]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [fin].[ufnGetBSCheckTDocID]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[fin].[ufnGetBSCheckTDate]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [fin].[ufnGetBSCheckTDate]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[fin].[ufnGetBSCheckTBankID]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [fin].[ufnGetBSCheckTBankID]
GO

Create Function [fin].[ufnGetBSCheckTBankID]
	(
		@BankID int,@DocID int
	)
Returns Table
As
Return
(	
	Select a.TBankID,a.BankID,b.BankName,
		b.CheckNum,b.CheckDate,b.Amount,b.DepoDate,b.AccountID,b.AccountName,CheckType='T',
		Acre=case when sum(case when a.IsDebit=0 then a.Amount else a.Amount*-1 end)>=0 then 1 else 0 end,
		Rech=case when sum(case when a.IsDebit=0 then a.Amount else a.Amount*-1 end)<=0 then 1 else 0 end,
		b.CityID,b.CityName,b.ProvinceID,b.City,b.Currency,b.Hsa,b.Own
		From [fin].[BankBook] a
		Left Outer Join [fin].[vCheckTBook] b On a.TBankID=b.TBankID
		Where a.BankID=@BankID and a.DocID<>@DocID and a.TypeID=1
		Group By a.TBankID,a.BankID,b.BankName,b.cityID,b.CityName,b.ProvinceID,
			b.City,b.currency,b.CheckNum,b.CheckDate,b.Amount,b.DepoDate,
			b.AccountID,b.AccountName,b.Hsa,b.Own
	Union
	Select a.TBankID,a.BankID,b.BankName,
		b.CheckNum,b.CheckDate,b.Amount,b.DepoDate,b.AccountID,b.AccountName,CheckType='F',
		Acre=case when sum(case when a.IsDebit=0 then a.Amount else a.Amount*-1 end)>=0 then 1 else 0 end,
		Rech=case when sum(case when a.IsDebit=0 then a.Amount else a.Amount*-1 end)<=0 then 1 else 0 end,
		b.CityID,b.CityName,b.ProvinceID,b.City,b.Currency,b.Hsa,b.Own
		From [fin].[BankBook] a
		Left Outer Join [fin].[vCheckFBook] b On a.TBankID=b.TBankID
		Where a.BankID=@BankID and a.DocID<>@DocID and a.TypeID=8
		Group By a.TBankID,a.BankID,b.BankName,b.cityID,b.CityName,b.ProvinceID,
			b.City,b.currency,b.CheckNum,b.CheckDate,b.Amount,b.DepoDate,
			b.AccountID,b.AccountName,b.Hsa,b.Own
)
GO

Create Function [fin].[ufnGetBSCheckTDocID]
	(
		@DocID int
	)
Returns Table
As
Return
(	
	Select a.TBankID,a.BankID,a.BankDate,b.BankName,
		b.CheckNum,b.CheckDate,b.Amount,b.DepoDate,b.AccountID,b.AccountName,CheckType='T',
		AmountDebCre=sum(case when a.IsDebit=0 then a.Amount else a.Amount*-1 end),
		b.CityID,b.CityName,b.ProvinceID,b.City,b.Currency,b.Hsa,b.Own
		From [fin].[BankBook] a
		Left Outer Join [fin].[vCheckTBook] b On a.TBankID=b.TBankID
		Where a.DocID=@DocID and a.TypeID=1
		Group By a.TBankID,a.BankID,a.BankDate,b.BankName,b.cityID,b.CityName,b.ProvinceID,
			b.City,b.currency,b.CheckNum,b.CheckDate,b.Amount,b.DepoDate,
			b.AccountID,b.AccountName,b.Hsa,b.Own
	Union
	Select a.TBankID,a.BankID,a.BankDate,b.BankName,
		b.CheckNum,b.CheckDate,b.Amount,b.DepoDate,b.AccountID,b.AccountName,CheckType='F',
		AmountDebCre=sum(case when a.IsDebit=0 then a.Amount else a.Amount*-1 end),
		b.CityID,b.CityName,b.ProvinceID,b.City,b.Currency,b.Hsa,b.Own
		From [fin].[BankBook] a
		Left Outer Join [fin].[vCheckFBook] b On a.TBankID=b.TBankID
		Where a.DocID=@DocID and a.TypeID=8
		Group By a.TBankID,a.BankID,a.BankDate,b.BankName,b.cityID,b.CityName,b.ProvinceID,
			b.City,b.currency,b.CheckNum,b.CheckDate,b.Amount,b.DepoDate,
			b.AccountID,b.AccountName,b.Hsa,b.Own
)
GO

Create Function [fin].[ufnGetBSCheckTDate]
	(
		@BankID int,@Date char(8)
	)
Returns Table
As
Return
(
	Select a.TBankID,a.BankID,a.CheckNum,a.CheckDate,a.DepoDate,a.Amount,a.Hsa,a.Own,
		BankName=isnull(c.Name,''),CheckType='T'
		From [fin].[CheckTBook] a
		Left Outer Join [fin].[Deposits] b On a.DocIDO=b.DocID and substring(a.DocO,1,2)='DP'
		Left Outer Join [fin].[Banks] c On a.BankID=c.BankID
		Where b.BankID=@BankID and a.DepoDate<dateadd(dd,1,@Date)
			and a.BankDate is null
	Union
	Select a.TBankID,a.BankID,a.CheckNum,a.CheckDate,a.DepoDate,a.Amount,a.Hsa,a.Own,
		BankName=isnull(c.Name,''),CheckType='F'
		From [fin].[CheckFBook] a
		Left Outer Join [fin].[BankTransfers] b On a.DocID=b.DocID 
		Left Outer Join [fin].[BankAccounts] c On a.BankID=c.BankID
		Where b.BankID=@BankID and a.DepoDate<dateadd(dd,1,@Date)
			and a.BankDate is null
)
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBSCheckTBankID]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetBSCheckTBankID]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBSCheckTDocID]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetBSCheckTDocID]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBSCheckTDate]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetBSCheckTDate]
GO

Create Procedure [fin].[uspGetBSCheckTBankID] 
(
	@BankID int,@DocID int,
	@Condition varchar(250),@UserLog varchar(20)
)	
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Sql varchar(1700)
		Set @Sql='Select * From '+
			'[fin].[ufnGetBSCheckTBankID]('+rtrim(str(@BankID))+','+
				rtrim(str(@DocID))+') Where '+rtrim(@Condition)
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


Create Procedure [fin].[uspGetBSCheckTDate] 
(
	@BankID int,@Date char(8),
	@UserLog varchar(20)
)	
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select *
			From [fin].[ufnGetBSCheckTDate](@BankID,@Date)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspGetBSCheckTDocID] 
(
	@DocID int,@UserLog varchar(20)
)	
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select *
			From [fin].[ufnGetBSCheckTDocID](@DocID)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

