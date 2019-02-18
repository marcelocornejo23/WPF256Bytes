IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspRepPermissionGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspRepPermissionGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetRegsPermissionGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsPermissionGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdRegsPermissionGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsPermissionGroups]
GO

Create Procedure [dbo].[uspRepPermissionGroups]
(
	@UserGroupID tinyint,@UserLevelID tinyint,
	@PadID Tinyint,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select UserGroupName=b.Name,UserLevelName=c.Name,
			TemplateName=isnull(d.Name,''),
			a.PadName,a.PadOrdNum,a.MenuID,a.MenuName,a.OrdNum,
			a.IsShortCut,a.IsVisible,a.IsEnabled,
			a.IsEnabledQ,a.IsEnabledR,a.IsEnabledU,a.IsEnabledD,a.IsEnabledS
			From [dbo].[vPermissionGroups] a
			Left Outer Join [dbo].[UserGroups] b On a.UserGroupID=b.UserGroupID
			Left Outer Join [dbo].[UserLevels] c On a.UserLevelID=c.UserLevelID
			Left Outer Join [dbo].[Templates] d On a.TemplateID=d.TemplateID
			Where (a.UserGroupID=@UserGroupID or @UserGroupID=0)
				and (a.UserLevelID=@UserLevelID or @UserLevelID=0)
				and (a.PadID=@PadID OR @PadID=0)
				and a.IsExist=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

ALTER Procedure [dbo].[uspGetRegsPermissionGroups] 
	(
		@UserGroupID int,@UserLevelID int,
		@PadID int,@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		If @UserLevelID>0
			Select a.PadID,PadName=b.name,PadOrdNum=b.OrdNum,
				a.MenuID,MenuName=a.Header,a.OrdNum,
				c.UserGroupID,d.UserLevelID,
				IsVisible=ISNULL(e.IsVisible,0),	
				IsEnabled=ISNULL(e.IsEnabled,0),
				IsShortCut=ISNULL(e.IsShortCut,0),
				TemplateID=ISNULL(e.TemplateID,0),
				TemplateName=ISNULL(f.Name,''),
				IsEnabledQ=ISNULL(e.IsEnabledQ,0),	
				IsEnabledR=ISNULL(e.IsEnabledR,0),	
				IsEnabledI=ISNULL(e.IsEnabledI,0),	
				IsEnabledU=ISNULL(e.IsEnabledU,0),	
				IsEnabledD=ISNULL(e.IsEnabledD,0),	
				IsEnabledS=ISNULL(e.IsEnabledS,0),
				IsExist=isnull(e.IsEnabled,0)
				From [dbo].[Menu] a
				Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
				Left Outer Join [dbo].[UserGroups] c On c.UserGroupID is not null
				Left Outer Join [dbo].[UserLevels] d On d.UserLevelID is not null
				Left Outer Join [dbo].[PermissionGroups] e On a.MenuID=e.MenuID
					and c.UserGroupID=e.UserGroupID
					and d.UserLevelID=e.UserLevelID
				Left Outer Join [dbo].[Templates] f On e.TemplateID=f.TemplateID
				Where c.UserGroupID=@UserGroupID and d.UserLevelID=@UserLevelID
					and (a.PadID=@PadID or @PadID=0)
		Else
			Select a.PadID,PadName=b.name,PadOrdNum=b.OrdNum,
				a.MenuID,MenuName=a.Header,a.OrdNum,
				c.UserGroupID,UserLevelID=0,
				IsVisible=ISNULL(e.IsVisible,0),	
				IsEnabled=ISNULL(e.IsEnabled,0),
				IsShortCut=ISNULL(e.IsShortCut,0),
				TemplateID=ISNULL(e.TemplateID,0),
				TemplateName=ISNULL(f.Name,''),
				IsEnabledQ=ISNULL(e.IsEnabledQ,0),	
				IsEnabledR=ISNULL(e.IsEnabledR,0),	
				IsEnabledI=ISNULL(e.IsEnabledI,0),	
				IsEnabledU=ISNULL(e.IsEnabledU,0),	
				IsEnabledD=ISNULL(e.IsEnabledD,0),	
				IsEnabledS=ISNULL(e.IsEnabledS,0),
				IsExist=isnull(e.IsEnabled,0)
				From [dbo].[Menu] a
				Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
				Left Outer Join [dbo].[UserGroups] c On c.UserGroupID is not null
				Left Outer Join [dbo].[PermissionGroups] e On a.MenuID=e.MenuID
					and c.UserGroupID=e.UserGroupID
					and e.UserLevelID=0
				Left Outer Join [dbo].[Templates] f On e.TemplateID=f.TemplateID
				Where c.UserGroupID=@UserGroupID 
					and (a.PadID=@PadID or @PadID=0)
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

Create Procedure [dbo].[uspGetRegsPermissionGroups] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[vPermissionGroups]'
		Set @Columns='usergroupid,userlevelid,padid,padname,padordnum,
			menuid,menuname,ordnum,isshortcut,templateid,templatename,
			isvisible,isenabled,userlevelid,isenabledq,isenabledr,
			isenabledi,isenabledu,isenabledd,isenableds'
		If len(@Condition)>0
			Set @Condition=' Where '+@Condition
		Set @Sql='Select '+@Columns+' From '+@Source+@Condition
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

ALTER Procedure [dbo].[uspRepPermissionGroups]
(
	@UserGroupID tinyint,@UserLevelID tinyint,
	@PadID Tinyint,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.PadID,PadName=b.name,PadOrdNum=b.OrdNum,
			a.MenuID,MenuName=a.Header,a.OrdNum,
			c.UserGroupID,e.UserLevelID,
			UserGroupName=isnull(c.Name,''),
			UserLevelName=isnull(d.Name,''),
			IsVisible=ISNULL(e.IsVisible,0),	
			IsEnabled=ISNULL(e.IsEnabled,0),
			IsShortCut=ISNULL(e.IsShortCut,0),
			TemplateID=ISNULL(e.TemplateID,0),
			TemplateName=ISNULL(f.Name,''),
			IsEnabledQ=ISNULL(e.IsEnabledQ,0),	
			IsEnabledR=ISNULL(e.IsEnabledR,0),	
			IsEnabledI=ISNULL(e.IsEnabledI,0),	
			IsEnabledU=ISNULL(e.IsEnabledU,0),	
			IsEnabledD=ISNULL(e.IsEnabledD,0),	
			IsEnabledS=ISNULL(e.IsEnabledS,0),
			IsExist=isnull(e.IsEnabled,0)
			From [dbo].[Menu] a
			Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
			Left Outer Join [dbo].[PermissionGroups] e On a.MenuID=e.MenuID
			Left Outer Join [dbo].[UserGroups] c On c.UserGroupID=e.UserGroupID
			Left Outer Join [dbo].[UserLevels] d On d.UserLevelID=e.UserLevelID
			Left Outer Join [dbo].[Templates] f On e.TemplateID=f.TemplateID
			Where (c.UserGroupID=@UserGroupID or @UserGroupID=0)
				and (e.UserLevelID=@UserLevelID or @UserLevelID=0)
				and (a.PadID=@PadID or @PadID=0)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO


Create Procedure [dbo].[uspUpdRegsPermissionGroups]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [dbo].[PermissionGroups]
				Where UserGroupID in (Select UserGroupID 
				From OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int))
                and UserLevelID in (Select UserLevelID 
				From OpenXml (@iDoc,@XmlPath,2) 
					With (UserLevelID int))
				and MenuID in (Select MenuID From [dbo].[Menu]
				Where PadID in (Select PadID From OpenXml (@iDoc,@XmlPath,2)
					With (PadID int) Group By PadID))
			Insert Into [dbo].[PermissionGroups]
				(UserGroupID,UserLevelID,MenuID,IsVisible,IsEnabled,TemplateID,IsShortCut,
					IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS)
				Select UserGroupID,UserLevelID,MenuID,IsVisible,IsEnabled,TemplateID,IsShortCut,
					IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserLevelID int,MenuID int,IsVisible bit,IsEnabled bit,
						IsShortCut bit,TemplateID int,IsEnabledQ bit,IsEnabledR bit,
						IsEnabledI bit,IsEnabledU bit,IsEnabledD bit,IsEnabledS bit)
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

