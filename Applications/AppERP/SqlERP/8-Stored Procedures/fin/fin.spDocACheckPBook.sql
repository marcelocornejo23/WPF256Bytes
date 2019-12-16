IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[fin].[ufnGetBSCheckPBankID]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [fin].[ufnGetBSCheckPBankID]
GO

Create Function [fin].[ufnGetBSCheckPBankID]
	(
		@BankID int,@DocID int
	)
Returns Table
As
Return
(	
	Select a.TBankID,a.BankID,b.BankName,b.CheckNum,b.CheckDate,b.Amount,b.DepoDate,CheckType='P',
		Acre=case when sum(case when a.IsDebit=0 then a.Amount else a.Amount*-1 end)<=0 then 1 else 0 end,
		Rech=case when sum(case when a.IsDebit=0 then a.Amount else a.Amount*-1 end)>=0 then 1 else 0 end
		From [fin].[BankBook] a
		Left Outer Join [fin].[vCheckPBook] b On a.TBankID=b.TBankID
		Where a.BankID=@BankID and a.DocID<>@DocID and a.TypeID=2
		Group By a.TBankID,a.BankID,b.BankName,b.CheckNum,b.CheckDate,b.Amount,b.DepoDate
)
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBSCheckPBankID]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetBSCheckPBankID]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBSCheckPDocID]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetBSCheckPDocID]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBSCheckPDate]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetBSCheckPDate]
GO

Create Procedure [fin].[uspGetBSCheckPBankID] 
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
			'[fin].[ufnGetBSCheckPBankID]('+rtrim(str(@BankID))+','+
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


Create Procedure [fin].[uspGetBSCheckPDate] 
(
	@BankID int,@Date char(8),
	@UserLog varchar(20)
)	
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.TBankID,a.BankID,a.BankName,
			a.CheckNum,a.CheckDate,a.Amount
			From [fin].[vCheckPBook] a
			Where a.BankID=@BankID and a.DepoDate<dateadd(dd,1,@Date)
				and a.BankDate Is Null
				and a.Amount>0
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

Create Procedure [fin].[uspGetBSCheckPDocID] 
(
	@DocID int,@UserLog varchar(20)
)	
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.TBankID,a.BankID,a.BankDate,b.BankName,b.CheckNum,b.CheckDate,b.Amount,
			AmountDebCre=sum(case when a.IsDebit=0 then a.Amount else a.Amount*-1 end)
			From [fin].[BankBook] a
			Left Outer Join [fin].[vCheckPBook] b On a.TBankID=b.TBankID
			Where a.DocID=@DocID and a.TypeID=2
			Group By a.TBankID,a.BankID,a.BankDate,b.BankName,
				b.CheckNum,b.CheckDate,b.Amount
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

