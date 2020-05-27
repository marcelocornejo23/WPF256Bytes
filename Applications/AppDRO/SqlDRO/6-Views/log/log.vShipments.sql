IF EXISTS(SELECT 1 from sys.views where name='vReEntries' and type='v')
	DROP VIEW [log].[vReEntries]
IF EXISTS(SELECT 1 from sys.views where name='vShipmentsDetail' and type='v')
	DROP VIEW [log].[vShipmentsDetail]
IF EXISTS(SELECT 1 from sys.views where name='vShipments' and type='v')
	DROP VIEW [log].[vShipments]
GO

Create View [log].[vShipmentsDetail]
As
	Select ShipID,PackID,Boxes=count(PackCode)
		From [log].[ShipmentsBoxes]
		Group By ShipID,PackID
GO

Create View [log].[vShipments]
As
Select a.ShipID,ShipDate=a.UpdDate,
	a.DPersonID,DPersonName=isnull(d.Name,''),
	c.ShipTypeID,c.PackID,c.UpdDate,
	c.CarrierID,c.CarrierName,
	a.CarrierZoneID,CarrierZoneName=isnull(f.Name,''),
	c.NotDispatch,c.LogAgentName,c.EntityName,c.ReEntry,
	c.ProvCode,c.ProvinceName,c.CityName,c.PostalCode,c.Address,
	c.AddressNote,c.Note,b.Boxes,c.ColdType,c.Urgent,c.Priority,
	c.DeliveryPayment,c.LargeVolumes,c.ServiceTypeName,c.ServiceCode,
	RouteOrd=ISNULL(e.RouteOrd,0)
	From [log].[Shipments] a
	Left Outer Join [log].[vShipmentsDetail] b On a.ShipID=b.ShipID
	Left Outer Join [log].[vPackages] c On b.PackID=c.PackID
	Left Outer Join [log].[DeliveryPerson] d On a.DPersonID=d.DPersonID
	Left Outer Join [log].[CarrierZonesDetail] e On a.CarrierZoneID=e.CarrierZoneID
	Left Outer Join [log].[CarrierZones] f On a.CarrierZoneID=f.CarrierZoneID
		--and c.LogAgentID=e.LogAgentID
GO

Create View [log].[vReEntries]
As
Select a.REntID,RenDate=a.UpdDate,
	DPersonID=isnull(d.DPersonID,0),DPersonName=isnull(e.Name,''),
	c.ShipTypeID,c.PackID,c.UpdDate,
	c.CarrierID,c.CarrierName,
	d.CarrierZoneID,CarrierZoneName=isnull(f.Name,''),
	c.NotDispatch,c.LogAgentName,c.EntityName,c.ReEntry,
	c.ProvCode,c.ProvinceName,c.CityName,c.PostalCode,c.Address,
	c.AddressNote,c.Note,c.Boxes,c.ColdType,c.Urgent,c.Priority,
	c.DeliveryPayment,c.LargeVolumes,c.ServiceTypeName,c.ServiceCode
	From [log].[ReEntries] a
	Left Outer Join [log].[ReEntriesBoxes] b On a.REntID=b.REntID
	Left Outer Join [log].[vPackages] c On b.PackID=c.PackID
	Left Outer Join [log].[Shipments] d On b.ShipID=d.ShipID
	Left Outer Join [log].[DeliveryPerson] e On d.DPersonID=e.DPersonID
	Left Outer Join [log].[CarrierZones] f On d.CarrierZoneID=f.CarrierZoneID
	Group By a.REntID,a.UpdDate,d.DPersonID,e.Name,
		c.ShipTypeID,c.PackID,c.UpdDate,
		c.CarrierID,c.CarrierName,
		d.CarrierZoneID,f.Name,
		c.NotDispatch,c.LogAgentName,c.EntityName,c.ReEntry,
		c.ProvCode,c.ProvinceName,c.CityName,c.PostalCode,c.Address,
		c.AddressNote,c.Note,c.Boxes,c.ColdType,c.Urgent,c.Priority,
		c.DeliveryPayment,c.LargeVolumes,c.ServiceTypeName,c.ServiceCode
GO



