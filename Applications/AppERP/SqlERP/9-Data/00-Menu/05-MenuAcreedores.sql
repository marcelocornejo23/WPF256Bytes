Delete From dbo.Menu Where PadID=5
GO

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,1,'Registro de Comprobantes','AppERP','ucDocs','cnDocsPInvDes','Invoice2')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,2,'Registro de Comp. de Ajustes','AppERP','ucDocs','cnDocsPAdjustmentsAcc','Document')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,3,'Reportes de Comprobantes','AppERP','ucReps','cnRepsPInvoices','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,4,'Proveedores','AppERP','ucCrud','cnCrudSuppliers','BusinessMan3')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,5,'Reportes de Ctas Corriente','AppERP','ucReps','cnRepsPAccounts','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,6,'Registro de Pagos','AppERP','ucDocs','cnDocsPPayments','Payment2')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,7,'Reportes de Pagos','AppERP','ucReps','cnRepsPPayments','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,8,'Administracion de Cuentas','AppERP','ucRegs','cnRegsPAccountManagement','Document2')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,9,'Tipos de Compras','AppERP','ucCrud','cnCrudPInvTypes','Crud')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,10,'Tipos de Facturacion','AppERP','ucCrud','cnCrudPFacTypes','Crud')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,11,'Tipos de Proveedores','AppERP','ucCrud','cnCrudSupplierTypes','Crud')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,12,'Grupos de Proveedores','AppERP','ucCrud','cnCrudSupplierGroups','Crud')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,13,'Asignacion de Grupos','AppERP','ucRegs','cnRegsSupplierGroups','Document2')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,14,'Documentacion','AppERP','ucRegs','cnRegsPAdmDocTypes','Document2')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,15,'Asignacion de Proveedores','AppERP','ucProc','cnProcUserSuppliers','Gear')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (5,16,'Reportes de Proveedores','AppERP','ucReps','cnRepsSuppliers','Report')
GO

Insert Into dbo.Menu
	(PadID,OrdNum,SubMenu,Header,AssemblyName,ParentControl,UserControl,Icon,Parameter)
	values (5,99,'Varios','Restricciones de Acceso','AppERP','ucRegs','cnRegsPUserAccess','KeyAccess','')
GO