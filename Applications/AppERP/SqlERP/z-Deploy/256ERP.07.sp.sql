IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetAccounts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddCrudAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspAddCrudAccounts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspUpdCrudAccounts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelCrudAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspDelCrudAccounts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActCrudAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspActCrudAccounts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetCrudAccounts]
GO

Create Procedure [acc].[uspGetAccounts]
As
Begin
	Select AccountID,Name,Active=case when Entries=0 then 0 else Active end
		From [acc].[Accounts]
		Where Enabled=1
End	
GO

Create Procedure [acc].[uspAddCrudAccounts]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[Accounts]
				(AccountID,Name,Active,Entries,CreUser)
				Select AccountID,Name,Active,Entries,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AccountID char(7),Name char(40),
					Active bit,Entries bit)
			Set @RetVal=(Select Top 1 AccountID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AccountID char(7)))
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

Create Procedure [acc].[uspUpdCrudAccounts]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [acc].[Accounts]
				Set Name=x.Name,Active=x.Active,Entries=x.Entries,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[Accounts] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AccountID char(7),Name char(40),
					Active bit,Entries bit) x
				Where a.AccountID=x.AccountID	
			Set @Flag=@@Rowcount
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

Create Procedure [acc].[uspDelCrudAccounts] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [acc].[Accounts]
			Where AccountID In (Select AccountID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (AccountID char(7)))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [acc].[uspActCrudAccounts] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [acc].[Accounts] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [acc].[Accounts]
			Where AccountID In (Select AccountID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (AccountID char(7)))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [acc].[uspGetCrudAccounts] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[Accounts]'
		Set @Columns='AccountID,name,active,enabled,entries,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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
	@DocType char(2),@DocID int,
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
			If @DocType='FC'
				Select @SubDiaID=1,@EntDate=RegDate,
					@EntDesc=Doc+DocLet+
						Right('0000'+Convert(varchar(4),DocPto),4)+
						Right('00000000'+Convert(varchar(8),DocNum),8)+
					' ('+Right('00000'+Convert(varchar(5),SupplierID),5)+
					') '+SupplierName
					From [pur].[vInvoices] Where DocID=@DocID
			If @DocType='FV'
				Select @SubDiaID=3,@EntDate=DocDate,
					@EntDesc=Doc+DocLet+
						Right('0000'+Convert(varchar(4),DocPto),4)+
						Right('00000000'+Convert(varchar(8),DocNum),8)+
					' ('+Right('00000'+Convert(varchar(5),CustomerID),5)+
					') '+CustomerName
					From [sal].[vInvoices] Where DocID=@DocID
			--If @DocType='RE'
			--	Select @SubDiaID=2,@EntDate=DocDate,
			--		@EntDesc='RE'+'X'+dbo.ufnStrZero(DocPto,4)+dbo.ufnStrZero(DocNum,8)+
			--		' ('+dbo.ufnStrZero(CustomerID,5)+') '+CustomerName
			--		From [pur].[vPayments] Where DocID=@DocID
			--If @DocType='OP'
			--	Select @SubDiaID=2,@EntDate=DocDate,
			--		@EntDesc='OP'+'X'+dbo.ufnStrZero(DocPto,4)+dbo.ufnStrZero(DocNum,8)+
			--		' ('+dbo.ufnStrZero(SupplierID,5)+') '+SupplierName
			--		From [pur].[vPayments] Where DocID=@DocID
			--If @DocType='DP'
			--	Select @SubDiaID=2,@EntDate=DocDate,
			--		@EntDesc='DP'+'X'+dbo.ufnStrZero(DocPto,4)+dbo.ufnStrZero(DocNum,8)+
			--		' ('+dbo.ufnStrZero(BankID,5)+') '+BankName
			--		From [fin].[vDeposits] Where DocID=@DocID
			--If @DocType='TB'
			--	Select @SubDiaID=2,@EntDate=DocDate,
			--		@EntDesc='TB'+'X'+dbo.ufnStrZero(DocPto,4)+dbo.ufnStrZero(DocNum,8)+
			--		' ('+dbo.ufnStrZero(BankID,5)+') '+BankName
			--		From [fin].[vTransBank] Where DocID=@DocID
			--If @DocType='TC'
			--	Select @SubDiaID=2,@EntDate=DocDate,
			--		@EntDesc='TC'+'X'+dbo.ufnStrZero(DocPto,4)+dbo.ufnStrZero(DocNum,8)+
			--		' ('+dbo.ufnStrZero(CashID,5)+') '+CashName
			--		From [fin].[vTransCash] Where DocID=@DocID
			--If @DocType='PV'
			--	Select @SubDiaID=2,@EntDate=DocDate,
			--		@EntDesc='PV'+'X'+dbo.ufnStrZero(DocPto,4)+dbo.ufnStrZero(DocNum,8)+
			--		Description
			--		From [fin].[PaymentVarE] Where DocID=@DocID
			--If @DocType='IV'
			--	Select @SubDiaID=2,@EntDate=DocDate,
			--		@EntDesc='IV'+'X'+dbo.ufnStrZero(DocPto,4)+dbo.ufnStrZero(DocNum,8)+
			--		Description
			--		From [fin].[PaymentVarI] Where DocID=@DocID

			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[Entries]
				(EntDate,EntDesc,SubDiaID,DocID,CreUser)
				Values (@EntDate,@EntDesc,@SubDiaID,@DocID,@UserLog)
			Declare @EntryID int=(Select Scope_Identity())
			Insert Into [acc].[EntriesDetail]
				(EntryID,AccountID,IsDebit,Amount)
				Select @EntryID,AccountID,IsDebit,Amount
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AccountID char(7),IsDebit bit,Amount money)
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

Create Procedure [acc].[uspUpdDocsTaxes]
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
						AmountTax money,Coeficiente smallmoney)
					Where AmountTax>0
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetEntries]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetEntries]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddDocsEntries]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspAddDocsEntries]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdDocsEntries]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdDocsEntries]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelDocsEntries]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspDelDocsEntries]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActDocsEntries]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspActDocsEntries]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetDocsEntriesDetails]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetDocsEntriesDetails]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetDocsEntries]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetDocsEntries]
GO

Create Procedure [acc].[uspGetEntries]
As
Begin
	Select entryid,entdesc,entdate,docid,closed,
		subdiaid,subdianame,stdid
		From [acc].[vEntries] a
End	
GO

Create Procedure [acc].[uspAddDocsEntries]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathDetail varchar(100),@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[Entries]
				(EntDate,EntDesc,SubDiaID,DocID,StdID,Closed,CreUser)
				Select EntDate,EntDesc,SubDiaID,DocID,StdID,Closed,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (EntDate smalldatetime,EntDesc varchar(100),
						SubDiaID int,DocID int,StdID char(1),Closed bit)
			Declare @EntryID int=(Select Scope_Identity())
			Set @RetVal=Convert(char(12),(@EntryID))
			Insert Into [acc].[EntriesDetail]
				(EntryID,AccountID,IsDebit,Amount)
				Select @EntryID,AccountID,IsDebit,Amount
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (AccountID char(7),IsDebit bit,Amount money)
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspUpdDocsEntries]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathDetail varchar(100),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @EntryID int=(Select EntryID From OpenXml 
				(@iDoc,@XmlPath,2) With (EntryID int))
			Update [acc].[Entries]
				Set EntDate=x.EntDate,EntDesc=x.EntDesc,
					SubDiaID=x.SubDiaID,StdID=x.StdID,Closed=x.Closed,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[Entries] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (EntryID int,EntDate smalldatetime,EntDesc varchar(100),
						SubDiaID int,DocID int,StdID char(1),Closed bit) x
				Where a.EntryID=x.EntryID	
			Set @Flag=@@Rowcount
			Delete From [acc].[EntriesDetail] Where EntryID=@EntryID
			Insert Into [acc].[EntriesDetail]
				(EntryID,AccountID,IsDebit,Amount)
				Select @EntryID,AccountID,IsDebit,Amount
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (AccountID char(7),IsDebit bit,Amount money)
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspDelDocsEntries] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [acc].[Entries]
			Where EntryID In (Select EntryID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (EntryID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspGetDocsEntries] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[vEntries]'
		Set @Columns='entryid,entdate,entdesc,subdiaid,docid,
			stdid,closed,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

Create Procedure [acc].[uspActDocsEntries] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [acc].[Entries] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [acc].[Entries]
			Where EntryID In (Select EntryID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (EntryID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspGetDocsEntriesDetails] 
	(
		@EntryID int
	)
As
Begin
	Select b.AccountID,AccountName=isnull(c.Name,''),
		AmountDeb=case when b.IsDebit=1 then b.Amount else 0 end,
		AmountHab=case when b.IsDebit=1 then 0 else b.Amount end
		From [acc].[Entries] a
		Left Outer Join [acc].[EntriesDetail] b On a.EntryID=b.EntryID
		Left Outer Join [acc].[Accounts] c On b.AccountID=c.AccountID
		Where a.EntryID=@EntryID
End
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetIngBrutosTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetIngBrutosTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddCrudIngBrutosTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspAddCrudIngBrutosTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudIngBrutosTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspUpdCrudIngBrutosTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelCrudIngBrutosTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspDelCrudIngBrutosTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActCrudIngBrutosTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspActCrudIngBrutosTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudIngBrutosTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetCrudIngBrutosTypes]
GO

Create Procedure [acc].[uspGetIngBrutosTypes]
As
Begin
	Select IngBTypeID,Name
		From [acc].[IngBrutosTypes]
End	
GO

Create Procedure [acc].[uspAddCrudIngBrutosTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[IngBrutosTypes]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [acc].[uspUpdCrudIngBrutosTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [acc].[IngBrutosTypes]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[IngBrutosTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (IngBTypeID int,Name char(30)) x
				Where a.IngBTypeID=x.IngBTypeID	
			Set @Flag=@@Rowcount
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

Create Procedure [acc].[uspDelCrudIngBrutosTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [acc].[IngBrutosTypes]
			Where IngBTypeID In (Select IngBTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (IngBTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [acc].[uspGetCrudIngBrutosTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[IngBrutosTypes]'
		Set @Columns='IngBTypeID,name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetInscGciasTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetInscGciasTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddCrudInscGciasTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspAddCrudInscGciasTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudInscGciasTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspUpdCrudInscGciasTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelCrudInscGciasTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspDelCrudInscGciasTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActCrudInscGciasTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspActCrudInscGciasTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudInscGciasTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetCrudInscGciasTypes]
GO


Create Procedure [acc].[uspGetInscGciasTypes]
As
Begin
	Select GciaTypeID,Name
		From [acc].[InscGciasTypes]
End	
GO

Create Procedure [acc].[uspAddCrudInscGciasTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[InscGciasTypes]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [acc].[uspUpdCrudInscGciasTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [acc].[InscGciasTypes]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[InscGciasTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (GciaTypeID int,Name char(30)) x
				Where a.GciaTypeID=x.GciaTypeID	
			Set @Flag=@@Rowcount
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

Create Procedure [acc].[uspDelCrudInscGciasTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [acc].[InscGciasTypes]
			Where GciaTypeID In (Select GciaTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (GciaTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [acc].[uspGetCrudInscGciasTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[InscGciasTypes]'
		Set @Columns='GciaTypeID,name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetIva]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetIva]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddCrudIva]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspAddCrudIva]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudIva]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspUpdCrudIva]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelCrudIva]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspDelCrudIva]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActCrudIva]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspActCrudIva]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudIva]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetCrudIva]
GO

Create Procedure [acc].[uspGetIva]
As
Begin
	Select IvaID,Name
		From [acc].[Iva]
End	
GO

Create Procedure [acc].[uspAddCrudIva]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[Iva]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [acc].[uspUpdCrudIva]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [acc].[Iva]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[Iva] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (IvaID int,Name char(30)) x
				Where a.IvaID=x.IvaID	
			Set @Flag=@@Rowcount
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

Create Procedure [acc].[uspDelCrudIva] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [acc].[Iva]
			Where IvaID In (Select IvaID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (IvaID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [acc].[uspGetCrudIva] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[Iva]'
		Set @Columns='IvaID,name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetIvaTasas]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetIvaTasas]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddCrudIvaTasas]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspAddCrudIvaTasas]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudIvaTasas]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspUpdCrudIvaTasas]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelCrudIvaTasas]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspDelCrudIvaTasas]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActCrudIvaTasas]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspActCrudIvaTasas]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudIvaTasas]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetCrudIvaTasas]
GO

Create Procedure [acc].[uspGetIvaTasas]
(
	@TaxGroupID int
)
As
Begin
	Select IvaTasaID,Name,Tasa,IvaTypeID,IvaTypeName
		From [acc].[vIvaTasas]
		Where (@TaxGroupID=0) Or
			(@TaxGroupID=1 and ActiveSal=1) Or 
			(@TaxGroupID=2 and ActivePur=1)
End	
GO

Create Procedure [acc].[uspAddCrudIvaTasas]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[IvaTasas]
				(Name,Tasa,ActiveSal,ActivePur,IvaTypeID,IvaBookGral,CreUser)
				Select Name,Tasa,ActiveSal,ActivePur,IvaTypeID,IvaBookGral,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Tasa smallmoney,IvaBookGral bit,
						ActiveSal bit,ActivePur bit,IvaTypeID tinyint)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [acc].[uspUpdCrudIvaTasas]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [acc].[IvaTasas]
				Set Name=x.Name,Tasa=x.Tasa,
					ActiveSal=x.ActiveSal,ActivePur=x.ActivePur,
					IvaTypeID=x.IvaTypeID,IvaBookGral=x.IvaBookGral,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[IvaTasas] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (IvaTasaID int,Name char(30),Tasa smallmoney,
					ActiveSal bit,ActivePur bit,IvaTypeID tinyint,
					IvaBookGral bit) x
				Where a.IvaTasaID=x.IvaTasaID	
			Set @Flag=@@Rowcount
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

Create Procedure [acc].[uspDelCrudIvaTasas] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [acc].[IvaTasas]
			Where IvaTasaID In (Select IvaTasaID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (IvaTasaID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [acc].[uspGetCrudIvaTasas] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Set @Condition=replace(@Condition,',','.')
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[vIvaTasas]'
		Set @Columns='IvaTasaID,name,tasa,activesal,activepur,ivabookgral,
			ivatypeid,ivatypename,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetIvaTasaTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetIvaTasaTypes]
GO

Create Procedure [acc].[uspGetIvaTasaTypes]
As
Begin
	Select IvaTypeID,Name
		From [acc].[IvaTasaTypes]
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetRegsParIngBrutos]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetRegsParIngBrutos]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdRegsParIngBrutos]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdRegsParIngBrutos]
GO

Create Procedure [acc].[uspGetRegsParIngBrutos] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ProvinceID,ProvinceName=a.name,
			AccVtaID=isnull(b.AccVtaID,''),
			AccVtaName=isnull(c.Name,''),
			TaxPerID=isnull(b.TaxPerID,0),
			TaxPerName=isnull(d.Name,''),
			TaxRetID=isnull(b.TaxRetID,0),
			TaxRetName=isnull(e.Name,''),
			AgentPer=isnull(b.AgentPer,0),
			AgentRet=isnull(b.AgentRet,0),
			ExentPer=isnull(b.ExentPer,0),
			ExentRet=isnull(b.ExentRet,0),
			Tasa1Per=isnull(b.Tasa1Per,0),
			IMin1Per=isnull(b.IMin1Per,0),
			Tasa2Per=isnull(b.Tasa2Per,0),
			IMin2Per=isnull(b.IMin2Per,0),
			Tasa1Ret=isnull(b.Tasa1Ret,0),
			IMin1Ret=isnull(b.IMin1Ret,0),
			Tasa2Ret=isnull(b.Tasa2Ret,0),
			IMin2Ret=isnull(b.IMin2Ret,0),
			Adelanto=isnull(b.Adelanto,0),
			TasaAdel=isnull(b.TasaAdel,0),
			CoefAdel=isnull(b.CoefAdel,0)
			From [gen].[Provinces] a
			Left Outer Join [acc].[ParIngBrutos] b On a.ProvinceID=b.ProvinceID
			Left Outer Join [acc].[Accounts] c On b.AccVtaID=c.AccountID
			Left Outer Join [acc].[Taxes] d On b.TaxPerID=d.TaxID
			Left Outer Join [acc].[Taxes] e On b.TaxRetID=e.TaxID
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

Create Procedure [acc].[uspUpdRegsParIngBrutos]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [acc].[ParIngBrutos]
				Set AccVtaID=x.AccVtaID,Adelanto=x.Adelanto,
					TaxPerID=x.TaxPerID,TaxRetID=x.TaxRetID,
					AgentPer=x.AgentPer,AgentRet=x.AgentRet,
					ExentPer=x.ExentPer,ExentRet=x.ExentRet,
				    Tasa1Per=x.Tasa1Per,IMin1Per=x.IMin1Per,
				    Tasa2Per=x.Tasa2Per,IMin2Per=x.IMin2Per,
				    Tasa1Ret=x.Tasa1Ret,IMin1Ret=x.IMin1Ret,
				    Tasa2Ret=x.Tasa2Ret,IMin2Ret=x.IMin2Ret,
					TasaAdel=x.TasaAdel,CoefAdel=x.CoefAdel,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[ParIngBrutos] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ProvinceID char(2),AccVtaID char(7),
						TaxPerID int,TaxRetID int,
						AgentPer bit,AgentRet bit,
						ExentPer bit,ExentRet bit,
						Tasa1Per money,IMin1Per money,
						Tasa2Per money,IMin2Per money,
						Tasa1Ret money,IMin1Ret money,
						Tasa2Ret money,IMin2Ret money,
						Adelanto bit,TasaAdel money,CoefAdel money) x
				Where a.ProvinceID=x.ProvinceID	
			Insert Into [acc].[ParIngBrutos]
				(ProvinceID,AccVtaID,TaxPerID,TaxRetID,
					AgentPer,AgentRet,ExentPer,ExentRet,
					Tasa1Per,IMin1Per,Tasa2Per,IMin2Per,
					Tasa1Ret,IMin1Ret,Tasa2Ret,IMin2Ret,
					Adelanto,TasaAdel,CoefAdel)
				Select x.ProvinceID,x.AccVtaID,x.TaxPerID,x.TaxRetID,
					x.AgentPer,x.AgentRet,x.ExentPer,x.ExentRet,
					X.Tasa1Per,x.IMin1Per,x.Tasa2Per,x.IMin2Per,
					x.Tasa1Ret,x.IMin1Ret,x.Tasa2Ret,x.IMin2Ret,
					x.Adelanto,x.TasaAdel,x.CoefAdel
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProvinceID char(2),AccVtaID char(7),
						TaxPerID int,TaxRetID int,
						AgentPer bit,AgentRet bit,
						ExentPer bit,ExentRet bit,
						Tasa1Per money,IMin1Per money,
						Tasa2Per money,IMin2Per money,
						Tasa1Ret money,IMin1Ret money,
						Tasa2Ret money,IMin2Ret money,
						Adelanto bit,TasaAdel money,CoefAdel money) x
					Left Outer Join [acc].[ParIngBrutos] y On x.ProvinceID=y.ProvinceID
					Where y.ProvinceID Is Null
			Set @Flag=@@Rowcount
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetPaymentTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetPaymentTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddCrudPaymentTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspAddCrudPaymentTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudPaymentTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdCrudPaymentTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelCrudPaymentTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspDelCrudPaymentTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActCrudPaymentTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspActCrudPaymentTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudPaymentTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetCrudPaymentTypes]
GO


Create Procedure [acc].[uspGetPaymentTypes]
As
Begin
	Select PayTypeID,Name,LimCred
		From [acc].[PaymentTypes]
End	
GO

Create Procedure [acc].[uspAddCrudPaymentTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[PaymentTypes]
				(Name,LimCred,CreUser)
				Select Name,LimCred,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),LimCred bit)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [acc].[uspUpdCrudPaymentTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [acc].[PaymentTypes]
				Set Name=x.Name,LimCred=x.LimCred,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[PaymentTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PayTypeID int,Name char(30),LimCred bit) x
				Where a.PayTypeID=x.PayTypeID	
			Set @Flag=@@Rowcount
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

Create Procedure [acc].[uspDelCrudPaymentTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [acc].[PaymentTypes]
			Where PayTypeID In (Select PayTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PayTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [acc].[uspGetCrudPaymentTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[PaymentTypes]'
		Set @Columns='PayTypeID,name,limcred,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudPercepcionesIBCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdCrudPercepcionesIBCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudPercepcionesIBCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetCrudPercepcionesIBCust]
GO

Create Procedure [acc].[uspGetCrudPercepcionesIBCust] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.TaxID,TaxName=a.Name,
			CustomerID=isnull(b.CustomerID,0),Tasa=isnull(b.Tasa,0)
			From [acc].[Taxes] a
			Left Outer Join [acc].[PercepcionesIBCust] b On a.TaxID=b.TaxID
				and b.CustomerID=@EntityID
			Where a.TaxGroupID=1 and a.TaxTypeID=3 and a.Active=1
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

Create Procedure [acc].[uspUpdCrudPercepcionesIBCust]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [acc].[PercepcionesIBCust]
				Where CustomerID=@EntityID and TaxID Not In
					(Select TaxID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (TaxID int)) 
			Update [acc].[PercepcionesIBCust]
				Set Tasa=x.Tasa,UpdUser=@UserLog,UpdDate=getdate()
				From [acc].[PercepcionesIBCust] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Tasa smallmoney) x
				Where a.CustomerID=@EntityID and a.TaxID=x.TaxID
			Insert Into [acc].[PercepcionesIBCust]
				(CustomerID,TaxID,Tasa,UpdUser)
				Select @EntityID,x.TaxID,x.Tasa,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Tasa smallmoney) x
					Left Outer Join [acc].[PercepcionesIBCust] y On 
						@EntityID=y.CustomerID and x.TaxID=y.TaxID
					Where y.CustomerID Is Null
			Set @Flag=@@Rowcount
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudRetencionesIBSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdCrudRetencionesIBSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudRetencionesIBSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetCrudRetencionesIBSupp]
GO

Create Procedure [acc].[uspGetCrudRetencionesIBSupp] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.TaxID,TaxName=a.Name,SupplierID=isnull(b.SupplierID,0),
			Tasa=isnull(b.Tasa,0),Coeficiente=isnull(b.Coeficiente,0)
			From [acc].[Taxes] a
			Left Outer Join [acc].[RetencionesIBSupp] b On a.TaxID=b.TaxID
				and b.SupplierID=@EntityID
			Where a.TaxGroupID=4 and a.TaxTypeID=10 and a.Active=1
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

Create Procedure [acc].[uspUpdCrudRetencionesIBSupp]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [acc].[RetencionesIBSupp]
				Where SupplierID=@EntityID and TaxID Not In
					(Select TaxID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (TaxID int)) 
			Update [acc].[RetencionesIBSupp]
				Set Tasa=x.Tasa,Coeficiente=x.Coeficiente,
					UpdUser=@UserLog,UpdDate=getdate()
				From [acc].[RetencionesIBSupp] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Tasa smallmoney,Coeficiente smallmoney) x
				Where a.SupplierID=@EntityID and a.TaxID=x.TaxID
			Insert Into [acc].[RetencionesIBSupp]
				(SupplierID,TaxID,Tasa,Coeficiente,UpdUser)
				Select @EntityID,x.TaxID,x.Tasa,x.Coeficiente,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Tasa smallmoney,Coeficiente smallmoney) x
					Left Outer Join [acc].[RetencionesIBSupp] y On 
						@EntityID=y.SupplierID and x.TaxID=y.TaxID
					Where y.SupplierID Is Null
			Set @Flag=@@Rowcount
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetSubDialy]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetSubDialy]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddCrudSubDialy]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspAddCrudSubDialy]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudSubDialy]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspUpdCrudSubDialy]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelCrudSubDialy]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspDelCrudSubDialy]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActCrudSubDialy]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspActCrudSubDialy]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudSubDialy]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetCrudSubDialy]
GO

Create Procedure [acc].[uspGetSubDialy]
As
Begin
	Select SubDiaID,Name
		From [acc].[SubDialy]
End	
GO

Create Procedure [acc].[uspAddCrudSubDialy]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[SubDialy]
				(Name,EntryNo,CreUser)
				Select Name,EntryNo,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),EntryNo int)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [acc].[uspUpdCrudSubDialy]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [acc].[SubDialy]
				Set Name=x.Name,EntryNo=x.EntryNo,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[SubDialy] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (SubDiaID int,Name char(30),EntryNo int) x
				Where a.SubDiaID=x.SubDiaID	
			Set @Flag=@@Rowcount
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

Create Procedure [acc].[uspDelCrudSubDialy] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [acc].[SubDialy]
			Where SubDiaID In (Select SubDiaID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (SubDiaID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [acc].[uspGetCrudSubDialy] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[SubDialy]'
		Set @Columns='SubDiaID,name,entryno,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetTaxes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetTaxes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddCrudTaxes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspAddCrudTaxes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudTaxes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdCrudTaxes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelCrudTaxes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspDelCrudTaxes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActCrudTaxes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspActCrudTaxes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudTaxes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetCrudTaxes]
GO

Create Procedure [acc].[uspGetTaxes]
(
	@TaxGroupID int,@TaxTypeID int
)
As
Begin
	Select a.TaxID,a.Name,a.ShortName,a.TaxTypeID,a.General,
		a.AccountID,AccountName=isnull(b.Name,'')
		From [acc].[Taxes] a
		Left Outer Join [acc].[Accounts] b On a.AccountID=b.AccountID
		Where (a.TaxGroupID=@TaxGroupID 
			and (a.TaxTypeID=@TaxTypeID Or @TaxTypeID=0)
			and a.Active=1) and a.Enabled=1
End	
GO

Create Procedure [acc].[uspAddCrudTaxes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[Taxes]
				(Name,ShortName,Active,General,TaxTypeID,TaxGroupID,AccountID,CreUser)
				Select Name,ShortName,Active,General,TaxTypeID,TaxGroupID,AccountID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(40),ShortName varchar(20),
					Active bit,General bit,TaxTypeID tinyint,
					TaxGroupID tinyint,AccountID char(7))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [acc].[uspUpdCrudTaxes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [acc].[Taxes]
				Set Name=x.Name,ShortName=x.ShortName,Active=x.Active,General=x.General,
					TaxTypeID=x.TaxTypeID,TaxGroupID=x.TaxGroupID,AccountID=x.AccountID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[Taxes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Name char(40),ShortName varchar(20),
					Active bit,General bit,TaxTypeID tinyint,
					TaxGroupID tinyint,AccountID char(7)) x
				Where a.TaxID=x.TaxID	
			Set @Flag=@@Rowcount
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

Create Procedure [acc].[uspDelCrudTaxes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [acc].[Taxes]
			Where TaxID In (Select TaxID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (TaxID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [acc].[uspGetCrudTaxes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[Taxes]'
		Set @Columns='TaxID,name,shortname,active,enabled,general,taxtypeid,
			taxgroupid,accountid,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

Create Procedure [acc].[uspActCrudTaxes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [acc].[Taxes] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [acc].[Taxes]
			Where TaxID In (Select TaxID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (TaxID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudTaxesBank]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdCrudTaxesBank]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudTaxesBank]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetCrudTaxesBank]
GO

Create Procedure [acc].[uspGetCrudTaxesBank] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.BankID,a.TaxID,TaxName=b.Name,a.Active,b.TaxTypeID,b.TaxGroupID,b.ShortName
			From [acc].[TaxesBank] a
			Left Outer Join [acc].[Taxes] b On a.TaxID=b.TaxID
			Where a.BankID=@EntityID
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

Create Procedure [acc].[uspUpdCrudTaxesBank]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [acc].[TaxesBank]
				Where BankID=@EntityID and TaxID Not In
					(Select TaxID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (TaxID int)) 
			Update [acc].[TaxesBank]
				Set Active=x.Active
				From [acc].[TaxesBank] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Active bit) x
				Where a.BankID=@EntityID and a.TaxID=x.TaxID
			Insert Into [acc].[TaxesBank]
				(BankID,TaxID,Active)
				Select @EntityID,x.TaxID,x.Active
					From OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Active bit) x
					Left Outer Join [acc].[TaxesBank] y On 
						@EntityID=y.BankID and x.TaxID=y.TaxID
					Where y.BankID Is Null
			Set @Flag=@@Rowcount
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


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudTaxesCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdCrudTaxesCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudTaxesCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetCrudTaxesCust]
GO

Create Procedure [acc].[uspGetCrudTaxesCust] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustomerID,a.TaxID,TaxName=b.Name,a.Active,b.TaxTypeID,b.TaxGroupID,b.ShortName
			From [acc].[TaxesCust] a
			Left Outer Join [acc].[Taxes] b On a.TaxID=b.TaxID
			Where a.CustomerID=@EntityID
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

Create Procedure [acc].[uspUpdCrudTaxesCust]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [acc].[TaxesCust]
				Where CustomerID=@EntityID and TaxID Not In
					(Select TaxID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (TaxID int)) 
			Update [acc].[TaxesCust]
				Set Active=x.Active,UpdUser=@UserLog,UpdDate=getdate()
				From [acc].[TaxesCust] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Active bit) x
				Where a.CustomerID=@EntityID and a.TaxID=x.TaxID
			Insert Into [acc].[TaxesCust]
				(CustomerID,TaxID,Active,UpdUser)
				Select @EntityID,x.TaxID,x.Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Active bit) x
					Left Outer Join [acc].[TaxesCust] y On 
						@EntityID=y.CustomerID and x.TaxID=y.TaxID
					Where y.CustomerID Is Null
			Set @Flag=@@Rowcount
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


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudTaxesSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdCrudTaxesSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudTaxesSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetCrudTaxesSupp]
GO

Create Procedure [acc].[uspGetCrudTaxesSupp] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SupplierID,a.TaxID,TaxName=b.Name,a.Active,b.TaxTypeID,b.TaxGroupID,b.ShortName
			From [acc].[TaxesSupp] a
			Left Outer Join [acc].[Taxes] b On a.TaxID=b.TaxID
			Where a.SupplierID=@EntityID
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

Create Procedure [acc].[uspUpdCrudTaxesSupp]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [acc].[TaxesSupp]
				Where SupplierID=@EntityID and TaxID Not In
					(Select TaxID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (TaxID int)) 
			Update [acc].[TaxesSupp]
				Set Active=x.Active,UpdUser=@UserLog,UpdDate=getdate()
				From [acc].[TaxesSupp] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Active bit) x
				Where a.SupplierID=@EntityID and a.TaxID=x.TaxID
			Insert Into [acc].[TaxesSupp]
				(SupplierID,TaxID,Active,UpdUser)
				Select @EntityID,x.TaxID,x.Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Active bit) x
					Left Outer Join [acc].[TaxesSupp] y On 
						@EntityID=y.SupplierID and x.TaxID=y.TaxID
					Where y.SupplierID Is Null
			Set @Flag=@@Rowcount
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetTaxGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetTaxGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddCrudTaxGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspAddCrudTaxGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudTaxGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdCrudTaxGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelCrudTaxGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspDelCrudTaxGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActCrudTaxGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspActCrudTaxGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudTaxGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetCrudTaxGroups]
GO

Create Procedure [acc].[uspGetTaxGroups]
As
Begin
	Select TaxGroupID,Name
		From [acc].[TaxGroups]
End	
GO

Create Procedure [acc].[uspAddCrudTaxGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[TaxGroups]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [acc].[uspUpdCrudTaxGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [acc].[TaxGroups]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[TaxGroups] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TaxGroupID int,Name char(30)) x
				Where a.TaxGroupID=x.TaxGroupID	
			Set @Flag=@@Rowcount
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

Create Procedure [acc].[uspDelCrudTaxGroups] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [acc].[TaxGroups]
			Where TaxGroupID In (Select TaxGroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (TaxGroupID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [acc].[uspGetCrudTaxGroups] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[TaxGroups]'
		Set @Columns='TaxGroupID,name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetTaxTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetTaxTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddCrudTaxTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspAddCrudTaxTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudTaxTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdCrudTaxTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelCrudTaxTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspDelCrudTaxTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActCrudTaxTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspActCrudTaxTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudTaxTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetCrudTaxTypes]
GO

Create Procedure [acc].[uspGetTaxTypes]
As
Begin
	Select TaxTypeID,Name
		From [acc].[TaxTypes]
End	
GO

Create Procedure [acc].[uspAddCrudTaxTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[TaxTypes]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [acc].[uspUpdCrudTaxTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [acc].[TaxTypes]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[TaxTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TaxTypeID int,Name char(30)) x
				Where a.TaxTypeID=x.TaxTypeID	
			Set @Flag=@@Rowcount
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

Create Procedure [acc].[uspDelCrudTaxTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [acc].[TaxTypes]
			Where TaxTypeID In (Select TaxTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (TaxTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [acc].[uspGetCrudTaxTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[TaxTypes]'
		Set @Columns='TaxTypeID,name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspRepIvaSiap]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspRepIvaSiap]
GO

Create Procedure [acc].[uspRepIvaSiap]
(
	@DateIni char(8),@DateEnd char(8),
	@AFavor money,@UserLog varchar(20)
)
As
Begin
	Begin Try
		Declare @Periodo char(6),@TasaIva money,@Orden tinyint,@Tipo varchar(10),
			@Concepto varchar(20),@Importe money,@Iva money,@Total money,@Saldo money
		Declare @PerAnt char(6),@IvaVenta money=0,@IvaCompra money=0,
			@TotPer money=0,@FlagV bit=0,@FlagC bit=0
		If @AFavor=0
			Begin
				Declare @FechAnt date=dateadd(dd,-1,dateadd(mm,1,@DateIni))
				Declare @DateAnt char(8)=str(year(@FechAnt),4)+
					Right('00'+Convert(varchar(2),month(@FechAnt)),2)+
					Right('00'+Convert(varchar(2),day(@FechAnt)),2)
				Declare C_IVAANT Cursor Static For
					Select Periodo,Orden,Iva
						From [acc].[ufnRepIvaSiap]('19000101',@DateAnt)
						Order By Periodo,Orden
				Open C_IVAANT
				Fetch Next From C_IVAANT Into @Periodo,@Orden,@Iva
				Set @PerAnt=@Periodo
				Set @IvaCompra=0
				Set @IvaVenta=0
				While @@FETCH_STATUS<>-1
					Begin
						If @Orden=1
							Set @IvaVenta=@IvaVenta+@Iva
						Else
							Set @IvaCompra=@IvaCompra+@Iva
						Fetch Next From C_IVAANT Into @Periodo,@Orden,@Iva
						If @PerAnt<>@Periodo
							Begin
								Set @AFavor=case when @IvaVenta>@IvaCompra+@AFavor then 0
									else @IvaCompra+@AFavor-@IvaVenta end
								Set @PerAnt=@Periodo
								Set @IvaCompra=0
								Set @IvaVenta=0
							End
					End
				Close C_IVAANT
				Deallocate C_IVAANT
			End
		Create Table #IvaSiap (Periodo char(6),TasaIva money,Orden tinyint,Tipo varchar(10),
			Concepto varchar(20),Facturado money,Iva money,Total money,Saldo money)
		Declare C_IVA Cursor Static For
			Select a.Periodo,a.TasaIva,a.Orden,a.Tipo,a.Concepto,a.Importe,a.Iva,
				Total=(Select SUM(Iva) From [acc].[ufnRepIvaSiap](@DateIni,@DateEnd)
					Where Periodo=a.Periodo and Tipo=a.Tipo)
				From [acc].[ufnRepIvaSiap](@DateIni,@DateEnd) a
				Order By a.Periodo,a.Orden,a.TasaIva,a.Tipo,a.Concepto
		Open C_IVA
		Fetch Next From C_IVA Into @Periodo,@TasaIva,@Orden,@Tipo,@Concepto,@Importe,@Iva,@Total
		Set @PerAnt=@Periodo
		Set @IvaCompra=0
		Set @IvaVenta=0
		While @@FETCH_STATUS<>-1
			Begin
				If @Orden=1
					Begin
						If @FlagV=0
							Begin
								Set @FlagV=1
								Set @TotPer=@Total
							End
						Else Set @TotPer=0
					End
				If @Orden=2
					Begin
						If @FlagC=0
							Begin
								Set @FlagC=1
								Set @TotPer=@Total
							End
						Else Set @TotPer=0
					End
				Insert Into #IvaSiap (Periodo,TasaIva,Orden,Tipo,Concepto,Facturado,Iva,Total,Saldo)
					Values (@Periodo,@TasaIva,@Orden,@Tipo,@Concepto,@Importe,@Iva,@TotPer,0)
				If @Orden=1
					Set @IvaVenta=@IvaVenta+@Iva
				Else
					Set @IvaCompra=@IvaCompra+@Iva
				Fetch Next From C_IVA Into @Periodo,@TasaIva,@Orden,@Tipo,@Concepto,@Importe,@Iva,@Total
				If @PerAnt<>@Periodo
					Begin
						Insert Into #IvaSiap (Periodo,TasaIva,Orden,Tipo,Concepto,Facturado,Iva,Total,Saldo)
							Values (@PerAnt,0,3,'','PERIODO ANTERIOR',0,0, @AFavor,@IvaVenta-@IvaCompra-@AFavor)
						Set @AFavor=case when @IvaVenta>@IvaCompra+@AFavor then 0 else @IvaCompra+@AFavor-@IvaVenta end
						Set @PerAnt=@Periodo
						Set @IvaCompra=0
						Set @IvaVenta=0
						Set @FlagC=0
						Set @FlagV=0
					End
			End
		Insert Into #IvaSiap (Periodo,TasaIva,Orden,Tipo,Concepto,Facturado,Iva,Total,Saldo)
			Values (@PerAnt,0,3,'','PERIODO ANTERIOR',@IvaVenta,@IvaCompra,@AFavor,@IvaVenta-@IvaCompra-@AFavor)
		Close C_IVA
		Deallocate C_IVA
		Select Periodo,TasaIva,Tipo,Concepto,Facturado,Iva,Total,Saldo,
			GravIb=case when Tipo='VENTAS' then Facturado-Iva else 0 end
			From #IvaSiap
			Order By Periodo,Orden,TasaIva,Tipo,Concepto
		Drop Table #IvaSiap
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO



IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBankAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetBankAccounts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspAddCrudBankAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspAddCrudBankAccounts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdCrudBankAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspUpdCrudBankAccounts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspDelCrudBankAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspDelCrudBankAccounts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspActCrudBankAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspActCrudBankAccounts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCrudBankAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCrudBankAccounts]
GO

Create Procedure [fin].[uspGetBankAccounts]
As
Begin
	Select BankID,Name,Active
		From [fin].[BankAccounts]
		Where Enabled=1
End	
GO

Create Procedure [fin].[uspAddCrudBankAccounts]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathTaxes varchar(100),@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [fin].[BankAccounts]
				(Name,Active,CBU,BankAccount,CurrencyID,BTypeID,Hsa,Idc,CityID,
				AccountID,AccPDebID,AccPCreID,AccPTraID,CreUser)
				Select Name,Active,CBU,BankAccount,CurrencyID,BTypeID,Hsa,Idc,CityID,
					AccountID,AccPDebID,AccPCreID,AccPTraID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,CBU char(22),
					BankAccount char(15),Hsa tinyint,Idc bit,CurrencyID tinyint,
					BTypeID tinyint,AccountID char(7),CityID int,
					AccPDebID char(7),AccPCreID char(7),AccPTraID char(7))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Declare @EntityID int=(Select BankID 
				From OpenXml (@iDoc,@XmlPath,2) With (BankID int))	
			Exec sp_xml_removedocument @iDoc
			Exec [acc].[uspUpdCrudTaxesBank] @XmlPathTaxes,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspUpdCrudBankAccounts]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathTaxes varchar(100),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [fin].[BankAccounts]
				Set Name=x.Name,Active=x.Active,CBU=x.CBU,
					BankAccount=x.BankAccount,
					CurrencyID=x.CurrencyID,BTypeID=x.BTypeID,
					Hsa=x.Hsa,Idc=x.Idc,CityID=x.CityID,
					AccountID=x.AccountID,AccPDebID=x.AccPDebID,
					AccPCreID=x.AccPCreID,AccPTraID=x.AccPTraID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[BankAccounts] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (BankID int,Name varchar(50),Active bit,CBU char(22),
					BankAccount char(15),Hsa tinyint,Idc bit,CurrencyID tinyint,
					BTypeID tinyint,AccountID char(7),CityID int,
					AccPDebID char(7),AccPCreID char(7),AccPTraID char(7)) x
				Where a.BankID=x.BankID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select BankID 
				From OpenXml (@iDoc,@XmlPath,2) With (BankID int))	
			Exec sp_xml_removedocument @iDoc
			Exec [acc].[uspUpdCrudTaxesBank] @XmlPathTaxes,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspDelCrudBankAccounts] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [fin].[BankAccounts]
			Where BankID In (Select BankID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (BankID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [fin].[uspActCrudBankAccounts] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [fin].[BankAccounts] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [fin].[BankAccounts]
			Where BankID In (Select BankID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (BankID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [fin].[uspGetCrudBankAccounts] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[fin].[vBankAccounts]'
		Set @Columns='BankID,name,active,enabled,cityid,cityname,
			citypostalcode,provinceid,provincename,bankaccount,
			cbu,currencyid,currencyname,currency,
			btypeid,btypename,accountid,accpdebid,accpcreid,accptraid,
			hsa,idc,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBankAccountTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetBankAccountTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspAddCrudBankAccountTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspAddCrudBankAccountTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdCrudBankAccountTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspUpdCrudBankAccountTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspDelCrudBankAccountTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspDelCrudBankAccountTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspActCrudBankAccountTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspActCrudBankAccountTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCrudBankAccountTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCrudBankAccountTypes]
GO

Create Procedure [fin].[uspGetBankAccountTypes]
As
Begin
	Select BTypeID,Name
		From [fin].[BankAccountTypes]
End	
GO

Create Procedure [fin].[uspAddCrudBankAccountTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [fin].[BankAccountTypes]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [fin].[uspUpdCrudBankAccountTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [fin].[BankAccountTypes]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[BankAccountTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (BTypeID int,Name char(30)) x
				Where a.BTypeID=x.BTypeID	
			Set @Flag=@@Rowcount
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

Create Procedure [fin].[uspDelCrudBankAccountTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [fin].[BankAccountTypes]
			Where BTypeID In (Select BTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (BTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [fin].[uspGetCrudBankAccountTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[fin].[BankAccountTypes]'
		Set @Columns='BTypeID,name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBankExpenses]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetBankExpenses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspAddCrudBankExpenses]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspAddCrudBankExpenses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdCrudBankExpenses]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspUpdCrudBankExpenses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspDelCrudBankExpenses]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspDelCrudBankExpenses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspActCrudBankExpenses]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspActCrudBankExpenses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCrudBankExpenses]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCrudBankExpenses]
GO


Create Procedure [fin].[uspGetBankExpenses]
As
Begin
	Select BExpID,Name
		From [fin].[BankExpenses]
End	
GO

Create Procedure [fin].[uspAddCrudBankExpenses]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [fin].[BankExpenses]
				(Name,AccountID,Iva,Idc,Cal,CreUser)
				Select Name,AccountID,Iva,Idc,Cal,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),AccountID char(7),
						Iva bit,Idc bit,Cal bit)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [fin].[uspUpdCrudBankExpenses]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [fin].[BankExpenses]
				Set Name=x.Name,AccountID=x.AccountID,
					Iva=x.Iva,Idc=x.Idc,Cal=x.Cal,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[BankExpenses] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (BExpID int,Name char(30),
					AccountID char(7),Iva bit,Idc bit,Cal bit) x
				Where a.BExpID=x.BExpID	
			Set @Flag=@@Rowcount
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

Create Procedure [fin].[uspDelCrudBankExpenses] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [fin].[BankExpenses]
			Where BExpID In (Select BExpID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (BExpID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [fin].[uspGetCrudBankExpenses] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[fin].[BankExpenses]'
		Set @Columns='BExpID,name,accountid,iva,idc,cal,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBanks]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetBanks]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspAddCrudBanks]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspAddCrudBanks]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdCrudBanks]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspUpdCrudBanks]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspDelCrudBanks]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspDelCrudBanks]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspActCrudBanks]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspActCrudBanks]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCrudBanks]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCrudBanks]
GO

Create Procedure [fin].[uspGetBanks]
As
Begin
	Select BankID,Name,Active
		From [fin].[Banks]
		Where Enabled=1
End	
GO

Create Procedure [fin].[uspAddCrudBanks]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [fin].[Banks]
				(BankID,Name,Active,CreUser)
				Select BankID,Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (BankID int,Name varchar(50),Active bit)
			Set @RetVal=(Select Top 1 BankID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (BankID varchar(30)))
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

Create Procedure [fin].[uspDelCrudBanks] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [fin].[Banks]
			Where BankID In (Select BankID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (BankID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [fin].[uspUpdCrudBanks]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [fin].[Banks]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[Banks] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (BankID int,Name varchar(50),Active bit) x
				Where a.BankID=x.BankID	
			Set @Flag=@@Rowcount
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

Create Procedure [fin].[uspActCrudBanks] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [fin].[Banks] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [fin].[Banks]
			Where BankID In (Select BankID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (BankID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [fin].[uspGetCrudBanks] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[fin].[Banks]'
		Set @Columns='Bankid,name,active,enabled,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCash]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCash]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspAddCrudCash]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspAddCrudCash]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdCrudCash]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspUpdCrudCash]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspDelCrudCash]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspDelCrudCash]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspActCrudCash]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspActCrudCash]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCrudCash]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCrudCash]
GO

Create Procedure [fin].[uspGetCash]
As
Begin
	Select CashID,Name,CurrencyName,Active
		From [fin].[vCash]
		Where Enabled=1
End	
GO

Create Procedure [fin].[uspAddCrudCash]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [fin].[Cash]
				(Name,Active,CurrencyID,AccountID,CreUser)
				Select Name,Active,CurrencyID,AccountID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit,CurrencyID tinyint,AccountID char(7))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [fin].[uspUpdCrudCash]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [fin].[Cash]
				Set Name=x.Name,Active=x.Active,
					CurrencyID=x.CurrencyID,AccountID=x.AccountID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[Cash] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CashID int,Name char(30),Active bit,
					CurrencyID tinyint,AccountID char(7)) x
				Where a.CashID=x.CashID	
			Set @Flag=@@Rowcount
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

Create Procedure [fin].[uspDelCrudCash] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [fin].[Cash]
			Where CashID In (Select CashID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CashID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [fin].[uspActCrudCash] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [fin].[Cash] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [fin].[Cash]
			Where CashID In (Select CashID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CashID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [fin].[uspGetCrudCash] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[fin].[vCash]'
		Set @Columns='CashID,name,active,enabled,
			currencyid,currencyname,accountid,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCrudCheckPBook]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCrudCheckPBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdCrudCheckPBook]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspUpdCrudCheckPBook]
GO

Create Procedure [fin].[uspGetCrudCheckPBook] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[fin].[vCheckPBook]'
		Set @Columns='TBankID,bankid,bankname,checknum,checkdate,depodate,
			bankdate,hsa,docid,doc,stdid,currency,currencyid,cityid,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

Create Procedure [fin].[uspUpdCrudCheckPBook]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [fin].[CheckPBook]
				Set CheckNum=x.CheckNum,CheckDate=x.CheckDate,
					DepoDate=x.DepoDate,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[CheckPBook] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TBankID int,CheckNum char(8),
						CheckDate date,DepoDate date) x
				Where a.TBankID=x.TBankID	
			Set @Flag=@@Rowcount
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


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetChecksBook]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetChecksBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspAddCrudChecksBook]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspAddCrudChecksBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdCrudChecksBook]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspUpdCrudChecksBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspDelCrudChecksBook]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspDelCrudChecksBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspActCrudChecksBook]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspActCrudChecksBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCrudChecksBook]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCrudChecksBook]
GO

Create Procedure [fin].[uspGetChecksBook]
As
Begin
	Select CheckID,BankName,CheckNumI,CheckNumE,CheckNumC,Active
		From [fin].[vChecksBook]
		Where Enabled=1
End	
GO

Create Procedure [fin].[uspAddCrudChecksBook]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [fin].[ChecksBook]
				(BankID,Active,CheckNumI,CheckNumE,CheckNumc,CreUser)
				Select BankID,Active,CheckNumI,CheckNumE,CheckNumc,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (BankID int,Active bit,CheckNumI char(8),
						CheckNumE char(8),CheckNumC char(8))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [fin].[uspUpdCrudChecksBook]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [fin].[ChecksBook]
				Set BankID=x.BankID,Active=x.Active,
					CheckNumC=x.CheckNumC,CheckNumI=x.CheckNumI,
					CheckNumE=x.CheckNumE,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[ChecksBook] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CheckID int,BankID int,Active bit,
					CheckNumI char(8),CheckNumE char(8),CheckNumC char(8)) x
				Where a.CheckID=x.CheckID	
			Set @Flag=@@Rowcount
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

Create Procedure [fin].[uspActCrudChecksBook] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [fin].[ChecksBook] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [fin].[ChecksBook]
			Where BankID In (Select BankID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (BankID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [fin].[uspGetCrudChecksBook] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[fin].[vChecksBook]'
		Set @Columns='CheckID,bankid,bankname,active,enabled,checknumi,checknume,
			checknumc,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCrudCheckTBook]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCrudCheckTBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdCrudCheckTBook]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspUpdCrudCheckTBook]
GO

Create Procedure [fin].[uspGetCrudCheckTBook] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[fin].[vCheckTBook]'
		Set @Columns='TBankID,bankid,bankname,checknum,checkdate,depodate,
			bankdate,hsa,docidi,doci,docido,doco,stdid,currency,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

Create Procedure [fin].[uspUpdCrudCheckTBook]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [fin].[CheckTBook]
				Set CheckNum=x.CheckNum,CheckDate=x.CheckDate,
					DepoDate=x.DepoDate,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[CheckTBook] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TBankID int,CheckNum char(8),
						CheckDate date,DepoDate date) x
				Where a.TBankID=x.TBankID	
			Set @Flag=@@Rowcount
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


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCurrencies]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCurrencies]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspAddCrudCurrencies]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspAddCrudCurrencies]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdCrudCurrencies]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspUpdCrudCurrencies]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspDelCrudCurrencies]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspDelCrudCurrencies]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspActCrudCurrencies]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspActCrudCurrencies]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCrudCurrencies]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCrudCurrencies]
GO

Create Procedure [fin].[uspGetCurrencies]
As
Begin
	Select CurrencyID,Name
		From [fin].[Currencies]
End	
GO

Create Procedure [fin].[uspAddCrudCurrencies]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [fin].[Currencies]
				(Name,Currency,AccountID,CreUser)
				Select Name,Currency,AccountID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Currency varchar(5),AccountID char(7))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [fin].[uspUpdCrudCurrencies]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [fin].[Currencies]
				Set Name=x.Name,Currency=x.Currency,
					AccountID=x.AccountID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[Currencies] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CurrencyID int,Name char(30),
					Currency varchar(5),AccountID char(7)) x
				Where a.CurrencyID=x.CurrencyID	
			Set @Flag=@@Rowcount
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

Create Procedure [fin].[uspDelCrudCurrencies] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [fin].[Currencies]
			Where CurrencyID In (Select CurrencyID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CurrencyID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [fin].[uspGetCrudCurrencies] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[fin].[Currencies]'
		Set @Columns='CurrencyID,name,currency,accountid,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetTransfTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetTransfTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspAddCrudTransfTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspAddCrudTransfTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdCrudTransfTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspUpdCrudTransfTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspDelCrudTransfTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspDelCrudTransfTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspActCrudTransfTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspActCrudTransfTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCrudTransfTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCrudTransfTypes]
GO

Create Procedure [fin].[uspGetTransfTypes]
As
Begin
	Select TTypeID,Name
		From [fin].[TransfTypes]
End	
GO

Create Procedure [fin].[uspAddCrudTransfTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [fin].[TransfTypes]
				(Name,BExpID,Idc,CreUser)
				Select Name,BExpID,Idc,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),BExpID int,Idc bit)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [fin].[uspUpdCrudTransfTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [fin].[TransfTypes]
				Set Name=x.Name,BExpID=x.BExpID,Idc=x.Idc,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[TransfTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TTypeID int,Name char(30),
						BExpID int,Idc bit) x
				Where a.TTypeID=x.TTypeID	
			Set @Flag=@@Rowcount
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

Create Procedure [fin].[uspDelCrudTransfTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [fin].[TransfTypes]
			Where TTypeID In (Select TTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (TTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [fin].[uspGetCrudTransfTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[fin].[TransfTypes]'
		Set @Columns='TTypeID,name,bexpid,idc,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspAddCrudAdmDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspAddCrudAdmDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdCrudAdmDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdCrudAdmDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspDelCrudAdmDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspDelCrudAdmDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspActCrudAdmDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspActCrudAdmDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCrudAdmDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCrudAdmDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetAdmDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetAdmDocs]
GO

Create Procedure [gen].[uspGetAdmDocs]
As
Begin
	Select AdmDocID,Name
		From [gen].[AdmDocs]
End	
GO

Create Procedure [gen].[uspAddCrudAdmDocs]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [gen].[AdmDocs]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [gen].[uspUpdCrudAdmDocs]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [gen].[AdmDocs]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [gen].[AdmDocs] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID tinyint,Name varchar(50)) x
				Where a.AdmDocID=x.AdmDocID	
			Set @Flag=@@Rowcount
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

Create Procedure [gen].[uspDelCrudAdmDocs] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [gen].[AdmDocs]
			Where AdmDocID In (Select AdmDocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (AdmDocID char(2)))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [gen].[uspGetCrudAdmDocs] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[gen].[AdmDocs]'
		Set @Columns='AdmDocID,Name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdCrudAppDocWFlow]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdCrudAppDocWFlow]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCrudAppDocWFlow]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCrudAppDocWFlow]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspAddCrudAppDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspAddCrudAppDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdCrudAppDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdCrudAppDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspDelCrudAppDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspDelCrudAppDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspActCrudAppDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspActCrudAppDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCrudAppDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCrudAppDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetAppDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetAppDocs]
GO


Create Procedure [gen].[uspGetCrudAppDocWFlow] 
	(
		@DocTyp char(2),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select StdWFlowID,DocTyp,Name,Active,OrdNum
			From [gen].[StdWFlows]
			Where DocTyp=@DocTyp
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

Create Procedure [gen].[uspUpdCrudAppDocWFlow]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@DocTyp char(2),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [gen].[StdWFlows]
				Where DocTyp=@DocTyp and StdWFlowID Not In
					(Select StdWFlowID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (StdWFlowID int)) 
			Update [gen].[StdWFlows]
				Set Name=x.Name,Active=x.Active,OrdNum=x.OrdNum,
					UpdUser=@UserLog,UpdDate=getdate()
				From [gen].[StdWFlows] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (StdWFlowID int,Name char(4),Active bit,OrdNum int) x
				Where a.DocTyp=@DocTyp and a.StdWFlowID=x.StdWFlowID
			Insert Into [gen].[StdWFlows]
				(DocTyp,Name,Active,OrdNum,UpdUser)
				Select @DocTyp,x.Name,x.Active,x.OrdNum,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (StdWFlowID int,Name char(4),Active bit,OrdNum int) x
					Left Outer Join [gen].[StdWFlows] y On 
						@DocTyp=y.DocTyp and x.StdWFlowID=y.StdWFlowID
					Where y.DocTyp Is Null
			Set @Flag=@@Rowcount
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



Create Procedure [gen].[uspGetAppDocs]
As
Begin
	Select a.DocTyp,a.Name,a.DocType,a.PrintFormName
		From [gen].[AppDocs] a
End	
GO

Create Procedure [gen].[uspAddCrudAppDocs]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathStdWFlows varchar(100),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [gen].[AppDocs]
				(DocTyp,Name,DocType,PrintFormName,CreUser)
				Select DocTyp,Name,DocType,PrintFormName,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocTyp char(2),Name varchar(120),
						DocType varchar(20),
						PrintFormName varchar(20))
			Declare @DocTyp char(2)=(Select Top 1 DocTyp 
				From OpenXml (@iDoc,@XmlPath,2) With (DocTyp char(2)))
			Exec sp_xml_removedocument @iDoc
			Exec [gen].[uspUpdCrudAppDocWFlow] @XmlPathStdWFlows,@XmlEntity,@DocTyp,@UserLog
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

Create Procedure [gen].[uspUpdCrudAppDocs]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathStdWFlows varchar(100),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [gen].[AppDocs]
				Set Name=x.Name,DocType=x.DocType,
					PrintFormName=x.PrintFormName,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [gen].[AppDocs] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocTyp char(2),Name varchar(120),
						DocType varchar(20),
						PrintFormName varchar(20)) x
				Where a.DocTyp=x.DocTyp	
			Set @Flag=@@Rowcount
			Declare @DocTyp char(2)=(Select Top 1 DocTyp 
				From OpenXml (@iDoc,@XmlPath,2) With (DocTyp char(2)))
			Exec sp_xml_removedocument @iDoc
			Exec [gen].[uspUpdCrudAppDocWFlow] @XmlPathStdWFlows,@XmlEntity,@DocTyp,@UserLog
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

Create Procedure [gen].[uspDelCrudAppDocs] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [gen].[AppDocs]
			Where DocTyp In (Select DocTyp From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocTyp char(2)))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [gen].[uspGetCrudAppDocs] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[gen].[AppDocs]'
		Set @Columns='DocTyp,name,doctype,printformname,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspAddCrudCities]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspAddCrudCities]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdCrudCities]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdCrudCities]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspDelCrudCities]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspDelCrudCities]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspActCrudCities]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspActCrudCities]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCrudCities]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCrudCities]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCities]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCities]
GO

Create Procedure [gen].[uspGetCities]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
--Exec gen.uspGetCities '982',1,'marcelo'
--Exec gen.uspGetCities '7130',0,'marcelo'
--Exec gen.uspGetCities 'L',0,'marcelo'
Begin
	Begin Try
		If IsNumeric(@SearchText)=0
			Select CityID,Name,ProvinceID,ProvinceName,PostalCode,Active
			From [gen].[vCities]
			Where Substring(Name,1,len(@SearchText))=@SearchText
				and Enabled=1
		Else
			If @SearchByID=1
				Select CityID,Name,ProvinceID,ProvinceName,PostalCode,Active
				From [gen].[vCities]
				Where Convert(int,@SearchText)=CityID
					and Enabled=1
			Else
				Select CityID,Name,ProvinceID,ProvinceName,PostalCode,Active
				From [gen].[vCities]
				Where len(@SearchText)=4 and
					Substring(PostalCode,1,len(@SearchText))=@SearchText
					and Enabled=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch

End	
GO

Create Procedure [gen].[uspAddCrudCities]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [gen].[Cities]
				(Name,Active,ProvinceID,PostalCode,CreUser)
				Select Name,Active,ProvinceID,PostalCode,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit,ProvinceID char(2),PostalCode varchar(8))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [gen].[uspUpdCrudCities]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [gen].[Cities]
				Set Name=x.Name,Active=x.Active,
					ProvinceID=x.ProvinceID,PostalCode=x.PostalCode,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [gen].[Cities] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CityID int,Name char(30),Active bit,
					ProvinceID char(2),PostalCode varchar(8)) x
				Where a.CityID=x.CityID	
			Set @Flag=@@Rowcount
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

Create Procedure [gen].[uspDelCrudCities] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [gen].[Cities]
			Where CityID In (Select CityID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CityID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [gen].[uspActCrudCities] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [gen].[Cities] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [gen].[Cities]
			Where CityID In (Select CityID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CityID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [gen].[uspGetCrudCities] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[gen].[vCities]'
		Set @Columns='CityID,name,active,enabled,provinceid,provincename,
			postalcode,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetDocNums]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetDocNums]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdRegsDocNums]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdRegsDocNums]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetRegsDocNums]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetRegsDocNums]
GO

Create Procedure [gen].[uspGetDocNums]
(
	@DocTyp char(2)
)
As
Begin
	Select DocTyp,DocLet,DocPto,DocNum,Cai,CaiExp
		From [gen].[DocNums]
		Where DocTyp=@DocTyp
			and Active=1
End	
GO

Create Procedure [gen].[uspGetRegsDocNums] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocTyp,a.DocLet,a.DocPto,a.DocNum,a.Cai,a.CaiExp,a.Active,
			Descrip=(Select Top 1 Name
				From [gen].[AppDocs] Where DocTyp=a.DocTyp)
			From [gen].[DocNums] a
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

Create Procedure [gen].[uspUpdRegsDocNums]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [gen].[DocNums]	
				Where DocTyp+DocLet+Right('0000'+Convert(varchar(4),DocPto),4) Not In 
				(Select DocTyp+DocLet+Right('0000'+Convert(varchar(4),DocPto),4)
				From OpenXml (@iDoc,@XmlPath,2) 
					With (DocTyp char(2),DocLet char(1),DocPto int))
			Update [gen].[DocNums]
				Set DocNum=x.DocNum,Active=x.Active,
					Cai=x.Cai,CaiExp=x.CaiExp,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [gen].[DocNums] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocTyp char(2),DocLet char(1),DocPto int,DocNum int,
						Active bit,Cai char(14),CaiExp date) x
				Where a.DocTyp=x.DocTyp and a.DocLet=x.DocLet 
					and a.DocPto=x.DocPto	
			Insert Into [gen].[DocNums]
				(DocTyp,DocLet,DocPto,DocNum,Active,Cai,CaiExp)
				Select x.DocTyp,x.DocLet,x.DocPto,x.DocNum,x.Active,x.Cai,x.CaiExp
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocTyp char(2),DocLet char(1),DocPto int,DocNum int,
						Active bit,Cai char(14),CaiExp date) x
					Left Outer Join [gen].[DocNums] y On x.DocTyp=y.DocTyp
						and x.DocLet=y.DocLet and x.DocPto=y.DocPto
					Where y.DocNum Is Null
			Set @Flag=@@Rowcount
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetDocuments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetDocuments]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspAddDocuments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspAddDocuments]
GO

Create Procedure [gen].[uspGetDocuments]
(
	@Doc char(15),@EntityID int,
	@DocID int output
)
As
Begin
	Set @DocID=(Select DocID From [gen].[Documents]
		Where Doc=@Doc and EntityID=@EntityID)
	If @DocID is null Set @DocID=0
End
GO

Create Procedure [gen].[uspAddDocuments]
(
	@DocLet char(1),@Doc char(2),
	@DocPto int,@DocNum int,
	@EntityID int,@DocID int output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Set @Flag=1
		Begin Transaction
			Insert Into [gen].[Documents]
				(Doc,EntityID,YDocDate)
				Values (@Doc+@DocLet+Right('0000'+Convert(varchar(4),@DocPto),4)+
					Right('00000000'+Convert(varchar(8),@DocNum),8),
					@EntityID,substring(convert(char(4),datepart(year,getdate())),3,2))
			Set @DocID=(Select Scope_Identity())
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID 
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspAddCrudHolidays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspAddCrudHolidays]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdCrudHolidays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdCrudHolidays]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspDelCrudHolidays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspDelCrudHolidays]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspActCrudHolidays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspActCrudHolidays]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCrudHolidays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCrudHolidays]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetHolidays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetHolidays]
GO

Create Procedure [gen].[uspGetHolidays]
As
Begin
	Select HolidayID,Name,Bank,Logistic
		From [gen].[Holidays]
End	
GO

Create Procedure [gen].[uspAddCrudHolidays]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [gen].[Holidays]
				(HolidayID,Name,Bank,Logistic,CreUser)
				Select HolidayID,Name,Bank,Logistic,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (HolidayID date,Name char(30),Bank bit,Logistic bit)
			Set @RetVal=(Select Top 1 HolidayID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (HolidayID varchar(30)))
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

Create Procedure [gen].[uspUpdCrudHolidays]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [gen].[Holidays]
				Set Name=x.Name,Bank=x.Bank,Logistic=x.Logistic,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [gen].[Holidays] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (HolidayID date,Name char(30),Bank bit,Logistic bit) x
				Where a.HolidayID=x.HolidayID	
			Set @Flag=@@Rowcount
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

Create Procedure [gen].[uspDelCrudHolidays] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [gen].[Holidays]
			Where HolidayID In (Select HolidayID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (HolidayID date))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [gen].[uspGetCrudHolidays] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[gen].[Holidays]'
		Set @Columns='Holidayid,name,bank,logistic,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetParameters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetParameters]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Parameters' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Parameters]
GO

CREATE TABLE [dbo].[Parameters](
	[ParameterID] [tinyint] IDENTITY(1,1) NOT NULL,
	[SRVFileName] [varchar](100) NOT NULL DEFAULT(''),
	[SRVFilePath] [varchar](100) NOT NULL DEFAULT(''),
	[IvaTasaID] [acc].[IvaTasaID] NOT NULL,
	[IvaTasa] [smallmoney] NOT NULL,
	[AccDeuID] [acc].[AccountID] NOT NULL,
	[AccAcrID] [acc].[AccountID] NOT NULL,
	[wsAfipFElect] [bit] NOT NULL DEFAULT(0),
 CONSTRAINT [PK_dbo.Parameters] PRIMARY KEY CLUSTERED 
(	[ParameterID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Create Procedure [gen].[uspGetParameters]
(
	@Condition varchar(200)
)
As
Begin
	Select a.SRVFileName,a.SRVFilePath,
		a.IvaTasaID,a.IvaTasa,a.AccDeuID,a.AccAcrID,a.wsAfipFElect,
		IvaTaxIDSal=b.TaxID,IvaTaxIDPur=c.TaxID
		From [dbo].[Parameters] a
		Left Outer Join [acc].[Taxes] b On b.Name='IVA DEBITO FISCAL'
		Left Outer Join [acc].[Taxes] c On c.Name='IVA CREDITO FISCAL'
		Where a.ParameterID=1
End	
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspAddCrudProvinces]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspAddCrudProvinces]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdCrudProvinces]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdCrudProvinces]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspDelCrudProvinces]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspDelCrudProvinces]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspActCrudProvinces]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspActCrudProvinces]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCrudProvinces]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCrudProvinces]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetProvinces]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetProvinces]
GO

Create Procedure [gen].[uspGetProvinces]
As
Begin
	Select ProvinceID,Name
		From [gen].[Provinces]
End	
GO

Create Procedure [gen].[uspAddCrudProvinces]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [gen].[Provinces]
				(ProvinceID,Name,RegionID,CreUser)
				Select ProvinceID,Name,RegionID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProvinceID char(2),Name char(30),RegionID tinyint)
			Set @RetVal=(Select Top 1 ProvinceID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProvinceID varchar(30)))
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

Create Procedure [gen].[uspUpdCrudProvinces]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [gen].[Provinces]
				Set Name=x.Name,RegionID=x.RegionID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [gen].[Provinces] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ProvinceID char(2),Name char(30),RegionID tinyint) x
				Where a.ProvinceID=x.ProvinceID	
			Set @Flag=@@Rowcount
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

Create Procedure [gen].[uspDelCrudProvinces] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [gen].[Provinces]
			Where ProvinceID In (Select ProvinceID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ProvinceID char(2)))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [gen].[uspGetCrudProvinces] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[gen].[vProvinces]'
		Set @Columns='provinceid,name,regionid,regionname,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspAddCrudRegions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspAddCrudRegions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdCrudRegions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdCrudRegions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspDelCrudRegions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspDelCrudRegions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspActCrudRegions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspActCrudRegions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCrudRegions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCrudRegions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetRegions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetRegions]
GO

Create Procedure [gen].[uspGetRegions]
As
Begin
	Select RegionID,Name
		From [gen].[Regions]
End	
GO

Create Procedure [gen].[uspAddCrudRegions]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [gen].[Regions]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [gen].[uspUpdCrudRegions]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [gen].[Regions]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [gen].[Regions] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (RegionID int,Name char(30)) x
				Where a.RegionID=x.RegionID	
			Set @Flag=@@Rowcount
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

Create Procedure [gen].[uspDelCrudRegions] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [gen].[Regions]
			Where RegionID In (Select RegionID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (RegionID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [gen].[uspGetCrudRegions] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[gen].[Regions]'
		Set @Columns='Regionid,name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdCrudStdCausesDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdCrudStdCausesDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCrudStdCausesDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCrudStdCausesDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspAddCrudStdCauses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspAddCrudStdCauses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdCrudStdCauses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdCrudStdCauses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspDelCrudStdCauses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspDelCrudStdCauses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspActCrudStdCauses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspActCrudStdCauses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCrudStdCauses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCrudStdCauses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetStdCauses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetStdCauses]
GO

Create Procedure [gen].[uspGetCrudStdCausesDocs] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select StdCauseID=0,a.DocTyp,a.Name,a.DocType,
				StdD=null,StdR=null,StdP=null,StdC=null,StdA=null
				From [gen].[AppDocs] a
		Else
			Select StdCauseID=@EntityID,a.DocTyp,a.Name,a.DocType,
				b.StdD,b.StdR,b.StdP,b.StdC,b.StdA
				From [gen].[AppDocs] a
				Left Outer Join [gen].[StdCauseDocs] b On a.DocTyp=b.DocTyp
					and b.StdCauseID=@EntityID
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

Create Procedure [gen].[uspUpdCrudStdCausesDocs]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [gen].[StdCauseDocs]
				Set StdD=x.StdD,StdR=x.StdR,StdP=x.StdP,StdC=x.StdC,StdA=x.StdA,
					UpdUser=@UserLog,UpdDate=getdate()
				From [gen].[StdCauseDocs] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocTyp char(2),StdD bit,StdR bit,StdP bit,StdC bit,StdA bit) x
				Where a.StdCauseID=@EntityID and a.DocTyp=x.DocTyp
			Insert Into [gen].[StdCauseDocs]
				(StdCauseID,DocTyp,StdD,StdR,StdP,StdC,StdA,UpdUser)
				Select @EntityID,x.DocTyp,x.StdD,x.StdR,x.StdP,x.StdC,x.StdA,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocTyp char(2),StdD bit,StdR bit,StdP bit,StdC bit,StdA bit) x
					Left Outer Join[gen].[StdCauseDocs]y On 
						@EntityID=y.StdCauseID and x.DocTyp=y.DocTyp
					Where y.DocTyp Is Null and
						(x.StdD is not null
							or x.StdR is not null or x.StdP is not null
							or x.StdC is not null or x.StdA is not null)
			Set @Flag=@@Rowcount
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


Create Procedure [gen].[uspGetStdCauses]
As
Begin
	Select StdCauseID,Name,Active
		From [gen].[StdCauses]
End	
GO

Create Procedure [gen].[uspAddCrudStdCauses]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathStdCauseDocs varchar(100),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [gen].[StdCauses]
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(40),Active bit)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [gen].[uspUpdCrudStdCauses]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [gen].[StdCauses]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [gen].[StdCauses] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (StdCauseID int,Name char(40),Active bit) x
				Where a.StdCauseID=x.StdCauseID	
			Set @Flag=@@Rowcount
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

Create Procedure [gen].[uspDelCrudStdCauses] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [gen].[StdCauses]
			Where StdCauseID In (Select StdCauseID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (StdCauseID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [gen].[uspActCrudStdCauses] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [gen].[StdCauses] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [gen].[StdCauses]
			Where StdCauseID In (Select StdCauseID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (StdCauseID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [gen].[uspGetCrudStdCauses] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[gen].[StdCauses]'
		Set @Columns='StdCauseID,name,active,enabled,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetRegsAccountManagement]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetRegsAccountManagement]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdRegsAccountManagement]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdRegsAccountManagement]
GO

Create Procedure [pur].[uspGetRegsAccountManagement] 
	(
		@SupplierID int,@State char(1),
		@DateIni char(8),@DateEnd char(8)
	)
As
Begin
	Select a.DocID,a.Doc,a.DocDate,a.AmountDoc,a.AmountPay,a.AmountPan,a.State,
		CreUser=(Select Top 1 CreUser  From [pur].[AccountManagement] 
			Where DocID=a.DocID	Order By CreDate Desc),
		CreDate=(Select Top 1 CreDate  From [pur].[AccountManagement] 
			Where DocID=a.DocID	Order By CreDate Desc),
		Note=(Select Top 1 Note  From [pur].[AccountManagement] 
			Where DocID=a.DocID	Order By CreDate Desc)
		From [pur].[Accounts] a
		Where a.SupplierID=@SupplierID and a.State=@State
			and a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
End
GO

Create Procedure [pur].[uspUpdRegsAccountManagement]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
		@XmlPathDocs varchar(100),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [pur].[AccountManagement]
				(SupplierID,State,Note,CreUser)
				Select SupplierID,State,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2)
					With (SupplierID int,State char(1),Note varchar(250))
			Declare @ManageID int=(Select Scope_Identity())
			Insert Into [pur].[AccountManagementDocs]
				(ManageID,DocID)
				Select @ManageID,DocID
					From OpenXml (@iDoc,@XmlPathDocs,2) With (DocID int,Selected bit)
					Where Selected=1
			Set @Flag=@@Rowcount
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddDocsAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelDocsAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActDocsAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsAdjustmentsAcc]
GO

Create Procedure [pur].[uspGetAdjustmentsAcc]
As
Begin
	Select docid,invtypeid,doclet,doc,docpto,docnum,docdate,
		supplierid,suppliername,provinceid,cityname,
		amount,stdid,detour,complaint,ticket
		From [pur].[vDocAdjustmentsAcc] a
End	
GO

Create Procedure [pur].[uspAddDocsAdjustmentsAcc]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @DocID int,@DocLet char(1),@Doc char(2),@DocPto int,@DocNum int
			Select Top 1 @DocLet=DocLet,@Doc=Doc,@DocPto=DocPto
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocLet char(1),Doc char(2),DocPto int)
			Set @DocNum=(Select Top 1 DocNum From [gen].[DocNums] Where DocTyp='AC' and Active=1)
			Update [gen].[DocNums] Set DocNum=DocNum+1
				From [gen].[DocNums] Where DocTyp='AC' and Active=1
			Exec [gen].[uspAddDocuments] @DocLet,'AC',@DocPto,@DocNum,0,@DocID output
			Insert Into [pur].[AdjustmentsAcc]
				(DocID,InvTypeID,DocLet,Doc,DocPto,DocNum,DocDate,SupplierID,Amount,Note,CreUser)
				Select @DocID,InvTypeID,DocLet,Doc,DocPto,@DocNum,DocDate,SupplierID,Amount,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocLet char(1),InvTypeID tinyint,Doc char(2),DocPto int,DocNum int,
						DocDate smalldatetime,SupplierID int,
						Amount money,Note varchar(250))
			Set @RetVal=Convert(char(12),@DocID)+Convert(char(8),@DocNum)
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

Create Procedure [pur].[uspUpdDocsAdjustmentsAcc]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [pur].[AdjustmentsAcc]
				Set InvTypeID=x.InvTypeID,DocLet=x.DocLet,Doc=x.Doc,
					DocPto=x.DocPto,DocNum=x.DocNum,
					SupplierID=x.SupplierID,DocDate=x.DocDate,
					Amount=x.Amount,StdID=x.StdID,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[AdjustmentsAcc] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,InvTypeID tinyint,DocLet char(1),Doc char(2),
						DocPto int,DocNum int,DocDate smalldatetime,
						SupplierID int,Amount money,
						Note varchar(250),StdID char(1)) x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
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

Create Procedure [pur].[uspDelDocsAdjustmentsAcc] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [pur].[AdjustmentsAcc]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [pur].[uspGetDocsAdjustmentsAcc] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pur].[vDocAdjustmentsAcc]'
		Set @Columns='docid,invtypeid,doclet,doc,docpto,docnum,docdate,supplierid,
			suppliername,cityname,provinceid,amount,
			stdid,stdcauseid,stdnote,stdwflowid,note,
			detourid,detour,complaintid,complaint,ticketid,ticket,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

Create Procedure [pur].[uspActDocsAdjustmentsAcc] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [pur].[AdjustmentsAcc] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[AdjustmentsAcc]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudAdmDocSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudAdmDocSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudAdmDocSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudAdmDocSupp]
GO

Create Procedure [pur].[uspGetCrudAdmDocSupp] 
	(
		@EntityID int,@EntityTypeID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select SupplierID=0,a.AdmDocID,AdmDocName=isnull(b.Name,''),
				Active=0,ExpDate=null
				From [pur].[AdmDocTypes] a
				Left Outer Join [gen].[AdmDocs] b On a.AdmDocID=b.AdmDocID
				Group By a.AdmDocID,b.Name
		Else 
			Select a.SupplierID,b.AdmDocID,AdmDocName=isnull(c.Name,''),
				d.Active,d.ExpDate
				From [pur].[Suppliers] a
				Left Outer Join [pur].[AdmDocTypes] b On b.SuppTypeID=@EntityTypeID
				Left Outer Join [gen].[AdmDocs] c On b.AdmDocID=c.AdmDocID
				Left Outer Join [pur].[AdmDocSupp] d On a.SupplierID=d.SupplierID
					and b.AdmDocID=d.AdmDocID
				Where a.SupplierID=@EntityID and b.AdmDocID is not null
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

Create Procedure [pur].[uspUpdCrudAdmDocSupp]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[AdmDocSupp]
				Where SupplierID=@EntityID and AdmDocID Not In
					(Select AdmDocID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (AdmDocID int)) 
			Update [pur].[AdmDocSupp]
				Set Active=x.Active,ExpDate=x.ExpDate
				From [pur].[AdmDocSupp] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID int,Active bit,
						ExpDate smalldatetime) x
				Where a.SupplierID=@EntityID and a.AdmDocID=x.AdmDocID
			Insert Into [pur].[AdmDocSupp]
				(SupplierID,AdmDocID,Active,ExpDate)
				Select @EntityID,x.AdmDocID,x.Active,x.ExpDate
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID int,Active bit,
						ExpDate smalldatetime) x
					Left Outer Join [pur].[AdmDocSupp] y On 
						@EntityID=y.SupplierID and x.AdmDocID=y.AdmDocID
					Where y.SupplierID Is Null
			Set @Flag=@@Rowcount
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


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudFacTypes]
GO

Create Procedure [pur].[uspGetFacTypes]
As
Begin
	Select FacTypeID,Name,InvTypeID,Active,AccAcrID
		From [pur].[FacTypes]
		Where Enabled=1
End	
GO

Create Procedure [pur].[uspAddCrudFacTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [pur].[FacTypes]
				(Name,Active,InvTypeID,AccAcrID,CreUser)
				Select Name,Active,InvTypeID,AccAcrID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit,InvTypeID tinyint,AccAcrID char(7))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [pur].[uspUpdCrudFacTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [pur].[FacTypes]
				Set Name=x.Name,Active=x.Active,
					InvTypeID=x.InvTypeID,AccAcrID=x.AccAcrID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[FacTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (FacTypeID int,Name char(30),
					Active bit,InvTypeID tinyint,AccAcrID char(7)) x
				Where a.FacTypeID=x.FacTypeID	
			Set @Flag=@@Rowcount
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

Create Procedure [pur].[uspDelCrudFacTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [pur].[FacTypes]
			Where FacTypeID In (Select FacTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (FacTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [pur].[uspActCrudFacTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [pur].[FacTypes] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[FacTypes]
			Where FacTypeID In (Select FacTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (FacTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [pur].[uspGetCrudFacTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pur].[FacTypes]'
		Set @Columns='FacTypeID,name,active,enabled,InvTypeID,AccAcrID,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudFacTypeSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudFacTypeSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudFacTypeSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudFacTypeSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetInvTypeSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetInvTypeSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetFacTypeSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetFacTypeSupp]	
GO

Create Procedure [pur].[uspGetInvTypeSupp] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select SupplierID=0,a.InvTypeID,a.Name,a.Active
				From [pur].[InvTypes] a
		Else
			Select a.SupplierID,b.InvTypeID,Name=isnull(c.Name,''),c.Active
				From [pur].[FacTypeSupp] a
				Left Outer Join [pur].[FacTypes] b On a.FacTypeID=b.FacTypeID
				Left Outer Join [pur].[InvTypes] c On b.InvTypeID=c.InvTypeID
				Where a.SupplierID=@EntityID
				Group By a.SupplierID,b.InvTypeID,c.Name,c.Active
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

Create Procedure [pur].[uspGetFacTypeSupp] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select SupplierID=0,a.FacTypeID,a.Name,
				a.InvTypeID,InvTypeName=isnull(b.Name,''),
				AccAcrID='',AccAcrName='',a.Active,IsDefault=0,OrdNum=0
				From [pur].[FacTypes] a
				Left Outer Join [pur].[InvTypes] b On a.InvTypeID=b.InvTypeID
		Else
			Select a.SupplierID,a.FacTypeID,Name=isnull(b.Name,''),
				InvTypeID=isnull(b.InvTypeID,0),InvTypeName=isnull(b.Name,''),
				AccAcrID=case when a.AccAcrID='' then b.AccAcrID else a.AccAcrID end,
				AccAcrName=isnull(d.Name,''),
				Active=case when a.Active=0 or b.Active=0 then 0 else 1 end,
				a.IsDefault,a.OrdNum
				From [pur].[FacTypeSupp] a
				Left Outer Join [pur].[FacTypes] b On a.FacTypeID=b.FacTypeID
				Left Outer Join [pur].[InvTypes] c On b.InvTypeID=c.InvTypeID
				Left Outer Join [acc].[Accounts] d 
					On case when a.AccAcrID='' then b.AccAcrID else a.AccAcrID end=d.AccountID
				Where a.SupplierID=@EntityID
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

Create Procedure [pur].[uspGetCrudFacTypeSupp] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SupplierID,a.FacTypeID,FacTypeName=isnull(b.Name,''),
			a.AccAcrID,AccAcrName=isnull(c.Name,''),
			Active=case when a.Active=0 or b.Active=0 then 0 else 1 end,
			a.IsDefault,a.OrdNum
			From [pur].[FacTypeSupp] a
			Left Outer Join [pur].[FacTypes] b On a.FacTypeID=b.FacTypeID
			Left Outer Join [acc].[Accounts] c On a.AccAcrID=c.AccountID
			Where a.SupplierID=@EntityID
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

Create Procedure [pur].[uspUpdCrudFacTypeSupp]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[FacTypeSupp]
				Where SupplierID=@EntityID and FacTypeID Not in
					(Select FacTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (FacTypeID int) )
			Update [pur].[FacTypeSupp]
				Set Active=x.Active,IsDefault=x.IsDefault,AccAcrID=x.AccAcrID,
					OrdNum=x.OrdNum,UpdUser=@UserLog,UpdDate=getdate()
				From [pur].[FacTypeSupp] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (FacTypeID int,Active bit,IsDefault bit,
						AccAcrID char(7),OrdNum tinyint) x
				Where a.SupplierID=@EntityID and a.FacTypeID=x.FacTypeID
			Insert Into [pur].[FacTypeSupp]
				(SupplierID,FacTypeID,Active,IsDefault,AccAcrID,OrdNum,UpdUser)
				Select @EntityID,x.FacTypeID,x.Active,x.IsDefault,
					isnull(x.AccAcrID,''),isnull(x.OrdNum,0),@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (EntityID int,FacTypeID int,Active bit,IsDefault bit,
						AccAcrID char(7),OrdNum tinyint) x
					Left Outer Join [pur].[FacTypeSupp] y On 
						@EntityID=y.SupplierID and x.FacTypeID=y.FacTypeID
					Where y.SupplierID Is Null
			Set @Flag=@@Rowcount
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



IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddDocsInvDes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddDocsInvDes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsInvDes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsInvDes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsInvDesDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsInvDesDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsInvDesDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsInvDesDetail]
GO

Create Procedure [pur].[uspGetDocsInvDesDetail]
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Item,a.Description,a.IvaTasaID,a.IvaTasa,
			a.Price,a.Quantity,IvaTasaName=isnull(b.Name,'')
			From [pur].[InvDesDetail] a
			Left Outer Join [acc].[IvaTasas] b On a.IvaTasaID=b.IvaTasaID
			Where a.DocID=@DocID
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

Create Procedure [pur].[uspAddDocsInvDes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@XmlPathDetail varchar(100),@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Exec [pur].[uspAddDocsInvoices] @XmlPath,@XmlEntity,
				@XmlPathEntry,@XmlPathTaxes,@UserLog,@RetVal output
			Declare @DocID int=convert(int,substring(@RetVal,1,12))
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [pur].[InvDesDetail]
				(DocID,Item,Description,IvaTasaID,IvaTasa,Price,Quantity)
				Select @DocID,x.Item,x.Description,x.IvaTasaID,
					x.IvaTasa,x.Price,x.Quantity
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (Item int,Description varchar(200),IvaTasaID int,
						IvaTasa smallmoney,Price money,Quantity int) x
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspUpdDocsInvDes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@XmlPathDetail varchar(100),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max),@DocID int	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Exec [pur].[uspUpdDocsInvoices] @XmlPath,@XmlEntity,
				@XmlPathEntry,@XmlPathTaxes,@UserLog,@DocID output
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[InvDesDetail] 
				Where DocID=@DocID
			Insert Into [pur].[InvDesDetail]
				(DocID,Item,Description,IvaTasaID,IvaTasa,Price,Quantity)
				Select @DocID,x.Item,x.Description,x.IvaTasaID,
					x.IvaTasa,x.Price,x.Quantity
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (Item int,Description varchar(200),IvaTasaID int,
						IvaTasa smallmoney,Price money,Quantity int) x
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddDocsInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelDocsInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActDocsInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsInvoices]
GO

Create Procedure [pur].[uspGetInvoices]
As
Begin
	Select docid,doclet,doc,docpto,docnum,docdate,
		SupplierID,Suppliername,provinceid,cityname,
		amount,stdid,detour,complaint,ticket
		From [pur].[vDocInvoices] a
End	
GO

Create Procedure [pur].[uspAddDocsInvoices]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@UserLog varchar(20),@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @DocID int,@DocLet char(1),@Doc char(2),
				@DocPto int,@DocNum int,@EntityID int
			Select Top 1 @DocLet=DocLet,@Doc=Doc,@DocPto=DocPto,@DocNum=DocNum,
				@EntityID=SupplierID
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocLet char(1),Doc char(2),DocPto int,DocNum int,SupplierID int)
			Exec [gen].[uspAddDocuments] @DocLet,@Doc,@DocPto,@DocNum,@EntityID,@DocID output
			Insert Into [pur].[Invoices]
				(DocID,InvTypeID,FacTypeID,DocLet,Doc,DocPto,DocNum,Trans,
					SupplierID,SuppPayID,PayTypeID,DocDate,ExpDate,FinDate,RegDate,
					Amount,AmountGrav,AmountNGra,AmountIva,IvaTasas,
					AmountPIva,AmountPIBr,AmountPMun,AmountIInt,AmountOtri,AmountIFac,
					Discount1,Discount2,DiscFinc,Cai,CaiExp,Note,CreUser)
				Select @DocID,InvTypeID,FacTypeID,DocLet,Doc,DocPto,DocNum,Trans,
					SupplierID,SuppPayID,PayTypeID,DocDate,ExpDate,FinDate,
					RegDate=case when RegDate is null or RegDate<DocDate then DocDate else RegDate end,
					Amount,AmountGrav,AmountNGra,AmountIva,IvaTasas,
					AmountPIva,AmountPIBr,AmountPMun,AmountIInt,AmountOtri,AmountIFac,
					Discount1,Discount2,DiscFinc,Cai,CaiExp,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,InvTypeID tinyint,FacTypeID int,
						DocLet char(1),Doc char(2),DocPto int,DocNum int,Trans int,
						DocDate smalldatetime,ExpDate smalldatetime,
						RegDate smalldatetime,FinDate smalldatetime,
						SupplierID int,SuppPayID int,PayTypeID tinyint,Amount money,
						AmountGrav money,AmountNGra money,AmountIva money,IvaTasas int,
						AmountPIva money,AmountPIBr money,AmountPMun money,
						AmountIInt money,AmountOTri money,AmountIFac money,
						Discount1 smallmoney,Discount2 smallmoney,DiscFinc smallmoney,
						Cai char(14),CaiExp smalldatetime,Note varchar(250))				
			Set @RetVal=Convert(char(12),@DocID)+Convert(char(8),@DocNum)
			Exec sp_xml_removedocument @iDoc
			Exec [acc].[uspUpdDocsEntry] 'FC',@DocID,@XmlPathEntry,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsTaxes] @DocID,@XmlPathTaxes,@XmlEntity,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspUpdDocsInvoices]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@UserLog varchar(20),@DocID int output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Set @DocID=(Select DocID From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int))
			Update [pur].[Invoices]
				Set InvTypeID=x.InvTypeID,FacTypeID=x.FacTypeID,
					DocLet=x.DocLet,Doc=x.Doc,DocPto=x.DocPto,DocNum=x.DocNum,
					RegDate=case when x.RegDate is null or x.RegDate<x.DocDate then x.DocDate else x.RegDate end,
					Trans=x.Trans,SupplierID=x.SupplierID,
					SuppPayID=x.SuppPayID,PayTypeID=x.PayTypeID,
					DocDate=x.DocDate,ExpDate=x.ExpDate,FinDate=x.FinDate,Amount=x.Amount,
					AmountGrav=x.AmountGrav,AmountNGra=x.AmountNGra,AmountIva=x.AmountIva,
					AmountPIva=x.AmountPIva,AmountPIBr=x.AmountPIBr,AmountPMun=x.AmountPMun,
					AmountIInt=x.AmountIInt,AmountOTri=x.AmountOTri,AmountIFac=x.AmountIFac,
					IvaTasas=x.IvaTasas,StdID=x.StdID,Closed=x.Closed,
					Discount1=x.Discount1,Discount2=x.Discount2,DiscFinc=x.DiscFinc,
					Cai=x.Cai,CaiExp=x.CaiExp,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[Invoices] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,InvTypeID tinyint,FacTypeID int,
						DocLet char(1),Doc char(2),DocPto int,DocNum int,Trans int,
						DocDate smalldatetime,ExpDate smalldatetime,
						RegDate smalldatetime,FinDate smalldatetime,
						SupplierID int,SuppPayID int,PayTypeID tinyint,Amount money,
						AmountGrav money,AmountNGra money,AmountIva money,IvaTasas int,
						AmountPIva money,AmountPIBr money,AmountPMun money,
						AmountIInt money,AmountOTri money,AmountIFac money,
						Discount1 smallmoney,Discount2 smallmoney,DiscFinc smallmoney,
						Cai char(14),CaiExp smalldatetime,Note varchar(250),
						StdID char(1),Closed bit)  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [acc].[uspUpdDocsEntry] 'FC',@DocID,@XmlPathEntry,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsTaxes] @DocID,@XmlPathTaxes,@XmlEntity,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspDelDocsInvoices] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [pur].[Invoices]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [pur].[uspGetDocsInvoices] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pur].[vDocInvoices]'
		Set @Columns='docid,doctyp,invtypeid,factypeid,doclet,doc,docpto,docnum,
			trans,docdate,expdate,regdate,findate,daysexp,daysfin,
			SupplierID,SuppPayID,paytypeid,Suppliername,
			cityname,provinceid,amount,amountgrav,amountngra,amountiva,ivatasas,
			amountpiva,amountpibr,amountpmun,amountiint,amountotri,amountifac,
			discount1,discount2,discfinc,cai,caiexp,note,
			detourid,detour,complaintid,complaint,ticketid,ticket,
			stdid,stdcauseid,stdnote,stdwflowid,closed,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

Create Procedure [pur].[uspActDocsInvoices] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [pur].[Invoices] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[Invoices]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetInvTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetInvTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddCrudInvTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddCrudInvTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudInvTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudInvTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelCrudInvTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelCrudInvTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActCrudInvTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActCrudInvTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudInvTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudInvTypes]
GO


Create Procedure [pur].[uspGetInvTypes]
As
Begin
	Select InvTypeID,Name,Active
		From [pur].[InvTypes]
		Where Enabled=1
End	
GO

Create Procedure [pur].[uspAddCrudInvTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [pur].[InvTypes]
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [pur].[uspUpdCrudInvTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [pur].[InvTypes]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[InvTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID int,Name char(30),Active bit) x
				Where a.InvTypeID=x.InvTypeID	
			Set @Flag=@@Rowcount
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

Create Procedure [pur].[uspDelCrudInvTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [pur].[InvTypes]
			Where InvTypeID In (Select InvTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (InvTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [pur].[uspActCrudInvTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [pur].[InvTypes] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[InvTypes]
			Where InvTypeID In (Select InvTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (InvTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [pur].[uspGetCrudInvTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pur].[InvTypes]'
		Set @Columns='InvTypeID,name,active,enabled,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetRegsAdmDocTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetRegsAdmDocTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdRegsAdmDocTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdRegsAdmDocTypes]
GO

Create Procedure [pur].[uspGetRegsAdmDocTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pur].[vAdmDocTypes]'
		Set @Columns='admdocid,admdocname,supptypeid,supptypename,isrequired'
		Set @Sql='Select '+@Columns+' From '+@Source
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

Create Procedure [pur].[uspUpdRegsAdmDocTypes]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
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
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[AdmDocTypes]	
				Where Right('00'+Convert(varchar(2),AdmDocID),2)+Right('00'+Convert(varchar(2),SuppTypeID),2) Not In 
					(Select Right('00'+Convert(varchar(2),AdmDocID),2)+Right('00'+Convert(varchar(2),SuppTypeID),2)
						From OpenXml (@iDoc,@XmlPath,2) 
						With (AdmDocID tinyint,SuppTypeID int))
			Update [pur].[AdmDocTypes]
				Set IsRequired=x.IsRequired,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[AdmDocTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID tinyint,SuppTypeID tinyint,
						IsRequired bit) x
				Where a.AdmDocID=x.AdmDocID	and a.SuppTypeID=x.SuppTypeID
			Insert Into [pur].[AdmDocTypes]
				(AdmDocID,SuppTypeID,IsRequired)
				Select x.AdmDocID,x.SuppTypeID,x.IsRequired
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID tinyint,SuppTypeID int,IsRequired bit) x
					Left Outer Join [pur].[AdmDocTypes] y On x.AdmDocID=y.AdmDocID
						and x.SuppTypeID=y.SuppTypeID
					Where y.AdmDocID Is Null
			Set @Flag=@@Rowcount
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


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierGroupInvT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierGroupInvT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierGroupInvT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierGroupInvT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierGroupSupT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierGroupSupT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierGroupSupT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierGroupSupT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierGroupPayT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierGroupPayT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierGroupPayT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierGroupPayT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierGroupProv]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierGroupProv]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierGroupProv]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierGroupProv]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierGroupCity]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierGroupCity]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierGroupCity]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierGroupCity]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierGroupAmoG]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierGroupAmoG]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierGroupAmoG]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierGroupAmoG]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierGroupUser]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierGroupUser]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierGroupUser]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierGroupUser]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetSupplierGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetSupplierGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddCrudSupplierGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddCrudSupplierGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelCrudSupplierGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelCrudSupplierGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActCrudSupplierGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActCrudSupplierGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierGroups]
GO

Create Procedure [pur].[uspGetSupplierGroups]
(
	@UserLog varchar(20)
)
As
Begin
	Select a.SuppGroupID,a.Name
		From [pur].[SupplierGroups] a
		Left Outer Join [pur].[SupplierGroupUser] b On a.SuppGroupID=b.SuppGroupID
		Where b.SuppGroupID Is Null Or
			(@UserLog In (Select UserLog=case when c.UserName is not null 
				then c.UserName else b.UserName end
				From [pur].[SupplierGroupUser] a
				Left Outer Join [dbo].[Users] b On a.UserGroupID=b.UserGroupID
					and (a.UserLevelID=0 Or b.UserLevelID<=a.UserLevelID)
				Left Outer Join [dbo].[Users] c On a.UserID=c.UserID
				Where a.Include=1 
					and (b.UserName=@UserLog Or c.UserName=@UserLog))
			and
				@UserLog Not In (Select UserLog=case when c.UserName is not null 
				then c.UserName else b.UserName end
				From [pur].[SupplierGroupUser] a
				Left Outer Join [dbo].[Users] b On a.UserGroupID=b.UserGroupID
					and (a.UserLevelID=0 Or b.UserLevelID<=a.UserLevelID)
				Left Outer Join [dbo].[Users] c On a.UserID=c.UserID
				Where a.Include=0
					and (b.UserName=@UserLog Or c.UserName=@UserLog)))
		Group By a.SuppGroupID,a.Name
End	
GO

Create Procedure [pur].[uspGetCrudSupplierGroupInvT] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SuppGroupID,
			a.InvTypeID,InvTypeName=isnull(b.Name,''),a.Include
		From [pur].[SupplierGroupInvT] a
		Left Outer Join [pur].[InvTypes] b On a.InvTypeID=b.InvTypeID
		Where a.SuppGroupID=@EntityID 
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

Create Procedure [pur].[uspGetCrudSupplierGroupSupT] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SuppGroupID,
			a.SuppTypeID,SupTypeName=isnull(b.Name,''),a.Include
		From [pur].[SupplierGroupSupT] a
		Left Outer Join [pur].[SupplierTypes] b On a.SuppTypeID=b.SuppTypeID
		Where a.SuppGroupID=@EntityID 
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

Create Procedure [pur].[uspGetCrudSupplierGroupPayT] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SuppGroupID,
			a.PayTypeID,PayTypeName=isnull(b.Name,''),a.Include
		From [pur].[SupplierGroupPayT] a
		Left Outer Join [acc].[PaymentTypes] b On a.PayTypeID=b.PayTypeID
		Where a.SuppGroupID=@EntityID 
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

Create Procedure [pur].[uspGetCrudSupplierGroupProv] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SuppGroupID,
			a.ProvinceID,ProvinceName=isnull(b.Name,''),a.Include
		From [pur].[SupplierGroupProv] a
		Left Outer Join [gen].[Provinces] b On a.ProvinceID=b.ProvinceID
		Where a.SuppGroupID=@EntityID 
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

Create Procedure [pur].[uspGetCrudSupplierGroupCity] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SuppGroupID,
			a.CityID,CityName=isnull(b.Name,''),a.Include
		From [pur].[SupplierGroupCity] a
		Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
		Where a.SuppGroupID=@EntityID 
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

Create Procedure [pur].[uspGetCrudSupplierGroupAmoG] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select SuppGroupID=@EntityID,
			a.AmountID,AmountName=a.Name,
			b.AmountMin,b.AmountMax,b.Include
		From [gen].[AmountGroups] a
		Left Outer Join [pur].[SupplierGroupAmoG] b On a.AmountID=b.AmountID
			and b.SuppGroupID=@EntityID
		Where a.AmountID In (1,2)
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

Create Procedure [pur].[uspGetCrudSupplierGroupUser] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SuppGroupID,
			a.UserGroupID,UserGroupName=isnull(b.Name,''),
			a.UserLevelID,UserLevelName=isnull(c.Name,''),
			a.UserID,UserName=isnull(d.UserName,''),a.Include
		From [pur].[SupplierGroupUser] a
		Left Outer Join [dbo].[UserGroups] b On a.UserGroupID=b.UserGroupID
		Left Outer Join [dbo].[UserLevels] c On a.UserLevelID=c.UserLevelID
		Left Outer Join [dbo].[Users] d On a.UserID=d.UserID
		Where a.SuppGroupID=@EntityID 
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


Create Procedure [pur].[uspUpdCrudSupplierGroupInvT]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[SupplierGroupInvT]
				Where SuppGroupID=@EntityID and InvTypeID Not In
					(Select InvTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (InvTypeID int)) 
			Update [pur].[SupplierGroupInvT]
				Set Include=x.Include,UpdDate=getdate()
				From [pur].[SupplierGroupInvT] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID int,Include bit) x
				Where a.SuppGroupID=@EntityID 
					and a.InvTypeID=x.InvTypeID
			Insert Into [pur].[SupplierGroupInvT]
				(SuppGroupID,InvTypeID,Include,UpdUser)
				Select @EntityID,x.InvTypeID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID int,Include bit) x
					Left Outer Join [pur].[SupplierGroupInvT] y On 
						@EntityID=y.SuppGroupID 
						and x.InvTypeID=y.InvTypeID
					Where y.SuppGroupID Is Null
			Set @Flag=@@Rowcount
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

Create Procedure [pur].[uspUpdCrudSupplierGroupSupT]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[SupplierGroupSupT]
				Where SuppGroupID=@EntityID and SuppTypeID Not In
					(Select SuppTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (SuppTypeID int)) 
			Update [pur].[SupplierGroupSupT]
				Set Include=x.Include,UpdDate=getdate()
				From [pur].[SupplierGroupSupT] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (SuppTypeID int,Include bit) x
				Where a.SuppGroupID=@EntityID 
					and a.SuppTypeID=x.SuppTypeID
			Insert Into [pur].[SupplierGroupSupT]
				(SuppGroupID,SuppTypeID,Include,UpdUser)
				Select @EntityID,x.SuppTypeID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (SuppTypeID int,Include bit) x
					Left Outer Join [pur].[SupplierGroupSupT] y On 
						@EntityID=y.SuppGroupID 
						and x.SuppTypeID=y.SuppTypeID
					Where y.SuppGroupID Is Null
			Set @Flag=@@Rowcount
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

Create Procedure [pur].[uspUpdCrudSupplierGroupPayT]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[SupplierGroupPayT]
				Where SuppGroupID=@EntityID and PayTypeID Not In
					(Select PayTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (PayTypeID int)) 
			Update [pur].[SupplierGroupPayT]
				Set Include=x.Include,UpdDate=getdate()
				From [pur].[SupplierGroupPayT] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PayTypeID int,Include bit) x
				Where a.SuppGroupID=@EntityID 
					and a.PayTypeID=x.PayTypeID
			Insert Into [pur].[SupplierGroupPayT]
				(SuppGroupID,PayTypeID,Include,UpdUser)
				Select @EntityID,x.PayTypeID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PayTypeID int,Include bit) x
					Left Outer Join [pur].[SupplierGroupPayT] y On 
						@EntityID=y.SuppGroupID 
						and x.PayTypeID=y.PayTypeID
					Where y.SuppGroupID Is Null
			Set @Flag=@@Rowcount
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

Create Procedure [pur].[uspUpdCrudSupplierGroupProv]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[SupplierGroupProv]
				Where SuppGroupID=@EntityID and ProvinceID Not In
					(Select ProvinceID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (ProvinceID char(2))) 
			Update [pur].[SupplierGroupProv]
				Set Include=x.Include,UpdDate=getdate()
				From [pur].[SupplierGroupProv] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ProvinceID char(2),Include bit) x
				Where a.SuppGroupID=@EntityID 
					and a.ProvinceID=x.ProvinceID
			Insert Into [pur].[SupplierGroupProv]
				(SuppGroupID,ProvinceID,Include,UpdUser)
				Select @EntityID,x.ProvinceID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProvinceID char(2),Include bit) x
					Left Outer Join [pur].[SupplierGroupProv] y On 
						@EntityID=y.SuppGroupID 
						and x.ProvinceID=y.ProvinceID
					Where y.SuppGroupID Is Null
			Set @Flag=@@Rowcount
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

Create Procedure [pur].[uspUpdCrudSupplierGroupCity]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[SupplierGroupCity]
				Where SuppGroupID=@EntityID and CityID Not In
					(Select CityID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (CityID int)) 
			Update [pur].[SupplierGroupCity]
				Set Include=x.Include,UpdDate=getdate()
				From [pur].[SupplierGroupCity] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CityID int,Include bit) x
				Where a.SuppGroupID=@EntityID 
					and a.CityID=x.CityID
			Insert Into [pur].[SupplierGroupCity]
				(SuppGroupID,CityID,Include,UpdUser)
				Select @EntityID,x.CityID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (CityID int,Include bit) x
					Left Outer Join [pur].[SupplierGroupCity] y On 
						@EntityID=y.SuppGroupID 
						and x.CityID=y.CityID
					Where y.SuppGroupID Is Null
			Set @Flag=@@Rowcount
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

Create Procedure [pur].[uspUpdCrudSupplierGroupAmoG]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[SupplierGroupAmoG]
				Where SuppGroupID=@EntityID and AmountID Not In
					(Select AmountID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (AmountID int)) 
			Update [pur].[SupplierGroupAmoG]
				Set AmountMin=x.AmountMin,AmountMax=x.AmountMax,
					Include=x.Include,UpdDate=getdate()
				From [pur].[SupplierGroupAmoG] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AmountID int,AmountMin money,
						AmountMax money,Include bit) x
				Where a.SuppGroupID=@EntityID 
					and a.AmountID=x.AmountID
			Insert Into [pur].[SupplierGroupAmoG]
				(SuppGroupID,AmountID,AmountMin,AmountMax,Include,UpdUser)
				Select @EntityID,x.AmountID,x.AmountMin,x.AmountMax,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AmountID int,Include bit,
						AmountMin money,AmountMax money) x
					Left Outer Join [pur].[SupplierGroupAmoG] y On 
						@EntityID=y.SuppGroupID 
						and x.AmountID=y.AmountID
					Where y.SuppGroupID Is Null
			Set @Flag=@@Rowcount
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

Create Procedure [pur].[uspUpdCrudSupplierGroupUser]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[SupplierGroupUser]
				Where SuppGroupID=@EntityID 
					and str(UserGroupID,2)+str(UserLevelID,2)+str(UserID,3) Not In
					(Select str(UserGroupID,2)+str(UserLevelID,2)+str(UserID,3)
						From OpenXml (@iDoc,@XmlPath,2) 
						With (UserGroupID int,UserLevelID int,UserID int)) 
			Update [pur].[SupplierGroupUser]
				Set Include=x.Include,UpdDate=getdate()
				From [pur].[SupplierGroupUser] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserLevelID int,UserID int,Include bit) x
				Where a.SuppGroupID=@EntityID 
					and a.UserGroupID=x.UserGroupID
					and a.UserLevelID=x.UserLevelID
					and a.UserID=x.UserID
			Insert Into [pur].[SupplierGroupUser]
				(SuppGroupID,UserGroupID,UserLevelID,UserID,Include,UpdUser)
				Select @EntityID,x.UserGroupID,x.UserLevelID,
					x.UserID,x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserLevelID int,UserID int,Include bit) x
					Left Outer Join [pur].[SupplierGroupUser] y On 
						@EntityID=y.SuppGroupID 
						and x.UserGroupID=y.UserGroupID
						and x.UserLevelID=y.UserLevelID
						and x.UserID=y.UserID
					Where y.SuppGroupID Is Null
			Set @Flag=@@Rowcount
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


Create Procedure [pur].[uspAddCrudSupplierGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathInvTypes varchar(100),
	@XmlPathSupplierTypes varchar(100),
	@XmlPathPaymentTypes varchar(100),
	@XmlPathProvinces varchar(100),
	@XmlPathCities varchar(100),
	@XmlPathAmountGroups varchar(100),
	@XmlPathGroupLevelUsers varchar(100),
	@UserLog varchar(20),@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [pur].[SupplierGroups]
				(Name,Active,UpdUser,CreUser)
				Select Name,Active,@UserLog,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdCrudSupplierGroupInvT] @XmlPathInvTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupSupT] @XmlPathSupplierTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupPayT] @XmlPathPaymentTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupProv] @XmlPathProvinces,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupCity] @XmlPathCities,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupAmoG] @XmlPathAmountGroups,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupUser] @XmlPathGroupLevelUsers,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [pur].[uspUpdCrudSupplierGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathInvTypes varchar(100),
	@XmlPathSupplierTypes varchar(100),
	@XmlPathPaymentTypes varchar(100),
	@XmlPathProvinces varchar(100),
	@XmlPathCities varchar(100),
	@XmlPathAmountGroups varchar(100),
	@XmlPathGroupLevelUsers varchar(100),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [pur].[SupplierGroups]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[SupplierGroups] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (SuppGroupID int,Name char(30),Active bit) x
				Where a.SuppGroupID=x.SuppGroupID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Declare @EntityID int=(Select SuppGroupID 
				From OpenXml (@iDoc,@XmlPath,2) With (SuppGroupID int))
			Exec [pur].[uspUpdCrudSupplierGroupInvT] @XmlPathInvTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupSupT] @XmlPathSupplierTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupPayT] @XmlPathPaymentTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupProv] @XmlPathProvinces,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupCity] @XmlPathCities,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupAmoG] @XmlPathAmountGroups,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupUser] @XmlPathGroupLevelUsers,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [pur].[uspDelCrudSupplierGroups] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [pur].[SupplierGroups]
			Where SuppGroupID In (Select SuppGroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (SuppGroupID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [pur].[uspGetCrudSupplierGroups] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pur].[SupplierGroups]'
		Set @Columns='SuppGroupID,name,active,,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetSuppliers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddCrudSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddCrudSuppliers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSuppliers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelCrudSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelCrudSuppliers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActCrudSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActCrudSuppliers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSuppliers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsSuppliers]
GO

Create Procedure [pur].[uspUpdDocsSuppliers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [pur].[Suppliers]
				Set Name=x.Name,Active=x.Active,AdmDoc=x.AdmDoc,
					SuppTypeID=x.SuppTypeID,TaxName=x.TaxName,
					Cuit=x.Cuit,IvaID=x.IvaID,DaysExp=x.DaysExp,
					PayTypeID=x.PayTypeID,GciaTypeID=x.GciaTypeID,
					GciaInsc=x.GciaInsc,IngBTypeID=x.IngBTypeID,
					IngBInsc=x.IngBInsc,AccDeuID=x.AccDeuID,
					AccAcrID=x.AccAcrID,DiscFinc=x.DiscFinc,
					Cai=x.Cai,CaiExp=x.CaiExp,BankID=x.BankID,
					BankAccount=x.BankAccount,CBU=x.CBU,
					AddressStreet=x.AddressStreet,DaysFin=x.DaysFin,
					AddressNumber=x.AddressNumber,
					AddressFloor=x.AddressFloor,NoteInv=x.NoteInv,
					CityID=x.CityID,PostalCode=x.PostalCode,
					Phone=x.Phone,Fax=x.Fax,Contact=x.Contact,
					Schedule=x.Schedule,Note=x.Note,
					Discount1=x.Discount1,Discount2=x.Discount2,
					VacationsDateIni=x.VacationsDateIni,
					VacationsDateEnd=x.VacationsDateEnd,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[Suppliers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (SupplierID int,Name varchar(50),Active bit,AdmDoc bit,
						SuppTypeID tinyint,TaxName varchar(50),Cuit char(11),
						IvaID tinyint,PayTypeID tinyint,GciaTypeID tinyint,
						GciaInsc char(10),IngBTypeID tinyint,IngBInsc char(10),
						AccDeuID char(7),AccAcrID char(7),DaysExp int,
						Cai char(14),CaiExp smalldatetime,BankID int,
						BankAccount char(16),CBU char(22),DaysFin int,
						AddressStreet varchar(80),
						AddressNumber varchar(10),NoteInv varchar(250),
						AddressFloor tinyint,Note varchar(250),
						AddressNote varchar(200),CityID int,
						PostalCode char(8),Email varchar(200),
						Phone varchar(200),Fax varchar(200),
						Contact varchar(200),Schedule varchar(200),
						Discount1 decimal,Discount2 decimal,DiscFinc decimal,
						VacationsDateIni date,VacationsDateEnd date) x
				Where a.SupplierID=x.SupplierID	
			Set @Flag=@@Rowcount
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspGetSuppliers]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
--Exec pur.uspGetSuppliers '',0,'marcelo'
--Exec pur.uspGetSuppliers 'L',0,'marcelo'
--Exec pur.uspGetSuppliers '43',0,'marcelo'
--Exec pur.uspGetSuppliers '30583783519',0,'marcelo'
Begin
	Begin Try
		Set @SearchByID=IsNumeric(@SearchText)
		If @SearchByID=0
			Select a.SupplierID,a.Name,b.provinceid,
				cityname=b.name,a.active,a.phone,a.cuit
				From [pur].[Suppliers] a
				Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
				Where a.Enabled=1 and (@SearchText='' 
					OR Substring(a.Name,1,len(@SearchText))=@SearchText)
		Else
			Begin
				If Len(@SearchText)<6
					Select a.SupplierID,a.Name,b.provinceid,
						cityname=b.name,a.active,a.phone,a.cuit
						From [pur].[Suppliers] a
						Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
						Where Convert(int,@SearchText)=a.SupplierID
							and a.Enabled=1
				Else
					Select a.SupplierID,a.Name,b.provinceid,
						cityname=b.name,a.active,a.phone,a.cuit
						From [pur].[Suppliers] a
						Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
						Where (Len(@SearchText)=11 and a.Cuit=@SearchText)
							and a.Enabled=1
			End
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch

End	
GO

Create Procedure [pur].[uspAddCrudSuppliers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathAdmDocs varchar(100),@XmlPathFacTypes varchar(100),
	@XmlPathTaxes varchar(100),@XmlPathRetencionesIB varchar(100),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [pur].[Suppliers]
				(Name,Active,AdmDoc,SuppTypeID,TaxName,Cuit,IvaID,
					PayTypeID,DaysExp,DaysFin,GciaTypeID,GciaInsc,IngBTypeID,
					IngBInsc,AccDeuID,AccAcrID,
					Cai,CaiExp,BankID,BankAccount,CBU,AddressStreet,
					AddressNumber,AddressFloor,AddressNote,CityID,
					PostalCode,Email,Phone,Fax,Contact,Schedule,
					Note,Discount1,Discount2,DiscFinc,NoteInv,
					VacationsDateIni,VacationsDateEnd,CreUser)
				Select Name,Active,AdmDoc,SuppTypeID,TaxName,Cuit,IvaID,
					PayTypeID,DaysExp,DaysFin,GciaTypeID,GciaInsc,
					IngBTypeID,IngBInsc,AccDeuID,AccAcrID,
					Cai,CaiExp,BankID,BankAccount,CBU,AddressStreet,
					AddressNumber,AddressFloor,AddressNote,CityID,
					PostalCode,Email,Phone,Fax,Contact,Schedule,
					Note,Discount1,Discount2,DiscFinc,NoteInv,
					VacationsDateIni,VacationsDateEnd,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,AdmDoc bit,SuppTypeID tinyint,
						TaxName varchar(50),Cuit char(11),IvaID tinyint,
						PayTypeID tinyint,GciaTypeID tinyint,GciaInsc char(10),
						IngBTypeID tinyint,IngBInsc char(10),DaysExp int,
						AccDeuID char(7),AccAcrID char(7),DaysFin int,
						Cai char(14),CaiExp smalldatetime,BankID int,
						BankAccount char(16),CBU char(22),
						AddressStreet varchar(80),
						AddressNumber varchar(10),NoteInv varchar(250),
						AddressFloor tinyint,Note varchar(250),
						AddressNote varchar(200),CityID int,
						PostalCode char(8),Email varchar(200),
						Phone varchar(200),Fax varchar(200),
						Contact varchar(200),Schedule varchar(200),
						Discount1 decimal,Discount2 decimal,DiscFinc decimal,
						VacationsDateIni date,VacationsDateEnd date)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdCrudAdmDocSupp] @XmlPathAdmDocs,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudFacTypeSupp] @XmlPathFacTypes,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudTaxesSupp] @XmlPathTaxes,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudRetencionesIBSupp] @XmlPathRetencionesIB,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspUpdCrudSuppliers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathAdmDocs varchar(100),@XmlPathFacTypes varchar(100),
	@XmlPathTaxes varchar(100),@XmlPathRetencionesIB varchar(100),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [pur].[Suppliers]
				Set Name=x.Name,Active=x.Active,AdmDoc=x.AdmDoc,
					SuppTypeID=x.SuppTypeID,TaxName=x.TaxName,
					Cuit=x.Cuit,IvaID=x.IvaID,DaysExp=x.DaysExp,
					PayTypeID=x.PayTypeID,GciaTypeID=x.GciaTypeID,
					GciaInsc=x.GciaInsc,IngBTypeID=x.IngBTypeID,
					IngBInsc=x.IngBInsc,AccDeuID=x.AccDeuID,
					AccAcrID=x.AccAcrID,DiscFinc=x.DiscFinc,
					Cai=x.Cai,CaiExp=x.CaiExp,BankID=x.BankID,
					BankAccount=x.BankAccount,CBU=x.CBU,
					AddressStreet=x.AddressStreet,DaysFin=x.DaysFin,
					AddressNumber=x.AddressNumber,
					AddressFloor=x.AddressFloor,NoteInv=x.NoteInv,
					CityID=x.CityID,PostalCode=x.PostalCode,
					Phone=x.Phone,Fax=x.Fax,Contact=x.Contact,
					Schedule=x.Schedule,Note=x.Note,
					Discount1=x.Discount1,Discount2=x.Discount2,
					VacationsDateIni=x.VacationsDateIni,
					VacationsDateEnd=x.VacationsDateEnd,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[Suppliers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (SupplierID int,Name varchar(50),Active bit,AdmDoc bit,
						SuppTypeID tinyint,TaxName varchar(50),Cuit char(11),
						IvaID tinyint,PayTypeID tinyint,GciaTypeID tinyint,
						GciaInsc char(10),IngBTypeID tinyint,IngBInsc char(10),
						AccDeuID char(7),AccAcrID char(7),DaysExp int,
						Cai char(14),CaiExp smalldatetime,BankID int,
						BankAccount char(16),CBU char(22),DaysFin int,
						AddressStreet varchar(80),
						AddressNumber varchar(10),NoteInv varchar(250),
						AddressFloor tinyint,Note varchar(250),
						AddressNote varchar(200),CityID int,
						PostalCode char(8),Email varchar(200),
						Phone varchar(200),Fax varchar(200),
						Contact varchar(200),Schedule varchar(200),
						Discount1 decimal,Discount2 decimal,DiscFinc decimal,
						VacationsDateIni date,VacationsDateEnd date) x
				Where a.SupplierID=x.SupplierID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select SupplierID 
				From OpenXml (@iDoc,@XmlPath,2) With (SupplierID int))			
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdCrudAdmDocSupp] @XmlPathAdmDocs,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudFacTypeSupp] @XmlPathFacTypes,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudTaxesSupp] @XmlPathTaxes,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudRetencionesIBSupp] @XmlPathRetencionesIB,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspDelCrudSuppliers] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [pur].[Suppliers]
			Where SupplierID In (Select SupplierID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (SupplierID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspActCrudSuppliers] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [pur].[Suppliers]
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[Suppliers]
			Where SupplierID In (Select SupplierID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (SupplierID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspGetCrudSuppliers] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(800),@Sql varchar(1000)
		Set @Source='[pur].[vSuppliers]'
		Set @Columns='SupplierID,name,active,enabled,admdoc,supptypeid,taxname,cuit,ivaid,
			paytypeid,daysexp,daysfin,gciatypeid,gciainsc,ingbtypeid,ingbinsc,accdeuid,
			accacrid,cai,caiexp,bankid,bankaccount,cbu,email,phone,fax,contact,
			addressstreet,addressnumber,addressfloor,addressnote,postalcode,
			cityid,cityname,citypostalcode,provinceid,provincename,
			schedule,note,upduser,upddate,creuser,credate,noteinv,
			accdeuname,accacrname,discount1,discount2,discfinc,
			vacations,VacationsDateIni,VacationsDateEnd' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspRepSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepSuppliers]
GO
Create Procedure [pur].[uspRepSuppliers]
(
	@Filter int,
	@InvTypeID tinyint,@SuppGroupID tinyint,
	@SuppTypeID tinyint,@PayTypeID tinyint,
	@ProvinceID char(2),@CityID int,
	@IvaID int,@IngBTypeID tinyint,
	@GciaTypeID tinyint,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.SupplierID,a.Name,a.Active,a.AdmDoc,a.TaxName,
			a.AddressStreet,a.AddressNumber,a.AddressNumber,a.AddressFloor,a.AddressNote,
			a.Email,a.Phone,a.Fax,a.Contact,a.Schedule,a.Note,
			a.Discount1,a.Discount2,a.DiscFinc,
			a.VacationsDateIni,a.VacationsDateEnd,a.NoteInv,
			a.SuppTypeID,SuppTypeName=isnull(b.Name,'SIN ASIGNAR'),a.PostalCode,
			a.PayTypeID,PayTypeName=isnull(c.Name,'SIN ASIGNAR'),a.DaysExp,a.DaysFin,a.CityID,
			CityName=isnull(d.Name,'SIN ASIGNAR'),CityPostalCode=isnull(d.PostalCode,''),
			ProvinceID=isnull(d.ProvinceID,''),ProvinceName=isnull(d.ProvinceName,'SIN ASIGNAR'),
			a.IvaID,IvaName=isnull(e.Name,'SIN ASIGNAR'),a.Cuit,
			a.IngBInsc,a.IngBTypeID,IngBTypeName=isnull(f.Name,'SIN ASIGNAR'),
			a.GciaInsc,a.GciaTypeID,GciaTypeName=isnull(g.Name,'SIN ASIGNAR')
			From [pur].[Suppliers] a
			Left Outer Join [pur].[SupplierTypes] b On a.SuppTypeID=b.SuppTypeID
			Left Outer Join [acc].[PaymentTypes] c On a.PayTypeID=c.PayTypeID
			Left Outer Join [gen].[vCities] d On a.CityID=d.CityID
			Left Outer Join [acc].[Iva] e On a.IvaID=e.IvaID
			Left Outer Join [acc].[IngBrutosTypes] f On a.IngBTypeID=f.IngBTypeID
			Left Outer Join [acc].[InscGciasTypes] g On a.GciaTypeID=g.GciaTypeID
			Where case when @Filter=0 and a.Active=1 then 1
				when @Filter=1 and a.Active=0 then 1
				when @Filter=2 then 1 else 0 end=1
				and (@InvTypeID=0 or a.SupplierID In 
					(Select SupplierID From [pur].[vInvTypeSupp] Where InvTypeID=@InvTypeID))
				and (@SuppTypeID=0 or @SuppTypeID=a.SuppTypeID or (@SuppTypeID=100 and b.Name Is Null))
				and (@PayTypeID=0 or @PayTypeID=a.PayTypeID or (@PayTypeID=100 and c.Name Is Null))
				and (@CityID=0 or @CityID=a.CityID or (@CityID=100000 and d.Name Is Null))
				and (@ProvinceID='' or @ProvinceID=d.ProvinceID or (@ProvinceID='ZZ' and d.Name Is Null))
				and (@IvaID=0 or @IvaID=a.IvaID or (@IvaID=100 and f.Name Is Null))
				and (@IngBTypeID=0 or @IngBTypeID=a.IngBTypeID or (@IngBTypeID=100 and f.Name Is Null))
				and (@GciaTypeID=0 or @GciaTypeID=a.GciaTypeID or (@GciaTypeID=100 and g.Name Is Null))
				and a.Enabled=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetSupplierTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetSupplierTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddCrudSupplierTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddCrudSupplierTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelCrudSupplierTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelCrudSupplierTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActCrudSupplierTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActCrudSupplierTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierTypes]
GO


Create Procedure [pur].[uspGetSupplierTypes]
As
Begin
	Select SuppTypeID,Name
		From [pur].[SupplierTypes]
End	
GO

Create Procedure [pur].[uspAddCrudSupplierTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [pur].[SupplierTypes]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [pur].[uspUpdCrudSupplierTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [pur].[SupplierTypes]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[SupplierTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (SuppTypeID int,Name char(30)) x
				Where a.SuppTypeID=x.SuppTypeID	
			Set @Flag=@@Rowcount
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

Create Procedure [pur].[uspDelCrudSupplierTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [pur].[SupplierTypes]
			Where SuppTypeID In (Select SuppTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (SuppTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [pur].[uspGetCrudSupplierTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pur].[SupplierTypes]'
		Set @Columns='SuppTypeID,name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetRegsAccountManagement]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetRegsAccountManagement]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdRegsAccountManagement]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdRegsAccountManagement]
GO

Create Procedure [sal].[uspGetRegsAccountManagement] 
	(
		@CustomerID int,@State char(1),
		@DateIni char(8),@DateEnd char(8)
	)
As
Begin
	Select a.DocID,a.Doc,a.DocDate,a.AmountDoc,a.AmountPay,a.AmountPan,a.State,
		CreUser=(Select Top 1 CreUser  From [sal].[AccountManagement] 
			Where DocID=a.DocID	Order By CreDate Desc),
		CreDate=(Select Top 1 CreDate  From [sal].[AccountManagement] 
			Where DocID=a.DocID	Order By CreDate Desc),
		Note=(Select Top 1 Note  From [sal].[AccountManagement] 
			Where DocID=a.DocID	Order By CreDate Desc)
		From [sal].[Accounts] a
		Where a.CustomerID=@CustomerID and a.State=@State
			and a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
End
GO


Create Procedure [sal].[uspUpdRegsAccountManagement]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
		@XmlPathDocs varchar(100),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sal].[AccountManagement]
				(CustomerID,State,Note,CreUser)
				Select CustomerID,State,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2)
					With (CustomerID int,State char(1),Note varchar(250))
			Declare @ManageID int=(Select Scope_Identity())
			Insert Into [sal].[AccountManagementDocs]
				(ManageID,DocID)
				Select @ManageID,DocID
					From OpenXml (@iDoc,@XmlPathDocs,2) With (DocID int,Selected bit)
					Where Selected=1
			Set @Flag=@@Rowcount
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddDocsAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdDocsAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelDocsAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActDocsAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetDocsAdjustmentsAcc]
GO

Create Procedure [sal].[uspGetAdjustmentsAcc]
As
Begin
	Select docid,doclet,doc,docpto,docnum,docdate,
		customerid,customername,provinceid,cityname,
		amount,stdid,detour,complaint,ticket
		From [sal].[vDocAdjustmentsAcc] a
End	
GO

Create Procedure [sal].[uspAddDocsAdjustmentsAcc]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @DocID int,@DocLet char(1),@Doc char(2),@DocPto int,@DocNum int
			Select Top 1 @DocLet=DocLet,@Doc=Doc,@DocPto=DocPto
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocLet char(1),Doc char(2),DocPto int)
			Set @DocNum=(Select Top 1 DocNum From [gen].[DocNums] Where DocTyp='AV' and Active=1)
			Update [gen].[DocNums] Set DocNum=DocNum+1
				From [gen].[DocNums] Where DocTyp='AV' and Active=1
			Exec [gen].[uspAddDocuments] @DocLet,'AV',@DocPto,@DocNum,0,@DocID output
			Insert Into [sal].[AdjustmentsAcc]
				(DocID,InvTypeID,DocLet,Doc,DocPto,DocNum,DocDate,CustomerID,Amount,Note,CreUser)
				Select @DocID,InvTypeID,DocLet,Doc,DocPto,@DocNum,DocDate,CustomerID,Amount,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID tinyint,DocLet char(1),Doc char(2),DocPto int,DocNum int,
						DocDate smalldatetime,CustomerID int,
						Amount money,Note varchar(250))
			Set @RetVal=Convert(char(12),@DocID)+Convert(char(8),@DocNum)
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

Create Procedure [sal].[uspUpdDocsAdjustmentsAcc]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[AdjustmentsAcc]
				Set InvTypeID=x.InvTypeID,DocLet=x.DocLet,Doc=x.Doc,
					DocPto=x.DocPto,DocNum=x.DocNum,
					customerid=x.customerid,DocDate=x.DocDate,
					Amount=x.Amount,StdID=x.StdID,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[AdjustmentsAcc] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID tinyint,DocID int,DocLet char(1),Doc char(2),
						DocPto int,DocNum int,DocDate smalldatetime,
						customerid int,Amount money,
						Note varchar(250),StdID char(1)) x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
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

Create Procedure [sal].[uspDelDocsAdjustmentsAcc] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[AdjustmentsAcc]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspGetDocsAdjustmentsAcc] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[vDocAdjustmentsAcc]'
		Set @Columns='docid,doctyp,invtypeid,doclet,doc,docpto,docnum,docdate,customerid,
			customername,cityname,provinceid,amount,
			detourid,detour,complaintid,complaint,ticketid,ticket,
			stdid,stdcauseid,stdnote,stdwflowid,note,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

Create Procedure [sal].[uspActDocsAdjustmentsAcc] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [sal].[AdjustmentsAcc] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[AdjustmentsAcc]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudAdmDocCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudAdmDocCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudAdmDocCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudAdmDocCust]
GO

Create Procedure [sal].[uspGetCrudAdmDocCust] 
	(
		@EntityID int,@EntityTypeID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select CustomerID=0,a.AdmDocID,AdmDocName=isnull(b.Name,''),
				Active=0,ExpDate=null
				From [sal].[AdmDocTypes] a
				Left Outer Join [gen].[AdmDocs] b On a.AdmDocID=b.AdmDocID
				Group By a.AdmDocID,b.Name
		Else 
			Select CustomerID=@EntityID,b.AdmDocID,AdmDocName=isnull(c.Name,''),
				Active=isnull(d.Active,0),d.ExpDate
				From [sal].[Customers] a
				Left Join [sal].[AdmDocTypes] b On b.CustTypeID=@EntityTypeID
				Right Outer Join [gen].[AdmDocs] c On b.AdmDocID=c.AdmDocID
				Left Outer Join [sal].[AdmDocCust] d On a.CustomerID=d.CustomerID
					and b.AdmDocID=d.AdmDocID
				Where a.CustomerID=@EntityID and b.AdmDocID is not null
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

Create Procedure [sal].[uspUpdCrudAdmDocCust]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[AdmDocCust]
				Where CustomerID=@EntityID and AdmDocID Not In
					(Select AdmDocID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (AdmDocID int)) 
			Update [sal].[AdmDocCust]
				Set Active=x.Active,ExpDate=x.ExpDate
				From [sal].[AdmDocCust] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID int,Active bit,
						ExpDate smalldatetime) x
				Where a.CustomerID=@EntityID and a.AdmDocID=x.AdmDocID
			Insert Into [sal].[AdmDocCust]
				(CustomerID,AdmDocID,Active,ExpDate)
				Select @EntityID,x.AdmDocID,x.Active,x.ExpDate
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID int,Active bit,
						ExpDate smalldatetime) x
					Left Outer Join [sal].[AdmDocCust] y On 
						@EntityID=y.CustomerID and x.AdmDocID=y.AdmDocID
					Where y.CustomerID Is Null
			Set @Flag=@@Rowcount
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


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetRegsAdmDocTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetRegsAdmDocTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdRegsAdmDocTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdRegsAdmDocTypes]
GO

Create Procedure [sal].[uspGetRegsAdmDocTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[vAdmDocTypes]'
		Set @Columns='admdocid,admdocname,custtypeid,custypename,isrequired'
		Set @Sql='Select '+@Columns+' From '+@Source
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


Create Procedure [sal].[uspUpdRegsAdmDocTypes]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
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
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[AdmDocTypes]	
				Where Right('00'+Convert(varchar(2),AdmDocID),2)+Right('00'+Convert(varchar(2),CustTypeID),2) Not In 
					(Select Right('00'+Convert(varchar(2),AdmDocID),2)+Right('00'+Convert(varchar(2),CustTypeID),2)
						From OpenXml (@iDoc,@XmlPath,2) 
						With (AdmDocID tinyint,CustTypeID int))
			Update [sal].[AdmDocTypes]
				Set IsRequired=x.IsRequired,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[AdmDocTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID tinyint,CustTypeID tinyint,
						IsRequired bit) x
				Where a.AdmDocID=x.AdmDocID	and a.CustTypeID=x.CustTypeID
			Insert Into [sal].[AdmDocTypes]
				(AdmDocID,CustTypeID,IsRequired)
				Select x.AdmDocID,x.CustTypeID,x.IsRequired
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID tinyint,CustTypeID int,IsRequired bit) x
					Left Outer Join [sal].[AdmDocTypes] y On x.AdmDocID=y.AdmDocID
						and x.CustTypeID=y.CustTypeID
					Where y.AdmDocID Is Null
			Set @Flag=@@Rowcount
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerGroupInvT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerGroupInvT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerGroupInvT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerGroupInvT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerGroupCutT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerGroupCutT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerGroupCutT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerGroupCutT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerGroupPayT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerGroupPayT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerGroupPayT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerGroupPayT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerGroupProv]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerGroupProv]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerGroupProv]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerGroupProv]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerGroupCity]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerGroupCity]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerGroupCity]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerGroupCity]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerGroupAmoG]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerGroupAmoG]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerGroupAmoG]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerGroupAmoG]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerGroupUser]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerGroupUser]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerGroupUser]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerGroupUser]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCustomerGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCustomerGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddCrudCustomerGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddCrudCustomerGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelCrudCustomerGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelCrudCustomerGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActCrudCustomerGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActCrudCustomerGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerGroups]
GO

Create Procedure [sal].[uspGetCustomerGroups]
(
	@UserLog varchar(20)
)
As
Begin
	Select a.CustGroupID,a.Name
		From [sal].[CustomerGroups] a
		Left Outer Join [sal].[CustomerGroupUser] b On a.CustGroupID=b.CustGroupID
		Where b.CustGroupID Is Null Or
			(@UserLog In (Select UserLog=case when c.UserName is not null 
				then c.UserName else b.UserName end
				From [sal].[CustomerGroupUser] a
				Left Outer Join [dbo].[Users] b On a.UserGroupID=b.UserGroupID
					and (a.UserLevelID=0 Or b.UserLevelID<=a.UserLevelID)
				Left Outer Join [dbo].[Users] c On a.UserID=c.UserID
				Where a.Include=1 
					and (b.UserName=@UserLog Or c.UserName=@UserLog))
			and
				@UserLog Not In (Select UserLog=case when c.UserName is not null 
				then c.UserName else b.UserName end
				From [sal].[CustomerGroupUser] a
				Left Outer Join [dbo].[Users] b On a.UserGroupID=b.UserGroupID
					and (a.UserLevelID=0 Or b.UserLevelID<=a.UserLevelID)
				Left Outer Join [dbo].[Users] c On a.UserID=c.UserID
				Where a.Include=0
					and (b.UserName=@UserLog Or c.UserName=@UserLog)))
		Group By a.CustGroupID,a.Name
End	
GO

Create Procedure [sal].[uspGetCrudCustomerGroupInvT] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustGroupID,
			a.InvTypeID,InvTypeName=isnull(b.Name,''),a.Include
		From [sal].[CustomerGroupInvT] a
		Left Outer Join [sal].[InvTypes] b On a.InvTypeID=b.InvTypeID
		Where a.CustGroupID=@EntityID 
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

Create Procedure [sal].[uspGetCrudCustomerGroupCutT] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustGroupID,
			a.CustTypeID,CustTypeName=isnull(b.Name,''),a.Include
		From [sal].[CustomerGroupCutT] a
		Left Outer Join [sal].[CustomerTypes] b On a.CustTypeID=b.CustTypeID
		Where a.CustGroupID=@EntityID 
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

Create Procedure [sal].[uspGetCrudCustomerGroupPayT] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustGroupID,
			a.PayTypeID,PayTypeName=isnull(b.Name,''),a.Include
		From [sal].[CustomerGroupPayT] a
		Left Outer Join [acc].[PaymentTypes] b On a.PayTypeID=b.PayTypeID
		Where a.CustGroupID=@EntityID 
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

Create Procedure [sal].[uspGetCrudCustomerGroupProv] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustGroupID,
			a.ProvinceID,ProvinceName=isnull(b.Name,''),a.Include
		From [sal].[CustomerGroupProv] a
		Left Outer Join [gen].[Provinces] b On a.ProvinceID=b.ProvinceID
		Where a.CustGroupID=@EntityID 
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

Create Procedure [sal].[uspGetCrudCustomerGroupCity] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustGroupID,
			a.CityID,CityName=isnull(b.Name,''),a.Include
		From [sal].[CustomerGroupCity] a
		Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
		Where a.CustGroupID=@EntityID 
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

Create Procedure [sal].[uspGetCrudCustomerGroupAmoG] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select CustGroupID=@EntityID,
			a.AmountID,AmountName=a.Name,
			b.AmountMin,b.AmountMax,b.Include
		From [gen].[AmountGroups] a
		Left Outer Join [sal].[CustomerGroupAmoG] b On a.AmountID=b.AmountID
			and b.CustGroupID=@EntityID
		Where a.AmountID In (1,2)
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

Create Procedure [sal].[uspGetCrudCustomerGroupUser] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustGroupID,
			a.UserGroupID,UserGroupName=isnull(b.Name,''),
			a.UserLevelID,UserLevelName=isnull(c.Name,''),
			a.UserID,UserName=isnull(d.UserName,''),a.Include
		From [sal].[CustomerGroupUser] a
		Left Outer Join [dbo].[UserGroups] b On a.UserGroupID=b.UserGroupID
		Left Outer Join [dbo].[UserLevels] c On a.UserLevelID=c.UserLevelID
		Left Outer Join [dbo].[Users] d On a.UserID=d.UserID
		Where a.CustGroupID=@EntityID 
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


Create Procedure [sal].[uspUpdCrudCustomerGroupInvT]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[CustomerGroupInvT]
				Where CustGroupID=@EntityID and InvTypeID Not In
					(Select InvTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (InvTypeID int)) 
			Update [sal].[CustomerGroupInvT]
				Set Include=x.Include,UpdDate=getdate()
				From [sal].[CustomerGroupInvT] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID int,Include bit) x
				Where a.CustGroupID=@EntityID 
					and a.InvTypeID=x.InvTypeID
			Insert Into [sal].[CustomerGroupInvT]
				(CustGroupID,InvTypeID,Include,UpdUser)
				Select @EntityID,x.InvTypeID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID int,Include bit) x
					Left Outer Join [sal].[CustomerGroupInvT] y On 
						@EntityID=y.CustGroupID 
						and x.InvTypeID=y.InvTypeID
					Where y.CustGroupID Is Null
			Set @Flag=@@Rowcount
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

Create Procedure [sal].[uspUpdCrudCustomerGroupCutT]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[CustomerGroupCutT]
				Where CustGroupID=@EntityID and CustTypeID Not In
					(Select CustTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (CustTypeID int)) 
			Update [sal].[CustomerGroupCutT]
				Set Include=x.Include,UpdDate=getdate()
				From [sal].[CustomerGroupCutT] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CustTypeID int,Include bit) x
				Where a.CustGroupID=@EntityID 
					and a.CustTypeID=x.CustTypeID
			Insert Into [sal].[CustomerGroupCutT]
				(CustGroupID,CustTypeID,Include,UpdUser)
				Select @EntityID,x.CustTypeID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (CustTypeID int,Include bit) x
					Left Outer Join [sal].[CustomerGroupCutT] y On 
						@EntityID=y.CustGroupID 
						and x.CustTypeID=y.CustTypeID
					Where y.CustGroupID Is Null
			Set @Flag=@@Rowcount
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

Create Procedure [sal].[uspUpdCrudCustomerGroupPayT]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[CustomerGroupPayT]
				Where CustGroupID=@EntityID and PayTypeID Not In
					(Select PayTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (PayTypeID int)) 
			Update [sal].[CustomerGroupPayT]
				Set Include=x.Include,UpdDate=getdate()
				From [sal].[CustomerGroupPayT] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PayTypeID int,Include bit) x
				Where a.CustGroupID=@EntityID 
					and a.PayTypeID=x.PayTypeID
			Insert Into [sal].[CustomerGroupPayT]
				(CustGroupID,PayTypeID,Include,UpdUser)
				Select @EntityID,x.PayTypeID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PayTypeID int,Include bit) x
					Left Outer Join [sal].[CustomerGroupPayT] y On 
						@EntityID=y.CustGroupID 
						and x.PayTypeID=y.PayTypeID
					Where y.CustGroupID Is Null
			Set @Flag=@@Rowcount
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

Create Procedure [sal].[uspUpdCrudCustomerGroupProv]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[CustomerGroupProv]
				Where CustGroupID=@EntityID and ProvinceID Not In
					(Select ProvinceID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (ProvinceID char(2))) 
			Update [sal].[CustomerGroupProv]
				Set Include=x.Include,UpdDate=getdate()
				From [sal].[CustomerGroupProv] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ProvinceID char(2),Include bit) x
				Where a.CustGroupID=@EntityID 
					and a.ProvinceID=x.ProvinceID
			Insert Into [sal].[CustomerGroupProv]
				(CustGroupID,ProvinceID,Include,UpdUser)
				Select @EntityID,x.ProvinceID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProvinceID char(2),Include bit) x
					Left Outer Join [sal].[CustomerGroupProv] y On 
						@EntityID=y.CustGroupID 
						and x.ProvinceID=y.ProvinceID
					Where y.CustGroupID Is Null
			Set @Flag=@@Rowcount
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

Create Procedure [sal].[uspUpdCrudCustomerGroupCity]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[CustomerGroupCity]
				Where CustGroupID=@EntityID and CityID Not In
					(Select CityID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (CityID int)) 
			Update [sal].[CustomerGroupCity]
				Set Include=x.Include,UpdDate=getdate()
				From [sal].[CustomerGroupCity] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CityID int,Include bit) x
				Where a.CustGroupID=@EntityID 
					and a.CityID=x.CityID
			Insert Into [sal].[CustomerGroupCity]
				(CustGroupID,CityID,Include,UpdUser)
				Select @EntityID,x.CityID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (CityID int,Include bit) x
					Left Outer Join [sal].[CustomerGroupCity] y On 
						@EntityID=y.CustGroupID 
						and x.CityID=y.CityID
					Where y.CustGroupID Is Null
			Set @Flag=@@Rowcount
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

Create Procedure [sal].[uspUpdCrudCustomerGroupAmoG]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[CustomerGroupAmoG]
				Where CustGroupID=@EntityID and AmountID Not In
					(Select AmountID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (AmountID int)) 
			Update [sal].[CustomerGroupAmoG]
				Set AmountMin=x.AmountMin,AmountMax=x.AmountMax,
					Include=x.Include,UpdDate=getdate()
				From [sal].[CustomerGroupAmoG] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AmountID int,AmountMin money,
						AmountMax money,Include bit) x
				Where a.CustGroupID=@EntityID 
					and a.AmountID=x.AmountID
			Insert Into [sal].[CustomerGroupAmoG]
				(CustGroupID,AmountID,AmountMin,AmountMax,Include,UpdUser)
				Select @EntityID,x.AmountID,x.AmountMin,x.AmountMax,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AmountID int,Include bit,
						AmountMin money,AmountMax money) x
					Left Outer Join [sal].[CustomerGroupAmoG] y On 
						@EntityID=y.CustGroupID 
						and x.AmountID=y.AmountID
					Where y.CustGroupID Is Null
			Set @Flag=@@Rowcount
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

Create Procedure [sal].[uspUpdCrudCustomerGroupUser]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[CustomerGroupUser]
				Where CustGroupID=@EntityID 
					and str(UserGroupID,2)+str(UserLevelID,2)+str(UserID,3) Not In
					(Select str(UserGroupID,2)+str(UserLevelID,2)+str(UserID,3)
						From OpenXml (@iDoc,@XmlPath,2) 
						With (UserGroupID int,UserLevelID int,UserID int)) 
			Update [sal].[CustomerGroupUser]
				Set Include=x.Include,UpdDate=getdate()
				From [sal].[CustomerGroupUser] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserLevelID int,UserID int,Include bit) x
				Where a.CustGroupID=@EntityID 
					and a.UserGroupID=x.UserGroupID
					and a.UserLevelID=x.UserLevelID
					and a.UserID=x.UserID
			Insert Into [sal].[CustomerGroupUser]
				(CustGroupID,UserGroupID,UserLevelID,UserID,Include,UpdUser)
				Select @EntityID,x.UserGroupID,x.UserLevelID,
					x.UserID,x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserLevelID int,UserID int,Include bit) x
					Left Outer Join [sal].[CustomerGroupUser] y On 
						@EntityID=y.CustGroupID 
						and x.UserGroupID=y.UserGroupID
						and x.UserLevelID=y.UserLevelID
						and x.UserID=y.UserID
					Where y.CustGroupID Is Null
			Set @Flag=@@Rowcount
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


Create Procedure [sal].[uspAddCrudCustomerGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathInvTypes varchar(100),
	@XmlPathCustomerTypes varchar(100),
	@XmlPathPaymentTypes varchar(100),
	@XmlPathProvinces varchar(100),
	@XmlPathCities varchar(100),
	@XmlPathAmountGroups varchar(100),
	@XmlPathGroupLevelUsers varchar(100),
	@UserLog varchar(20),@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sal].[CustomerGroups]
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [sal].[uspUpdCrudCustomerGroupInvT] @XmlPathInvTypes,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupCutT] @XmlPathCustomerTypes,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupPayT] @XmlPathPaymentTypes,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupProv] @XmlPathProvinces,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupCity] @XmlPathCities,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupAmoG] @XmlPathAmountGroups,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupUser] @XmlPathGroupLevelUsers,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [sal].[uspUpdCrudCustomerGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathInvTypes varchar(100),
	@XmlPathCustomerTypes varchar(100),
	@XmlPathPaymentTypes varchar(100),
	@XmlPathProvinces varchar(100),
	@XmlPathCities varchar(100),
	@XmlPathAmountGroups varchar(100),
	@XmlPathGroupLevelUsers varchar(100),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[CustomerGroups]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[CustomerGroups] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CustGroupID int,Name char(30),Active bit) x
				Where a.CustGroupID=x.CustGroupID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Declare @EntityID int=(Select CustGroupID 
				From OpenXml (@iDoc,@XmlPath,2) With (CustGroupID int))
			Exec [sal].[uspUpdCrudCustomerGroupInvT] @XmlPathInvTypes,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupCutT] @XmlPathCustomerTypes,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupPayT] @XmlPathPaymentTypes,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupProv] @XmlPathProvinces,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupCity] @XmlPathCities,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupAmoG] @XmlPathAmountGroups,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupUser] @XmlPathGroupLevelUsers,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [sal].[uspDelCrudCustomerGroups] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[CustomerGroups]
			Where CustGroupID In (Select CustGroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CustGroupID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspGetCrudCustomerGroups] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[CustomerGroups]'
		Set @Columns='CustGroupID,name,active,,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCustomers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddCrudCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddCrudCustomers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelCrudCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelCrudCustomers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActCrudCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActCrudCustomers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdDocsCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdDocsCustomers]
GO

Create Procedure [sal].[uspUpdDocsCustomers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[Customers]
				Set Name=x.Name,Active=x.Active,AdmDoc=x.AdmDoc,
					CustTypeID=x.CustTypeID,PayTypeID=x.PayTypeID,
					TaxName=x.TaxName,Cuit=x.Cuit,DaysExp=x.DaysExp,
					IvaID=x.IvaID,GciaTypeID=x.GciaTypeID,
					GciaInsc=x.GciaInsc,IngBTypeID=x.IngBTypeID,
					IngBInsc=x.IngBInsc,AccDeuID=x.AccDeuID,
					AccAcrID=x.AccAcrID,DiscFinc=x.DiscFinc,
					AddressStreet=x.AddressStreet,DaysFin=x.DaysFin,
					AddressNumber=x.AddressNumber,
					AddressFloor=x.AddressFloor,NoteInv=x.NoteInv,
					CityID=x.CityID,PostalCode=x.PostalCode,
					Phone=x.Phone,Fax=x.Fax,Contact=x.Contact,
					Schedule=x.Schedule,Note=x.Note,
					Discount1=x.Discount1,Discount2=x.Discount2,
					VacationsDateIni=x.VacationsDateIni,
					VacationsDateEnd=x.VacationsDateEnd,
					LimCredCtr=x.LimCredInv,LimCredInv=x.LimCredInv,
					LimCredVal=x.LimCredVal,LimCredDay=x.LimCredDay,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[Customers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CustomerID int,Name varchar(50),Active bit,AdmDoc bit,
						CustTypeID tinyint,PayTypeID tinyint,
						TaxName varchar(50),Cuit char(11),IvaID tinyint,
						GciaTypeID tinyint,GciaInsc char(10),
						IngBTypeID tinyint,IngBInsc char(10),
						AccDeuID char(7),AccAcrID char(7),
						AddressStreet varchar(80),DaysFin int,
						AddressNumber varchar(10),DaysExp int,
						AddressFloor tinyint,Note varchar(250),
						AddressNote varchar(200),CityID int,
						PostalCode char(8),Email varchar(200),
						Phone varchar(200),Fax varchar(200),NoteInv varchar(250),
						Contact varchar(200),Schedule varchar(200),
						Discount1 decimal,Discount2 decimal,DiscFinc decimal,
						VacationsDateIni date,VacationsDateEnd date,
						LimCredCtr bit,LimCredInv money,LimCredVal money,LimCredDay int) x
				Where a.CustomerID=x.CustomerID	
			Set @Flag=@@Rowcount
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspGetCustomers]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
--Exec sal.uspGetCustomers '',0,'marcelo'
--Exec sal.uspGetCustomers 'L',0,'marcelo'
--Exec sal.uspGetCustomers '111',0,'marcelo'
--Exec sal.uspGetCustomers '30999003156',0,'marcel
Begin
	Begin Try
		Set @SearchByID=IsNumeric(@SearchText)
		If @SearchByID=0
			Select a.CustomerID,a.Name,b.provinceid,
				cityname=b.name,a.active,a.phone,a.cuit
				From [sal].[Customers] a
				Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
				Where a.Enabled=1 and (@SearchText='' 
					OR Substring(a.Name,1,len(@SearchText))=@SearchText)
		Else
			Begin
				If Len(@SearchText)<6
					Select a.CustomerID,a.Name,b.provinceid,
						cityname=b.name,a.active,a.phone,a.cuit
						From [sal].[Customers] a
						Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
						Where Convert(int,@SearchText)=a.CustomerID
							and a.Enabled=1
				Else
					Select a.CustomerID,a.Name,b.provinceid,
						cityname=b.name,a.active,a.phone,a.cuit
						From [sal].[Customers] a
						Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
						Where (Len(@SearchText)=11 and a.Cuit=@SearchText)
							and a.Enabled=1
			End
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch

End	
GO


Create Procedure [sal].[uspAddCrudCustomers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathAdmDocs varchar(100),@XmlPathFacTypes varchar(100),
	@XmlPathPercepcionesIB varchar(100),@XmlPathTaxes varchar(100),
	@UserLog varchar(20),@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sal].[Customers]
				(Name,Active,AdmDoc,CustTypeID,PayTypeID,DaysExp,DaysFin,
					TaxName,Cuit,IvaID,GciaTypeID,GciaInsc,
					IngBTypeID,IngBInsc,AccDeuID,AccAcrID,AddressStreet,
					AddressNumber,AddressFloor,AddressNote,CityID,
					PostalCode,Email,Phone,Fax,Contact,Schedule,Note,
					Discount1,Discount2,DiscFinc,
					VacationsDateIni,VacationsDateEnd,NoteInv,
					LimCredCtr,LimCredInv,LimCredVal,LimCredDay,CreUser)
				Select Name,Active,AdmDoc,CustTypeID,PayTypeID,DaysExp,DaysFin,
					TaxName,Cuit,IvaID,GciaTypeID,GciaInsc,
					IngBTypeID,IngBInsc,AccDeuID,AccAcrID,AddressStreet,
					AddressNumber,AddressFloor,AddressNote,CityID,
					PostalCode,Email,Phone,Fax,Contact,Schedule,Note,
					Discount1,Discount2,DiscFinc,
					VacationsDateIni,VacationsDateEnd,NoteInv,
					LimCredCtr,LimCredInv,LimCredVal,LimCredDay,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,AdmDoc bit,
						CustTypeID tinyint,PayTypeID tinyint,
						TaxName varchar(50),Cuit char(11),IvaID tinyint,
						GciaTypeID tinyint,GciaInsc char(10),
						IngBTypeID tinyint,IngBInsc char(10),
						AccDeuID char(7),AccAcrID char(7),
						AddressStreet varchar(80),NoteInv varchar(250),
						AddressNumber varchar(10),DaysExp int,DaysFin int,
						AddressFloor tinyint,Note varchar(250),
						AddressNote varchar(200),CityID int,
						PostalCode char(8),Email varchar(200),
						Phone varchar(200),Fax varchar(200),
						Contact varchar(200),Schedule varchar(200),
						Discount1 decimal,Discount2 decimal,DiscFinc decimal,
						VacationsDateIni date,VacationsDateEnd date,
						LimCredCtr bit,LimCredInv money,LimCredVal money,LimCredDay int)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [sal].[uspUpdCrudAdmDocCust] @XmlPathAdmDocs,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudFacTypeCust] @XmlPathFacTypes,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudPercepcionesIBCust] @XmlPathPercepcionesIB,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudTaxesCust] @XmlPathTaxes,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspUpdCrudCustomers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathAdmDocs varchar(100),@XmlPathFacTypes varchar(100),
	@XmlPathPercepcionesIB varchar(100),@XmlPathTaxes varchar(100),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[Customers]
				Set Name=x.Name,Active=x.Active,AdmDoc=x.AdmDoc,
					CustTypeID=x.CustTypeID,PayTypeID=x.PayTypeID,
					TaxName=x.TaxName,Cuit=x.Cuit,DaysExp=x.DaysExp,
					IvaID=x.IvaID,GciaTypeID=x.GciaTypeID,
					GciaInsc=x.GciaInsc,IngBTypeID=x.IngBTypeID,
					IngBInsc=x.IngBInsc,AccDeuID=x.AccDeuID,
					AccAcrID=x.AccAcrID,DiscFinc=x.DiscFinc,
					AddressStreet=x.AddressStreet,DaysFin=x.DaysFin,
					AddressNumber=x.AddressNumber,
					AddressFloor=x.AddressFloor,NoteInv=x.NoteInv,
					CityID=x.CityID,PostalCode=x.PostalCode,
					Phone=x.Phone,Fax=x.Fax,Contact=x.Contact,
					Schedule=x.Schedule,Note=x.Note,
					Discount1=x.Discount1,Discount2=x.Discount2,
					VacationsDateIni=x.VacationsDateIni,
					VacationsDateEnd=x.VacationsDateEnd,
					LimCredCtr=x.LimCredInv,LimCredInv=x.LimCredInv,
					LimCredVal=x.LimCredVal,LimCredDay=x.LimCredDay,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[Customers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CustomerID int,Name varchar(50),Active bit,AdmDoc bit,
						CustTypeID tinyint,PayTypeID tinyint,
						TaxName varchar(50),Cuit char(11),IvaID tinyint,
						GciaTypeID tinyint,GciaInsc char(10),
						IngBTypeID tinyint,IngBInsc char(10),
						AccDeuID char(7),AccAcrID char(7),
						AddressStreet varchar(80),DaysFin int,
						AddressNumber varchar(10),DaysExp int,
						AddressFloor tinyint,Note varchar(250),
						AddressNote varchar(200),CityID int,
						PostalCode char(8),Email varchar(200),
						Phone varchar(200),Fax varchar(200),NoteInv varchar(250),
						Contact varchar(200),Schedule varchar(200),
						Discount1 decimal,Discount2 decimal,DiscFinc decimal,
						VacationsDateIni date,VacationsDateEnd date,
						LimCredCtr bit,LimCredInv money,LimCredVal money,LimCredDay int) x
				Where a.CustomerID=x.CustomerID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select CustomerID 
				From OpenXml (@iDoc,@XmlPath,2) With (CustomerID int))
			Exec sp_xml_removedocument @iDoc
			Exec [sal].[uspUpdCrudAdmDocCust] @XmlPathAdmDocs,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudFacTypeCust] @XmlPathFacTypes,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudPercepcionesIBCust] @XmlPathPercepcionesIB,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudTaxesCust] @XmlPathTaxes,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspDelCrudCustomers] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[Customers]
			Where CustomerID In (Select CustomerID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CustomerID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspActCrudCustomers] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [sal].[Customers] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[Customers]
			Where CustomerID In (Select CustomerID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CustomerID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspGetCrudCustomers] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(600),@Sql varchar(1000)
		Set @Source='[sal].[vCustomers]'
		Set @Columns='CustomerID,name,active,enabled,admdoc,CustTypeID,paytypeid,daysexp,
			daysfin,taxname,cuit,ivaid,gciatypeid,gciainsc,ingbtypeid,ingbinsc,
			accdeuid,accacrid,addressstreet,addressnumber,addressfloor,addressnote,
			postalcode,cityid,cityname,citypostalcode,provinceid,provincename,email,
			phone,fax,contact,schedule,note,upduser,upddate,creuser,credate,
			accdeuname,accacrname,discount1,discount2,discfinc,
			vacations,vacationsdateini,vacationsdateend,noteinv,
			limcredctr,limcredinv,limcredval,limcredday' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepCustomers]
GO
Create Procedure [sal].[uspRepCustomers]
(
	@Filter int,
	@InvTypeID tinyint,@CustGroupID tinyint,
	@CustTypeID tinyint,@PayTypeID tinyint,
	@ProvinceID char(2),@CityID int,
	@IvaID int,@IngBTypeID tinyint,
	@GciaTypeID tinyint,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.CustomerID,a.Name,a.Active,a.AdmDoc,a.TaxName,
			a.AddressStreet,a.AddressNumber,a.AddressNumber,a.AddressFloor,a.AddressNote,
			a.Email,a.Phone,a.Fax,a.Contact,a.Schedule,a.Note,
			a.Discount1,a.Discount2,a.DiscFinc,
			a.VacationsDateIni,a.VacationsDateEnd,
			a.LimCredCtr,a.LimCredInv,a.LimCredVal,a.LimCredDay,a.NoteInv,
			a.CustTypeID,CustTypeName=isnull(b.Name,'SIN ASIGNAR'),a.PostalCode,
			a.PayTypeID,PayTypeName=isnull(c.Name,'SIN ASIGNAR'),a.DaysExp,a.DaysFin,a.CityID,
			CityName=isnull(d.Name,'SIN ASIGNAR'),CityPostalCode=isnull(d.PostalCode,''),
			ProvinceID=isnull(d.ProvinceID,''),ProvinceName=isnull(d.ProvinceName,'SIN ASIGNAR'),
			a.IvaID,IvaName=isnull(e.Name,'SIN ASIGNAR'),a.Cuit,
			a.IngBInsc,a.IngBTypeID,IngBTypeName=isnull(f.Name,'SIN ASIGNAR'),
			a.GciaInsc,a.GciaTypeID,GciaTypeName=isnull(g.Name,'SIN ASIGNAR')
			From [sal].[Customers] a
			Left Outer Join [sal].[CustomerTypes] b On a.CustTypeID=b.CustTypeID
			Left Outer Join [acc].[PaymentTypes] c On a.PayTypeID=c.PayTypeID
			Left Outer Join [gen].[vCities] d On a.CityID=d.CityID
			Left Outer Join [acc].[Iva] e On a.IvaID=e.IvaID
			Left Outer Join [acc].[IngBrutosTypes] f On a.IngBTypeID=f.IngBTypeID
			Left Outer Join [acc].[InscGciasTypes] g On a.GciaTypeID=g.GciaTypeID
			Where case when @Filter=0 and a.Active=1 then 1
				when @Filter=1 and a.Active=0 then 1
				when @Filter=2 then 1 else 0 end=1
				and (@InvTypeID=0 or a.CustomerID In 
					(Select CustomerID From [sal].[vInvTypeCust] Where InvTypeID=@InvTypeID))
				and (@CustTypeID=0 or @CustTypeID=a.CustTypeID or (@CustTypeID=100 and b.Name Is Null))
				and (@PayTypeID=0 or @PayTypeID=a.PayTypeID or (@PayTypeID=100 and c.Name Is Null))
				and (@CityID=0 or @CityID=a.CityID or (@CityID=100000 and d.Name Is Null))
				and (@ProvinceID='' or @ProvinceID=d.ProvinceID or (@ProvinceID='ZZ' and d.Name Is Null))
				and (@IvaID=0 or @IvaID=a.IvaID or (@IvaID=100 and f.Name Is Null))
				and (@IngBTypeID=0 or @IngBTypeID=a.IngBTypeID or (@IngBTypeID=100 and f.Name Is Null))
				and (@GciaTypeID=0 or @GciaTypeID=a.GciaTypeID or (@GciaTypeID=100 and g.Name Is Null))
				and a.Enabled=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCustomerTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCustomerTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddCrudCustomerTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddCrudCustomerTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelCrudCustomerTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelCrudCustomerTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActCrudCustomerTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActCrudCustomerTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerTypes]
GO

Create Procedure [sal].[uspGetCustomerTypes]
As
Begin
	Select CustTypeID,Name
		From [sal].[CustomerTypes]
End	
GO

Create Procedure [sal].[uspAddCrudCustomerTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sal].[CustomerTypes]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [sal].[uspUpdCrudCustomerTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[CustomerTypes]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[CustomerTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CustTypeID int,Name char(30)) x
				Where a.CustTypeID=x.CustTypeID	
			Set @Flag=@@Rowcount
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

Create Procedure [sal].[uspDelCrudCustomerTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[CustomerTypes]
			Where CustTypeID In (Select CustTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CustTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspGetCrudCustomerTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[CustomerTypes]'
		Set @Columns='CustTypeID,name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetDocTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetDocTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddCrudDocTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddCrudDocTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudDocTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudDocTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelCrudDocTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelCrudDocTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActCrudDocTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActCrudDocTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudDocTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudDocTypes]
GO

Create Procedure [sal].[uspGetDocTypes]
As
Begin
	Select DocTypeID,Name
		From [sal].[DocTypes]
End	
GO

Create Procedure [sal].[uspAddCrudDocTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sal].[DocTypes]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [sal].[uspUpdCrudDocTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[DocTypes]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[DocTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocTypeID int,Name char(30)) x
				Where a.DocTypeID=x.DocTypeID	
			Set @Flag=@@Rowcount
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

Create Procedure [sal].[uspDelCrudDocTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[DocTypes]
			Where DocTypeID In (Select DocTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspGetCrudDocTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[DocTypes]'
		Set @Columns='DocTypeID,name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudFacTypeCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudFacTypeCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudFacTypeCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudFacTypeCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetInvTypeCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetInvTypeCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypeCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypeCust]
GO

Create Procedure [sal].[uspGetInvTypeCust] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select CustomerID=0,a.InvTypeID,Name=a.Name,a.Active
				From [sal].[InvTypes] a
		Else
			Select a.CustomerID,b.InvTypeID,Name=isnull(c.Name,''),c.Active
				From [sal].[FacTypeCust] a
				Left Outer Join [sal].[FacTypes] b On a.FacTypeID=b.FacTypeID
				Left Outer Join [sal].[InvTypes] c On b.InvTypeID=c.InvTypeID
				Where a.CustomerID=@EntityID
				Group By a.CustomerID,b.InvTypeID,c.Name,c.Active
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

Create Procedure [sal].[uspGetFacTypeCust] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select CustomerID=0,a.FacTypeID,a.Name,
			    a.InvTypeID,InvTypeName=isnull(b.Name,''),
				AccAcrID='',AccAcrName='',a.Active,IsDefault=0,OrdNum=0
				From [sal].[FacTypes] a
				Left Outer Join [sal].[InvTypes] b On a.InvTypeID=b.InvTypeID
		Else
			Select a.CustomerID,a.FacTypeID,Name=isnull(b.Name,''),
				InvTypeID=isnull(b.InvTypeID,0),InvTypeName=isnull(c.Name,''),
				AccAcrID=case when a.AccAcrID='' then b.AccAcrID else a.AccAcrID end,
				AccAcrName=isnull(d.Name,''),
				Active=case when a.Active=0 or b.Active=0 then 0 else 1 end,
				a.IsDefault,a.OrdNum
				From [sal].[FacTypeCust] a
				Left Outer Join [sal].[FacTypes] b On a.FacTypeID=b.FacTypeID
				Left Outer Join [sal].[InvTypes] c On b.InvTypeID=c.InvTypeID
				Left Outer Join [acc].[Accounts] d 
					On case when a.AccAcrID='' then b.AccAcrID else a.AccAcrID end=d.AccountID
				Where a.CustomerID=@EntityID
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


Create Procedure [sal].[uspGetCrudFacTypeCust] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustomerID,a.FacTypeID,FacTypeName=isnull(b.Name,''),
			a.AccAcrID,AccAcrName=isnull(c.Name,''),
			Active=case when a.Active=0 or b.Active=0 then 0 else 1 end,
			a.IsDefault,a.OrdNum
			From [sal].[FacTypeCust] a
			Left Outer Join [sal].[FacTypes] b On a.FacTypeID=b.FacTypeID
			Left Outer Join [acc].[Accounts] c On a.AccAcrID=c.AccountID
			Where a.CustomerID=@EntityID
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

Create Procedure [sal].[uspUpdCrudFacTypeCust]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[FacTypeCust]
				Where CustomerID=@EntityID and FacTypeID Not in
					(Select FacTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (FacTypeID int)) 
			Update [sal].[FacTypeCust]
				Set Active=x.Active,IsDefault=x.IsDefault,AccAcrID=x.AccAcrID,
					OrdNum=x.OrdNum,UpdUser=@UserLog,UpdDate=getdate()
				From [sal].[FacTypeCust] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (FacTypeID int,Active bit,IsDefault bit,
						AccAcrID char(7),OrdNum tinyint) x
				Where a.CustomerID=@EntityID and a.FacTypeID=x.FacTypeID
			Insert Into [sal].[FacTypeCust]
				(CustomerID,FacTypeID,Active,IsDefault,AccAcrID,OrdNum,UpdUser)
				Select @EntityID,x.FacTypeID,x.Active,x.IsDefault,
					isnull(x.AccAcrID,''),x.OrdNum,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (EntityID int,FacTypeID int,Active bit,IsDefault bit,
						AccAcrID char(7),OrdNum tinyint) x
					Left Outer Join [sal].[FacTypeCust] y On 
						@EntityID=y.CustomerID and x.FacTypeID=y.FacTypeID
					Where y.CustomerID Is Null
			Set @Flag=@@Rowcount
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


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudFacTypes]
GO

Create Procedure [sal].[uspGetFacTypes]
As
Begin
	Select FacTypeID,Name,InvTypeID,Active,AccAcrID
		From [sal].[FacTypes]
		Where Enabled=1
End	
GO

Create Procedure [sal].[uspAddCrudFacTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sal].[FacTypes]
				(Name,Active,InvTypeID,AccAcrID,CreUser)
				Select Name,Active,InvTypeID,AccAcrID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit,InvTypeID tinyint,AccAcrID char(7))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [sal].[uspUpdCrudFacTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[FacTypes]
				Set Name=x.Name,Active=x.Active,
					InvTypeID=x.InvTypeID,AccAcrID=x.AccAcrID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[FacTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (FacTypeID int,Name char(30),
					Active bit,InvTypeID tinyint,AccAcrID char(7)) x
				Where a.FacTypeID=x.FacTypeID	
			Set @Flag=@@Rowcount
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

Create Procedure [sal].[uspDelCrudFacTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[FacTypes]
			Where FacTypeID In (Select FacTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (FacTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspActCrudFacTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [sal].[FacTypes] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[FacTypes]
			Where FacTypeID In (Select FacTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (FacTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspGetCrudFacTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[FacTypes]'
		Set @Columns='FacTypeID,name,active,enabled,InvTypeID,AccAcrID,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddDocsInvDes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddDocsInvDes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdDocsInvDes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdDocsInvDes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetDocsInvDesDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetDocsInvDesDetail]
GO

Create Procedure [sal].[uspGetDocsInvDesDetail]
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Item,a.Description,a.IvaTasaID,a.IvaTasa,
			a.Price,a.Quantity,IvaTasaName=isnull(b.Name,'')
			From [sal].[InvDesDetail] a
			Left Outer Join [acc].[IvaTasas] b On a.IvaTasaID=b.IvaTasaID
			Where a.DocID=@DocID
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

Create Procedure [sal].[uspAddDocsInvDes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@XmlPathDetail varchar(100),@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Exec [sal].[uspAddDocsInvoices] @XmlPath,@XmlEntity,
				@XmlPathEntry,@XmlPathTaxes,@UserLog,@RetVal output
			Declare @DocID int=convert(int,substring(@RetVal,1,12))
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sal].[InvDesDetail]
				(DocID,Item,Description,IvaTasaID,IvaTasa,Price,Quantity)
				Select @DocID,x.Item,x.Description,x.IvaTasaID,
					x.IvaTasa,x.Price,x.Quantity
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (Item int,Description varchar(200),IvaTasaID int,
						IvaTasa smallmoney,Price money,Quantity int) x
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspUpdDocsInvDes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@XmlPathDetail varchar(100),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max),@DocID int	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Exec [sal].[uspUpdDocsInvoices] @XmlPath,@XmlEntity,
				@XmlPathEntry,@XmlPathTaxes,@UserLog,@DocID output
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[InvDesDetail] 
				Where DocID=@DocID
			Insert Into [sal].[InvDesDetail]
				(DocID,Item,Description,IvaTasaID,IvaTasa,Price,Quantity)
				Select @DocID,x.Item,x.Description,x.IvaTasaID,
					x.IvaTasa,x.Price,x.Quantity
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (Item int,Description varchar(200),IvaTasaID int,
						IvaTasa smallmoney,Price money,Quantity int) x
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetInvTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetInvTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddCrudInvTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddCrudInvTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudInvTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudInvTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelCrudInvTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelCrudInvTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActCrudInvTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActCrudInvTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudInvTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudInvTypes]
GO


Create Procedure [sal].[uspGetInvTypes]
As
Begin
	Select InvTypeID,Name,Active
		From [sal].[InvTypes]
		Where Enabled=1
End	
GO

Create Procedure [sal].[uspAddCrudInvTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sal].[InvTypes]
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [sal].[uspUpdCrudInvTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[InvTypes]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[InvTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID int,Name char(30),Active bit) x
				Where a.InvTypeID=x.InvTypeID	
			Set @Flag=@@Rowcount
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

Create Procedure [sal].[uspDelCrudInvTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[InvTypes]
			Where InvTypeID In (Select InvTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (InvTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspActCrudInvTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [sal].[InvTypes] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[InvTypes]
			Where InvTypeID In (Select InvTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (InvTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspGetCrudInvTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[InvTypes]'
		Set @Columns='InvTypeID,name,active,enabled,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddDocsInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdDocsInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelDocsInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActDocsInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetDocsInvoices]
GO

Create Procedure [sal].[uspGetInvoices]
As
Begin
	Select docid,doclet,doc,docpto,docnum,docdate,
		CustomerID,customername,provinceid,cityname,
		amount,stdid,detour,complaint,ticket
		From [sal].[vDocInvoices] a
End	
GO

Create Procedure [sal].[uspAddDocsInvoices]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@UserLog varchar(20),@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @DocID int,@DocLet char(1),@Doc char(2),
				@DocPto int,@DocNum int,@EntityID int
			Select Top 1 @DocLet=DocLet,@Doc=Doc,@DocPto=DocPto,@DocNum=DocNum,
				@EntityID=CustomerID
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocLet char(1),Doc char(2),DocPto int,DocNum int,CustomerID int)
			Set @DocNum=(Select Top 1 DocNum From [gen].[DocNums] 
				Where DocTyp='FV' and Active=1 and DocLet=@DocLet and DocPto=@DocPto)
			Update [gen].[DocNums] Set DocNum=DocNum+1
				From [gen].[DocNums] 
				Where DocTyp='FV' and Active=1 and DocLet=@DocLet 
					and Doc=@Doc and DocPto=@DocPto
			Exec [gen].[uspAddDocuments] @DocLet,@Doc,@DocPto,@DocNum,0,@DocID output
			Insert Into [sal].[Invoices]
				(DocID,InvTypeID,FacTypeID,DocTypeID,DocLet,Doc,DocPto,DocNum,Trans,
					CustomerID,CustPayID,PayTypeID,DocDate,ExpDate,FinDate,
					Concepto,PerSerIni,PerSerEnd,
					Amount,AmountGrav,AmountNGra,AmountIva,IvaTasas,
					AmountPIva,AmountPIBr,AmountPMun,AmountIInt,AmountOtri,AmountIFac,
					Discount1,Discount2,DiscFinc,Cai,CaiExp,
					Note,NoteHeader,NoteFooter,Copies,CreUser)
				Select @DocID,InvTypeID,FacTypeID,DocTypeID,DocLet,Doc,DocPto,DocNum,Trans,
					CustomerID,CustPayID,PayTypeID,DocDate,ExpDate,FinDate,
					Concepto,PerSerIni,PerSerEnd,
					Amount,AmountGrav,AmountNGra,AmountIva,IvaTasas,
					AmountPIva,AmountPIBr,AmountPMun,AmountIInt,AmountOtri,AmountIFac,
					Discount1,Discount2,DiscFinc,Cai,CaiExp,
					Note,NoteHeader,NoteFooter,Copies,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,InvTypeID tinyint,FacTypeID int,DocTypeID tinyint,
						DocLet char(1),Doc char(2),DocPto int,DocNum int,Trans int,
						DocDate smalldatetime,ExpDate smalldatetime,FinDate smalldatetime,
						CustomerID int,CustPayID int,PayTypeID tinyint,Amount money,
						AmountGrav money,AmountNGra money,AmountIva money,IvaTasas int,
						AmountPIva money,AmountPIBr money,AmountPMun money,
						AmountIInt money,AmountOTri money,AmountIFac money,
						Discount1 smallmoney,Discount2 smallmoney,DiscFinc smallmoney,
						Cai char(14),CaiExp smalldatetime,Note varchar(250),
						NoteHeader varchar(250),NoteFooter varchar(250),
						Copies tinyint,Concepto int,PerSerIni date,PerSerEnd date)				
			Set @RetVal=Convert(char(12),@DocID)+Convert(char(8),@DocNum)
			Exec sp_xml_removedocument @iDoc
			Exec [acc].[uspUpdDocsEntry] 'FV',@DocID,@XmlPathEntry,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsTaxes] @DocID,@XmlPathTaxes,@XmlEntity,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspUpdDocsInvoices]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@UserLog varchar(20),@DocID int output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Set @DocID=(Select DocID From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int))
			Update [sal].[Invoices]
				Set InvTypeID=x.InvTypeID,FacTypeID=x.FacTypeID,DocTypeID=x.DocTypeID,
					DocLet=x.DocLet,Doc=x.Doc,DocPto=x.DocPto,DocNum=x.DocNum,
					Trans=x.Trans,CustomerID=x.CustomerID,
					CustPayID=x.CustPayID,PayTypeID=x.PayTypeID,
					DocDate=x.DocDate,ExpDate=x.ExpDate,FinDate=x.FinDate,Amount=x.Amount,
					AmountGrav=x.AmountGrav,AmountNGra=x.AmountNGra,AmountIva=x.AmountIva,
					AmountPIva=x.AmountPIva,AmountPIBr=x.AmountPIBr,AmountPMun=x.AmountPMun,
					AmountIInt=x.AmountIInt,AmountOTri=x.AmountOTri,AmountIFac=x.AmountIFac,
					IvaTasas=x.IvaTasas,StdID=x.StdID,Closed=x.Closed,
					Discount1=x.Discount1,Discount2=x.Discount2,DiscFinc=x.DiscFinc,
					Cai=x.Cai,CaiExp=x.CaiExp,Note=x.Note,Copies=x.Copies,
					Concepto=x.Concepto,PerSerIni=x.PerSerIni,PerSerEnd=x.PerSerEnd,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[Invoices] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,InvTypeID tinyint,FacTypeID int,DocTypeID tinyint,
						DocLet char(1),Doc char(2),DocPto int,DocNum int,Trans int,
						DocDate smalldatetime,ExpDate smalldatetime,FinDate smalldatetime,
						CustomerID int,CustPayID int,PayTypeID tinyint,Amount money,
						AmountGrav money,AmountNGra money,AmountIva money,IvaTasas int,
						AmountPIva money,AmountPIBr money,AmountPMun money,
						AmountIInt money,AmountOTri money,AmountIFac money,
						Discount1 smallmoney,Discount2 smallmoney,DiscFinc smallmoney,
						Cai char(14),CaiExp smalldatetime,Note varchar(250),
						Copies tinyint,StdID char(1),Closed bit,
						Concepto int,PerSerIni date,PerSerEnd date)  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [acc].[uspUpdDocsEntry] 'FV',@DocID,@XmlPathEntry,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsTaxes] @DocID,@XmlPathTaxes,@XmlEntity,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspDelDocsInvoices] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[Invoices]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspGetDocsInvoices] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[vDocInvoices]'
		Set @Columns='docid,doctyp,invtypeid,factypeid,doctypeid,doclet,doc,docpto,docnum,
			trans,docdate,expdate,findate,daysexp,daysfin,
			concepto,perserini,perserend,
			CustomerID,CustPayID,paytypeid,customername,
			cityname,provinceid,amount,amountgrav,amountngra,amountiva,ivatasas,
			amountpiva,amountpibr,amountpmun,amountiint,amountotri,amountifac,
			discount1,discount2,discfinc,cai,caiexp,note,noteheader,notefooter,copies,
			detourid,detour,complaintid,complaint,ticketid,ticket,
			stdid,stdcauseid,stdnote,stdwflowid,closed,upduser,upddate,creuser,credate,
			cuit,ivaname,paytypename,address,postalcode,provincename,
			obsadicionales1,obsadicionales2,obsadicionales3,
			obsadicionales4,obsadicionales5,obsadicionales6' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

Create Procedure [sal].[uspActDocsInvoices] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [sal].[Invoices] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[Invoices]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspRepInvoicesDet]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepInvoicesDet]
GO

Create Procedure [pur].[uspRepInvoicesDet]
(
	@SupplierID int,
	@InvTypeID tinyint,@PayTypeID tinyint,
	@SuppGrouID tinyint,@SuppTypeID tinyint,
	@ProvinceID char(2),@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocDate,a.DocLet,a.Doc,a.DocPto,a.DocNum,a.StdID,a.Amount,
			a.SupplierID,SupplierName=isnull(b.Name,''),
			InvTypeName=isnull(c.Name,''),PayTypeName=isnull(d.Name,''),
			CityName=isnull(f.Name,''),	ProvinceID=isnull(f.ProvinceID,''),
			ProvinceName=isnull(f.ProvinceName,'')
			From [pur].[Invoices] a
			Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
			Left Outer Join [pur].[InvTypes] c On a.InvTypeID=c.InvTypeID
			Left Outer Join [acc].[PaymentTypes] d On a.PayTypeID=d.PayTypeID
			Left Outer Join [pur].[SupplierTypes] e On b.SuppTypeID=e.SuppTypeID
			Left Outer Join [gen].[vCities] f On b.CityID=f.CityID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@InvTypeID=0 or @InvTypeID=a.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID='' or @ProvinceID=f.ProvinceID)
				and (rtrim(@Doc)='' or a.Doc=@Doc)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddDocsInvDesCheck]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddDocsInvDesCheck]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdDocsInvDesCheck]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdDocsInvDesCheck]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetDocsInvDesCheck]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetDocsInvDesCheck]
GO

Create Procedure [sal].[uspGetDocsInvDesCheck]
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.TBankID,a.AmountExp,a.IvaTasa,a.IvaTasaID,
			a.BankName,a.City,a.Currency,a.CheckNum,a.CheckDate,a.Amount
		From [sal].[vInvDesCheck] a
		Where a.DocID=@DocID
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

Create Procedure [sal].[uspAddDocsInvDesCheck]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@XmlPathDetail varchar(100),@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Exec [sal].[uspAddDocsInvoices] @XmlPath,@XmlEntity,
				@XmlPathEntry,@XmlPathTaxes,@UserLog,@RetVal output
			Declare @DocID int=convert(int,substring(@RetVal,1,12))
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sal].[InvDesCheck]
				(DocID,Item,TBankID,IvaTasaID,IvaTasa,AmountExp)
				Select @DocID,x.Item,x.TBankID,x.IvaTasaID,
					x.IvaTasa,x.AmountExp
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (Item int,TBankID int,IvaTasaID int,
						IvaTasa smallmoney,AmountExp money) x
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspUpdDocsInvDesCheck]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@XmlPathDetail varchar(100),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max),@DocID int	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Exec [sal].[uspUpdDocsInvoices] @XmlPath,@XmlEntity,
				@XmlPathEntry,@XmlPathTaxes,@UserLog,@DocID output
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[InvDesCheck] 
				Where DocID=@DocID
			Insert Into [sal].[InvDesCheck]
				(DocID,Item,TBankID,IvaTasaID,IvaTasa,AmountExp)
				Select @DocID,x.Item,x.TBankID,x.IvaTasaID,
					x.IvaTasa,x.AmountExp
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (Item int,TBankID int,IvaTasaID int,
						IvaTasa smallmoney,AmountExp money) x
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO
