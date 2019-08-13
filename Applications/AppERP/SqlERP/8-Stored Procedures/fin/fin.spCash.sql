IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCashList]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCashList]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCash]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCash]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCrudCash]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCrudCash]
GO

Create Procedure [fin].[uspGetCashList]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select CashID,Name,ShortName,CurrencyName,Active
			From [fin].[vCash]
			Where Enabled=1
				and CashID Not In (Select CashID From [fin].[ufnGetUserCashRestrictions](@UserLog))
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [fin].[uspGetCash]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
Begin
	Begin Try
		If IsNumeric(@SearchText)=0
			Select *
			From [fin].[vCash]
			Where Substring(Name,1,len(@SearchText))=@SearchText
				and Enabled=1
				and CashID Not In (Select CashID From [fin].[ufnGetUserCashRestrictions](@UserLog))
		Else
			Select *
			From [fin].[vCash]
			Where Convert(int,@SearchText)=CashID
				and Enabled=1
				and CashID Not In (Select CashID From [fin].[ufnGetUserCashRestrictions](@UserLog))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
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
		Declare @Filter varchar(200)=' and CashID Not In (Select CashID From [fin].[ufnGetUserCashRestrictions]('''+@UserLog+'''))'
		Set @Source='[fin].[vCash]'
		Set @Columns='CashID,name,shortname,active,enabled,
			currencyid,currencyname,accountid,accountname,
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
	OBJECT_ID(N'[fin].[uspUpdDocsCash]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspUpdDocsCash]
GO

Create Procedure [fin].[uspAddCrudCash]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathCashDocs varchar(100),@UserLog varchar(20),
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
				(Name,ShortName,Active,CurrencyID,AccountID,CreUser)
				Select Name,ShortName,Active,CurrencyID,AccountID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),ShortName varchar(20),
						Active bit,CurrencyID tinyint,AccountID char(7))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec [fin].[uspUpdCrudCashDocs] @XmlPathCashDocs,@XmlEntity,@UserLog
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

Create Procedure [fin].[uspUpdCrudCash]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathCashDocs varchar(100),@UserLog varchar(20)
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
				Set Name=x.Name,ShortName=x.ShortName,Active=x.Active,
					CurrencyID=x.CurrencyID,AccountID=x.AccountID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[Cash] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CashID int,Name char(30),ShortName varchar(20),
						Active bit,CurrencyID tinyint,AccountID char(7)) x
				Where a.CashID=x.CashID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [fin].[uspUpdCrudCashDocs] @XmlPathCashDocs,@XmlEntity,@UserLog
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

Create Procedure [fin].[uspUpdDocsCash]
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

