IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepCashBookBal]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepCashBookBal]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepCashBookSum]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepCashBookSum]
GO

Create Procedure [fin].[uspRepCashBookBal]
(
	@CashID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select Descrip,DocDate,CashID,CashName,
			AmountDeb=sum(AmountDeb),AmountCre=sum(AmountCre)
			From (
				Select Descrip='SALDO ANTERIOR',
					DocDate=dateadd(dd,-1,@DateIni),a.CashID,a.CashName,
					AmountDeb=sum(case when substring(a.Doc,1,2) In ('RE','IV','TR')
						then a.Amount else 0 end),
					AmountCre=sum(case when substring(a.Doc,1,2) In ('RE','IV','TR')
						then 0 else a.Amount end)
					From [fin].[vCashBook] a
					Where a.DocDate<@DateIni
						and (a.CashID=@CashID or @CashID=0)
						and a.CashID Not In (Select CashID From [fin].[ufnGetUserCashRestrictions](@UserLog))
					Group By a.CashID,a.CashName
				Union
				Select Descrip='SALDO ANTERIOR',
					DocDate=dateadd(dd,-1,@DateIni),a.CashID,a.CashName,
					AmountDeb=sum(a.Amount),AmountCre=0
					From [fin].[vCashTransfers] a
					Where a.DocDate<@DateIni
						and a.stdid<>'A'
						and (a.CashID=@CashID or @CashID=0)
						and a.CashID Not In (Select CashID From [fin].[ufnGetUserCashRestrictions](@UserLog))
					Group By a.CashID,a.CashName
			) z Group By Descrip,DocDate,CashID,CashName
		Union
		Select Descrip=a.Doc,a.DocDate,a.CashID,a.CashName,
			AmountDeb=case when substring(a.Doc,1,2) In ('RE','IV','TR')
				then a.Amount else 0 end,
			AmountCre=case when substring(a.Doc,1,2) In ('RE','IV','TR')
				then 0 else a.Amount end
			From [fin].[vCashBook] a
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (a.CashID=@CashID or @CashID=0)
				and a.CashID Not In (Select CashID From [fin].[ufnGetUserCashRestrictions](@UserLog))
		Union
		Select Descrip=a.DocTyp+a.DocLet+Right('00000'+Convert(varchar(5),a.DocPto),5)+
				Right('00000000'+Convert(varchar(8),a.DocNum),8),a.DocDate,a.CashID,a.CashName,
			AmountDeu=a.Amount,AmountCre=0
			From [fin].[vCashTransfers] a
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and a.stdid<>'A'
				and (a.CashID=@CashID or @CashID=0)
				and a.CashID Not In (Select CashID From [fin].[ufnGetUserCashRestrictions](@UserLog))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Procedure [fin].[uspRepCashBookSum]
(
	@CashID int,@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select CashID,CashName,AmountSal=sum(AmountSal) From (
		Select a.CashID,a.CashName,
			AmountSal=sum(case when substring(a.Doc,1,2) In ('RE','IV','TR')
				then a.Amount else a.Amount*-1 end)
			From [fin].[vCashBook] a
			Where a.DocDate<dateadd(dd,1,@DateEnd)
				and (a.CashID=@CashID or @CashID=0)
				and a.CashID Not In (Select CashID From [fin].[ufnGetUserCashRestrictions](@UserLog))
			Group By a.CashID,a.CashName
		Union
		Select a.CashID,a.CashName,
			AmountSal=sum(a.Amount)
			From [fin].[vCashTransfers] a
			Where a.DocDate<dateadd(dd,1,@DateEnd)
				and a.stdid<>'A'
				and (a.CashID=@CashID or @CashID=0)
				and a.CashID Not In (Select CashID From [fin].[ufnGetUserCashRestrictions](@UserLog))
			Group By a.CashID,a.CashName) z
		Group By CashID,CashName
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
