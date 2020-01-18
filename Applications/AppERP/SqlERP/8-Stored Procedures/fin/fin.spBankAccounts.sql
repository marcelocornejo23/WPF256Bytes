IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBankAccountsList]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetBankAccountsList]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBankAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetBankAccounts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCrudBankAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCrudBankAccounts]
GO

Create Procedure [fin].[uspGetBankAccountsList]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select BankID,Name,Active,BTypeID
			From [fin].[BankAccounts]
			Where Enabled=1
				and BankID Not In (Select BankID From [fin].[ufnGetUserBankRestrictions](@UserLog))
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [fin].[uspGetBankAccounts]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
Begin
	Begin Try
		If IsNumeric(@SearchText)=0
			Select *
			From [fin].[vBankAccounts]
			Where Substring(Name,1,len(@SearchText))=@SearchText
				and Enabled=1
				and BankID Not In (Select BankID From [fin].[ufnGetUserBankRestrictions](@UserLog))
		Else
			Select *
			From [fin].[vBankAccounts]
			Where Convert(int,@SearchText)=BankID
				and Enabled=1
				and BankID Not In (Select BankID From [fin].[ufnGetUserBankRestrictions](@UserLog))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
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
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(3000)
		Declare @Filter varchar(200)=' and BankID Not In (Select BankID From [fin].[ufnGetUserBankRestrictions]('''+@UserLog+'''))'
		Set @Source='[fin].[vBankAccounts]'
		Set @Columns='BankID,name,active,enabled,cityid,cityname,
			citypostalcode,provcode,provincename,bankaccount,
			aliascbu,cbu,currencyid,currencyname,currency,
			btypeid,btypename,accountid,accountname,
			accpdebid,accpdebname,accpcreid,accpcrename,sircreb,
			accptraid,accptraname,accptreid,accptrename,
			hsa,idc,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition+@Filter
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
	OBJECT_ID(N'[fin].[uspUpdDocsBankAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspUpdDocsBankAccounts]
GO

Create Procedure [fin].[uspAddCrudBankAccounts]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathExpenses varchar(100),@UserLog varchar(20),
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
				(Name,Active,CBU,AliasCBU,BankAccount,CurrencyID,
					BTypeID,Hsa,Idc,SirCreb,CityID,
					AccountID,AccPDebID,AccPCreID,AccPTraID,AccPTreID,CreUser)
				Select Name,Active,CBU,AliasCBU,BankAccount,CurrencyID,
					BTypeID,Hsa,Idc,SirCreb,CityID,
					AccountID,AccPDebID,AccPCreID,AccPTraID,AccPTreID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,CBU char(22),AliasCBU char(20),
					BankAccount char(15),Hsa tinyint,Idc bit,SirCreb bit,
					CurrencyID tinyint,BTypeID tinyint,AccountID char(7),CityID int,
					AccPDebID char(7),AccPCreID char(7),AccPTraID char(7),AccPTreID char(7))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Declare @EntityID int=(Select BankID 
				From OpenXml (@iDoc,@XmlPath,2) With (BankID int))	
			Exec sp_xml_removedocument @iDoc
			Exec [fin].[uspUpdCrudBankExpRel] @XmlPathExpenses,@XmlEntity,@EntityID,@UserLog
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
		@XmlPathExpenses varchar(100),@UserLog varchar(20)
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
					AliasCBU=x.AliasCBU,BankAccount=x.BankAccount,
					CurrencyID=x.CurrencyID,BTypeID=x.BTypeID,
					Hsa=x.Hsa,Idc=x.Idc,SirCreb=x.SirCreb,
					CityID=x.CityID,AccPTreID=x.AccPTreID,
					AccountID=x.AccountID,AccPDebID=x.AccPDebID,
					AccPCreID=x.AccPCreID,AccPTraID=x.AccPTraID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[BankAccounts] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (BankID int,Name varchar(50),Active bit,CBU char(22),
					BankAccount char(15),Hsa tinyint,Idc bit,SirCreb bit,
					CurrencyID tinyint,AccPTreID char(7),
					BTypeID tinyint,AccountID char(7),CityID int,AliasCBU char(20),
					AccPDebID char(7),AccPCreID char(7),AccPTraID char(7)) x
				Where a.BankID=x.BankID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select BankID 
				From OpenXml (@iDoc,@XmlPath,2) With (BankID int))	
			Exec sp_xml_removedocument @iDoc
			Exec [fin].[uspUpdCrudBankExpRel] @XmlPathExpenses,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [fin].[uspUpdDocsBankAccounts]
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
					AliasCBU=x.AliasCBU,BankAccount=x.BankAccount,
					CurrencyID=x.CurrencyID,BTypeID=x.BTypeID,
					Hsa=x.Hsa,Idc=x.Idc,SirCreb=x.SirCreb,
					CityID=x.CityID,AccPTreID=x.AccPTreID,
					AccountID=x.AccountID,AccPDebID=x.AccPDebID,
					AccPCreID=x.AccPCreID,AccPTraID=x.AccPTraID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[BankAccounts] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (BankID int,Name varchar(50),Active bit,CBU char(22),
					BankAccount char(15),Hsa tinyint,Idc bit,SirCreb bit,
					CurrencyID tinyint,	BTypeID tinyint,AccountID char(7),
					CityID int,AliasCBU char(20),AccPTreID char(7),
					AccPDebID char(7),AccPCreID char(7),AccPTraID char(7)) x
				Where a.BankID=x.BankID	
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBanksCheckP]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetBanksCheckP]
GO
Create Procedure [fin].[uspGetBanksCheckP]
	(
		@BankID int,
		@UserLog varchar(20)
	)
As
Begin
	Begin Try
		Select a.BankID,BankName=a.Name,b.CityID,
			CityName=isnull(b.Name,''),
			PostalCode=isnull(b.PostalCode,''),
			ProvCode=isnull(c.ProvCode,''),
			Currency=isnull(d.Currency,''),
			AccountID=a.AccPDebID,AccountName=isnull(e.Name,'')
			From [fin].[BankAccounts] a
			Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
			Left Outer Join [gen].[Provinces] c On b.ProvinceID=c.ProvinceID
			Left Outer Join [fin].[Currencies] d On d.CurrencyID=a.CurrencyID
			Left Outer Join [acc].[Accounts] e On e.AccountID=a.AccPDebID
			Where (@BankID=0 or a.BankID=@BankID) and a.BTypeID=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch

End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBanksTransP]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetBanksTransP]
GO
Create Procedure [fin].[uspGetBanksTransP]
	(
		@BankID int,
		@UserLog varchar(20)
	)
As
Begin
	Begin Try
		Select a.BankID,BankName=a.Name,b.CityID,
			CityName=isnull(b.Name,''),
			PostalCode=isnull(b.PostalCode,''),
			ProvCode=isnull(c.ProvCode,''),
			Currency=isnull(d.Currency,''),
			AccountID=a.AccPTreID,AccountName=isnull(e.Name,'')
			From [fin].[BankAccounts] a
			Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
			Left Outer Join [gen].[Provinces] c On b.ProvinceID=c.ProvinceID
			Left Outer Join [fin].[Currencies] d On d.CurrencyID=a.CurrencyID
			Left Outer Join [acc].[Accounts] e On e.AccountID=a.AccPTreID
			Where (@BankID=0 or a.BankID=@BankID) and a.BTypeID in (1,2,3)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch

End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBanksTransT]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetBanksTransT]
GO
Create Procedure [fin].[uspGetBanksTransT]
	(
		@BankID int,
		@UserLog varchar(20)
	)
As
Begin
	Begin Try
		Select a.TBankID,a.BankDate,a.Amount,
			a.BankID,BankName=isnull(b.Name,''),
			a.TTypeID,TTypeName=isnull(e.Name,''),
			Currency=isnull(c.Currency,''),a.Note,a.Received,
			AccountID=b.AccPTraID,AccountName=isnull(d.Name,'')
			From [fin].[TransTBook] a
			Left Outer Join [fin].[BankAccounts] b On a.BankID=b.BankID
			Left Outer Join [fin].[Currencies] c On b.CurrencyID=c.CurrencyID
			Left Outer Join [acc].[Accounts] d On d.AccountID=b.AccPTraID
			Left Outer Join [fin].[TransfTypes] e On a.TTypeID=e.TTypeID
			Where (a.BankID=@BankID or @BankID=0)
				and a.DocIDO=0
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
