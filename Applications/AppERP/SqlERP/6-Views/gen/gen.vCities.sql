IF EXISTS(SELECT 1 from sys.views where name='vCities' and type='v')
	DROP VIEW [gen].[vCities]
IF EXISTS(SELECT 1 from sys.views where name='vCitiesPostal' and type='v')
	DROP VIEW [gen].[vCitiesPostal]
GO

Create View [gen].[vCities]
As
Select a.CityID,a.Name,a.ProvinceID,b.ProvCode,ProvinceName=b.name,a.PostalEnabled,
	a.Active,a.Enabled,a.PostalCode,a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
	From [gen].[Cities] a
	Left Outer Join [gen].[Provinces] b On a.ProvinceID=b.ProvinceID
GO

Create View [gen].[vCitiesPostal]
As
Select a.CityID,a.Name,a.ProvinceID,b.ProvCode,ProvinceName=b.name,
	a.Active,a.Enabled,a.PostalCode,a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
	From [gen].[Cities] a
	Left Outer Join [gen].[Provinces] b On a.ProvinceID=b.ProvinceID
	Where a.PostalEnabled=1
GO