Delete From [snt].[AgentTypes]
If @@ROWCOUNT>0
	DBCC CHECKIDENT ('[snt].[AgentTypes]', RESEED, 0);
Set Identity_Insert [snt].[AgentTypes] On
Insert Into [snt].[AgentTypes]
	(ATypeID,Name) 
	Select AgentID,Name 
		From [WS02].[MTSBosch].[Trace].[Agents]
Set Identity_Insert [snt].[AgentTypes] Off
GO	

Delete From [snt].[IncludeTypes]
If @@ROWCOUNT>0
	DBCC CHECKIDENT ('[snt].[IncludeTypes]', RESEED, 0);
Insert Into [snt].[IncludeTypes]
	(Name) values ('TODAS LAS PRESENTACIONES')
Insert Into [snt].[IncludeTypes]
	(Name) values ('ALGUNAS PRESENTACIONES')	
GO

Delete From [snt].[ErrorTypes]
Insert Into [snt].[ErrorTypes]
	(ErrorID,Name) Select ErrorID,Description 
		From [WS02].[MTSBosch].[Trace].[ErrorTypes] where ErrorID<>100
GO

Delete From [snt].[EventTypes]
Insert Into [snt].[EventTypes]
	(EventTypeID,Name) Select EventCode,name
		From [WS02].[MTSBosch].[Trace].[EventLogs]
Update snt.EventTypes Set DocType='VENTAS'
	From snt.EventTypes Where EventTypeID in (1)
Update snt.EventTypes Set DocType='INGRESOS'
	From snt.EventTypes Where EventTypeID in (2,25)
Update snt.EventTypes Set DocType='DEV.PROVEEDOR'
	From snt.EventTypes Where EventTypeID in (5,18,20)
Update snt.EventTypes Set DocType='DEV.CLIENTE'
	From snt.EventTypes Where EventTypeID in (6,19,21)
Update snt.EventTypes Set DocType='DESTRUCCION'
	From snt.EventTypes Where EventTypeID in (7,22,23)
Update snt.EventTypes Set DocType='PERDIDAS'
	From snt.EventTypes Where EventTypeID in (9)
Update snt.EventTypes Set DocType='VARIOS'
	From snt.EventTypes Where EventTypeID in (24)
GO

Delete From snt.EventGroups
Insert Into snt.EventGroups
	(eventgroupid,name,transtypeid) values (1,'INGRESOS',2)
Insert Into snt.EventGroups
	(eventgroupid,name,transtypeid) values (2,'DESPACHOS',3)
Insert Into snt.EventGroups
	(eventgroupid,name,transtypeid) values (3,'RECEPCION DEVOLUCIONES',3)
Insert Into snt.EventGroups
	(eventgroupid,name,transtypeid) values (4,'PERDIDAS',1)
Insert Into snt.EventGroups
	(eventgroupid,name,transtypeid) values (5,'DESPACHO VENTAS',3)
Insert Into snt.EventGroups
	(eventgroupid,name,transtypeid) values (6,'DESPACHO DEVOLUCIONES',3)
Insert Into snt.EventGroups
	(eventgroupid,name,transtypeid) values (7,'DESPACHO DESTRUCCIONES',1)
Insert Into snt.EventGroups
	(eventgroupid,name,transtypeid) values (8,'VARIOS',1)
Delete From snt.EventGroupTypes
Insert Into snt.EventGroupTypes
	(EventGroupID,EventTypeID) Values (1,2)
Insert Into snt.EventGroupTypes
	(EventGroupID,EventTypeID) Values (1,25)
Insert Into snt.EventGroupTypes
	(EventGroupID,EventTypeID) Values (2,1)
Insert Into snt.EventGroupTypes
	(EventGroupID,EventTypeID) Values (2,22)
Insert Into snt.EventGroupTypes
	(EventGroupID,EventTypeID) Values (2,23)
Insert Into snt.EventGroupTypes
	(EventGroupID,EventTypeID) Values (2,5)
Insert Into snt.EventGroupTypes
	(EventGroupID,EventTypeID) Values (2,7)
Insert Into snt.EventGroupTypes
	(EventGroupID,EventTypeID) Values (2,18)
Insert Into snt.EventGroupTypes
	(EventGroupID,EventTypeID) Values (2,20)
Insert Into snt.EventGroupTypes
	(EventGroupID,EventTypeID) Values (3,21)
Insert Into snt.EventGroupTypes
	(EventGroupID,EventTypeID) Values (3,19)
Insert Into snt.EventGroupTypes
	(EventGroupID,EventTypeID) Values (3,6)
Insert Into snt.EventGroupTypes
	(EventGroupID,EventTypeID) Values (4,9)
Insert Into snt.EventGroupTypes
	(EventGroupID,EventTypeID) Values (8,24)
Insert Into snt.EventGroupTypes
	(EventGroupID,EventTypeID) Values (5,1)
Insert Into snt.EventGroupTypes
	(EventGroupID,EventTypeID) Values (6,5)
Insert Into snt.EventGroupTypes
	(EventGroupID,EventTypeID) Values (6,18)
Insert Into snt.EventGroupTypes
	(EventGroupID,EventTypeID) Values (6,20)
Insert Into snt.EventGroupTypes
	(EventGroupID,EventTypeID) Values (7,7)
Insert Into snt.EventGroupTypes
	(EventGroupID,EventTypeID) Values (7,22)
Insert Into snt.EventGroupTypes
	(EventGroupID,EventTypeID) Values (7,23)
GO

Delete From [snt].[Events]
Insert Into [snt].[Events]
	(EventID,EventTypeID,ATypeNID,ATypeSID,ATypeTID) 
		Select EventID,EventCode,AgentNID,AgentSID,AgentTID 
			From [WS02].[MTSBosch].[Trace].[Events]
GO

Delete From [snt].[EventsDoc]
Insert Into [snt].[EventsDoc]
	(EventTypeID,Doc,SNTInf) Select EventCode,Doc,InfAnmat 
		From [WS02].[MTSBosch].[Trace].[EventsDoc]
GO
