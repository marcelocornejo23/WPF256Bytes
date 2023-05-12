IF EXISTS(SELECT 1 from sys.views where name='vComputers' and type='v')
	DROP VIEW [dbo].[vComputers]
GO

Create View [dbo].[vComputers]
As
	Select a.*,LocationName=isnull(b.Name,'')
		From [dbo].[Computers] a
		Left Outer Join [dbo].[Locations] b On a.LocationID=b.LocationID
GO

IF EXISTS(SELECT 1 from sys.views where name='vPermissions' and type='v')
	DROP VIEW [dbo].[vPermissions]
GO

Create View [dbo].[vPermissions]
As
Select a.PadID,PadName=b.name,PadOrdNum=b.OrdNum,
	a.MenuID,MenuName=a.Header,a.OrdNum,c.UserID,a.Note,
	IsVisible=ISNULL(e.IsVisible,case when c.UserGroupID=1 then 1 else 0 end),	
	IsEnabled=ISNULL(e.IsEnabled,case when c.UserGroupID=1 then 1 else 0 end),
	IsShortCut=case when h.MenuID is null then 0 else 1 end,
	TemplateID=ISNULL(e.TemplateID,0),
	TemplateName=ISNULL(f.Name,''),
	UserLevelID=ISNULL(e.UserLevelID,3),
	UserLevelName=isnull(g.Name,''),
	IsEnabledQ=ISNULL(e.IsEnabledQ,case when c.UserGroupID=1 then 1 else 0 end),	
	IsEnabledR=ISNULL(e.IsEnabledR,case when c.UserGroupID=1 then 1 else 0 end),	
	IsEnabledI=ISNULL(e.IsEnabledI,case when c.UserGroupID=1 then 1 else 0 end),	
	IsEnabledU=ISNULL(e.IsEnabledU,case when c.UserGroupID=1 then 1 else 0 end),	
	IsEnabledD=ISNULL(e.IsEnabledD,case when c.UserGroupID=1 then 1 else 0 end),	
	IsEnabledS=ISNULL(e.IsEnabledS,case when c.UserGroupID=1 then 1 else 0 end),
	IsExist=isnull(e.IsEnabled,0)
	From [dbo].[Menu] a
	Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
	Left Outer Join [dbo].[Users] c On c.UserID is not null
	Left Outer Join [dbo].[Permissions] e On a.MenuID=e.MenuID
		and c.UserID=e.UserID
	Left Outer Join [dbo].[Templates] f On e.TemplateID=f.TemplateID
	Left Outer Join [dbo].[UserLevels] g On ISNULL(e.UserLevelID,3)=g.UserLevelID
	Left Outer Join [dbo].[MenuUsers] h On a.MenuID=h.MenuID
		and c.UserID=h.UserID
GO

IF EXISTS(SELECT 1 from sys.views where name='vPrinters' and type='v')
	DROP VIEW [dbo].[vPrinters]
GO

Create View [dbo].[vPrinters]
As
	Select a.*,LocationName=isnull(b.Name,'')
		From [dbo].[Printers] a
		Left Outer Join [dbo].[Locations] b On a.LocationID=b.LocationID
GO

IF EXISTS(SELECT 1 from sys.views where name='vPrintForms' and type='v')
	DROP VIEW [dbo].[vPrintForms]
GO

Create View [dbo].[vPrintForms]
As
	Select a.PrintFormID,a.Name,a.PaperSizeID,PaperSize=isnull(b.Name,''),
		a.PaperTypeID,PaperType=isnull(c.Name,''),a.Orientation,
		a.BothSides,a.PagesPerSheet,a.Active,a.Enabled
		From [dbo].[PrintForms] a
		Left Outer Join [dbo].[PaperSizes] b On a.PaperSizeID=b.PaperSizeID
		Left Outer Join [dbo].[PaperTypes] c On a.PaperTypeID=c.PaperTypeID
GO

IF EXISTS(SELECT 1 from sys.views where name='vUserGroups' and type='v')
	DROP VIEW [dbo].[vUserGroups]
GO

Create View [dbo].[vUserGroups]
As
	Select a.*,LocationName=isnull(b.Name,'')
		From [dbo].[UserGroups] a
		Left Outer Join [dbo].[Locations] b On a.LocationID=b.LocationID
GO

IF EXISTS(SELECT 1 from sys.views where name='vUsers' and type='v')
	DROP VIEW [dbo].[vUsers]
GO

Create View [dbo].[vUsers]
As
	Select a.UserID,a.UserName,a.Active,a.Enabled,a.ThemeID,
		a.Email,a.Resolution,a.FormZoom,a.OpenMenu,
		a.UserProfileID,UserProfileName=isnull(b.Name,''),
		a.UserGroupID,UserGroupName=isnull(c.Name,''),
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [dbo].[Users] a
		Left Outer Join [dbo].[UserProfiles] b On a.UserProfileID=b.UserProfileID
		Left Outer Join [dbo].[UserGroups] c On a.UserGroupID=c.UserGroupID
GO

IF EXISTS(SELECT 1 from sys.views where name='vUsersAccessFilters' and type='v')
	DROP VIEW [dbo].[vUsersAccessFilters]
GO

Create View [dbo].[vUsersAccessFilters]
As
	Select a.UserID,AccessFilterID=0,IsFilter=0
	From [dbo].[Users] a
GO

