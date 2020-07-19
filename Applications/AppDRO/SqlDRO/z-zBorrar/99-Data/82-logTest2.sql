Delete From [log].[Shipments]
Delete From [log].[ReEntries]
GO

--control duplicados
--Select PackID,COUNT(PACKID) FROM (
--	Select PackID=a.SPackID,CarrierID=case when a.CarrierID=5 then 64
--		when a.CarrierID=2 then 999 when a.CarrierID=3 then 998
--		else a.CarrierID end,
--		ServiceTypeID=isnull(c.ServiceTypeID,0),
--		ShipTypeID=case when SUBSTRING(packid,1,1)='1' then 1
--			when SUBSTRING(packid,1,1)='2' then 2
--			when SUBSTRING(packid,1,1)='3' then 3
--			when SUBSTRING(packid,1,1)='4' then 5 else 0 end,
--			Boxes=case when a.Boxes=0 then 1 else a.Boxes end,
--		EntityName,LogAgentID,LogAgentName,Address=ShipAddress,
--		CityID=ShipCityID,PostalCode=isnull(ShipPostalCode,''),AddressNote='',
--		Priority=ISNULL(Priority,3),DeliveryPayment=ConReem,NotDispatch=0,
--		ColdType=case when Cold=0 then 1 else 2 end,LargeVolumes=0,
--		Note=isnull(ShipNote,''),State=' ',ReEntry=a.ReInBox,a.UpdDate,a.UpdUser
--	From [WS02].[ERPBosch].[Logistics].[vShipPack] a
--	Left Outer Join [log].[ServiceTypes] c On CONVERT(int,SUBSTRING(packid,1,1))=c.ShipTypeID
--		and case when Cold=0 then 1 else 2 end=c.ColdType
--		and case when Cold=1 then 1 when a.Priority<3 then 1 else 0 end=c.Urgent
--	Left Outer Join [log].[Carriers] d On case when a.CarrierID=5 then 64
--		when a.CarrierID=2 then 999 when a.CarrierID=3 then 998
--		else a.CarrierID end=d.CarrierID
--	Where d.CarrierID is not null 
--		and a.SPackID not in (13544,23886,51731)) Z
--Group By PackID Having count(packid)>1

Delete From [log].[Packages]
Set Identity_Insert [log].[Packages] On
Insert Into [log].[Packages]
	(PackID,CarrierID,ServiceTypeID,ShipTypeID,Boxes,
		EntityName,LogAgentID,LogAgentName,Address,CityID,PostalCode,
		AddressNote,Priority,DeliveryPayment,NotDispatch,ColdType,
		LargeVolumes,Note,StdID,ReEntry,UpdDate,UpdUser)		
	Select PackID=a.SPackID,CarrierID=case when a.CarrierID=5 then 64
		when a.CarrierID=2 then 999 when a.CarrierID=3 then 998
		else a.CarrierID end,
		ServiceTypeID=isnull(c.ServiceTypeID,0),
		ShipTypeID=case when SUBSTRING(packid,1,1)='1' then 1
			when SUBSTRING(packid,1,1)='2' then 2
			when SUBSTRING(packid,1,1)='3' then 3
			when SUBSTRING(packid,1,1)='4' then 5 else 0 end,
			Boxes=case when a.Boxes=0 then 1 else a.Boxes end,
		EntityName,LogAgentID,LogAgentName,Address=ShipAddress,
		CityID=ShipCityID,PostalCode=isnull(ShipPostalCode,''),AddressNote='',
		Priority=ISNULL(Priority,3),DeliveryPayment=ConReem,NotDispatch=0,
		ColdType=case when Cold=0 then 1 else 2 end,LargeVolumes=0,
		Note=isnull(ShipNote,''),State=' ',ReEntry=a.ReInBox,a.UpdDate,a.UpdUser
	From [WS02].[ERPBosch].[Logistics].[vShipPack] a
	Left Outer Join [log].[ServiceTypes] c On CONVERT(int,SUBSTRING(packid,1,1))=c.ShipTypeID
		and case when Cold=0 then 1 else 2 end=c.ColdType
		and case when Cold=1 then 1 when a.Priority<3 then 1 else 0 end=c.Urgent
	Left Outer Join [log].[Carriers] d On case when a.CarrierID=5 then 64
		when a.CarrierID=2 then 999 when a.CarrierID=3 then 998
		else a.CarrierID end=d.CarrierID
	Where d.CarrierID is not null 
		and a.SPackID not in (13544,23886,51731) 
Set Identity_Insert [log].[Packages] Off
GO
Insert Into [log].[PackagesDetail]
	(PackID,SendID)
	Select a.SPackID,a.JobID
		From [WS02].[ERPBosch].[Logistics].[ShipPackagingDet] a
		Left Outer Join [log].[Packages] b On a.SPackID=b.PackID
		Where b.PackID is not null
GO

-- despachamos hasta el 01/01/2017
Insert Into log.Packages
	(CarrierID,UpdDate,ServiceTypeID,ShipTypeID,Priority,Boxes,EntityName,
		LogAgentID,LogAgentName,Address,CityID,PostalCode,AddressNote,
		DeliveryPayment,NotDispatch,ColdType,LargeVolumes)
	Select CarrierID=b.DCarrierZoneID,UpdDate=Convert(varchar(8),a.UpdDate,112),
		ServiceTypeID=1,ShipTypeID=9,Priority=2,Boxes=3,EntityName=b.Name,
		LogAgentID=b.CarrierID,LogAgentName=b.Name,
		Address=rtrim(b.AddressStreet)+b.AddressNumber,b.CityID,b.PostalCode,
		AddressNote='',a.DeliveryPayment,a.NotDispatch,a.ColdType,a.LargeVolumes
		From log.Packages a
		Left Outer Join log.Carriers b On a.CarrierID=b.CarrierID
		Where b.DCarrierZoneID<>0 and a.UpdDate<'20170101'
		Group By b.DCarrierZoneID,Convert(varchar(8),a.UpdDate,112),
			b.CarrierID,b.Name,b.AddressStreet,b.AddressNumber,
			b.CityID,b.PostalCode,a.DeliveryPayment,a.NotDispatch,
			a.ColdType,a.LargeVolumes
GO

Insert Into log.Shipments
	(CarrierID,UpdDate,DPersonID,CarrierZoneID)
	Select a.CarrierID,UpdDate=Convert(varchar(8),a.UpdDate,112),
		DPersonID=1,CarrierZoneID=case when d.CarrierZoneID 
			is not null then d.CarrierZoneID when e.CarrierZoneID 
			is not null then e.CarrierZoneID else 0 end
		From log.Packages a
		Left Outer Join log.Carriers b On a.CarrierID=b.CarrierID
		Left Outer Join [gen].[Cities] c On a.CityID=c.CityID
		Left Outer Join [log].[vCarrierZonesDetail] d On a.CarrierID=d.CarrierID
			and ((case when a.ShipTypeID=1 or a.ShipTypeID=4 then 'C'
					when a.ShipTypeID=2 or a.ShipTypeID=3 then 'P'
					when a.ShipTypeID=9 then 'T' else ' ' end=d.LogType
				and a.LogAgentID=d.LogAgentID 
				and a.CityID=d.CityID and c.ProvinceID=d.ProvinceID) or 
				(a.CityID=d.CityID and d.CityID<>0 and d.LogAgentID=0) or
				(c.ProvinceID=d.ProvinceID and d.ProvinceID<>' ' 
					and d.CityID=0 and d.LogAgentID=0))
		Left Outer Join [log].[CarrierZones] e On a.CarrierID=e.CarrierID
			and e.ZonDefault=1 		
		Where b.DCarrierZoneID=0 and a.UpdDate<'20170101'
		Group By a.CarrierID,Convert(varchar(8),a.UpdDate,112),
			d.CarrierZoneID,e.CarrierZoneID
GO

Insert Into log.ShipmentsBoxes
	(ShipID,PackCode)
	Select z.ShipID,PackCode=str(a.ShipTypeID,1)+
		Right('000000000'+Convert(varchar(9),a.PackID),9)+
		Right('000'+Convert(varchar(3),y.BoxNum),3)
		From log.Packages a
		Left Outer Join log.Carriers b On a.CarrierID=b.CarrierID
		Left Outer Join [gen].[Cities] c On a.CityID=c.CityID
		Left Outer Join [log].[vCarrierZonesDetail] d On a.CarrierID=d.CarrierID
			and ((case when a.ShipTypeID=1 or a.ShipTypeID=4 then 'C'
					when a.ShipTypeID=2 or a.ShipTypeID=3 then 'P'
					when a.ShipTypeID=9 then 'T' else ' ' end=d.LogType
				and a.LogAgentID=d.LogAgentID 
				and a.CityID=d.CityID and c.ProvinceID=d.ProvinceID) or 
				(a.CityID=d.CityID and d.CityID<>0 and d.LogAgentID=0) or
				(c.ProvinceID=d.ProvinceID and d.ProvinceID<>' ' 
					and d.CityID=0 and d.LogAgentID=0))
		Left Outer Join [log].[CarrierZones] e On a.CarrierID=e.CarrierID
			and e.ZonDefault=1 
		Left Outer Join log.PackagesBoxes y On a.PackID=y.PackID
		Left Outer Join log.Shipments z On a.CarrierID=z.CarrierID
			and Convert(varchar(8),a.UpdDate,112)=z.UpdDate
			and z.CarrierZoneID=case when d.CarrierZoneID 
			is not null then d.CarrierZoneID when e.CarrierZoneID 
			is not null then e.CarrierZoneID else 0 end
		Where b.DCarrierZoneID=0 and a.UpdDate<'20170101'
		Order By z.ShipID,a.PackID
GO

Select count(a.packid),sum(a.boxes)
		From log.Packages a
		Left Outer Join log.Carriers b On a.CarrierID=b.CarrierID
		Where b.DCarrierZoneID<>0 and a.UpdDate<'20170101'

Select count(a.packid),sum(a.boxes)
	From log.Packages a
	Left Outer Join log.Carriers b On a.CarrierID=b.CarrierID
	Where b.DCarrierZoneID=0 and a.UpdDate<'20170101'
select * from log.shipments 
select * from log.ShipmentsBoxes
select * from log.Packages where packid=19045
select * from log.ShipmentsBoxes where packid=19045 order by PackCode
GO
