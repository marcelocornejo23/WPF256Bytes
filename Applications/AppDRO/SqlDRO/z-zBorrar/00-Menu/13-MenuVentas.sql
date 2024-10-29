Delete From dbo.Menu Where PadID=13 
GO

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,01,'Licitaciones','AppDRO','ucDocs','cnDocsSTenders','Document','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,02,'Presupuestos','AppDRO','ucDocs','cnDocsSBudGets','Document','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,03,'Pedidos','AppDRO','ucDocs','cnDocsSOrders','Document','')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,04,'Remitos','AppDRO','ucDocs','cnDocsSDispatchNotes','Document','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,05,'Facturas','AppDRO','ucDocs','cnDocsSInvoices','Document','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,06,'Comprobantes Varios','AppERP','ucDocs','cnDocsSInvDes','Invoice1','')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,08,'Listas de Precios','AppDRO','ucRegs','cnRegsSPriceList','Gear','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,09,'Ordenes de Trabajo','AppDRO','ucReps','cnRepsSWorkOrders','Report','')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,10,'Preparado de Pedidos','AppDRO','ucRegs','cnRegsSPreWorkOrders','Gear','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,11,'Facturacion de Pedidos','AppDRO','ucRegs','cnRegsSInvoices','Gear','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,12,'Facturacion de Remitos','AppDRO','ucRegs','cnRegsSDispatchNotes','Gear','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (13,13,'Impresion de Comprobantes','AppDRO','ucReps','cnRepsSInvDocs','Report')


Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,21,'Pedidos de Devolucion','AppDRO','ucDocs','cnDocsSDevOrds','Document','Devoluciones')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,22,'Ingreso de Devoluciones','AppDRO','ucDocs','cnDocsSDevCont','Document','Devoluciones')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu,Parameter)
	Values (13,23,'Transmision SNT Dev. Ventas','AppDRO','ucRegs','cnRegsTransacInf','Antena','Devoluciones','Recp Devoluciones')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,24,'Control Devoluciones','AppDRO','ucDocs','cnDocsSDevCont','Document','Devoluciones')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,25,'Creditos por Devolucion','AppDRO','ucDocs','cnDocsSDevCred','Document','Devoluciones')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,26,'Despacho de Rechazos','AppDRO','ucDocs','cnRegsSDevRejected','Document','Devoluciones')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,27,'Rechazos de Devoluciones','AppDRO','ucDocs','cnDocsSDevRejected','Document','Devoluciones')


Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,71,'Reportes de Licitaciones','AppDRO','ucReps','cnRepsSTenders','Report','Reportes')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,72,'Reportes de Presupuestos','AppDRO','ucReps','cnRepsSBudGets','Report','Reportes')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,73,'Reportes de Pedidos','AppDRO','ucReps','cnRepsSOrders','Report','Reportes')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,74,'Reportes de Remitos','AppDRO','ucReps','cnRepsSRemits','Report','Reportes')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,75,'Reportes de Facturas','AppDRO','ucReps','cnRepsSInvoices','Report','Reportes')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,76,'Reportes de Listas de Precios','AppDRO','ucReps','cnRepsSPriceList','Report','Reportes')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,77,'Reportes de Ofertas Especiales','AppDRO','ucReps','cnRepsSPriceList','Report','Reportes')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,79,'Tablero de Control','AppDRO','ucCont','cnContSales','Panel','Reportes')


Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,91,'Tipos de Facturacion','AppDRO','ucCrud','cnCrudSFacTypes','Crud','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,92,'Tipos de Licitaciones','AppDRO','ucCrud','cnCrudTenderTypes','Crud','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,93,'Tipos de Listas de Precios','AppDRO','ucCrud','cnCrudSPriceList','Crud','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,94,'Tipos de Devoluciones','AppDRO','ucCrud','cnCrudSDevOrderTypes','Crud','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,95,'Ofertas Especiales','AppDRO','ucRegs','cnRegsSPriceOffers','Gear','Varios')
GO

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,95,'Generacion de Archivos','AppDRO','ucProm','cnProcSPricesFiles','FileUpLoad','Precios')
GO

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (13,95,'Condiciones de Clientes','AppDRO','ucRegs','cnRegsSCustomersCond','Gear','Precios')
GO