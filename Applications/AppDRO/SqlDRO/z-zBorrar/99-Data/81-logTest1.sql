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


Update [log].[Carriers] 
	Set DCarrierZoneID=case when CarrierID in (6,7,11,12,15,16) then 29 else 0 end,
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
	Select a.DCarrierZoneID,a.Name,1,0,b.PickupTime
		From [log].[Carriers] a
		Left Outer Join [log].[Carriers] b On a.DCarrierZoneID=b.CarrierID
		Where a.CarrierID in (6,7)
Insert Into [log].[CarrierZones]
	(CarrierID,Name,Active,ZonDefault,PickupTime) 
		Values (29,'BUENOS AIRES',1,0,'18:00')
Insert Into [log].[CarrierZonesDetail]
	(CarrierZoneID,ProvinceID,CityID,LogType,LogAgentID)
	Select b.CarrierZoneID,a.ProvinceID,a.CityID,'T',a.CarrierID
		From [log].[vCarriers] a
		Left Outer Join [log].[CarrierZones] b On a.DCarrierZoneID=b.CarrierID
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
