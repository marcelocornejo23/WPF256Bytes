IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetErrorTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetErrorTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspAddCrudErrorTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspAddCrudErrorTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspUpdCrudErrorTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspUpdCrudErrorTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspDelCrudErrorTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspDelCrudErrorTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspActCrudErrorTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspActCrudErrorTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetCrudErrorTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetCrudErrorTypes]
GO

Create Or Alter Procedure [snt].[uspGetErrorTypes]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select ErrorID,Name
			From [snt].[ErrorTypes]
			Where Convert(char(4),ErrorID) In (Select substring(ErrMsg,1,4) 
				From [snt].[TransacInf] Where State=' ' or State='G'
				Group By substring(ErrMsg,1,4)) 
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [snt].[uspAddCrudErrorTypes]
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
			Insert Into [snt].[ErrorTypes]
				(ErrorID,Name,CreUser)
				Select ErrorID,Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ErrorID int,Name varchar(250))
			Set @RetVal=(Select Top 1 ErrorID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ErrorID int))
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

Create Or Alter Procedure [snt].[uspUpdCrudErrorTypes]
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
			Update [snt].[ErrorTypes]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [snt].[ErrorTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ErrorID int,Name varchar(250)) x
				Where a.ErrorID=x.ErrorID	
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

Create Or Alter Procedure [snt].[uspDelCrudErrorTypes] 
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
		Delete From [snt].[ErrorTypes]
			Where ErrorID In (Select ErrorID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ErrorID int))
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

Create Or Alter Procedure [snt].[uspGetCrudErrorTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[snt].[ErrorTypes]'
		Set @Columns='ErrorID,name,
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