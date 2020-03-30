IF EXISTS(SELECT 1 from sys.views where name='vRegions' and type='v')
	DROP VIEW [dbo].[vRegions]
GO

Create View [dbo].[vRegions]
As
	Select a.RegionID,a.Name,a.CountryID,CountryName=isnull(b.Name,'')
		From [dbo].[Regions] a
		Left Outer Join [dbo].[Countries] b On a.CountryID=b.CountryID
GO

