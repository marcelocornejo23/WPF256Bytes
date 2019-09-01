IF EXISTS(SELECT 1 from sys.views where name='vProvinces' and type='v')
	DROP VIEW [gen].[vProvinces]
GO

Create View [gen].[vProvinces]
As
	Select a.ProvinceID,a.Name,a.ProvCode,a.AfipCode,
		a.RegionID,RegionName=isnull(b.name,''),
		a.CreUser,a.CreDate,a.UpdUser,a.UpdDate
		From [gen].[Provinces] a
		Left Outer Join [gen].[Regions] b On a.RegionID=b.RegionID
GO
