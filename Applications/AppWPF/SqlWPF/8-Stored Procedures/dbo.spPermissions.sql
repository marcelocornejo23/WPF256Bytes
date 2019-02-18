IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspRepPermissions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspRepPermissions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetRegsPermissions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsPermissions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdRegsPermissions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsPermissions]
GO

Create Procedure [dbo].[uspRepPermissions]
(
	@UserID int,
	@UserGroupID tinyint,@UserLevelID tinyint,
	@PadID Tinyint,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select b.UserName,b.UserGroupName,b.UserLevelName,
			a.PadName,a.PadOrdNum,a.MenuName,a.OrdNum,
			TemplateName=isnull(c.Name,''),
			a.IsShortCut,a.IsVisible,a.IsEnabled,
			a.IsEnabledQ,a.IsEnabledR,a.IsEnabledU,a.IsEnabledD,a.IsEnabledS
			From [dbo].[vPermissions] a
			Left Outer Join [dbo].[vUsers] b On a.UserID=b.UserID
			Left Outer Join [dbo].[Templates] c On a.TemplateID=c.TemplateID
			Where (a.UserID=@UserID or @UserID=0)
				and (b.UserGroupID=@UserGroupID or @UserGroupID=0)
				and (b.UserLevelID=@UserLevelID or @UserLevelID=0)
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

Create Procedure [dbo].[uspGetRegsPermissions] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[vPermissions]'
		Set @Columns='userid,padid,padname,padordnum,menuid,menuname,ordnum,
			isshortcut,templateid,templatename,userlevelid,userlevelname,
			isvisible,isenabled,isenabledq,isenabledr,isenabledi,isenabledu,
			isenabledd,isenableds'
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

Create Procedure [dbo].[uspUpdRegsPermissions]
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
			Delete From [dbo].[Permissions]
				Where UserID in (Select UserID 
				From OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int))
				and MenuID in (Select MenuID From [dbo].[Menu]
				Where PadID in (Select PadID From OpenXml (@iDoc,@XmlPath,2)
					With (PadID int) Group By PadID))
			Insert Into [dbo].[Permissions]
				(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,
					IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS)
				Select UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,
					IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,MenuID int,IsVisible bit,IsEnabled bit,
						UserLevelID int,TemplateID int,IsEnabledQ bit,IsEnabledR bit,
						IsEnabledI bit,IsEnabledU bit,IsEnabledD bit,IsEnabledS bit)
			Insert Into [dbo].[MenuUsers]
				(UserID,UserGroupID,MenuID,OrdNum,IsOpen)
				Select a.UserID,0,a.MenuID,99,0
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,MenuID int,IsShortCut bit) a
					Left Outer Join [dbo].[MenuUsers] b On a.UserID=b.UserID
						and a.MenuID=b.MenuID
					Where a.IsShortCut=1 and b.UserID is null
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
