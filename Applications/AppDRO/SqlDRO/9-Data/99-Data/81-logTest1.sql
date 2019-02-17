Delete From [log].[CarrierZones] Where ZonDefault=0
Insert Into [log].[CarrierZones]
	(name,carrierid,zondefault,active,pickuptime)
	values ('CENTRO',1,0,1,'19:00')
Insert Into [log].[CarrierZones]
	(name,carrierid,zondefault,active,pickuptime)
	values ('NORTE',1,0,1,'15:00')
Insert Into [log].[CarrierZones]
	(name,carrierid,zondefault,active,pickuptime)
	values ('SUR',1,0,1,'19:00')
Insert Into [log].[CarrierZones]
	(name,carrierid,zondefault,active,pickuptime)
	values ('CORDOBA',29,0,1,'19:00')
GO

Declare @ID int=(Select Top 1 CarrierZoneID From log.CarrierZones Where ZonDefault=0 Order By CarrierZoneID)
Delete From [log].[CarrierZonesDetail]
Insert Into [log].[CarrierZonesDetail]
	(CarrierZoneID,ProvinceID,CityID,LogType,LogAgentID)
	Values (@ID,'SF',11468,'C',111)
Insert Into [log].[CarrierZonesDetail]
	(CarrierZoneID,ProvinceID,CityID,LogType,LogAgentID)
	Values (@ID,'SF',11468,'C',11)	
Insert Into [log].[CarrierZonesDetail]
	(CarrierZoneID,ProvinceID,CityID,LogType,LogAgentID)
	Values (@ID+1,'SF',11468,'C',5)	
Insert Into [log].[CarrierZonesDetail]
	(CarrierZoneID,ProvinceID,CityID,LogType,LogAgentID)
	Values (@ID+3,'CO',0,'',0)	
GO

Delete From [log].[DestinationsLis] Where OrdNum>2
Insert Into [log].[DestinationsLis]
	(CityID,CarrierID,OrdNum,Active,DSat,CDay,CFri,CSat,DeliveryHour,UpdUser,UpdDate)
	Select a.CityID,CarrierID=41,OrdNum=3,a.Active,a.DSat,a.CDay,a.CFri,a.CSat,a.DeliveryHour,a.UpdUser,a.UpdDate
		From [log].[DestinationsLis] a
		Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
		Left Outer Join [log].[DestinationsLis] c On a.CityID=c.CityID and c.CarrierID=41
		Where a.CarrierID=29 and b.ProvinceID In ('SF','ER','CR') and c.CarrierID is null
	Union
	Select a.CityID,CarrierID=36,OrdNum=4,a.Active,a.DSat,a.CDay,a.CFri,a.CSat,a.DeliveryHour,a.UpdUser,a.UpdDate
		From [log].[DestinationsLis] a
		Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
		Left Outer Join [log].[DestinationsLis] c On a.CityID=c.CityID and c.CarrierID=36
		Where a.CarrierID=29 and b.ProvinceID='CR' and c.CarrierID is null
	Union
	Select a.CityID,CarrierID=29,OrdNum=3,a.Active,a.DSat,a.CDay,a.CFri,a.CSat,a.DeliveryHour,a.UpdUser,a.UpdDate
		From [log].[DestinationsLis] a
		Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
		Left Outer Join [log].[DestinationsLis] c On a.CityID=c.CityID and c.CarrierID=29
		Where b.ProvinceID='ER' and c.CarrierID is null
	Union
	Select a.CityID,CarrierID=41,OrdNum=3,a.Active,a.DSat,a.CDay,a.CFri,a.CSat,a.DeliveryHour,a.UpdUser,a.UpdDate
		From [log].[DestinationsLis] a
		Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
		Left Outer Join [log].[DestinationsLis] c On a.CityID=c.CityID and c.CarrierID=41
		Where b.ProvinceID='SF' and a.CityID<11000 and c.CarrierID is null	
GO

--Select ProvinceID,ProvinceName,CityID,CityName,OrdExc,OrdNum,
--	CarrierID,CarrierName,CarrierZoneID,CarrierZoneName
--	From log.vDestinationsReg
--	Where ProvinceID='SF'
--	-- In ('SF','ER','CR')
--	Order By ProvinceID,CityID,OrdExc Desc,OrdNum

--Delete From log.DestinationsExc	
--Insert Into log.DestinationsExc
--	(CarrierID,ProvinceID,CarrierID,CityID,Active,InvTypeID,LogType,LogAgentID,Priority,ColdType)
--	Values (41,'CR',0,0,1,0,'',0,0,1)
--Insert Into log.DestinationsExc
--	(CarrierID,ProvinceID,CarrierID,CityID,Active,InvTypeID,LogType,LogAgentID,Priority,ColdType)
--	Values (36,'CR',0,4906,1,0,'',0,0,1)	
--Insert Into log.DestinationsExc
--	(CarrierID,ProvinceID,CarrierID,CityID,Active,InvTypeID,LogType,LogAgentID,Priority,ColdType)
--	Values (41,'SF',29,0,1,0,'',0,0,1)	
--GO

Update [log].[Carriers] 
	Set DCarrierID=case when CarrierID in (6,7,11,12,15,16) then 29 else 0 end,
		CityID=case when CityID=0 then 11468 else CityID end
	From [log].[Carriers] 
Update [log].[Carriers] 
	Set ShipFileEmail='marcelo.cornejo@drogueriabosch.com.ar',ShipFileEsp=0,
		ShipFileTxt=case when CarrierID=15 then 1 else 0 end,
		ShipFileXls=case when CarrierID<>16 OR CarrierID=1 then 1 else 0 end,
		ShipFilePdf=case when CarrierID<>36 then 1 else 0 end
	From [log].[Carriers] Where CarrierID In (1,15,16,36)
GO

Delete From [log].[CarrierZones] Where CarrierID=29 and ZonDefault=0
Insert Into [log].[CarrierZones]
	(CarrierID,Name,Active,ZonDefault,PickupTime) 
	Select a.DCarrierID,a.Name,1,0,b.PickupTime
		From [log].[Carriers] a
		Left Outer Join [log].[Carriers] b On a.DCarrierID=b.CarrierID
		Where a.CarrierID in (6,7)
Insert Into [log].[CarrierZones]
	(CarrierID,Name,Active,ZonDefault,PickupTime) 
		Values (29,'BUENOS AIRES',1,0,'18:00')
Insert Into [log].[CarrierZonesDetail]
	(CarrierZoneID,ProvinceID,CityID,LogType,LogAgentID)
	Select b.CarrierZoneID,a.ProvinceID,a.CityID,'T',a.CarrierID
		From [log].[vCarriers] a
		Left Outer Join [log].[CarrierZones] b On a.DCarrierID=b.CarrierID
			and rtrim(a.Name)=rtrim(b.Name)
		Where a.CarrierID in (6,7)
Insert Into [log].[CarrierZonesDetail]
	(CarrierZoneID,ProvinceID,CityID,LogType,LogAgentID)
	Select CarrierZoneID,'BA',0,'',0
		From [log].[CarrierZones]
		Where CarrierID=29 and rtrim(Name)='BUENOS AIRES'
GO

Set Identity_Insert [log].[DeliveryPerson] On
Insert Into [log].[DeliveryPerson]
	(DPersonID,Name,Active,UpdUser,UpdDate)
	Select DelEmplID,Name,Active,UpdUser,UpdDate
		From [WS02].[ERPBosch].[Logistics].[DeliveryEmplo]
Set Identity_Insert [log].[DeliveryPerson] Off
GO


Delete From [log].[Shipments]
Delete From [log].[ReEntries]
GO

Delete From [log].[Packages]
Set Identity_Insert [log].[Packages] On
Insert Into [log].[Packages]
	(PackID,CarrierID,ServiceTypeID,ShipTypeID,Boxes,
		EntityName,LogAgentID,LogAgentName,Address,CityID,PostalCode,
		AddressNote,Priority,DeliveryPayment,NotDispatch,ColdType,
		LargeVolume,Note,State,ReEntry,UpdDate,UpdUser)		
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
		ColdType=case when Cold=0 then 1 else 2 end,LargeVolume=0,
		Note=isnull(ShipNote,''),State=' ',ReEntry=a.ReInBox,a.UpdDate,a.UpdUser
	From [WS02].[ERPBosch].[Logistics].[vShipPack] a
	Left Outer Join [log].[ServiceTypes] c On CONVERT(int,SUBSTRING(packid,1,1))=c.ShipTypeID
		and case when Cold=0 then 1 else 2 end=c.ColdType
		and case when Cold=1 then 1 when a.Priority<3 then 1 else 0 end=c.Urgent
	Left Outer Join [log].[Carriers] d On case when a.CarrierID=5 then 64
		when a.CarrierID=2 then 999 when a.CarrierID=3 then 998
		else a.CarrierID end=d.CarrierID
	Where d.CarrierID is not null 
		and a.SPackID not in (13544,23886) 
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
		DeliveryPayment,NotDispatch,ColdType,LargeVolume)
	Select CarrierID=b.DCarrierID,UpdDate=Convert(varchar(8),a.UpdDate,112),
		ServiceTypeID=1,ShipTypeID=9,Priority=2,Boxes=3,EntityName=b.Name,
		LogAgentID=b.CarrierID,LogAgentName=b.Name,
		Address=rtrim(b.AddressStreet)+b.AddressNumber,b.CityID,b.PostalCode,
		AddressNote='',a.DeliveryPayment,a.NotDispatch,a.ColdType,a.LargeVolume
		From log.Packages a
		Left Outer Join log.Carriers b On a.CarrierID=b.CarrierID
		Where b.DCarrierID<>0 and a.UpdDate<'20170101'
		Group By b.DCarrierID,Convert(varchar(8),a.UpdDate,112),
			b.CarrierID,b.Name,b.AddressStreet,b.AddressNumber,
			b.CityID,b.PostalCode,a.DeliveryPayment,a.NotDispatch,
			a.ColdType,a.LargeVolume
GO

Insert Into log.PreDispatchsBoxes
	(PackID,PackCode)
	Select c.PackID,PackCode=str(a.ShipTypeID,1)+
		Right('000000000'+Convert(varchar(9),a.PackID),9)+
		Right('000'+Convert(varchar(3),d.BoxNum),3)
		From log.Packages a
		Left Outer Join log.Carriers b On a.CarrierID=b.CarrierID
		Left Outer Join log.Packages c On c.ShipTypeID=9
			and b.DCarrierID=c.CarrierID
			and a.CarrierID=c.LogAgentID 
			and Convert(varchar(8),a.UpdDate,112)=c.UpdDate
			and a.DeliveryPayment=c.DeliveryPayment
			and a.NotDispatch=c.NotDispatch
			and a.ColdType=c.ColdType and a.LargeVolume=c.LargeVolume
		Left Outer Join log.PackagesBoxes d On a.PackID=d.PackID
		Where b.DCarrierID<>0 and a.UpdDate<'20170101'
		Group By c.PackID,a.ShipTypeID,a.PackID,d.BoxNum
		Order By c.PackID,a.PackID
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
		Where b.DCarrierID=0 and a.UpdDate<'20170101'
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
		Where b.DCarrierID=0 and a.UpdDate<'20170101'
		Order By z.ShipID,a.PackID
GO

Select count(a.packid),sum(a.boxes)
		From log.Packages a
		Left Outer Join log.Carriers b On a.CarrierID=b.CarrierID
		Where b.DCarrierID<>0 and a.UpdDate<'20170101'
Select * From log.PreDispatchsBoxes

Select count(a.packid),sum(a.boxes)
	From log.Packages a
	Left Outer Join log.Carriers b On a.CarrierID=b.CarrierID
	Where b.DCarrierID=0 and a.UpdDate<'20170101'
select * from log.shipments 
select * from log.ShipmentsBoxes
select * from log.Packages where packid=19045
select * from log.ShipmentsBoxes where packid=19045 order by PackCode
GO
