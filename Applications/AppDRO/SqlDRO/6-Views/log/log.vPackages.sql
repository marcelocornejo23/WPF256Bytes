IF EXISTS(SELECT 1 from sys.views where name='vPackages' and type='v')
	DROP VIEW [log].[vPackages]
GO

Create View [log].[vPackages]
As
	--Select PackCode=convert(char(1),a.ShipTypeID)+
	--	Right('000000000'+Convert(varchar(9),a.PackID),9)+
	--	Right('000'+Convert(varchar(3),a.Boxes),3),
	Select
		a.PackID,a.Boxes,a.BoxGeneric,a.Note,a.StdID,a.ReEntry,
		a.ColdType,a.LargeVolumes,a.Priority,c.Urgent,
		a.CarrierID,CarrierName=b.Name,
		a.ServiceTypeID,ServiceTypeName=c.Name,
		ServiceCode=case when d.ServiceCode is not null 
			then d.ServiceCode else c.ServiceCode end,
		a.ShipTypeID,ShipTypeName=e.Name,
		b.DCarrierZoneID,DCarrierName=isnull(h.Name,''),
		a.EntityName,a.LogAgentID,a.LogAgentName,
		f.ProvinceID,f.ProvCode,f.ProvinceName,CityName=f.Name,
		a.Address,a.PostalCode,a.AddressNote,
		a.DeliveryPayment,a.NotDispatch,
		a.UpdUser,a.UpdDate
		From [log].[Packages] a
		Left Outer Join [log].[Carriers] b On a.CarrierID=b.CarrierID
		Left Outer Join [log].[ServiceTypes] c On a.ServiceTypeID=c.ServiceTypeID
		Left Outer Join [log].[ServiceTypesCarr] d On a.CarrierID=d.CarrierID
			and a.ServiceTypeID=d.ServiceTypeID
		Left Outer Join [log].[ShipTypes] e On a.ShipTypeID=e.ShipTypeID
		Left Outer Join [gen].[vCities] f On a.CityID=f.CityID
		Left Outer Join [log].[CarrierZones] g On b.DCarrierZoneID=g.CarrierZoneID
		Left Outer Join [log].[Carriers] h On g.CarrierID=h.CarrierID
GO