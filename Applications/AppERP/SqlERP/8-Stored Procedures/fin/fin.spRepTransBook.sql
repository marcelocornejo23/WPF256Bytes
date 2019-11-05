IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepTransTPend]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepTransTPend]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepTransTBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepTransTBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepTransPBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepTransPBook]
GO

Create Procedure [fin].[uspRepTransTPend]
(
	@BankID int,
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
				and (@BankID=0 or a.BankID=@BankID)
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
	@BankID int,@CustomerID int,@SPersonID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.BankID,a.BankName,a.Currency,a.BankDate,
			a.TTypeID,a.TTypeName,a.Amount,a.DocI,a.DocO,
			CustomerID=isnull(b.CustomerID,0),CustomerName=isnull(b.CustomerName,''),
			CityName=isnull(b.CityName,''),ProvCode=isnull(b.ProvCode,''),
			SPersonID=isnull(c.SPersonID,0),SPersonName=isnull(d.Name,'')
			From [fin].[vTransTBook] a
			Left Outer Join [sal].[vPayments] b On a.DocIDO=b.DocID
			Left Outer Join [sal].[vCustomersBase] c On b.CustomerID=c.CustomerID
			Left Outer Join [sal].[SalesPersons] d On c.SPersonID=d.SPersonID
			Where a.BankDate>=@DateIni and a.BankDate<dateadd(dd,1,@DateEnd)
				and substring(a.DocO,1,2)='RE'
				and (@BankID=0 or a.BankID=@BankID)
				and (@CustomerID=0 or b.CustomerID=@CustomerID)
				and (@SPersonID=0 or c.SPersonID=@SPersonID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

