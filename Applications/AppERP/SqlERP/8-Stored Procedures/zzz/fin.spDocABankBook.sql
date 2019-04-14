IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBSAmountDate]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetBSAmountDate]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBSBankBkDocID]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetBSBankBkDocID]
GO

Create Procedure [fin].[uspGetBSBankBkDocID] 
(
	@DocID int,@UserLog varchar(20)
)	
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select *
			From [fin].[vBankBook]
			Where DocID=@DocID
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

Create Procedure [fin].[uspGetBSAmountDate] 
(
	@BankID int,@Date char(8),
	@DocID int,@UserLog varchar(20),
	@RetVal money Output
)	
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select @RetVal=sum(case when IsDebit=1 then Amount else Amount*-1 end)
			From [fin].[BankBook] 
			Where BankID=@BankID and DocID<>@DocID	
				and BankDate<dateadd(dd,1,@Date)
		If @RetVal Is Null Set @RetVal=0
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
