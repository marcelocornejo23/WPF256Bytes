IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepTransTPend]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepTransTPend]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepTransTBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepTransTBook]
GO

Create Procedure [fin].[uspRepTransTPend]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.BankID,a.BankName,a.Currency,a.BankDate,
			a.TTypeID,a.TTypeName,a.Amount,a.DocI,a.Note,a.Received
			From [fin].[vTransTBook] a
			Where a.BankDate>=@DateIni and a.BankDate<dateadd(dd,1,@DateEnd)
				and a.DocIDO=0
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Procedure [fin].[uspRepTransTBook]
(
	@CustomerID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.BankID,a.BankName,a.Currency,a.BankDate,
			a.TTypeID,a.TTypeName,a.Amount,a.DocI,a.DocO,
			b.CustomerID,b.CustomerName,b.CityName,b.ProvinceID
			From [fin].[vTransTBook] a
			Left Outer Join [sal].[vPayments] b On a.DocIDO=b.DocID
			Where a.BankDate>=@DateIni and a.BankDate<dateadd(dd,1,@DateEnd)
				and substring(a.DocO,1,2)='RE'
				and (@CustomerID=0 or b.CustomerID=@CustomerID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
