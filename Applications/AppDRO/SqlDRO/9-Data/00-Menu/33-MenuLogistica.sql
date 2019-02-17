Delete From dbo.Menu Where PadID=33
GO
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (33,01,'PreDespachos','AppDRO','ucRegs','cnRegsPreDispatchs','BoxOpen','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (33,02,'Despachos','AppDRO','ucRegs','cnRegsDispatchs','Parcel','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu,Parameter)
	Values (33,03,'Transmision SNT Despachos','AppDRO','ucRegs','cnRegsTransacInf','Antena','','Despachos')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (33,04,'Reportes de Control','AppDRO','ucReps','cnRepsShipControl','Report','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (33,05,'Archivos de Despachos','AppDRO','ucProm','cnProcShipFiles','SendMail','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (33,06,'Reingresos','AppDRO','ucRegs','cnRegsReEntries','LoadMan','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (33,07,'Registro de Envios','AppDRO','ucCrud','cnCrudPackages','Appointment','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (33,08,'Notas de Envios','AppDRO','ucRegs','cnRegsDeliveryNotes','NoteMemo','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (33,09,'Tablero de Control','AppDRO','ucCont','cnContLogistics','Panel','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (33,10,'Reportes de PreDespachos','AppDRO','ucReps','cnRepsPreDispatchs','Report','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (33,11,'Reportes de Despachos','AppDRO','ucReps','cnRepsDispatchs','Report','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (33,12,'Reportes de ReIngresos','AppDRO','ucReps','cnRepsReEntries','Report','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (33,13,'Rutas de Despacho','AppDRO','ucCrud','cnRegsDestinationsLis','Road','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (33,14,'Transportes','AppDRO','ucCrud','cnCrudCarriers','Van','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (33,15,'Repartidores','AppDRO','ucCrud','cnCrudDeliveryPerson','Driving','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (33,16,'Zonas de Reparto','AppDRO','ucCrud','cnCrudCarrierZones','Crud','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (33,17,'Registro de Zonas','AppDRO','ucRegs','cnRegsCarrierZones','Gear','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (33,18,'Franjas Horarias','AppDRO','ucCrud','cnCrudSchedules','Hour24','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (33,19,'Cola de Despacho','AppDRO','ucCrud','cnRegsShipmentsQueue','Sorting','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (33,20,'Tipos de Despachos','AppDRO','ucCrud','cnCrudShipTypes','Crud','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (33,21,'Tipos de Servicios','AppDRO','ucCrud','cnCrudServiceTypes','Crud','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (33,22,'Cajas de Embalaje','AppDRO','ucCrud','cnCrudBoxes','Box','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (33,23,'Tipos de Cajas','AppDRO','ucCrud','cnCrudBoxTypes','BoxTypes','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (33,24,'Panel Grupos','AppDRO','ucCrud','cnCrudLPanelGroups','Crud','Varios')
GO