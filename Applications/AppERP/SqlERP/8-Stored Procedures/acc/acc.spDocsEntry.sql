IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdDocsEntry]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdDocsEntry]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetDocsEntry]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetDocsEntry]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdDocsTaxes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdDocsTaxes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetDocsTaxes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetDocsTaxes]
GO

Create Procedure [acc].[uspUpdDocsEntry]
(
	@DocTyp char(2),@DocID int,
	@XmlPath varchar(100),@XmlEntity nvarchar(max),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Delete From [acc].[Entries] Where DocID=@DocID

			Declare @EntDesc varchar(100),@SubDiaID int,@EntDate smalldatetime
			If @DocTyp='FC'
				Select @SubDiaID=1,@EntDate=RegDate,
					@EntDesc=Doc+DocLet+
						Right('00000'+Convert(varchar(5),DocPto),5)+
						Right('00000000'+Convert(varchar(8),DocNum),8)+
					' ('+Right('00000'+Convert(varchar(5),SupplierID),5)+
					') '+SupplierName
					From [pur].[vInvoices] Where DocID=@DocID
			If @DocTyp='FV'
				Select @SubDiaID=3,@EntDate=DocDate,
					@EntDesc=Doc+DocLet+
						Right('00000'+Convert(varchar(5),DocPto),5)+
						Right('00000000'+Convert(varchar(8),DocNum),8)+
					' ('+Right('00000'+Convert(varchar(5),CustomerID),5)+
					') '+CustomerName
					From [sal].[vInvoices] Where DocID=@DocID
			If @DocTyp='RE'
				Select @SubDiaID=2,@EntDate=DocDate,
					@EntDesc=@DocTyp+DocLet+
						Right('00000'+Convert(varchar(5),DocPto),5)+
						Right('00000000'+Convert(varchar(8),DocNum),8)+
					' ('+Right('00000'+Convert(varchar(5),CustomerID),5)+
					') '+CustomerName
					From [sal].[vPayments] Where DocID=@DocID
			If @DocTyp='OP'
				Select @SubDiaID=2,@EntDate=DocDate,
					@EntDesc=@DocTyp+DocLet+
						Right('00000'+Convert(varchar(5),DocPto),5)+
						Right('00000000'+Convert(varchar(8),DocNum),8)+
					' ('+Right('00000'+Convert(varchar(5),SupplierID),5)+
					') '+SupplierName
					From [pur].[vPayments] Where DocID=@DocID
			If @DocTyp='DP'
				Select @SubDiaID=2,@EntDate=DocDate,
					@EntDesc=@DocTyp+DocLet+
						Right('00000'+Convert(varchar(5),DocPto),5)+
						Right('00000000'+Convert(varchar(8),DocNum),8)+
					' ('+Right('00000'+Convert(varchar(5),BankID),5)+
					') '+BankName
					From [fin].[vDeposits] Where DocID=@DocID
			If @DocTyp='TB'
				Select @SubDiaID=2,@EntDate=DocDate,
					@EntDesc=@DocTyp+DocLet+
						Right('00000'+Convert(varchar(5),DocPto),5)+
						Right('00000000'+Convert(varchar(8),DocNum),8)+
					' ('+Right('00000'+Convert(varchar(5),BankID),5)+
					') '+BankName
					From [fin].[vBankTransfers] Where DocID=@DocID
			If @DocTyp='TC'
				Select @SubDiaID=2,@EntDate=DocDate,
					@EntDesc=@DocTyp+DocLet+
						Right('00000'+Convert(varchar(5),DocPto),5)+
						Right('00000000'+Convert(varchar(8),DocNum),8)+
					' ('+Right('00000'+Convert(varchar(5),CashID),5)+
					') '+CashName
					From [fin].[vCashTransfers] Where DocID=@DocID
			If @DocTyp='PG'
				Select @SubDiaID=2,@EntDate=DocDate,
					@EntDesc=@DocTyp+DocLet+
						Right('00000'+Convert(varchar(5),DocPto),5)+
						Right('00000000'+Convert(varchar(8),DocNum),8)+
					' '+substring(Description,1,84)
					From [fin].[PaymentsVarE] Where DocID=@DocID
			If @DocTyp='IV'
				Select @SubDiaID=2,@EntDate=DocDate,
					@EntDesc=@DocTyp+DocLet+
						Right('00000'+Convert(varchar(5),DocPto),5)+
						Right('00000000'+Convert(varchar(8),DocNum),8)+
					' '+substring(Description,1,84)
					From [fin].[PaymentsVarI] Where DocID=@DocID
			If @DocTyp='CB'
				Select @SubDiaID=2,@EntDate=DocDate,
					@EntDesc=@DocTyp+DocLet+
						Right('00000'+Convert(varchar(5),DocPto),5)+
						Right('00000000'+Convert(varchar(8),DocNum),8)+
					' ('+Right('00000'+Convert(varchar(5),BankID),5)+
					') '+BankName
					From [fin].[vBankStatements] Where DocID=@DocID

			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @Amount money
			Select @Amount=sum(Amount)
				From OpenXml (@iDoc,@XmlPath,2) 
				With (Amount money)
			If @Amount>0
				Begin
					Insert Into [acc].[Entries]
						(EntDate,EntDesc,SubDiaID,DocID,CreUser)
						Values (@EntDate,@EntDesc,@SubDiaID,@DocID,@UserLog)
					Declare @EntryID int=(Select Scope_Identity())
					Insert Into [acc].[EntriesDetail]
						(EntryID,AccountID,IsDebit,Amount)
						Select @EntryID,AccountID,IsDebit,Amount
							From OpenXml (@iDoc,@XmlPath,2) 
							With (AccountID char(7),IsDebit bit,Amount money)
				End
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspGetDocsEntry] 
	(
		@DocID int
	)
As
Begin
	Select b.AccountID,AccountName=isnull(c.Name,''),b.IsDebit,b.Amount
		From [acc].[Entries] a
		Left Outer Join [acc].[EntriesDetail] b On a.EntryID=b.EntryID
		Left Outer Join [acc].[Accounts] c On b.AccountID=c.AccountID
		Where a.DocID=@DocID
End
GO

Create Or Alter Procedure [acc].[uspUpdDocsTaxes]
(
	@DocID int,@XmlPath varchar(100),
	@XmlEntity nvarchar(max),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Delete From [acc].[TaxBook] Where DocID=@DocID
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[TaxBook]
				(DocID,TaxID,Tasa,AmountGrav,AmountTax,Coeficiente)
				Select @DocID,TaxID,Tasa,AmountGrav,AmountTax,Coeficiente
					From OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Tasa smallmoney,AmountGrav money,
						AmountTax money,Coeficiente smallmoney,
						AmountZero bit)
					Where AmountTax>0 or AmountZero=1
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspGetDocsTaxes] 
	(
		@DocID int
	)
As
Begin
	Select a.DocID,a.TaxID,TaxName=isnull(b.Name,''),
		ShortName=isnull(b.ShortName,''),b.General,b.TaxTypeID,
		a.Tasa,a.AmountGrav,a.AmountTax,a.Coeficiente,
		b.AccountID,AccountName=isnull(c.Name,'')
		From [acc].[TaxBook] a
		Left Outer Join [acc].[Taxes] b On a.TaxID=b.TaxID
		Left Outer Join [acc].[Accounts] c On b.AccountID=c.AccountID
		Where a.DocID=@DocID
End
GO



