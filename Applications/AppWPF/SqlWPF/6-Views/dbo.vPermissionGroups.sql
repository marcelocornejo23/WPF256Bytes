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