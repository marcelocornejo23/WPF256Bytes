IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetShipmentsFilesSum]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetShipmentsFilesSum]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetShipmentsFilesDet]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetShipmentsFilesDet]
IF EXISTS(SELECT 1 from sys.views where name='vShipmentsFilesDet' and type='v')
	DROP VIEW [log].[vShipmentsFilesDet]
IF EXISTS(SELECT 1 from sys.views where name='vShipmentsFilesSum' and type='v')
	DROP VIEW [log].[vShipmentsFilesSum]
GO

Create View [log].[vShipmentsFilesSum]
As
Select DispatchID=ltrim(str(c.CarrierID))+'-'+ltrim(str(a.ShipID)),
	a.ShipID,a.UpdDate,c.CarrierID,c.CarrierName,a.FilDate
	From [log].[Shipments] a
	Left Outer Join [log].[ShipmentsBoxes] b On a.ShipID=b.ShipID
	Left Outer Join [log].[vPackages] c On b.PackID=c.PackID
	Where b.ShipTypeID<>9
	Group By a.ShipID,a.UpdDate,a.FilDate,
		c.CarrierID,c.CarrierName
Union
Select DispatchID=ltrim(str(e.CarrierID))+'-'+ltrim(str(a.ShipID)),
	a.ShipID,a.UpdDate,e.CarrierID,e.CarrierName,f.FilDate
	From [log].[Shipments] a
	Left Outer Join [log].[ShipmentsBoxes] b On a.ShipID=b.ShipID
	Left Outer Join [log].[Packages] c On b.PackID=c.PackID
	Left Outer Join [log].[PreDispatchsBoxes] d On c.PackID=d.PackID
	Left Outer Join [log].[vPackages] e On d.SendID=e.PackID
	Left Outer Join [log].[PreShipments] f On c.PackID=f.PackID
	Where b.ShipTypeID=9
	Group By a.ShipID,a.UpdDate,f.FilDate,
		e.CarrierID,e.CarrierName
GO

Create Procedure [log].[uspGetShipmentsFilesSum]
(
	@DateIni char(8),@DateEnd char(8)
)
As
Begin
	Select a.DispatchID,a.ShipID,a.UpdDate,a.CarrierID,a.CarrierName,
		Process=case when a.FilDate is null then 1 else 0 end,
		b.ShipFileTxt,b.ShipFileXls,b.ShipFilePdf,b.ShipFileEsp,
		b.ShipFileEmail,b.ShipFileZip,b.ShipTxtHeader,
		b.ShipTxtSchema,b.ShipTxtFixed,b.ShipTxtSeparator
		From [log].[vShipmentsFilesSum] a
		Left Outer Join [log].[Carriers] b On a.CarrierID=b.CarrierID
		Where a.UpdDate>=@DateIni and a.UpdDate<dateadd(dd,1,@DateEnd)
			and (b.ShipFileTxt=1 Or b.ShipFileXls=1 or b.ShipFilePdf=1)
End	
GO

Create View [log].[vShipmentsFilesDet]
As
Select DispatchID=ltrim(str(c.CarrierID))+'-'+ltrim(str(a.ShipID)),
	a.ShipID,ShipDate=a.UpdDate,
	c.CarrierID,c.CarrierName,CarrierZoneName=isnull(d.Name,''),
	c.ShipTypeID,c.PackID,c.UpdDate,
	c.LogAgentID,c.LogAgentName,c.EntityName,
	c.ProvinceID,c.ProvinceName,c.CityName,c.PostalCode,c.Address,
	c.ColdType,c.Priority,c.DeliveryPayment,c.LargeVolume,
	c.NotDispatch,c.ServiceCode,c.ServiceTypeName,
	c.ReEntry,Boxes=count(b.PackCode)
	From [log].[Shipments] a
	Left Outer Join [log].[ShipmentsBoxes] b On a.ShipID=b.ShipID
	Left Outer Join [log].[vPackages] c On b.PackID=c.PackID
	Left Outer Join [log].[CarrierZones] d On a.CarrierZoneID=d.CarrierZoneID
	Where b.ShipTypeID<>9
	Group By a.ShipID,a.UpdDate,c.ShipTypeID,c.PackID,c.UpdDate,
		c.CarrierID,c.CarrierName,d.Name,c.ReEntry,
		c.LogAgentID,c.LogAgentName,c.EntityName,
		c.ProvinceID,c.ProvinceName,c.CityName,c.PostalCode,c.Address,
		c.ColdType,c.Priority,c.DeliveryPayment,c.LargeVolume,
		c.NotDispatch,c.ServiceCode,c.ServiceTypeName
Union
Select DispatchID=ltrim(str(e.CarrierID))+'-'+ltrim(str(a.ShipID)),
	a.ShipID,ShipDate=a.UpdDate,
	e.CarrierID,e.CarrierName,CarrierZoneName=isnull(g.Name,''),
	e.ShipTypeID,e.PackID,e.UpdDate,
	e.LogAgentID,e.LogAgentName,e.EntityName,
	e.ProvinceID,e.ProvinceName,e.CityName,e.PostalCode,e.Address,
	e.ColdType,e.Priority,e.DeliveryPayment,e.LargeVolume,
	e.NotDispatch,e.ServiceCode,e.ServiceTypeName,
	c.ReEntry,Boxes=count(d.PackCode)
	From [log].[Shipments] a
	Left Outer Join [log].[ShipmentsBoxes] b On a.ShipID=b.ShipID
	Left Outer Join [log].[Packages] c On b.PackID=c.PackID
	Left Outer Join [log].[PreDispatchsBoxes] d On c.PackID=d.PackID
	Left Outer Join [log].[vPackages] e On d.SendID=e.PackID
	Left Outer Join [log].[PreShipments] f On e.PackID=f.PackID
	Left Outer Join [log].[CarrierZones] g On f.CarrierZoneID=g.CarrierZoneID
	Where b.ShipTypeID=9
	Group By a.ShipID,a.UpdDate,e.ShipTypeID,e.PackID,e.UpdDate,
		e.CarrierID,e.CarrierName,g.Name,c.ReEntry,
		e.LogAgentID,e.LogAgentName,e.EntityName,
		e.ProvinceID,e.ProvinceName,e.CityName,e.PostalCode,e.Address,
		e.ColdType,e.Priority,e.DeliveryPayment,e.LargeVolume,
		e.NotDispatch,e.ServiceCode,e.ServiceTypeName
GO


Create Procedure [log].[uspGetShipmentsFilesDet]
(
	@DispatchList varchar(max)
)
As
Begin

	Select a.*,Comprobantes=b.Docs
		From [log].[vShipmentsFilesDet] a
		Cross Apply [log].[ufnGetShipDocs](ShipTypeID,PackID) b
		Left Outer Join dbo.ufnSplitList(@DispatchList) z ON a.DispatchID = z.Value
		Where z.Value is not null
End	
GO
