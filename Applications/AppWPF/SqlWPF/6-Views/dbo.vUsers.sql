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

