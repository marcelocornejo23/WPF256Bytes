IF EXISTS(SELECT 1 from sys.views where name='vUserGroups' and type='v')
	DROP VIEW [dbo].[vUserGroups]
GO

Create View [dbo].[vUserGroups]
As
	Select a.*,LocationName=isnull(b.Name,'')
		From [dbo].[UserGroups] a
		Left Outer Join [dbo].[Locations] b On a.LocationID=b.LocationID
GO
