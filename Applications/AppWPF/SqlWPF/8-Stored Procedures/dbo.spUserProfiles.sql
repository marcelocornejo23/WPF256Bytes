IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[dbo].[ufnGetUserProfileAdmper]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [dbo].[ufnGetUserProfileAdmper]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetUserProfilesPer]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetUserProfilesPer]
GO
Create Function [dbo].[ufnGetUserProfileAdmper]
(
	@UserLog varchar(20)
)
Returns Table
As
Return
(	
	Select a.UserProfileID From [dbo].[UserProfiles] a
		Where (Select case when UserGroupID=1 and UserProfileID=1 then 1 else 0 end
		From [dbo].[Users] Where rtrim(UserName)=@UserLog)=1 or 
		(UserProfileID>=(Select UserProfileID From [dbo].[Users] Where rtrim(UserName)=@UserLog))
)
GO
Create Procedure [dbo].[uspGetUserProfilesPer]
(
	@UserLog varchar(20)
)
As
--EXEC [dbo].[uspGetUserProfPer] 'MARCELO.CORNEJO'
--EXEC [dbo].[uspGetUserProfPer] 'CLAUDIA.MARSHALL'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select UserProfileID,Name
			From [dbo].[UserProfiles]
			Where UserProfileID In (Select UserProfileID From [dbo].[ufnGetUserProfileAdmper](@UserLog))
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[dbo].[ufnGetUserProfileAdmins]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [dbo].[ufnGetUserProfileAdmins]
GO
Create Function [dbo].[ufnGetUserProfileAdmins]
(
	@UserLog varchar(20)
)
Returns Table
As
Return
(	
	Select a.UserProfileID From [dbo].[UserProfiles] a
		Where (Select case when UserGroupID=1 and UserProfileID=1 then 1 else 0 end
		From [dbo].[Users] Where rtrim(UserName)=@UserLog)=1 or 
		(a.UserProfileID>(Select UserProfileID From [dbo].[Users] Where rtrim(UserName)=@UserLog))
)
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetUserProfiles]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetUserProfiles]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudUserProfiles]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudUserProfiles]
GO

Create Procedure [dbo].[uspGetUserProfiles]
(
	@UserLog varchar(20)
)
As
--EXEC [dbo].[uspGetUserProfiles] 'MARCELO.CORNEJO'
--EXEC [dbo].[uspGetUserProfiles] 'CLAUDIA.MARSHALL'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select UserProfileID,Name
			From [dbo].[UserProfiles]
			Where UserProfileID In (Select UserProfileID From [dbo].[ufnGetUserProfileAdmins])
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspGetCrudUserProfiles] 
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[UserProfiles]'
		Set @Columns='UserProfileid,name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition+
			' and UserProfileID in (Select UserProfileID From [dbo].[ufnGetUserProfileAdmins]('''+@UserLog+'''))'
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
	OBJECT_ID(N'[dbo].[uspAddCrudUserProfiles]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudUserProfiles]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudUserProfiles]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudUserProfiles]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudUserProfiles]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudUserProfiles]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudUserProfiles]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudUserProfiles]
GO

Create Procedure [dbo].[uspAddCrudUserProfiles]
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
			Insert Into [dbo].[UserProfiles]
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
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspUpdCrudUserProfiles]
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
			Update [dbo].[UserProfiles]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[UserProfiles] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserProfileID int,Name char(30)) x
				Where a.UserProfileID=x.UserProfileID	
			Set @Flag=@@Rowcount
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

Create Procedure [dbo].[uspDelCrudUserProfiles] 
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
		Delete From [dbo].[UserProfiles]
			Where UserProfileID In (Select UserProfileID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (UserProfileID int))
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

