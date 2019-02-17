DBCC CHECKIDENT ('[log].[DestinationsLis]', RESEED, 0);
GO
Delete From [log].[DestinationsLis]
GO


Delete From [log].[PanelGroups]
Set Identity_Insert [log].[PanelGroups] On	
Insert Into [log].[PanelGroups]
	(PanelGroupID,Name,Active,OrdNum) values (1,'VARIOS',1,99)
Insert Into [log].[PanelGroups]
	(PanelGroupID,Name,Active,OrdNum) values (2,'REPARTO BOSCH',1,1)
Insert Into [log].[PanelGroups]
	(PanelGroupID,Name,Active,OrdNum) values (3,'CORREO ARGENTINO',1,2)	
Insert Into [log].[PanelGroups]
	(PanelGroupID,Name,Active,OrdNum) values (4,'SERVIJUR',1,3)	
Insert Into [log].[PanelGroups]
	(PanelGroupID,Name,Active,OrdNum) values (5,'LOGISTICA ROSARIO',1,4)	
Insert Into [log].[PanelGroups]
	(PanelGroupID,Name,Active,OrdNum) values (6,'TRANSPORTE SER',1,5)	
Insert Into [log].[PanelGroups]
	(PanelGroupID,Name,Active,OrdNum) values (7,'DIRECTO',1,6)	
Insert Into [log].[PanelGroups]
	(PanelGroupID,Name,Active,OrdNum) values (8,'INDIRECTO',1,7)	
Insert Into [log].[PanelGroups]
	(PanelGroupID,Name,Active,OrdNum) values (9,'CONTACTAR',1,8)	
Set Identity_Insert [log].[PanelGroups] Off	
GO

Delete From [log].[DestinationsLis]
Update [log].[CarrierZones] Set Active=0 From [log].[CarrierZones]
Delete From [log].[CarrierZones]
DBCC CHECKIDENT ('[log].[CarrierZones]', RESEED, 0);
Delete From [log].[Carriers]
Set Identity_Insert [log].[Carriers] On
Insert Into [log].[Carriers]
	(CarrierID,Name,ShortName,Active,OwnCarrier,DirDispatch,SupplierID,AddressStreet,AddressNumber,AddressFloor,
		CityID,PostalCode,Email,Phone,Fax,Contact,Schedule,Note,DeliveryHour,PickupTime,PickupRequest,
		DeliveryPayment,DMon,DTue,DWed,DThu,DFri,DSat,CDay,CBox,ShipFileEmail,ShipFileEsp,ShipFileTxt,
		ShipFileXls,ShipFilePdf,SignDispatchNotes,LargeVolumes,PanelGroupID,DCarrierID,UpdUser,UpdDate,CreUser,CreDate)
	Select CarrierID=case when CarrierID=2 then 999 when CarrierID=3 then 998 else CarrierID end,
		Name=case when CarrierID=2 then '[RETIRO EN DROGUERIA]' when CarrierID=3 then '[TRANSPORTE SIN ASIGNAR]' else name end,
		ShortName=case when Acronym in ('INDIRECTO','DIRECTO') then '' else acronym end,
		Active=case when CarrierID=3 then 0 else Active end,OwnCarrier=case when CarrierID=1 then 1 else 0 end,
		DirDispatch=case when Acronym='INDIRECTO' then 0 else 1 end,SupplierID=0,AddressStreet=Address,
		AddresNumber='',AddressFloor='',CityID,PostalCode,Email,Phone,Fax='',
		Contact=case when fax='Transporte alternativo' then '' else REPLACE(fax,'Contacto: ','') end,
		Schedule='',Note=case when Fax='Transporte alternativo' then Fax else '' end+
			case when Email='Transporte alternativo' then Email else '' end+
			REPLACE(delhour,'de Despacho','Despacho'),
		DeliveryHour=HourDel,PickupTime=HourMax,
		PickupRequest=case when PATINDEX('%contactar%',DelHour)>0 then 1 else 0 end,
		DeliveryPayment=ConReem,DMon,DTue,DWed,DThu,DFri,DSat,CDay,CBox,FileEmail,FileEsp,FileTxt,
		FileXls,FilePdf,SignDispatchNotes=case when PATINDEX('%CONFORME: SI%',Note)>0 then 1 else 0 end,
		LargeVolumes=case when PATINDEX('%VOL. GDE: SI%',Note)>0 then 1 else 0 end,
		PanelGroupID=case when PATINDEX('%contactar%',DelHour)>0 then 9 when ST1Ord=1 then 2
			when ST1Ord=2 then 4 when ST1Ord=3 then 3 when ST1Ord=4 then 5 when ST1Ord=6 then 6
			when ST1Ord=7 then 7 when ST1Ord=8 then 8 else 1 end,DCarrierID,UpdUser,UpdDate,UpdUser,UpdDate
		From [WS02].[ERPBosch].[Logistics].[Carriers]
		Where CarrierID Not In (5,58,65) and 
			(Active=1 or CarrierID In (Select SCarrierID From [WS02].[ERPBosch].[Sales].[JobOrders] Group By SCarrierID))			
Set Identity_Insert [log].[Carriers] Off	
GO


Insert Into [log].[DestinationsLis]
	(CityID,CarrierID,OrdNum,Active,DSat,CDay,CFri,CSat,DeliveryHour,UpdUser,UpdDate)
	Select CityID,SCarrierID,OrdNum=case when main=2 then 2 else 1 end,
		Active=1,DSat,CDay,CFri,CSat,HourDel,UpdUser,UpdDate
		From [WS02].[ERPBosch].[Logistics].[ShipRoutes] Where ShipRouID<>246 and SCarrierID<>3
GO

--CONTROL DE DUPLICADOS		
--Select * From ERPBosch.Logistics.ShipRoutes
--where CityID in (select CityID from ERPBosch.Logistics.ShipRoutes group by CityID having COUNT(scarrierid)>1)	
	
