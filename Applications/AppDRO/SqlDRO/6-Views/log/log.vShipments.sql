IF EXISTS(SELECT 1 from sys.views where name='vReEntries' and type='v')
	DROP VIEW [log].[vReEntries]
IF EXISTS(SELECT 1 from sys.views where name='vPreDispatchs' and type='v')
	DROP VIEW [log].[vPreDispatchs]
IF EXISTS(SELECT 1 from sys.views where name='vPreDispatchsDetail' and type='v')
	DROP VIEW [log].[vPreDispatchsDetail]
IF EXISTS(SELECT 1 from sys.views where name='vPreShipments' and type='v')
	DROP VIEW [log].[vPreShipments]
IF EXISTS(SELECT 1 from sys.views where name='vShipmentsDetail' and type='v')
	DROP VIEW [log].[vShipmentsDetail]
IF EXISTS(SELECT 1 from sys.views where name='vShipments' and type='v')
	DROP VIEW [log].[vShipments]
GO


Create View [log].[vPreDispatchs]
As
Select a.PackID,a.UpdDate,a.DCarrierID,a.DCarrierName,
	a.CarrierID,a.CarrierName,
	a.NotDispatch,a.LogAgentName,a.EntityName,a.ReEntry,
	a.Boxes,a.ColdType,a.Urgent,a.Priority,
	a.DeliveryPayment,a.LargeVolume,a.ServiceTypeName
	From [log].[vPackages] a
	Where a.DCarrierID<>0 and a.State=' '  
GO

Create View [log].[vPreDispatchsDetail]
As
	Select PackID,SendID,Boxes=count(PackCode)
		From [log].[PreDispatchsBoxes]
		Group By PackID,SendID
GO

Create View [log].[vPreShipments]
As
Select ShipID=a.PackID,ShipDate=a.UpdDate,c.ShipTypeID,
	c.PackID,c.UpdDate,RouteOrd=0,
	c.CarrierID,c.CarrierName,
	d.CarrierZoneID,CarrierZoneName=isnull(e.Name,''),
	c.NotDispatch,c.LogAgentName,c.EntityName,c.ReEntry,
	c.ProvinceID,c.ProvinceName,c.CityName,c.PostalCode,c.Address,
	c.AddressNote,c.Note,b.Boxes,c.ColdType,c.Urgent,c.Priority,
	c.DeliveryPayment,c.LargeVolume,c.ServiceTypeName,c.ServiceCode
	From [log].[Packages] a
	Left Outer Join [log].[vPreDispatchsDetail] b On a.PackID=b.PackID
	Left Outer Join [log].[vPackages] c On b.SendID=c.PackID
	Left Outer Join [log].[PreShipments] d On a.PackID=d.PackID
	Left Outer Join [log].[CarrierZones] e On d.CarrierZoneID=e.CarrierZoneID
	Where a.ShipTypeID=9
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
	c.ProvinceID,c.ProvinceName,c.CityName,c.PostalCode,c.Address,
	c.AddressNote,c.Note,b.Boxes,c.ColdType,c.Urgent,c.Priority,
	c.DeliveryPayment,c.LargeVolume,c.ServiceTypeName,c.ServiceCode,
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
	Select a.REntID,a.UpdDate,b.PackCode,c.PackID,c.EntityName,c.CarrierName
		From [log].[ReEntries] a
		Left Outer Join [log].[ReEntriesBoxes] b On a.REntID=b.REntID
		Left Outer Join [log].[vPackages] c On b.PackID=c.PackID
GO


