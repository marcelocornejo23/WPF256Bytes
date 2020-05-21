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
