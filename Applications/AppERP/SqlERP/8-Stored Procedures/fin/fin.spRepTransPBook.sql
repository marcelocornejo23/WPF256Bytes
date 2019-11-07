IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepTransPBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepTransPBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepTransPFReg]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepTransPFReg]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepTransPSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepTransPSupp]
GO

Create Procedure [fin].[uspRepTransPBook]
(
	@BankID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.BankID,a.BankName,a.Currency,a.DocDate,a.TTypeName,a.Amount,
			a.Doc,a.DocIDB,RegDate=b.DocDate,Description=isnull(b.SupplierName,'')
			From [fin].[vTransPBook] a
			Left Outer Join [pur].[vPayments] b On a.DocID=b.DocID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)='OP'
				and (@BankID=0 or a.BankID=@BankID)
		Union
		Select a.BankID,a.BankName,a.Currency,a.DocDate,a.TTypeName,a.Amount,
			a.Doc,a.DocIDB,RegDate=b.DocDate,b.Description
			From [fin].[vTransPBook] a
			Left Outer Join [fin].[PaymentsVarE] b On a.DocID=b.DocID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)='PG'
				and (@BankID=0 or a.BankID=@BankID)
		Union
		Select a.BankID,a.BankName,a.Currency,a.DocDate,a.TTypeName,a.Amount,
			a.Doc,a.DocIDB,RegDate=b.DocDate,Description=isnull(b.BankName,'')
			From [fin].[vTransPBook] a
			Left Outer Join [fin].[vBankTransfers] b On a.DocID=b.DocID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)='TB'
				and (@BankID=0 or a.BankID=@BankID)
		Union
		Select a.BankID,a.BankName,a.Currency,a.DocDate,a.TTypeName,a.Amount,
			a.Doc,a.DocIDB,RegDate=b.DocDate,Description=isnull(b.CashName,'')
			From [fin].[vTransPBook] a
			Left Outer Join [fin].[vCashTransfers] b On a.DocID=b.DocID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)='TC'
				and (@BankID=0 or a.BankID=@BankID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Procedure [fin].[uspRepTransPFReg]
(
	@BankID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.BankID,a.BankName,a.Currency,a.DocDate,a.TTypeName,a.Amount,
			a.Doc,a.DocIDB,RegDate=b.DocDate,Description=isnull(b.SupplierName,'')
			From [fin].[vTransPBook] a
			Left Outer Join [pur].[vPayments] b On a.DocID=b.DocID
			Where b.DocDate>=@DateIni and b.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)='OP'
				and (@BankID=0 or a.BankID=@BankID)
		Union
		Select a.BankID,a.BankName,a.Currency,a.DocDate,a.TTypeName,a.Amount,
			a.Doc,a.DocIDB,RegDate=b.DocDate,b.Description
			From [fin].[vTransPBook] a
			Left Outer Join [fin].[PaymentsVarE] b On a.DocID=b.DocID
			Where b.DocDate>=@DateIni and b.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)='PG'
				and (@BankID=0 or a.BankID=@BankID)
		Union
		Select a.BankID,a.BankName,a.Currency,a.DocDate,a.TTypeName,a.Amount,
			a.Doc,a.DocIDB,RegDate=b.DocDate,Description=isnull(b.BankName,'')
			From [fin].[vTransPBook] a
			Left Outer Join [fin].[vBankTransfers] b On a.DocID=b.DocID
			Where b.DocDate>=@DateIni and b.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)='TB'
				and (@BankID=0 or a.BankID=@BankID)
		Union
		Select a.BankID,a.BankName,a.Currency,a.DocDate,a.TTypeName,a.Amount,
			a.Doc,a.DocIDB,RegDate=b.DocDate,Description=isnull(b.CashName,'')
			From [fin].[vTransPBook] a
			Left Outer Join [fin].[vCashTransfers] b On a.DocID=b.DocID
			Where b.DocDate>=@DateIni and b.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)='TC'
				and (@BankID=0 or a.BankID=@BankID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Procedure [fin].[uspRepTransPSupp]
(
	@BankID int,@SupplierID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.BankID,a.BankName,a.Currency,a.DocDate,a.TTypeName,a.Amount,
			a.Doc,a.DocIDB,RegDate=b.DocDate,
			SupplierID=isnull(b.SupplierID,0),SupplierName=isnull(b.SupplierName,''),
			CityName=isnull(b.CityName,''),ProvCode=isnull(b.ProvCode,'')
			From [fin].[vTransPBook] a
			Left Outer Join [pur].[vPayments] b On a.DocID=b.DocID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)='OP'
				and (@BankID=0 or a.BankID=@BankID)
				and (@SupplierID=0 or b.SupplierID=@SupplierID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO