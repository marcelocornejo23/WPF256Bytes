IF EXISTS(SELECT 1 from sys.views where name='vCarrierZonesDetail' and type='v')
	DROP VIEW [log].[vCarrierZonesDetail]
IF EXISTS(SELECT 1 from sys.views where name='vCarriersDest' and type='v')
	DROP VIEW [log].[vCarriersDest]
IF EXISTS(SELECT 1 from sys.views where name='vCarriers' and type='v')
	DROP VIEW [log].[vCarriers]
GO

Create View [log].[vCarriers]
As
	Select a.CarrierID,a.Name,a.ShortName,a.Active,a.Enabled,
		a.OwnCarrier,a.DirDispatch,a.DCarrierID,
		a.AddressStreet,a.AddressNumber,a.AddressFloor,
		a.CityID,a.PostalCode,a.SupplierID,
		ProvinceID=isnull(b.ProvinceID,''),
		ProvinceName=isnull(b.ProvinceName,''),
		CityName=isnull(b.name,''),
		CityPostalCode=isnull(b.PostalCode,''),
		a.Email,a.Phone,a.Fax,a.Contact,a.Note,
		a.Schedule,a.PickupTime,a.PickupRequest,
		a.DeliveryHour,a.DeliveryPayment,a.PanelGroupID,
		a.DMon,a.DTue,a.DWed,a.DThu,a.DFri,a.DSat,
		a.CFri,a.CSat,a.CDay,CBox,
		a.SignDispatchNotes,a.LargeVolumes,
		a.ShipFileEmail,a.ShipFileEsp,
		a.ShipFileTxt,a.ShipFileXls,a.ShipFilePdf,
		a.ShipFileZip,a.ShipTxtHeader,a.ShipTxtSchema,
		a.ShipTxtFixed,a.ShipTxtSeparator,
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [log].[Carriers] a
		Left Outer Join [gen].[vCities] b On a.CityID=b.CityID
GO

Create View [log].[vCarriersDest]
As
	Select a.CarrierID,a.Name,a.Active,a.Enabled,a.SignDispatchNotes,
		a.OwnCarrier,a.DeliveryPayment,a.DCarrierID,
		DCarrierName=case when b.Name is null then '' else b.Name end,
		DMon=case when a.DCarrierID=0 then a.DMon else b.DMon end,
		DTue=case when a.DCarrierID=0 then a.DTue else b.DTue end,
		DWed=case when a.DCarrierID=0 then a.DWed else b.DWed end,
		DThu=case when a.DCarrierID=0 then a.DThu else b.DThu end,
		DFri=case when a.DCarrierID=0 then a.DFri else b.DFri end,
		DSat=case when a.DCarrierID=0 then a.DSat else b.DSat end,
		CBox=case when a.DCarrierID=0 then a.CBox else b.CBox end,
		DirDispatch=case when a.DCarrierID=0 then a.DirDispatch else b.DirDispatch end,
		PickupTime=case when a.DCarrierID=0 then a.PickupTime else b.PickupTime end,
		PickupRequest=case when a.DCarrierID=0 then a.PickupRequest else b.PickupRequest end,
		LargeVolumes=case when (a.DCarrierID<>0 and b.LargeVolumes=1 and a.LargeVolumes=1)
			or (a.DCarrierID=0 and a.LargeVolumes=1) then 1 else 0 end
		From [log].[Carriers] a
		Left Outer Join [log].[Carriers] b On a.DCarrierID=b.CarrierID
GO

Create View [log].[vCarrierZonesDetail]
As
	Select a.CarrierID,a.CarrierZoneID,CarrierZoneName=a.Name,
		a.Active,a.Enabled,a.ZonDefault,a.PickupTime,
		ProvinceID=isnull(b.ProvinceID,''),
		CityID=isnull(b.CityID,0),
		LogType=isnull(b.LogType,''),
		LogAgentID=isnull(b.LogAgentID,0),
		RouteOrd=isnull(b.RouteOrd,0)
		From [log].[CarrierZones] a
		Left Outer Join [log].[CarrierZonesDetail] b On a.CarrierZoneID=b.CarrierZoneID
GO