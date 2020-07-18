Delete From dbo.Menu Where PadID=14 
GO

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (14,01,'Pedidos de Cotizacion','AppDRO','ucDocs','cnDocsPQuouteRequest','Dollar','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (14,02,'Ordenes de Compra','AppDRO','ucDocs','cnDocsPOrders','PurchaseOrder','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (14,03,'Registro de Ingresos','AppDRO','ucDocs','cnDocsPReceivings','FormDownLoad','')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (14,04,'Control de Ingresos','AppDRO','ucRegs','cnRegsIncomes','Gear','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (14,05,'Consulta de Control','AppDRO','ucDocs','cnDocsIncomes','NoteMemo','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (14,06,'Serializacion','AppDRO','ucRegs','cnRegsSerOrders','BarCode','')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (14,07,'Consulta de Serializacion','AppDRO','ucDocs','cnDocsSerOrders','QRCode','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu,Parameter)
	Values (14,08,'Transmision SNT Ingresos','AppDRO','ucRegs','cnRegsTransacInf','Antena','','Ingresos')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (14,09,'Remitos','AppDRO','ucDocs','cnDocsPDispatchNotes','NoteMemo','')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (14,10,'Facturas','AppDRO','ucDocs','cnDocsPInvoices','Invoice2','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (14,11,'Ordenes de Devolucion','AppDRO','ucDocs','cnDocsPDevOrders','FormUpLoad','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (14,12,'Despacho de Devoluciones','AppDRO','ucRegs','cnRegsPDevolutions','Export','')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (14,13,'Consulta de Devoluciones','AppDRO','ucDocs','cnDocsPDevolutions','Export','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu,Parameter)
	Values (14,14,'Transmision SNT Dev. Compras','AppDRO','ucRegs','cnRegsTransacInf','Antena','','Desp Devoluciones')


Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (14,20,'Costos','AppDRO','ucCrud','cnCrudCosts','Crud','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (14,21,'Reportes de Cotizaciones','AppDRO','ucReps','cnRepsPQuouteRequest','Report','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (14,22,'Reportes Ordenes de Compra','AppDRO','ucReps','cnRepsPOrders','Report','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (14,29,'Tablero de Control','AppDRO','ucCont','cnContPurchasing','Panel','Varios')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (14,41,'Listas de Precios','AppDRO','ucDocs','cnDocsPPricesList','Discount','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (14,42,'Precios Bases','AppDRO','ucRegs','cnRegsPPricesBase','Gear','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (14,43,'Listas de Laboratorios','AppDRO','ucCrud','cnCrudPPriceList','Crud','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (14,44,'Tipos de Facturacion','AppERP','ucCrud','cnCrudPFacTypes','Crud','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (14,45,'Tipos de Devoluciones','AppDRO','ucCrud','cnCrudPDevOrderTypes','Crud','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (14,46,'Panel Grupos','AppDRO','ucCrud','cnCrudPPanelGroups','Crud','Varios')
GO
