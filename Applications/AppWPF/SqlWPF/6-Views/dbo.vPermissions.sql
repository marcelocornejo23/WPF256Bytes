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