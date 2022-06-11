IF EXISTS(SELECT 1 from sys.views where name='vComputers' and type='v')
	DROP VIEW [dbo].[vComputers]
GO

Create View [dbo].[vUserGroups]
As
	Select a.*,LocationName=isnull(b.Name,'')
		From [dbo].[Computers] a
		Left Outer Join [dbo].[Locations] b On a.LocationID=b.LocationID
GO
