IF EXISTS(SELECT 1 from sys.views where name='vCarrierZonesDetail' and type='v')
	DROP VIEW [log].[vCarrierZonesDetail]
IF EXISTS(SELECT 1 from sys.views where name='vCarriers' and type='v')
	DROP VIEW [log].[vCarriers]
GO

Create View [log].[vCarriers]
As
	Select a.CarrierID,a.Name,a.ShortName,a.Active,a.Enabled,
		a.OwnCarrier,a.DirDispatch,a.DCarrierZoneID,
		a.AddressStreet,a.AddressNumber,a.AddressFloor,
		a.CityID,a.PostalCode,a.SupplierID,
		ProvCode=isnull(b.ProvCode,''),
		ProvinceName=isnull(b.ProvinceName,''),
		CityName=isnull(b.name,''),
		CityPostalCode=isnull(b.PostalCode,''),
		a.Email,a.Phone,a.Fax,a.Contact,a.Note,
		a.Schedule,a.PickupTime,a.PickupRequest,
		a.PickupTimeStop,8
		a.ShipFileEmail,a.ShipFileEsp,
		a.ShipFileTxt,a.ShipFileXls,a.ShipFilePdf,
		a.ShipFileZip,a.ShipTxtHeader,a.ShipTxtSchema,
		a.ShipTxtFixed,a.ShipTxtSeparator,
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [log].[Carriers] a
		Left Outer Join [gen].[vCities] b On a.CityID=b.CityID
GO

Create View [log].[vCarrierZonesDetail]
As
	Select a.CarrierID,a.CarrierZoneID,CarrierZoneName=a.Name,
		a.Active,a.Enabled,a.ZonDefault,a.PickupTime,
		ProvinceID=isnull(b.ProvinceID,0),
		CityID=isnull(b.CityID,0),
		LogType=isnull(b.LogType,''),
		LogAgentID=isnull(b.LogAgentID,0),
		RouteOrd=isnull(b.RouteOrd,0)
		From [log].[CarrierZones] a
		Left Outer Join [log].[CarrierZonesDetail] b On a.CarrierZoneID=b.CarrierZoneID
GO