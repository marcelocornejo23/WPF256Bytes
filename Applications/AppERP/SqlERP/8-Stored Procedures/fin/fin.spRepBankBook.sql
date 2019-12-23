IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepBankBookBal]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepBankBookBal]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepBankBookSum]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepBankBookSum]
GO

Create Procedure [fin].[uspRepBankBookBal]
(
	@BankID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select TypeID=0,TypeName='SIN',Descrip='SALDO ANTERIOR',
			BankDate=dateadd(dd,-1,@DateIni),a.BankID,a.BankName,
			AmountDeb=sum(case when a.IsDebit=0 then a.Amount else 0 end),
			AmountCre=sum(case when a.IsDebit=1 then a.Amount else 0 end),TBankID=0
			From [fin].[vBankBook] a
			Where a.BankDate<@DateIni
				and (a.BankID=@BankID or @BankID=0)
				and a.BankID Not In (Select BankID From [fin].[ufnGetUserBankRestrictions](@UserLog))
			Group By a.BankID,a.BankName
		Union
		Select a.TypeID,a.TypeName,a.Descrip,
			a.BankDate,a.BankID,a.BankName,
			AmountDeb=case when a.IsDebit=0 then a.Amount else 0 end,
			AmountCre=case when a.IsDebit=1 then a.Amount else 0 end,a.TBankID
			From [fin].[vBankBook] a
			Where a.BankDate>=@DateIni and a.BankDate<dateadd(dd,1,@DateEnd)
				and (a.BankID=@BankID or @BankID=0)
				and a.BankID Not In (Select BankID From [fin].[ufnGetUserBankRestrictions](@UserLog))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Procedure [fin].[uspRepBankBookSum]
(
	@BankID int,@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.BankID,a.BankName,AmountSal=sum(case when a.IsDebit=0 then a.Amount else a.Amount*-1 end)
			From [fin].[vBankBook] a
			Where a.BankDate<dateadd(dd,1,@DateEnd)
				and (a.BankID=@BankID or @BankID=0)
				and a.BankID Not In (Select BankID From [fin].[ufnGetUserBankRestrictions](@UserLog))
			Group By a.BankID,a.BankName
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
