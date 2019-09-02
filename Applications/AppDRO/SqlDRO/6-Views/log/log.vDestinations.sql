IF EXISTS(SELECT 1 from sys.views where name='vDestinationsSel' and type='v')
	DROP VIEW [log].[vDestinationsSel]
IF EXISTS(SELECT 1 from sys.views where name='vDestinationsReg' and type='v')
	DROP VIEW [log].[vDestinationsReg]
IF EXISTS(SELECT 1 from sys.views where name='vDestinationsNot' and type='v')
	DROP VIEW [log].[vDestinationsNot]
IF EXISTS(SELECT 1 from sys.views where name='vDestinationsExc' and type='v')
	DROP VIEW [log].[vDestinationsExc]
IF EXISTS(SELECT 1 from sys.views where name='vDestinationsLis' and type='v')
	DROP VIEW [log].[vDestinationsLis]
GO

Create View [log].[vDestinationsLis]
As
	Select c.ProvinceID,c.ProvCode,c.ProvinceName,a.CityID,CityName=c.name,c.PostalCode,
		LogType='',InvTypeID=0,LogAgentID=0,a.OrdNum,
		a.DestinationID,a.CarrierID,CarrierName=b.Name,
		CarrierZoneID=case 
			when d.CarrierZoneID is not null then d.CarrierZoneID
			when e.CarrierZoneID is not null then e.CarrierZoneID 
			else f.CarrierZoneID end,
		CarrierZoneName=case 
			when d.CarrierZoneName is not null then d.CarrierZoneName
			when e.CarrierZoneName is not null then e.CarrierZoneName 
			else f.CarrierZoneName end,
		b.DCarrierID,DCarrierName,
		b.DMon,b.DTue,b.DWed,b.DThu,b.DFri,a.DSat,b.CBox,
		a.CDay,a.CFri,a.CSat,a.DeliveryHour,
		b.OwnCarrier,b.DeliveryPayment,b.DirDispatch,
		PickupTime=case when d.PickupTime is null then b.PickupTime else d.PickupTime end
		From [log].[DestinationsLis] a
		Left Outer Join [log].[vCarriersDest] b On a.CarrierID=b.CarrierID
		Left Outer Join [gen].[vCities] c On a.CityID=c.CityID
		Left Outer Join [log].[vCarrierZonesDetail] d On a.CarrierID=d.CarrierID
			and c.ProvinceID=d.ProvinceID and a.CityID=d.CityID 
		Left Outer Join [log].[vCarrierZonesDetail] e On a.CarrierID=e.CarrierID
			and c.ProvinceID=e.ProvinceID 
		Left Outer Join [log].[vCarrierZonesDetail] f On a.CarrierID=f.CarrierID
			and f.ZonDefault=1				
		Where c.Active=1 and c.Enabled=1
GO

Create View [log].[vDestinationsExc]
As
Select a.CarrierID,a.Active,
	ProvinceID=case 
		when a.ProvinceID<>0 then a.ProvinceID 
		when b.CarrierID is not null then b.ProvinceID 
		when c.CarrierID is not null then c.ProvinceID 
		when d.CarrierID is not null then d.ProvinceID 
		else '' end,
	CityID=case 
		when a.CityID<>0 then a.CityID 
		when b.CarrierID is not null then b.CityID 
		when c.CarrierID is not null then c.CityID 
		when d.CarrierID is not null then d.CityID 
		else 0 end
	From [log].[DestinationsExc] a
	Left Outer Join [log].[vDestinationsLis] b On a.CarrierID=b.CarrierID
		and a.ProvinceID=b.ProvinceID and a.CityID=b.CityID
	Left Outer Join [log].[vDestinationsLis] c On a.CarrierID=c.CarrierID
		and a.ProvinceID=b.ProvinceID 	
	Left Outer Join [log].[vDestinationsLis] d On a.CarrierID=d.CarrierID
	Where a.InvTypeID=0 and a.LogType='' and a.LogAgentID=0
GO

Create View [log].[vDestinationsReg]
As
	Select c.ProvinceID,c.ProvCode,c.ProvinceName,a.CityID,CityName=c.name,c.PostalCode,
		OrdExc=case when g.CarrierID is not null then 2
			When h.CarrierID is not null then 1 else 0 end,a.OrdNum,
		a.DestinationID,a.CarrierID,CarrierName=b.Name,
		CarrierZoneID=case 
			when d.CarrierZoneID is not null then d.CarrierZoneID
			when e.CarrierZoneID is not null then e.CarrierZoneID 
			else f.CarrierZoneID end,
		CarrierZoneName=case 
			when d.CarrierZoneName is not null then d.CarrierZoneName
			when e.CarrierZoneName is not null then e.CarrierZoneName 
			else f.CarrierZoneName end,
		b.DCarrierID,b.DCarrierName,
		b.DMon,b.DTue,b.DWed,b.DThu,b.DFri,a.DSat,b.CBox,
		a.CDay,a.CFri,a.CSat,a.DeliveryHour,
		b.OwnCarrier,b.DeliveryPayment,b.DirDispatch,
		PickupTime=case when d.PickupTime is null then b.PickupTime else d.PickupTime end,
		b.PickupRequest,b.SignDispatchNotes,b.LargeVolumes
		From [log].[DestinationsLis] a
		Left Outer Join [log].[vCarriersDest] b On a.CarrierID=b.CarrierID
		Left Outer Join [gen].[vCities] c On a.CityID=c.CityID
		Left Outer Join [log].[vCarrierZonesDetail] d On a.CarrierID=d.CarrierID
			and c.ProvinceID=d.ProvinceID and a.CityID=d.CityID 
		Left Outer Join [log].[vCarrierZonesDetail] e On a.CarrierID=e.CarrierID
			and c.ProvinceID=e.ProvinceID 
		Left Outer Join [log].[vCarrierZonesDetail] f On a.CarrierID=f.CarrierID
			and f.ZonDefault=1	
		Left Outer Join [log].[vDestinationsExc] g On a.CarrierID=g.CarrierID
			and c.ProvinceID=g.ProvinceID and a.CityID=g.CityID
			and g.Active=1
		Left Outer Join [log].[DestinationsExc] h On a.CarrierID=h.CarrierID
			and c.ProvinceID=h.ProvinceID and h.CityID=0 and h.CarrierID=0
			and h.Active=1
		Where c.Active=1
GO

Create View [log].[vDestinationsNot]
As
	Select b.ProvCode,b.ProvinceName,b.CityID,b.CityName,
		b.PostalCode,OrdExc=0,OrdNum=0,
		DestinationID=0,CarrierID=0,CarrierName='',
		DCarrierID=0,DCarrierName='',CarrierZoneID=0,CarrierZoneName='',
		DMon=0,DTue=0,DWed=0,DThu=0,DFri=0,DSat=0,CBox=0,
		CDay=0,CFri=0,CSat=0,DeliveryHour=0,
		OwnCarrier=0,DeliveryPayment=0,DirDispatch=0,PickupTime=0,
		PickupRequest=0,SignDispatchNotes=0,LargeVolumes=0
		From [sal].[Orders] a
		Left Outer Join [sal].[vLogAgents] b On a.LogAgentID=b.LogAgentID
		Left Outer Join [log].[DestinationsLis] c On b.CityID=c.CityID
		Where a.StdID=' ' and c.CityID Is Null
		Group By b.CityID,b.CityName,b.ProvCode,b.ProvinceName,b.PostalCode 	
GO

