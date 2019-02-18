IF EXISTS(SELECT 1 from sys.views where name='vUsers' and type='v')
	DROP VIEW [dbo].[vUsers]
GO

Create View [dbo].[vUsers]
As
	Select a.UserID,a.UserName,a.Active,a.Enabled,a.ThemeID,
		a.Email,a.Resolution,a.FormZoom,a.OpenMenu,
		a.UserLevelID,UserLevelName=isnull(b.Name,''),
		a.UserGroupID,UserGroupName=isnull(c.Name,''),
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [dbo].[Users] a
		Left Outer Join [dbo].[UserLevels] b On a.UserLevelID=b.UserLevelID
		Left Outer Join [dbo].[UserGroups] c On a.UserGroupID=c.UserGroupID
GO