Delete From log.ShipTypes
Set Identity_Insert [log].[ShipTypes] On
Insert Into [log].[ShipTypes]
	(ShipTypeID,Name) Values (1,'ENVIOS DE PEDIDOS A CLIENTES')		
Insert Into [log].[ShipTypes]
	(ShipTypeID,Name) Values (2,'ENVIOS DE DEVOLUCIONES A PROVEEDORES')		
Insert Into [log].[ShipTypes]
	(ShipTypeID,Name) Values (3,'ENVIOS DE DESTRUCCIONES')		
Insert Into [log].[ShipTypes]
	(ShipTypeID,Name) Values (4,'ENVIOS DE DEVOLUCIONES A CLIENTES')	
Insert Into [log].[ShipTypes]
	(ShipTypeID,Name) Values (5,'ENVIOS VARIOS')	
Insert Into [log].[ShipTypes]
	(ShipTypeID,Name) Values (9,'ENVIOS A COMISIONISTAS')	
Set Identity_Insert [log].[ShipTypes] Off		
GO

Delete From log.ServiceTypes
Set Identity_Insert [log].[ServiceTypes] On
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (01,'PEDIDOS-SIN FRIO-NORMAL','PEDSFNOR',1,1,0)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (02,'PEDIDOS-CON FRIO-NORMAL','PEDCFNOR',1,2,0)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (03,'PEDIDOS-MIXTO-NORMAL','PEDMXNOR',1,3,0)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (04,'PEDIDOS-SIN FRIO-URGENTE','PEDSFURG',1,1,1)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (05,'PEDIDOS-CON FRIO-URGENTE','PEDCFURG',1,2,1)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (06,'PEDIDOS-MIXTO-URGEMTE','PEDMXURG',1,3,1)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (07,'DEVOLUCIONES-SIN FRIO-NORMAL','DEVSFNOR',2,1,0)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (08,'DEVOLUCIONES-CON FRIO-NORMAL','DEVCFNOR',2,2,0)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (09,'DEVOLUCIONES-MIXTO-NORMAL','DEVMXNOR',2,3,0)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (10,'DEVOLUCIONES-SIN FRIO-URGENTE','DEVSFURG',2,1,1)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (11,'DEVOLUCIONES-CON FRIO-URGENTE','DEVCFURG',2,2,1)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (12,'DEVOLUCIONES-MIXTO-URGEMTE','DEVMXURG',2,3,1)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (13,'DESTRUCCIONES-NORMAL','DESTRCNOR',3,1,0)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (14,'DESTRUCCIONES-URGENTE','DESTRCURG',3,1,1)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (15,'RECHAZODEV-SIN FRIO-NORMAL','RDVSFNOR',4,1,0)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (16,'RECHAZODEV-CON FRIO-NORMAL','RDVCFNOR',4,2,0)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (17,'RECHAZODEV-MIXTO-NORMAL','RDVMXNOR',4,3,0)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (18,'RECHAZODEV-SIN FRIO-URGENTE','RDVSFURG',4,1,1)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (19,'RECHAZODEV-CON FRIO-URGENTE','RDVCFURG',4,2,1)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (20,'RECHAZODEV-MIXTO-URGEMTE','RDVMXURG',4,3,1)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (21,'DOCUMENTACION-NORMAL','DOCUMTNOR',5,1,0)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (22,'DOCUMENTACION-URGENTE','DOCUMTURG',5,1,1)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (23,'ORDENRET-NORMAL','ODRSISNOR',5,1,0)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (24,'ORDENRET-URGENTE','ODRSISURG',5,1,1)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (25,'VARIOS-NORMAL','VARIOSNOR',5,1,0)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (26,'VARIOS-URGENTE','VARIOSURG',5,1,1)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (27,'COMISIONISTAS-SIN FRIO-NORMAL','COMSFNOR',9,1,0)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (28,'COMISIONISTAS-CON FRIO-NORMAL','COMCFNOR',9,2,0)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (29,'COMISIONISTAS-MIXTO-NORMAL','COMMXNOR',9,3,0)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (30,'COMISIONISTAS-SIN FRIO-URGENTE','COMSFURG',9,1,1)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (31,'COMISIONISTAS-CON FRIO-URGENTE','COMCFURG',9,2,1)
Insert Into [log].[ServiceTypes]
	(ServiceTypeID,Name,ServiceCode,ShipTypeID,ColdType,Urgent) Values (32,'COMISIONISTAS-MIXTO-URGEMTE','COMMXURG',9,3,1)
Set Identity_Insert [log].[ServiceTypes] Off	
GO

Delete From log.BoxTypes
Set Identity_Insert [log].[BoxTypes] On
Insert Into [log].[BoxTypes]
	(BoxTypeID,Name,Active) Values (1,'EMBALAJE DROGUERIA',1)		
Insert Into [log].[BoxTypes]
	(BoxTypeID,Name,Active) Values (2,'PACK LABORATORIO',1)	
Insert Into [log].[BoxTypes]
	(BoxTypeID,Name,Active) Values (3,'EMBALAJE COMUN',1)		
Set Identity_Insert [log].[BoxTypes] Off	
GO
