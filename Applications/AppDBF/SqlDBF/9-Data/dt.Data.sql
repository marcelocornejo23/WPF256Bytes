Select * From [256SRV].[srv].[Services]

Set Identity_Insert [256SRV].[srv].[Services] ON
Insert Into [256SRV].[srv].[Services]
	(ServiceID,Name,Prioridad,Note,CreUser) 
	Values (3,'ACTUALIZACION CLIPPER',1,'EJECUTAR DIARAMENTE A LAS 03HS','MARCELO.CORNEJO')
Set Identity_Insert [256SRV].[srv].[Services] Off
GO

Insert Into [srv].[Notifications]
	(ServiceID,Email,NotifyOK,NotifyErr,NotifyLog)
	Values (3,'marcelo.cornejo@256bytes.com.ar',1,1,1)
GO


select * from srv.Notifications
insert into srv.Services (Name,Prioridad,Note,LogProcOK,Testing,InProcess,Automatic,CreUser)
values ('ACTUALIZACION CLIPPER/LIC',1,'SrvLIC',1,0,0,0,'MARCELO.CORNEJO')
insert into srv.Notifications (ServiceID,Email,NotifyOK,NotifyErr,NotifyLog)
values (7,'marcelo.cornejo@256bytes.com.ar',1,1,1)