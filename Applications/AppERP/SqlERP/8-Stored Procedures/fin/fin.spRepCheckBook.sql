IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepCheckPBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepCheckPBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepCheckPFReg]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepCheckPFReg]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepCheckPSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepCheckPSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepCheckPSReg]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepCheckPSReg]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepCheckPVarE]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepCheckPVarE]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepCheckTCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepCheckTCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepCheckTVarI]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepCheckTVarI]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepCheckTDepo]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepCheckTDepo]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepCheckTPend]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepCheckTPend]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepCheckTRech]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepCheckTRech]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspRepCheckTRPen]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspRepCheckTRPen]
GO

Create Procedure [fin].[uspRepCheckPBook]
(
	@BankID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.BankID,a.BankName,a.BanKAccount,a.CityName,a.ProvCode,
			a.CreDate,a.CheckDate,a.CheckNum,a.Amount,a.Doc,
			DocB=case when a.DocIDB=0 or z.DocTyp is null then ''
				else z.DocTyp+z.DocLet+
				Right('00000'+Convert(varchar(5),z.DocPto),5)+
				Right('00000000'+Convert(varchar(8),z.DocNum),8) end
			From [fin].[vCheckPBook] a
			Left Outer Join [fin].[BankStatements] z On a.DocIDB=z.DocID
			Where a.CheckDate>=@DateIni and a.CheckDate<dateadd(dd,1,@DateEnd)
				and (@BankID=0 or a.BankID=@BankID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Procedure [fin].[uspRepCheckPFReg]
(
	@BankID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.BankID,a.BankName,a.BanKAccount,a.CityName,a.ProvCode,
			a.CreDate,a.CheckDate,a.CheckNum,a.Amount,a.Doc,
			DocB=case when a.DocIDB=0 or z.DocTyp is null then ''
				else z.DocTyp+z.DocLet+
				Right('00000'+Convert(varchar(5),z.DocPto),5)+
				Right('00000000'+Convert(varchar(8),z.DocNum),8) end
			From [fin].[vCheckPBook] a
			Left Outer Join [fin].[BankStatements] z On a.DocIDB=z.DocID
			Where a.CreDate>=@DateIni and a.CreDate<dateadd(dd,1,@DateEnd)
				and (@BankID=0 or a.BankID=@BankID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Procedure [fin].[uspRepCheckPSupp]
(
	@SupplierID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.BankID,a.BankName,a.BanKAccount,a.CityName,a.ProvCode,
			a.CreDate,a.CheckDate,a.CheckNum,a.Amount,
			EntityID=b.SupplierID,EntityName=b.SupplierName,
			EntityCityName=b.CityName,EntityProvCode=b.ProvCode,a.Doc,
			DocB=case when a.DocIDB=0 or z.DocTyp is null then ''
				else z.DocTyp+z.DocLet+
				Right('00000'+Convert(varchar(5),z.DocPto),5)+
				Right('00000000'+Convert(varchar(8),z.DocNum),8) end
			From [fin].[vCheckPBook] a
			Left Outer Join [pur].[vPayments] b On a.DocID=b.DocID
			Left Outer Join [fin].[BankStatements] z On a.DocIDB=z.DocID
			Where a.CheckDate>=@DateIni and a.CheckDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)='OP'
				and (@SupplierID=0 or b.SupplierID=@SupplierID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Procedure [fin].[uspRepCheckPSReg]
(
	@SupplierID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.BankID,a.BankName,a.BanKAccount,a.CityName,a.ProvCode,
			a.CreDate,a.CheckDate,a.CheckNum,a.Amount,
			EntityID=b.SupplierID,EntityName=b.SupplierName,
			EntityCityName=b.CityName,EntityProvCode=b.ProvCode,a.Doc,
			DocB=case when a.DocIDB=0 or z.DocTyp is null then ''
				else z.DocTyp+z.DocLet+
				Right('00000'+Convert(varchar(5),z.DocPto),5)+
				Right('00000000'+Convert(varchar(8),z.DocNum),8) end
			From [fin].[vCheckPBook] a
			Left Outer Join [pur].[vPayments] b On a.DocID=b.DocID
			Left Outer Join [fin].[BankStatements] z On a.DocIDB=z.DocID
			Where a.CreDate>=@DateIni and a.CreDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)='OP'
				and (@SupplierID=0 or b.SupplierID=@SupplierID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Procedure [fin].[uspRepCheckPVarE]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.BankID,a.BankName,a.BanKAccount,a.CityName,a.ProvCode,
			a.CreDate,a.CheckDate,a.CheckNum,a.Amount,
			b.Description,a.Doc,
			DocB=case when a.DocIDB=0 or z.DocTyp is null then ''
				else z.DocTyp+z.DocLet+
				Right('00000'+Convert(varchar(5),z.DocPto),5)+
				Right('00000000'+Convert(varchar(8),z.DocNum),8) end
			From [fin].[vCheckPBook] a
			Left Outer Join [fin].[vPaymentsVarE] b On a.DocID=b.DocID
			Left Outer Join [fin].[BankStatements] z On a.DocIDB=z.DocID
			Where a.CheckDate>=@DateIni and a.CheckDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)='PG'
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create or Alter Procedure [fin].[uspRepCheckTCust]
(
	@CustomerID int,@CityID int,@BankID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.BankID,a.BankName,a.CityName,a.ProvCode,
			a.CreDate,a.CheckDate,a.CheckNum,a.Amount,a.Hsa,a.Own,
			EntityID=b.CustomerID,EntityName=b.CustomerName,
			EntityCityName=b.CityName,EntityProvCode=b.ProvCode,a.DocI,
			DocO=case when a.DocIDO=0 then 'EN CARTERA' else a.DocO end
			From [fin].[vCheckTBook] a
			Left Outer Join [sal].[vPayments] b On a.DocIDI=b.DocID
			Where a.CheckDate>=@DateIni and a.CheckDate<dateadd(dd,1,@DateEnd)
				and substring(a.DocI,1,2)='RE'
				and (@CustomerID=0 or b.CustomerID=@CustomerID)
				and (@CityID=0 or a.CityID=@CityID)
				and (@BankID=0 or a.BankID=@BankID)

	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Procedure [fin].[uspRepCheckTVarI]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.BankID,a.BankName,a.CityName,a.ProvCode,
			a.CreDate,a.CheckDate,a.CheckNum,a.Amount,
			b.Description,a.DocI,
			DocO=case when a.DocIDO=0 then 'EN CARTERA' else a.DocO end
			From [fin].[vCheckTBook] a
			Left Outer Join [fin].[vPaymentsVarI] b On a.DocIDI=b.DocID
			Where a.CheckDate>=@DateIni and a.CheckDate<dateadd(dd,1,@DateEnd)
				and substring(a.DocI,1,2)='IV'
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Procedure [fin].[uspRepCheckTDepo]
(
	@BankID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.BankID,a.BankName,a.CityName,a.ProvCode,
			a.CreDate,a.CheckDate,a.CheckNum,a.Amount,
			EntityID=b.BankID,EntityName=b.BankName,
			b.BankAccount,b.BTypeName,a.DocI,a.DocO
			From [fin].[vCheckTBook] a
			Left Outer Join [fin].[vDeposits] b On a.DocIDO=b.DocID
			Where a.CheckDate>=@DateIni and a.CheckDate<dateadd(dd,1,@DateEnd)
				and substring(a.DocO,1,2)='DP'
				and (@BankID=0 or b.BankID=@BankID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create or Alter Procedure [fin].[uspRepCheckTPend]
(
	@CustomerID int,@CityID int,@BankID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.BankID,a.BankName,a.CityName,a.ProvCode,
			a.CreDate,a.CheckDate,a.CheckNum,a.Amount,a.Hsa,a.Own,
			EntityID=case when b.CustomerID is null then a.CustomerID else b.CustomerID end,
			EntityName=isnull(c.Name,'')
			From [fin].[vCheckTBook] a
			Left Outer Join [sal].[Payments] b On a.DocIDI=b.DocID
			Left Outer Join [sal].[Customers] c On 
				case when b.CustomerID is null then a.CustomerID else b.CustomerID end=c.CustomerID
			Where a.CheckDate>=@DateIni and a.CheckDate<dateadd(dd,1,@DateEnd)
				and a.DocIDO=0 and a.StdID=''
				and (@CustomerID=0 or case when b.CustomerID is null then a.CustomerID else b.CustomerID end=@CustomerID)
				and (@CityID=0 or a.CityID=@CityID)
				and (@BankID=0 or a.BankID=@BankID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create or Alter Procedure [fin].[uspRepCheckTRech]
(
	@CustomerID int,@CityID int,@BankID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.BankID,a.BankName,a.CityName,a.ProvCode,
			a.CreDate,a.CheckDate,a.CheckNum,a.Amount,a.Hsa,a.Own,
			EntityID=b.CustomerID,EntityName=b.CustomerName,
			EntityCityName=b.CityName,EntityProvCode=b.ProvCode,
			a.StdID,a.DocI,
			DocO=case when a.DocIDO=0 then 'EN CARTERA' else a.DocO end,
			DocD=case when d.Doc is null then 'PENDIENTE' else d.Doc end
			From [fin].[vCheckTBook] a
			Left Outer Join [sal].[vPayments] b On a.DocIDI=b.DocID
			Left Outer Join [sal].[InvDesCheck] c On a.TBankID=c.TBankID
			Left Outer Join [sal].[Accounts] d On c.DocID=d.DocID
			Where a.CheckDate>=@DateIni and a.CheckDate<dateadd(dd,1,@DateEnd)
				and substring(a.DocI,1,2)='RE' 
				and a.StdID<>' ' 
				and (@CustomerID=0 or b.CustomerID=@CustomerID)
				and (@CityID=0 or a.CityID=@CityID)
				and (@BankID=0 or a.BankID=@BankID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create or Alter Procedure [fin].[uspRepCheckTRPen]
(
	@CustomerID int,@CityID int,@BankID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.BankID,a.BankName,a.CityName,a.ProvCode,
			a.CreDate,a.CheckDate,a.CheckNum,a.Amount,a.Hsa,a.Own,
			EntityID=b.CustomerID,EntityName=b.CustomerName,
			EntityCityName=b.CityName,EntityProvCode=b.ProvCode,
			a.StdID,a.DocI,
			DocO=case when a.DocIDO=0 then 'EN CARTERA' else a.DocO end
			From [fin].[vCheckTBook] a
			Left Outer Join [sal].[vPayments] b On a.DocIDI=b.DocID
			Where a.CheckDate>=@DateIni and a.CheckDate<dateadd(dd,1,@DateEnd)
				and substring(a.DocI,1,2)='RE' 
				and a.StdID='R' 
				and (@CustomerID=0 or b.CustomerID=@CustomerID)
				and (@CityID=0 or a.CityID=@CityID)
				and (@BankID=0 or a.BankID=@BankID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
