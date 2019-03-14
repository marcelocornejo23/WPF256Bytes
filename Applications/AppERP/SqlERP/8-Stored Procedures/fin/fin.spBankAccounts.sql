IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBankAccountsList]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetBankAccountsList]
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
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdDocsBankAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspUpdDocsBankAccounts]
GO

Create Procedure [fin].[uspGetBankAccountsList]
As
Begin
	Select BankID,Name,Active,BTypeID
		From [fin].[BankAccounts]
		Where Enabled=1
End	
GO

Create Procedure [fin].[uspGetBankAccounts]
	(
		@SearchText varchar(100),@SearchByID bit,
		@BTypeID int,@UserLog varchar(20)
	)
As
Begin
	Begin Try
		If len(@SearchText)=0
			Select *
				From [fin].[vBankAccounts]
				Where Enabled=1
					and (@BTypeID=0 Or BTypeID=@BTypeID)
		Else
			Begin
				If IsNumeric(@SearchText)=0
					Select *
					From [fin].[vBankAccounts]
					Where Substring(Name,1,len(@SearchText))=@SearchText
						and Enabled=1
						and (@BTypeID=0 Or BTypeID=@BTypeID)
				Else
					Select *
					From [fin].[vBankAccounts]
					Where Convert(int,@SearchText)=BankID
						and Enabled=1
						and (@BTypeID=0 Or BTypeID=@BTypeID)
			End
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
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
				(Name,Active,CBU,AliasCBU,BankAccount,CurrencyID,BTypeID,Hsa,Ich,CityID,
				AccountID,AccPDebID,AccPCreID,AccPTraID,CreUser)
				Select Name,Active,CBU,AliasCBU,BankAccount,CurrencyID,BTypeID,Hsa,Ich,CityID,
					AccountID,AccPDebID,AccPCreID,AccPTraID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,CBU char(22),AliasCBU char(20),
					BankAccount char(15),Hsa tinyint,Ich bit,CurrencyID tinyint,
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
					AliasCBU=x.AliasCBU,BankAccount=x.BankAccount,
					CurrencyID=x.CurrencyID,BTypeID=x.BTypeID,
					Hsa=x.Hsa,Ich=x.Ich,CityID=x.CityID,
					AccountID=x.AccountID,AccPDebID=x.AccPDebID,
					AccPCreID=x.AccPCreID,AccPTraID=x.AccPTraID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[BankAccounts] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (BankID int,Name varchar(50),Active bit,CBU char(22),
					BankAccount char(15),Hsa tinyint,Ich bit,CurrencyID tinyint,
					BTypeID tinyint,AccountID char(7),CityID int,AliasCBU char(20),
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
					Hsa=x.Hsa,Ich=x.Ich,CityID=x.CityID,
					AccountID=x.AccountID,AccPDebID=x.AccPDebID,
					AccPCreID=x.AccPCreID,AccPTraID=x.AccPTraID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[BankAccounts] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (BankID int,Name varchar(50),Active bit,CBU char(22),
					BankAccount char(15),Hsa tinyint,Ich bit,CurrencyID tinyint,
					BTypeID tinyint,AccountID char(7),CityID int,AliasCBU char(20),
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
			aliascbu,cbu,currencyid,currencyname,currency,
			btypeid,btypename,accountid,accpdebid,accpcreid,accptraid,
			hsa,ich,upduser,upddate,creuser,credate' 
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
			ProvinceID=isnull(b.ProvinceID,''),
			Currency=isnull(d.Currency,''),
			AccountID=a.AccPDebID,AccountName=isnull(e.Name,'')
			From [fin].[BankAccounts] a
			Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
			Left Outer Join [gen].[Provinces] c On b.ProvinceID=c.ProvinceID
			Left Outer Join [fin].[Currencies] d On d.CurrencyID=a.CurrencyID
			Left Outer Join [acc].[Accounts] e On e.AccountID=a.AccPDebID
			Where a.BankID=@BankID and a.BTypeID=1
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
			ProvinceID=isnull(b.ProvinceID,''),
			Currency=isnull(d.Currency,''),
			AccountID=a.AccPDebID,AccountName=isnull(e.Name,'')
			From [fin].[BankAccounts] a
			Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
			Left Outer Join [gen].[Provinces] c On b.ProvinceID=c.ProvinceID
			Left Outer Join [fin].[Currencies] d On d.CurrencyID=a.CurrencyID
			Left Outer Join [acc].[Accounts] e On e.AccountID=a.AccPDebID
			Where a.BankID=@BankID and a.BTypeID in (1,2,3)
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
		Select a.BankID,BankName=a.Name,b.CityID,
			CityName=isnull(b.Name,''),
			PostalCode=isnull(b.PostalCode,''),
			ProvinceID=isnull(b.ProvinceID,''),
			Currency=isnull(d.Currency,''),
			AccountID=a.AccPDebID,AccountName=isnull(e.Name,'')
			From [fin].[BankAccounts] a
			Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
			Left Outer Join [gen].[Provinces] c On b.ProvinceID=c.ProvinceID
			Left Outer Join [fin].[Currencies] d On d.CurrencyID=a.CurrencyID
			Left Outer Join [acc].[Accounts] e On e.AccountID=a.AccPDebID
			Where a.BankID=@BankID and a.BTypeID in (1,2,3)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch

End	
GO
