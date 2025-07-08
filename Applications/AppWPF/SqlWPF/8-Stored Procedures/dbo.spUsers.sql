IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[dbo].[ufnGetUserAdmper]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [dbo].[ufnGetUserAdmper]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetUsersPer]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetUsersPer]

GO
Create Function [dbo].[ufnGetUserAdmper]
(
	@UserLog varchar(20)
)
Returns Table
As
Return
(	
	Select a.UserID From [dbo].[Users] a
		Left Outer Join [dbo].[UserGroupAdmins] b On a.UserGroupID=b.UserGroupID
			and b.UserID=(Select UserID From [dbo].[Users] Where rtrim(UserName)=@UserLog)
		Where (Select case when UserGroupID=1 and UserProfileID=1 then 1 else 0 end
			From [dbo].[Users] Where rtrim(UserName)=@UserLog)=1 or 
			(b.UserGroupID is not null and 
				(a.UserProfileID>(Select UserProfileID From [dbo].[Users] Where rtrim(UserName)=@UserLog)
				or a.UserProfileID=1))

)
GO
Create Procedure [dbo].[uspGetUsersPer]
(
	@UserLog varchar(20)
)
As
--EXEC [dbo].[uspGetUsersPer] 'MARCELO.CORNEJO'
--EXEC [dbo].[uspGetUsersPer] 'CLAUDIA.MARSHALL'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.UserID,a.UserName,a.UserGroupID,a.Active,a.UpdUser,a.UpdDate
			From [dbo].[Users] a
			Where a.Active=1 
				and a.UserID in (Select UserID From [dbo].[ufnGetUserAdmper](@UserLog))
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
	object_id(N'[dbo].[ufnGetUserAdmins]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [dbo].[ufnGetUserAdmins]
GO
Create Function [dbo].[ufnGetUserAdmins]
(
	@UserLog varchar(20)
)
Returns Table
As
Return
(	
	Select a.UserID From [dbo].[Users] a
		Left Outer Join [dbo].[UserGroupAdmins] b On a.UserGroupID=b.UserGroupID
			and b.UserID=(Select UserID From [dbo].[Users] Where rtrim(UserName)=@UserLog)
		Where (Select case when UserGroupID=1 and UserProfileID=1 then 1 else 0 end
			From [dbo].[Users] Where rtrim(UserName)=@UserLog)=1 
			or rtrim(a.UserName)=@UserLog or 
			(b.UserGroupID is not null	and 
				a.UserProfileID>(Select UserProfileID From [dbo].[Users] Where rtrim(UserName)=@UserLog))

)
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspRepUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspRepUsers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetUsers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudUsers]
GO
Create Procedure [dbo].[uspGetUsers]
(
	@UserLog varchar(20)
)
As
--EXEC [dbo].[uspGetUsers] 'MARCELO.CORNEJO'
--EXEC [dbo].[uspGetUsers] 'CLAUDIA.MARSHALL'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.UserID,a.UserName,a.UserGroupID,a.Active,a.UpdUser,a.UpdDate
			From [dbo].[Users] a
			Where a.Active=1 
				and a.UserID in (Select UserID From [dbo].[ufnGetUserAdmins](@UserLog))
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspRepUsers]
(
	@Filter int,
	@UserGroupID tinyint,@UserProfileID tinyint,
	@UserLog varchar(20)
)
As
--EXEC [dbo].[uspRepUsers] 0,0,0,'MARCELO.CORNEJO'
--EXEC [dbo].[uspRepUsers] 0,0,0,'CLAUDIA.MARSHALL'
Begin
	Begin Try
		Select a.UserID,a.UserName,a.Active,a.Resolution,a.FormZoom,a.OpenMenu,
			a.UserGroupID,UserGroupName=isnull(b.Name,''),
			a.UserProfileID,UserProfileName=isnull(c.Name,'')
			From [dbo].[Users] a
			Left Outer Join [dbo].[UserGroups] b On a.UserGroupID=b.UserGroupID
			Left Outer Join [dbo].[UserProfiles] c On a.UserProfileID=c.UserProfileID
			Where a.Enabled=1 and (case when @Filter=0 and a.Active=1 then 1
				when @Filter=1 and a.Active=0 then 1
				when @Filter=2 then 1 else 0 end=1
				and (@UserGroupID=0 or @UserGroupID=a.UserGroupID)
				and (@UserProfileID=0 or @UserProfileID=a.UserProfileID))
				and a.UserID in (Select UserID From [dbo].[ufnGetUserAdmins](@UserLog))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspGetCrudUsers] 
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
--Exec [dbo].[uspGetCrudUsers] 'UserID<>99999','MARCELO.CORNEJO'
--Exec [dbo].[uspGetCrudUsers] 'UserID<>99999','CLAUDIA.MARSHALL'
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[vUsers]'
		Set @Columns='userid,username,active,enabled,usergroupid,usergroupname,
			UserProfileid,UserProfilename,themeid,email,resolution,formzoom,
			upduser,upddate,creuser,credate,openmenu' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition+
			' and UserID in (Select UserID From [dbo].[ufnGetUserAdmins]('''+@UserLog+'''))'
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
	OBJECT_ID(N'[dbo].[uspAddCrudUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudUsers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudUsers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudUsers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudUsers]
GO

Create Procedure [dbo].[uspAddCrudUsers]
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
			Insert Into [dbo].[Users]
				(UserName,Active,UserGroupID,UserProfileID,OpenMenu,
					ThemeID,Email,Resolution,FormZoom,CreUser)
				Select UserName,Active,UserGroupID,UserProfileID,OpenMenu,
					ThemeID,Email,Resolution,FormZoom,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserName char(20),Active bit,UserGroupID int,
						UserProfileID int,ThemeID int,Email varchar(50),
						Resolution varchar(15),FormZoom int,OpenMenu bit)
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


Create Procedure [dbo].[uspUpdCrudUsers]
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
			Update [dbo].[Users]
				Set UserName=x.UserName,Active=x.Active,
					UserGroupID=x.UserGroupID,UserProfileID=x.UserProfileID,
					ThemeID=x.ThemeID,Email=x.Email,OpenMenu=x.OpenMenu,
					Resolution=x.Resolution,FormZoom=x.FormZoom,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[Users] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,UserName char(20),Active bit,UserGroupID int,
						UserProfileID int,ThemeID int,Email varchar(50),
						Resolution varchar(15),FormZoom int,OpenMenu bit) x
				Where a.UserID=x.UserID	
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

Create Procedure [dbo].[uspDelCrudUsers] 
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
		Delete From [dbo].[Users]
			Where UserID In (Select UserID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (UserID int))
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

Create Procedure [dbo].[uspActCrudUsers] 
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
		Update [dbo].[Users] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [dbo].[Users]
			Where UserID In (Select UserID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (UserID int))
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


