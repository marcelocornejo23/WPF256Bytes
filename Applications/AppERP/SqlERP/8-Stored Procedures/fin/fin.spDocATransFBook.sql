Create or Alter Function [fin].[ufnGetBSTransFBankID]
(
	@BankID int,@DocID int
)
Returns Table
As
Return
(	
	Select a.TBankID,a.BankID,b.BankName,a.BankDate,b.Amount,b.TTypeID,b.TTypeName,
		b.DocDate,b.AccountID,b.AccountName,b.BExpID,b.Idc,DocNum=isnull(x.DocNum,0),
		Acre=case when sum(case when a.IsDebit=0 then a.Amount else a.Amount*-1 end)<=0 then 1 else 0 end,
		Rech=case when sum(case when a.IsDebit=0 then a.Amount else a.Amount*-1 end)>=0 then 1 else 0 end
		From [fin].[BankBook] a
		Left Outer Join [fin].[vTransFBook] b On a.TBankID=b.TBankID
		Left Outer Join [fin].[BankTransfers] x On b.DocID=x.DocID
		Where a.BankID=@BankID and a.DocID<>@DocID and a.TypeID=9
		Group By a.TBankID,a.BankID,b.BankName,a.BankDate,b.Amount,b.TTypeID,b.TTypeName,
			b.DocDate,b.AccountID,b.AccountName,b.BExpID,b.Idc,x.DocNum
)
GO

Create or Alter Procedure [fin].[uspGetBSTransFBankID] 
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
			'[fin].[ufnGetBSTransFBankID]('+rtrim(str(@BankID))+','+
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

Create or Alter Procedure [fin].[uspGetBSTransFDate] 
(
	@BankID int,@Date char(8),
	@UserLog varchar(20)
)	
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.TBankID,a.BankID,BankName=isnull(b.Name,''),
			a.TTypeID,TTypeName=isnull(c.Name,''),
			a.DocDate,d.DocNum,c.BExpID,c.Idc,a.Amount
			From [fin].[TransFBook] a
			Left Outer Join [fin].[BankAccounts] b On a.BankID=b.BankID
			Left Outer Join [fin].[TransfTypes] c On a.TTypeID=c.TTypeID
			Left Outer Join [fin].[BankTransfers] d On a.DocID=d.DocID
			Where d.BankID=@BankID and a.DocDate<dateadd(dd,1,@Date)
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

Create or Alter Procedure [fin].[uspGetBSTransFDocID] 
(
	@DocID int,@UserLog varchar(20)
)	
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.TBankID,a.BankID,a.BankDate,b.BankName,a.TypeID,b.TTypeName,
			b.BExpID,b.DocDate,b.Idc,b.AccountID,b.AccountName,b.Amount,
			DocNum=isnull(x.DocNum,0),
			AmountDebCre=sum(case when a.IsDebit=0 then a.Amount else a.Amount*-1 end)
			From [fin].[BankBook] a
			Left Outer Join [fin].[vTransFBook] b On a.TBankID=b.TBankID
			Left Outer Join [fin].[BankTransfers] x On b.DocID=x.DocID
			Where a.DocID=@DocID and a.TypeID=9
			Group By a.TBankID,a.BankID,a.BankDate,b.BankName,a.TypeID,b.TTypeName,
				b.BExpID,b.DocDate,b.Idc,b.AccountID,b.AccountName,b.Amount,x.DocNum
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
