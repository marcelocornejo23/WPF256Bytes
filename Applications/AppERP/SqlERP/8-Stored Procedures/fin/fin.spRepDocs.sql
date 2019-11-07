IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepBankTransfers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepBankTransfers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepCashTransfers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepCashTransfers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepDeposits]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepDeposits]
GO

Create Procedure [fin].[uspRepCashTransfers]
(
	@CashID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocDate,a.DocLet,a.DocTyp,a.DocPto,a.DocNum,
			EntityID=a.CashID,Description=a.CashName,a.Note,a.StdID,
			b.Amount,Funds=c.Name
			From [fin].[vCashTransfers] a
			Left Outer Join [fin].[CashBook] b On a.DocID=b.DocID
			Left Outer Join [fin].[Cash] c On b.CashID=c.CashID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@CashID=0 or a.CashID=@CashID)
				and b.DocID Is Not Null
		Union
		Select a.DocDate,a.DocLet,a.DocTyp,a.DocPto,a.DocNum,
			EntityID=a.CashID,Description=a.CashName,a.Note,a.StdID,
			b.Amount,Funds='TRF '+c.Name
			From [fin].[vCashTransfers] a
			Left Outer Join [fin].[TransPBook] b On a.DocID=b.DocID
			Left Outer Join [fin].[BankAccounts] c On b.BankID=c.BankID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@CashID=0 or a.CashID=@CashID)
				and b.DocID Is Not Null
		Union
		Select a.DocDate,a.DocLet,a.DocTyp,a.DocPto,a.DocNum,
			EntityID=a.CashID,Description=a.CashName,a.Note,a.StdID,
			b.Amount,Funds='CHT '+b.CheckNum+' '+c.Name
			From [fin].[vCashTransfers] a
			Left Outer Join [fin].[CheckTBook] b On a.DocID=b.DocIDO
			Left Outer Join [fin].[Banks] c On b.BankID=c.BankID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@CashID=0 or a.CashID=@CashID)
				and b.DocIDO Is Not Null
		Union
		Select a.DocDate,a.DocLet,a.DocTyp,a.DocPto,a.DocNum,
			EntityID=a.CashID,Description=a.CashName,a.Note,a.StdID,
			b.Amount,Funds='CHP '+b.CheckNum+' '+c.Name
			From [fin].[vCashTransfers] a
			Left Outer Join [fin].[CheckPBook] b On a.DocID=b.DocID
			Left Outer Join [fin].[BankAccounts] c On b.BankID=c.BankID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@CashID=0 or a.CashID=@CashID)
				and b.DocID Is Not Null
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Procedure [fin].[uspRepBankTransfers]
(
	@BanKID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocDate,a.DocLet,a.DocTyp,a.DocPto,a.DocNum,
			EntityID=a.BankID,Description=a.BankName,a.Note,a.StdID,
			b.Amount,Funds=c.Name
			From [fin].[vBankTransfers] a
			Left Outer Join [fin].[TransPBook] b On a.DocID=b.DocID
			Left Outer Join [fin].[BankAccounts] c On b.BankID=c.BankID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@BankID=0 or a.BankID=@BankID)
				and b.DocID Is Not Null
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Procedure [fin].[uspRepDeposits]
(
	@BanKID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocDate,a.DocLet,a.DocTyp,a.DocPto,a.DocNum,a.Amount,
			EntityID=a.BankID,Description=a.BankName,a.Note,a.StdID
			From [fin].[vDeposits] a
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@BankID=0 or a.BankID=@BankID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepPaymentsVarE]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepPaymentsVarE]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepPaymentsVarI]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepPaymentsVarI]
GO

Create Procedure [fin].[uspRepPaymentsVarE]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocDate,a.DocLet,a.DocTyp,a.DocPto,a.DocNum,a.Amount,
			a.Description,a.Note,a.StdID
			From [fin].[PaymentsVarE] a
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Procedure [fin].[uspRepPaymentsVarI]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocDate,a.DocLet,a.DocTyp,a.DocPto,a.DocNum,a.Amount,
			a.Description,a.Note,a.StdID
			From [fin].[PaymentsVarI] a
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
