Delete From dbo.Menu Where PadID=5
GO

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (5,01,'Facturas','AppDRO','ucDocs','cnDocsPInvoices','Invoice2','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,02,'Comprobantes Varios','AppERP','ucDocs','cnDocsPInvDes','Invoice2')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,03,'Comprobantes de Ajustes','AppERP','ucDocs','cnDocsPAdjustmentsAcc','Document')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,04,'Proveedores','AppDRO','ucCrud','cnCrudSuppliers','BusinessMan3')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,05,'Cuentas Corriente','AppERP','ucReps','cnRepsPAccounts','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,06,'Pagos','AppERP','ucDocs','cnDocsPPayments','Payment2')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,07,'Tipos de Compras','AppERP','ucCrud','cnCrudPInvTypes','Crud')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,08,'Tipos de Facturacion','AppERP','ucCrud','cnCrudPFacTypes','Crud')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,09,'Tipos de Proveedores','AppERP','ucCrud','cnCrudSupplierTypes','Crud')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,10,'Reportes de Comprobantes','AppERP','ucReps','cnRepsPInvoices','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,11,'Reportes de Pagos','AppERP','ucReps','cnRepsPPayments','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,12,'Administracion de Cuentas','AppERP','ucRegs','cnRegsPAccountManagement','Document2')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,13,'Reportes de Cuentas','AppERP','ucReps','cnRepsPAccountManagement','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,14,'Reportes de Proveedores','AppDRO','ucReps','cnRepsSuppliers','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (5,15,'Tablero de Control','AppDRO','ucCont','cnContSuppliers','Panel','')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (5,41,'Grupos de Proveedores','AppERP','ucCrud','cnCrudSupplierGroups','Crud','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (5,42,'Asignacion de Grupos','AppERP','ucRegs','cnRegsSupplierGroups','Document2','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (5,43,'Documentacion','AppERP','ucRegs','cnRegsPAdmDocTypes','Document2','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (5,49,'Panel Grupos','AppDRO','ucCrud','cnCrudAPanelGroups','Crud','Varios')
GO

Insert Into dbo.Menu
	(PadID,OrdNum,SubMenu,Header,AssemblyName,ParentControl,UserControl,Icon,Parameter)
	values (5,99,'Varios','Restricciones de Acceso','AppERP','ucRegs','cnRegsPUserAccess','KeyAccess','')
GO
