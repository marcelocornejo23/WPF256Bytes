IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[fin].[ufnGetBSCashDepBankID]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [fin].[ufnGetBSCashDepBankID]
GO

Create Function [fin].[ufnGetBSCashDepBankID]
	(
		@BankID int,@DocID int
	)
Returns Table
As
Return
(	
	Select a.TBankID,a.BankID,b.CashName,b.Amount,b.DocDate,
		Acre=case when sum(case when a.IsDebit=0 then a.Amount else a.Amount*-1 end)>=0 then 1 else 0 end,
		Rech=case when sum(case when a.IsDebit=0 then a.Amount else a.Amount*-1 end)<=0 then 1 else 0 end
		From [fin].[BankBook] a
		Left Outer Join [fin].[vCashBook] b On a.TBankID=b.TBankID
		Where a.BankID=@BankID and a.DocID<>@DocID and a.TypeID=5
		Group By a.TBankID,a.BankID,b.CashName,b.Amount,b.DocDate
)
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBSCashDepBankID]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetBSCashDepBankID]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBSCashDepDocID]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetBSCashDepDocID]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBSCashDepDate]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetBSCashDepDate]
GO

Create Procedure [fin].[uspGetBSCashDepBankID] 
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
			'[fin].[ufnGetBSCashDepBankID]('+rtrim(str(@BankID))+','+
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


Create Procedure [fin].[uspGetBSCashDepDate] 
(
	@BankID int,@Date char(8),
	@UserLog varchar(20)
)	
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.TBankID,b.BankID,CashName=isnull(c.Name,''),
			a.DocDate,a.Amount
			From [fin].[CashBook] a
			Left Outer Join [fin].[Deposits] b On a.DocID=b.DocID and substring(a.Doc,1,2)='DP'
			Left Outer Join [fin].[Cash] c On a.CashID=c.CashID
			Where b.BankID=@BankID and a.DocDate<dateadd(dd,1,@Date)
				and a.BankDate Is Null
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

Create Procedure [fin].[uspGetBSCashDepDocID] 
(
	@DocID int,@UserLog varchar(20)
)	
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.TBankID,a.BankID,b.CashName,b.DocDate,b.Amount,
			AmountDebCre=sum(case when a.IsDebit=0 then a.Amount else a.Amount*-1 end)
			From [fin].[BankBook] a
			Left Outer Join [fin].[vCashBook] b On a.TBankID=b.TBankID
			Where a.DocID=@DocID and a.TypeID=5
			Group By a.TBankID,a.BankID,b.CashName,b.DocDate,b.Amount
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

