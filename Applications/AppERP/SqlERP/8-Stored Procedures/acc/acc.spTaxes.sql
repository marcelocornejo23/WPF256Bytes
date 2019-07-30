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
				(Name,ShortName,Active,General,TaxTypeID,TaxGroupID,
					AccountID,ProvinceID,Comprobante,CreUser)
				Select Name,ShortName,Active,General,TaxTypeID,TaxGroupID,
					AccountID,ProvinceID,Comprobante,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(40),ShortName varchar(20),
					Active bit,General bit,TaxTypeID tinyint,
					TaxGroupID tinyint,AccountID char(7),
					ProvinceID char(2),Comprobante varchar(100))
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
				Set Name=x.Name,ShortName=x.ShortName,
					Active=x.Active,General=x.General,
					TaxTypeID=x.TaxTypeID,
					TaxGroupID=x.TaxGroupID,
					AccountID=x.AccountID,
					ProvinceID=x.ProvinceID,
					Comprobante=x.Comprobante,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[Taxes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Name char(40),ShortName varchar(20),
					Active bit,General bit,TaxTypeID tinyint,
					TaxGroupID tinyint,AccountID char(7),
					ProvinceID char(2),Comprobante varchar(100)) x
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
		Set @Source='[acc].[vTaxes]'
		Set @Columns='TaxID,name,shortname,active,enabled,general,taxtypeid,
			taxgroupid,accountid,accountname,provinceid,comprobante,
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
