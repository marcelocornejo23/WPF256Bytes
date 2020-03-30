+IF EXISTS(SELECT 1 from sys.views where name='vWhiskys' and type='v')
	DROP VIEW [dbo].[vWhiskys]
GO

Create View [dbo].[vWhiskys]
As
	Select a.WhiskyID,a.Name,a.DistilleryID,a,RegionID,a.TypeID,
		a.LogoImage,a.ABV,a.Age,
		DistilleryName=isnull(b.Name,''),
		CountryName=isnull(c.CountryName,''),
		RegionName=isnull(c.Name,''),
		TypeName=isnull(d.Name,'')
		From [dbo].[Whiskys] a
		Left Outer Join [dbo].[Distilleris] b On a.CountryID=b.CountryID
		Left Outer Join [dbo].[vRegions] c On a.RegionID=c.RegionID
		Left Outer Join [dbo].[Types] d On a.TypeID=d.TypeID
GO

