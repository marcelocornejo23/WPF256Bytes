IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetGciasInscTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetGciasInscTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetGciasRegimenes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetGciasRegimenes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddCrudGciasRegimenes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspAddCrudGciasRegimenes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudGciasRegimenes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspUpdCrudGciasRegimenes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelCrudGciasRegimenes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspDelCrudGciasRegimenes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActCrudGciasRegimenes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspActCrudGciasRegimenes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudGciasRegimenes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetCrudGciasRegimenes]
GO

Create Procedure [acc].[uspGetGciasInscTypes]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select GciaInscID,Name
			From [acc].[GciasInscTypes]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO


Create Procedure [acc].[uspGetGciasRegimenes]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select GciaTypeID,Name,Note
			From [acc].[GciasRegimenes]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [acc].[uspAddCrudGciasRegimenes]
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
			Insert Into [acc].[GciasRegimenes]
				(GciaTypeID,Name,Note,CreUser)
				Select GciaTypeID,Name,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (GciaTypeID int,Name char(30),Note varchar(250))
			Set @RetVal=(Select Top 1 GciaTypeID
					From OpenXml (@iDoc,@XmlPath,2) With (GciaTypeID int))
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

Create Procedure [acc].[uspUpdCrudGciasRegimenes]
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
			Update [acc].[GciasRegimenes]
				Set Name=x.Name,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[GciasRegimenes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (GciaTypeID int,Name char(30),Note varchar(250)) x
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

Create Procedure [acc].[uspDelCrudGciasRegimenes] 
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
		Delete From [acc].[GciasRegimenes]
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

Create Procedure [acc].[uspGetCrudGciasRegimenes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[GciasRegimenes]'
		Set @Columns='GciaTypeID,name,note,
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