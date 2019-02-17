IF EXISTS(SELECT 1 from sys.views where name='vCities' and type='v')
	DROP VIEW [gen].[vCities]
GO

Create View [gen].[vCities]
As
Select a.CityID,a.Name,a.ProvinceID,ProvinceName=b.name,
	a.Active,a.Enabled,a.PostalCode,a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
	From [gen].[Cities] a
	Left Outer Join [gen].[Provinces] b On a.ProvinceID=b.ProvinceID
GO