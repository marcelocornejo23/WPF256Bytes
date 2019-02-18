IF EXISTS(SELECT 1 from sys.views where name='vPermissionGroups' and type='v')
	DROP VIEW [dbo].[vPermissionGroups]
GO

Create View [dbo].[vPermissionGroups]
As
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
GO

IF EXISTS(SELECT 1 from sys.views where name='vPermissions' and type='v')
	DROP VIEW [dbo].[vPermissions]
GO

Create View [dbo].[vPermissions]
As
Select a.PadID,PadName=b.name,PadOrdNum=b.OrdNum,
	a.MenuID,MenuName=a.Header,a.OrdNum,c.UserID,
	IsVisible=ISNULL(e.IsVisible,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),	
	IsEnabled=ISNULL(e.IsEnabled,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),
	IsShortCut=case when h.MenuID is null then 0 else 1 end,
	TemplateID=ISNULL(e.TemplateID,0),
	TemplateName=ISNULL(f.Name,''),
	UserLevelID=case when e.UserLevelID is null then c.UserLevelID else e.UserLevelID end,
	UserLevelName=isnull(g.Name,''),
	IsEnabledQ=ISNULL(e.IsEnabledQ,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),	
	IsEnabledR=ISNULL(e.IsEnabledR,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),	
	IsEnabledI=ISNULL(e.IsEnabledI,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),	
	IsEnabledU=ISNULL(e.IsEnabledU,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),	
	IsEnabledD=ISNULL(e.IsEnabledD,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),	
	IsEnabledS=ISNULL(e.IsEnabledS,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),
	IsExist=isnull(e.IsEnabled,0)
	From [dbo].[Menu] a
	Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
	Left Outer Join [dbo].[Users] c On c.UserID is not null
	Left Outer Join [dbo].[Permissions] e On a.MenuID=e.MenuID
		and c.UserID=e.UserID
	Left Outer Join [dbo].[Templates] f On e.TemplateID=f.TemplateID
	Left Outer Join [dbo].[UserLevels] g On 
		case when e.UserLevelID is null then c.UserLevelID else e.UserLevelID end=g.UserLevelID
	Left Outer Join [dbo].[MenuUsers] h On a.MenuID=h.MenuID
		and c.UserID=h.UserID
GO

IF EXISTS(SELECT 1 from sys.views where name='vPrinterTrays' and type='v')
	DROP VIEW [dbo].[vPrinterTrays]
GO

Create View [dbo].[vPrinterTrays]
As
	Select a.PrintTrayID,a.PrinterID,a.Tray,a.PrintFormID,a.Active,a.Enabled,a.IsPrivate,
		PrinterName=b.Name+
			'-'+Convert(char(1),a.Tray)+case when c.Name is not null then 
			'-'+c.Name else '' end,
		PrintFormName=isnull(c.Name,''),PaperSize=isnull(d.Name,''),
		PaperType=isnull(e.Name,''),Orientation=isnull(c.Orientation,''),
		BothSides=isnull(c.BothSides,''),PagesPerSheet=isnull(PagesPerSheet,0),
		Location=isnull(b.Location,'')
		From [dbo].[PrinterTrays] a
		Left Outer Join [dbo].[Printers] b On a.PrinterID=b.PrinterID
		Left Outer Join [dbo].[PrintForms] c on a.PrintFormID=c.PrintFormID
		Left Outer Join [dbo].[PaperSizes] d On c.PaperSizeID=d.PaperSizeID
		Left Outer Join [dbo].[PaperTypes] e On c.PaperTypeID=e.PaperTypeID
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

IF EXISTS(SELECT 1 from sys.views where name='vUsers' and type='v')
	DROP VIEW [dbo].[vUsers]
GO

Create View [dbo].[vUsers]
As
	Select a.UserID,a.UserName,a.Active,a.Enabled,a.ThemeID,
		a.Email,a.Resolution,a.FormZoom,
		a.UserLevelID,UserLevelName=isnull(b.Name,''),
		a.UserGroupID,UserGroupName=isnull(c.Name,''),
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [dbo].[Users] a
		Left Outer Join [dbo].[UserLevels] b On a.UserLevelID=b.UserLevelID
		Left Outer Join [dbo].[UserGroups] c On a.UserGroupID=c.UserGroupID
GO

IF EXISTS(SELECT 1 from sys.views where name='vPermissionGroups' and type='v')
	DROP VIEW [dbo].[vPermissionGroups]
GO

Create View [dbo].[vPermissionGroups]
As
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
GO

IF EXISTS(SELECT 1 from sys.views where name='vPermissions' and type='v')
	DROP VIEW [dbo].[vPermissions]
GO

Create View [dbo].[vPermissions]
As
Select a.PadID,PadName=b.name,PadOrdNum=b.OrdNum,
	a.MenuID,MenuName=a.Header,a.OrdNum,c.UserID,
	IsVisible=ISNULL(e.IsVisible,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),	
	IsEnabled=ISNULL(e.IsEnabled,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),
	IsShortCut=case when h.MenuID is null then 0 else 1 end,
	TemplateID=ISNULL(e.TemplateID,0),
	TemplateName=ISNULL(f.Name,''),
	UserLevelID=case when e.UserLevelID is null then c.UserLevelID else e.UserLevelID end,
	UserLevelName=isnull(g.Name,''),
	IsEnabledQ=ISNULL(e.IsEnabledQ,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),	
	IsEnabledR=ISNULL(e.IsEnabledR,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),	
	IsEnabledI=ISNULL(e.IsEnabledI,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),	
	IsEnabledU=ISNULL(e.IsEnabledU,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),	
	IsEnabledD=ISNULL(e.IsEnabledD,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),	
	IsEnabledS=ISNULL(e.IsEnabledS,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),
	IsExist=isnull(e.IsEnabled,0)
	From [dbo].[Menu] a
	Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
	Left Outer Join [dbo].[Users] c On c.UserID is not null
	Left Outer Join [dbo].[Permissions] e On a.MenuID=e.MenuID
		and c.UserID=e.UserID
	Left Outer Join [dbo].[Templates] f On e.TemplateID=f.TemplateID
	Left Outer Join [dbo].[UserLevels] g On 
		case when e.UserLevelID is null then c.UserLevelID else e.UserLevelID end=g.UserLevelID
	Left Outer Join [dbo].[MenuUsers] h On a.MenuID=h.MenuID
		and c.UserID=h.UserID
GO

IF EXISTS(SELECT 1 from sys.views where name='vPrinterTrays' and type='v')
	DROP VIEW [dbo].[vPrinterTrays]
GO

Create View [dbo].[vPrinterTrays]
As
	Select a.PrintTrayID,a.PrinterID,a.Tray,a.PrintFormID,a.Active,a.Enabled,a.IsPrivate,
		PrinterName=b.Name+
			'-'+Convert(char(1),a.Tray)+case when c.Name is not null then 
			'-'+c.Name else '' end,
		PrintFormName=isnull(c.Name,''),PaperSize=isnull(d.Name,''),
		PaperType=isnull(e.Name,''),Orientation=isnull(c.Orientation,''),
		BothSides=isnull(c.BothSides,''),PagesPerSheet=isnull(PagesPerSheet,0),
		Location=isnull(b.Location,'')
		From [dbo].[PrinterTrays] a
		Left Outer Join [dbo].[Printers] b On a.PrinterID=b.PrinterID
		Left Outer Join [dbo].[PrintForms] c on a.PrintFormID=c.PrintFormID
		Left Outer Join [dbo].[PaperSizes] d On c.PaperSizeID=d.PaperSizeID
		Left Outer Join [dbo].[PaperTypes] e On c.PaperTypeID=e.PaperTypeID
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

IF EXISTS(SELECT 1 from sys.views where name='vUsers' and type='v')
	DROP VIEW [dbo].[vUsers]
GO

Create View [dbo].[vUsers]
As
	Select a.UserID,a.UserName,a.Active,a.Enabled,a.ThemeID,
		a.Email,a.Resolution,a.FormZoom,
		a.UserLevelID,UserLevelName=isnull(b.Name,''),
		a.UserGroupID,UserGroupName=isnull(c.Name,''),
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [dbo].[Users] a
		Left Outer Join [dbo].[UserLevels] b On a.UserLevelID=b.UserLevelID
		Left Outer Join [dbo].[UserGroups] c On a.UserGroupID=c.UserGroupID
GO


