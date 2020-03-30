IF EXISTS(SELECT 1 from sys.views where name='vDistilleries' and type='v')
	DROP VIEW [dbo].[vDistilleries]
GO

Create View [dbo].[vDistilleries]
As
	Select a.RegionID,a.Name,a.Founded,a.RegionID,
		RegionName=isnull(b.Name,''),
		CountryName=isnull(b.CountryName,'')
		From [dbo].[Distilleries] a
		Left Outer Join [dbo].[vRegions] b On a.RegionID=b.RegionID
GO

