Delete From dbo.Menu Where PadID=4
GO

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (4,01,'Facturacion de Productos','AppDRO','ucDocs','cnDocsSInvProds','Document','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (4,02,'Debitos Cheques Rechazados','AppERP','ucDocs','cnDocsSInvCheck','Document','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,03,'Comprobantes Varios','AppERP','ucDocs','cnDocsSInvDes','Invoice1')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,04,'Impresion de Comprobantes','AppDRO','ucReps','cnRepsSInvDocs','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,05,'Comprobantes de Ajuste','AppERP','ucDocs','cnDocsSAdjustmentsAcc','Document')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,06,'Reportes de Comprobantes','AppERP','ucReps','cnRepsSInvoices','Report')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,07,'Clientes','AppDRO','ucCrud','cnCrudCustomers','BusinessMan2')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,08,'Cuentas Corrientes','AppERP','ucReps','cnRepsSAccounts','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,09,'Cobranzas','AppERP','ucDocs','cnDocsSPayments','Payment2')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,10,'Reportes de Cobranzas','AppERP','ucReps','cnRepsSPayments','Report')



Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,15,'Reportes de Clientes','AppDRO','ucReps','cnRepsCustomers','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (4,16,'Tablero de Control','AppDRO','ucCont','cnContCustomers','Panel','')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (4,21,'Representantes Comerciales','AppDRO','ucRegs','cnRegsSalesPersons','Menu','Vendedores')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (4,22,'Agentes de Venta','AppDRO','ucRegs','cnRegsSalesManagers','Menu','Vendedores')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (4,23,'Agentes de Cuenta','AppDRO','ucRegs','cnRegsAccountsManagers','Menu','Vendedores')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (4,24,'Agentes de Negocios','AppDRO','ucCrud','cnCrudBusinessAgents','Crud','Vendedores')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (4,25,'Tipos de Agentes','AppDRO','ucCrud','cnCrudBusinessAgentTypes','Crud','Vendedores')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (4,26,'Reportes de Comisiones','AppERP','ucReps','cnRepsVAccounts','Report','Vendedores')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (4,27,'Pagos de Comisiones','AppERP','ucDocs','cnDocsVPayments','Payment2','Vendedores')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (4,28,'Reportes de Pagos','AppERP','ucReps','cnRepsVPayments','Report','Vendedores')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (4,11,'Administracion de Cuentas','AppERP','ucRegs','cnRegsSAccountManagement','Document2','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,12,'Reportes de Cuentas','AppERP','ucReps','cnRepsSAccountManagement','Report','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (4,13,'Tipos de Ventas','AppERP','ucCrud','cnCrudSInvTypes','Crud','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Ico,SubMenun)
	Values (4,14,'Tipos de Facturacion','AppDRO','ucCrud','cnCrudSFacTypes','Crud','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (4,41,'Tipos de Clientes','AppERP','ucCrud','cnCrudCustomerTypes','Crud','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (4,42,'Grupos de Clientes','AppERP','ucCrud','cnCrudCustomerGroups','Crud','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (4,43,'Asignacion de Grupos','AppERP','ucRegs','cnRegsCustomerGroups','Document2','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (4,44,'Tipos de Documentos','AppERP','ucCrud','cnCrudDocTypes','Crud','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (4,45,'Documentacion','AppERP','ucRegs','cnRegsSAdmDocTypes','Document2','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (4,47,'Panel Grupos','AppDRO','ucCrud','cnCrudDPanelGroups','Crud','Varios')
GO

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (4,31,'NC por Facturas Anuladas','AppDRO','ucRegs','cnRegsNCFactAnul','Document2','Facturacion Electronica')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (4,32,'NC por Facturas Duplicadas','AppDRO','ucRegs','cnRegsNCFactDupl','Document2','Facturacion Electronica')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (4,32,'Conciliacion Sistema Clipper','AppDRO','ucRegs','cnRegsSisClipper','Document2','Facturacion Electronica')
GO

Insert Into dbo.Menu
	(PadID,OrdNum,SubMenu,Header,AssemblyName,ParentControl,UserControl,Icon,Parameter)
	values (4,99,'Varios','Restricciones de Acceso','AppERP','ucRegs','cnRegsSUserAccess','KeyAccess','')
GO