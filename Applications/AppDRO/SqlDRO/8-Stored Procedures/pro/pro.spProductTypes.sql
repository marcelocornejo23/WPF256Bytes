IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetProductTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetProductTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspAddCrudProductTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspAddCrudProductTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdCrudProductTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdCrudProductTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspDelCrudProductTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspDelCrudProductTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspActCrudProductTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspActCrudProductTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetCrudProductTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetCrudProductTypes]
GO

Create Or Alter Procedure [pro].[uspGetProductTypes]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select PTypeID,Name,Active
			From [pro].[ProductTypes]
			Where Enabled=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [pro].[uspAddCrudProductTypes]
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
			Insert Into [pro].[ProductTypes]
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit)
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

Create Or Alter Procedure [pro].[uspUpdCrudProductTypes]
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
			Update [pro].[ProductTypes]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pro].[ProductTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PTypeID int,Name varchar(50),Active bit) x
				Where a.PTypeID=x.PTypeID	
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

Create Or Alter Procedure [pro].[uspDelCrudProductTypes] 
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
		Delete From [pro].[ProductTypes]
			Where PTypeID In (Select PTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PTypeID int))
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

Create Or Alter Procedure [pro].[uspGetCrudProductTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pro].[ProductTypes]'
		Set @Columns='PTypeID,name,active,enabled,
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

Create Or Alter Procedure [pro].[uspActCrudProductTypes] 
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
		Update [pro].[ProductTypes]
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [pro].[ProductTypes]
			Where PTypeID In (Select PTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DrugID int))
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
