IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetAgentTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetAgentTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspAddCrudAgentTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspAddCrudAgentTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspUpdCrudAgentTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspUpdCrudAgentTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspDelCrudAgentTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspDelCrudAgentTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspActCrudAgentTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspActCrudAgentTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetCrudAgentTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetCrudAgentTypes]
GO

Create Procedure [snt].[uspGetAgentTypes]
As
Begin
	Select ATypeID,Name
		From [snt].[AgentTypes]
End	
GO

Create Procedure [snt].[uspAddCrudAgentTypes]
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
			Insert Into [snt].[AgentTypes]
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

Create Procedure [snt].[uspUpdCrudAgentTypes]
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
			Update [snt].[AgentTypes]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [snt].[AgentTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ATypeID int,Name varchar(50)) x
				Where a.ATypeID=x.ATypeID	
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

Create Procedure [snt].[uspDelCrudAgentTypes] 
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
		Delete From [snt].[AgentTypes]
			Where ATypeID In (Select ATypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ATypeID int))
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

Create Procedure [snt].[uspGetCrudAgentTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[snt].[AgentTypes]'
		Set @Columns='ATypeID,name,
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
	OBJECT_ID(N'[snt].[uspGetAnexoDrugs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetAnexoDrugs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetAnexos]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetAnexos]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspAddCrudAnexos]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspAddCrudAnexos]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspUpdCrudAnexos]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspUpdCrudAnexos]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspDelCrudAnexos]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspDelCrudAnexos]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspActCrudAnexos]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspActCrudAnexos]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetCrudAnexos]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetCrudAnexos]
GO

Create Procedure [snt].[uspGetAnexos]
As
Begin
	Select AnexoID,Name
		From [snt].[Anexos]
End	
GO

Create Procedure [snt].[uspGetAnexoDrugs]
As
Begin
	Select a.AnexoID,AnexoName=a.Name,DrugName=c.Name
		From [snt].[Anexos] a
		Left Outer Join [snt].[AnexoDrugs] b On a.AnexoID=b.AnexoID
		Left Outer Join [alf].[Drugs] c On b.DrugID=c.DrugID
End	
GO

Create Procedure [snt].[uspAddCrudAnexos]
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
			Insert Into [snt].[Anexos]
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

Create Procedure [snt].[uspUpdCrudAnexos]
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
			Update [snt].[Anexos]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [snt].[Anexos] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AnexoID int,Name varchar(50)) x
				Where a.AnexoID=x.AnexoID	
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

Create Procedure [snt].[uspDelCrudAnexos] 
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
		Delete From [snt].[Anexos]
			Where AnexoID In (Select AnexoID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (AnexoID int))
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

Create Procedure [snt].[uspGetCrudAnexos] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[snt].[Anexos]'
		Set @Columns='AnexoID,name,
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

Create Procedure [snt].[uspGetErrorTypes]
As
Begin
	Select ErrorID,Name
		From [snt].[ErrorTypes]
End	
GO

Create Procedure [snt].[uspAddCrudErrorTypes]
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

Create Procedure [snt].[uspUpdCrudErrorTypes]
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

Create Procedure [snt].[uspDelCrudErrorTypes] 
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

Create Procedure [snt].[uspGetCrudErrorTypes] 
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetEventGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetEventGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspAddCrudEventGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspAddCrudEventGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspUpdCrudEventGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspUpdCrudEventGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspDelCrudEventGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspDelCrudEventGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspActCrudEventGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspActCrudEventGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetCrudEventGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetCrudEventGroups]
GO

Create Procedure [snt].[uspGetEventGroups]
As
Begin
	Select EventGroupID,Name,TransTypeID
		From [snt].[EventGroups]
End	
GO

Create Procedure [snt].[uspAddCrudEventGroups]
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
			Insert Into [snt].[EventGroups]
				(EventGroupID,Name,TransTypeID,CreUser)
				Select EventGroupID,Name,TransTypeID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (EventGroupID int,Name varchar(100),
						TransTypeID int)
			Set @RetVal=Convert(varchar(100),
			(Select Top 1 EventGroupID
				From OpenXml (@iDoc,@XmlPath,2) 
					With (EventGroupID int) 
					Order By EventGroupID Desc))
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

Create Procedure [snt].[uspUpdCrudEventGroups]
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
			Update [snt].[EventGroups]
				Set Name=x.Name,TransTypeID=x.TransTypeID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [snt].[EventGroups] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (EventGroupID int,Name varchar(100),
						TransTypeID int) x
				Where a.EventGroupID=x.EventGroupID	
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

Create Procedure [snt].[uspDelCrudEventGroups] 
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
		Delete From [snt].[EventGroups]
			Where EventGroupID In (Select EventGroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (EventGroupID int))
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

Create Procedure [snt].[uspGetCrudEventGroups] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[snt].[EventGroups]'
		Set @Columns='EventGroupID,name,TransTypeID,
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
	OBJECT_ID(N'[snt].[uspGetEvents]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetEvents]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspAddCrudEvents]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspAddCrudEvents]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspUpdCrudEvents]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspUpdCrudEvents]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspDelCrudEvents]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspDelCrudEvents]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspActCrudEvents]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspActCrudEvents]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetCrudEvents]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetCrudEvents]
GO


Create Procedure [snt].[uspGetEvents]
As
Begin
	Select *
		From [snt].[vEvents]
End	
GO

Create Procedure [snt].[uspAddCrudEvents]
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
			Insert Into [snt].[Events]
				(EventID,EventTypeID,ATypeNID,ATypeSID,ATypeTID,CreUser)
				Select EventID,EventTypeID,ATypeNID,ATypeSID,ATypeTID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (EventID int,EventTypeID int,ATypeNID int,
						ATypeSID int,ATypeTID int)
			Set @RetVal=Convert(varchar(100),
			(Select Top 1 EventID
				From OpenXml (@iDoc,@XmlPath,2) 
					With (EventID int) 
					Order By EventID Desc))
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

Create Procedure [snt].[uspUpdCrudEvents]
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
			Update [snt].[Events]
				Set EventID=x.EventID,EventTypeID=x.EventTypeID,
					ATypeNID=x.ATypeNID,ATypeSID=x.ATypeSID,
					ATypeTID=x.ATypeTID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [snt].[Events] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (EventID int,EventTypeID int,ATypeNID int,
						ATypeSID int,ATypeTID int) x
				Where a.EventID=x.EventID	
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

Create Procedure [snt].[uspDelCrudEvents] 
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
		Delete From [snt].[Events]
			Where EventID In (Select EventID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (EventID int))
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

Create Procedure [snt].[uspGetCrudEvents] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[snt].[vEvents]'
		Set @Columns='EventID,eventtypeid,eventtypename,
			atypenid,atypenname,atypesid,atypesname,atypetid,atypetname,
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
	OBJECT_ID(N'[snt].[uspGetEventsDoc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetEventsDoc]
GO

Create Procedure [snt].[uspGetEventsDoc]
(
	@EventTypeID int,@ATypeSID int,@ATypeTID int
)
As
Begin
	Select *
		From [snt].[vEvents]
		Where EventTypeID=@EventTypeID 
			and (ATypeSID=@ATypeSID Or @ATypeSID=0)
			and (ATypeTID=@ATypeTID Or @ATypeTID=0)
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetEventTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetEventTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspAddCrudEventTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspAddCrudEventTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspUpdCrudEventTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspUpdCrudEventTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspDelCrudEventTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspDelCrudEventTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspActCrudEventTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspActCrudEventTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetCrudEventTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetCrudEventTypes]
GO

Create Procedure [snt].[uspGetEventTypes]
As
Begin
	Select EventTypeID,Name,DocType
		From [snt].[EventTypes]
End	
GO

Create Procedure [snt].[uspAddCrudEventTypes]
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
			Insert Into [snt].[EventTypes]
				(EventTypeID,Name,DocType,CreUser)
				Select EventTypeID,Name,DocType,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (EventTypeID int,Name varchar(100),DocType varchar(20))
			Set @RetVal=Convert(varchar(100),
			(Select Top 1 EventTypeID
				From OpenXml (@iDoc,@XmlPath,2) 
					With (EventTypeID int) 
					Order By EventTypeID Desc))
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

Create Procedure [snt].[uspUpdCrudEventTypes]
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
			Update [snt].[EventTypes]
				Set Name=x.Name,DocType=x.DocType,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [snt].[EventTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (EventTypeID int,Name varchar(100),
						DocType varchar(20)) x
				Where a.EventTypeID=x.EventTypeID	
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

Create Procedure [snt].[uspDelCrudEventTypes] 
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
		Delete From [snt].[EventTypes]
			Where EventTypeID In (Select EventTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (EventTypeID int))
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

Create Procedure [snt].[uspGetCrudEventTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[snt].[EventTypes]'
		Set @Columns='EventTypeID,name,doctype,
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
	OBJECT_ID(N'[snt].[uspGetIncludeTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetIncludeTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspAddCrudIncludeTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspAddCrudIncludeTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspUpdCrudIncludeTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspUpdCrudIncludeTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspDelCrudIncludeTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspDelCrudIncludeTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspActCrudIncludeTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspActCrudIncludeTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetCrudIncludeTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetCrudIncludeTypes]
GO


Create Procedure [snt].[uspGetIncludeTypes]
As
Begin
	Select ITypeID,Name
		From [snt].[IncludeTypes]
End	
GO

Create Procedure [snt].[uspAddCrudIncludeTypes]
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
			Insert Into [snt].[IncludeTypes]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(30))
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

Create Procedure [snt].[uspUpdCrudIncludeTypes]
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
			Update [snt].[IncludeTypes]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [snt].[IncludeTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ITypeID int,Name varchar(30)) x
				Where a.ITypeID=x.ITypeID	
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

Create Procedure [snt].[uspDelCrudIncludeTypes] 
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
		Delete From [snt].[IncludeTypes]
			Where ITypeID In (Select ITypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ITypeID int))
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

Create Procedure [snt].[uspGetCrudIncludeTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[snt].[IncludeTypes]'
		Set @Columns='ITypeID,name,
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
	OBJECT_ID(N'[snt].[uspGetPanelGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetPanelGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspAddCrudPanelGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspAddCrudPanelGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspUpdCrudPanelGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspUpdCrudPanelGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspDelCrudPanelGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspDelCrudPanelGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspActCrudPanelGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspActCrudPanelGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetCrudPanelGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetCrudPanelGroups]
GO

Create Procedure [snt].[uspGetPanelGroups]
As
Begin
	Select PanelGroupID,Name,Active
		From [snt].[PanelGroups]
		Where Enabled=1
End	
GO

Create Procedure [snt].[uspAddCrudPanelGroups]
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
			Insert Into [snt].[PanelGroups]
				(Name,Active,OrdNum,CreUser)
				Select Name,Active,OrdNum,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,OrdNum tinyint)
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

Create Procedure [snt].[uspUpdCrudPanelGroups]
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
			Update [snt].[PanelGroups]
				Set Name=x.Name,Active=x.Active,OrdNum=x.OrdNum,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [snt].[PanelGroups] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PanelGroupID int,Name varchar(50),
						Active bit,OrdNum tinyint) x
				Where a.PanelGroupID=x.PanelGroupID	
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

Create Procedure [snt].[uspDelCrudPanelGroups] 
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
		Delete From [snt].[PanelGroups]
			Where PanelGroupID In (Select PanelGroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PanelGroupID int))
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

Create Procedure [snt].[uspActCrudPanelGroups] 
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
		Update [snt].[PanelGroups]
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [snt].[PanelGroups]
			Where PanelGroupID In (Select PanelGroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PanelGroupID int))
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


Create Procedure [snt].[uspGetCrudPanelGroups] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[snt].[PanelGroups]'
		Set @Columns='PanelGroupID,name,active,enabled,ordnum,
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
	OBJECT_ID(N'[snt].[uspGetParameters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetParameters]
GO

Create Procedure [snt].[uspGetParameters]
With Encryption
As
Begin
	Select SNTDateIni,SNTMaxTransmits,
		SNTPassword=Convert(varchar(257),DecryptByPassPhrase(
			'Serre-Montauban 24 de julio de 1916',SNTPassword)) 
		From [dbo].[Parameters]
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspUpdTransacInf]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspUpdTransacInf]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetPendInfIC]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetPendInfIC]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetPendInfRV]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetPendInfRV]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetPendInfFV]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetPendInfFV]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetPendInfDC]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetPendInfDC]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetPendInfDV]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetPendInfDV]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetPendInfDE]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetPendInfDE]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetPendInfPE]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetPendInfPE]
GO

Create Procedure [snt].[uspGetPendInfIC]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocTyp,a.DocID,a.ProductID,a.BatchID,a.SerialID,a.UpdDate,
			a.TraceCode,a.ProductName,a.Detail,a.Batch,a.VtoDate,a.Gtin,
			a.SerialNum,b.DocDate,b.RemLet,b.RemPto,b.RemNum,
			b.InvLet,b.InvPto,b.InvNum,
			b.EntityID,b.EntityName,b.LogAgentID,b.LogAgentName,
			b.Gln,b.Cuit,b.EventID,b.EventType,b.EventName
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,'IC') a
			Left Outer Join [snt].[vReceivings] b On a.DocID=b.DocID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [snt].[uspGetPendInfRV]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocTyp,a.DocID,a.ProductID,a.BatchID,a.SerialID,a.UpdDate,
			a.TraceCode,a.ProductName,a.Detail,a.Batch,a.VtoDate,a.Gtin,
			a.SerialNum,b.DocDate,b.RemLet,b.RemPto,b.RemNum,
			b.InvLet,b.InvPto,b.InvNum,
			b.EntityID,b.EntityName,b.LogAgentID,b.LogAgentName,
			b.Gln,b.Cuit,b.EventID,b.EventType,b.EventName
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,'RV') a
			Left Outer Join [snt].[vDispatchNotes] b On a.DocID=b.DocID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [snt].[uspGetPendInfFV]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocTyp,a.DocID,a.ProductID,a.BatchID,a.SerialID,a.UpdDate,
			a.TraceCode,a.ProductName,a.Detail,a.Batch,a.VtoDate,a.Gtin,
			a.SerialNum,b.DocDate,b.RemLet,b.RemPto,b.RemNum,
			b.InvLet,b.InvPto,b.InvNum,
			b.EntityID,b.EntityName,b.LogAgentID,b.LogAgentName,
			b.Gln,b.Cuit,b.EventID,b.EventType,b.EventName
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,'FV') a
			Left Outer Join [snt].[vInvoices] b On a.DocID=b.DocID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [snt].[uspGetPendInfDC]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocTyp,a.DocID,a.ProductID,a.BatchID,a.SerialID,a.UpdDate,
			a.TraceCode,a.ProductName,a.Detail,a.Batch,a.VtoDate,a.Gtin,
			a.SerialNum,b.DocDate,b.RemLet,b.RemPto,b.RemNum,
			b.InvLet,b.InvPto,b.InvNum,
			b.EntityID,b.EntityName,b.LogAgentID,b.LogAgentName,
			b.Gln,b.Cuit,b.EventID,b.EventType,b.EventName
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,'DC') a
			Left Outer Join [snt].[vPDevolutions] b On a.DocID=b.DocID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [snt].[uspGetPendInfDV]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocTyp,a.DocID,a.ProductID,a.BatchID,a.SerialID,a.UpdDate,
			a.TraceCode,a.ProductName,a.Detail,a.Batch,a.VtoDate,a.Gtin,
			a.SerialNum,b.DocDate,b.RemLet,b.RemPto,b.RemNum,
			b.InvLet,b.InvPto,b.InvNum,
			b.EntityID,b.EntityName,b.LogAgentID,b.LogAgentName,
			b.Gln,b.Cuit,b.EventID,b.EventType,b.EventName
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,'DV') a
			Left Outer Join [snt].[vSDevolutions] b On a.DocID=b.DocID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [snt].[uspGetPendInfDE]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocTyp,a.DocID,a.ProductID,a.BatchID,a.SerialID,a.UpdDate,
			a.TraceCode,a.ProductName,a.Detail,a.Batch,a.VtoDate,a.Gtin,
			a.SerialNum,b.DocDate,b.RemLet,b.RemPto,b.RemNum,
			b.InvLet,b.InvPto,b.InvNum,
			b.EntityID,b.EntityName,b.LogAgentID,b.LogAgentName,
			b.Gln,b.Cuit,b.EventID,b.EventType,b.EventName
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,'DE') a
			Left Outer Join [snt].[vDestructions] b On a.DocID=b.DocID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [snt].[uspGetPendInfPE]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocTyp,a.DocID,a.ProductID,a.BatchID,a.SerialID,a.UpdDate,
			a.TraceCode,a.ProductName,a.Detail,a.Batch,a.VtoDate,a.Gtin,
			a.SerialNum,b.DocDate,b.RemLet,b.RemPto,b.RemNum,
			b.InvLet,b.InvPto,b.InvNum,
			b.EntityID,b.EntityName,b.LogAgentID,b.LogAgentName,
			b.Gln,b.Cuit,b.EventID,b.EventType,b.EventName
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,'PE') a
			Left Outer Join [snt].[vLosses] b On a.DocID=b.DocID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [snt].[uspUpdTransacInf]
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
			Insert Into [snt].[TransacInf]
				(TransNum,Doc,DocID,UpdDate,gtin,numero_serial,
					f_evento,h_evento,gln_origen,cuit_origen,
					gln_destino,cuit_destino,n_remito,n_factura,
					vencimiento,lote,id_evento,SerialID,ErrMsg)
				Select TransNum,Doc,DocID,UpdDate,gtin,numero_serial,
					f_evento,h_evento,gln_origen,cuit_origen,
					gln_destino,cuit_destino,n_remito,n_factura,
					vencimiento,lote,id_evento,SerialID,ErrMsg
					From OpenXml (@iDoc,@XmlPath,2) 
					With (TransNum int,Doc char(2),DocID int,
						UpdDate datetime,gtin char(14),
						numero_serial char(20),f_evento char(10),
						h_evento char(5),gln_origen char(13),
						cuit_origen char(11),gln_destino char(13),
						cuit_destino char(11),n_remito char(20),
						n_factura char(20),vencimiento char(10),
						lote char(20),id_evento char(4),
						SerialID int,ErrMsg varchar(8000))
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


