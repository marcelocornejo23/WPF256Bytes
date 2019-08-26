IF EXISTS(SELECT 1 from sys.views where name='vUsersAccessFilters' and type='v')
	DROP VIEW [dbo].[vUsersAccessFilters]
GO

Create View [dbo].[vUsersAccessFilters]
As
	Select a.UserID,AccessFilterID=1,IsFilter=(Select case when count(username)>0 then 1 else 0 end From sal.UserAccess where username=a.UserName)
	From [dbo].[Users] a
	Union
	Select a.UserID,AccessFilterID=2,IsFilter=(Select case when count(username)>0 then 1 else 0 end From pur.UserAccess where username=a.UserName)
	From [dbo].[Users] a
	Union
	Select a.UserID,AccessFilterID=3,IsFilter=(Select case when count(username)>0 then 1 else 0 end From fin.UserAccess where username=a.UserName)
	From [dbo].[Users] a
GO
