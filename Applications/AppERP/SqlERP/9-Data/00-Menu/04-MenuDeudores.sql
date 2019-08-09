Delete From dbo.Menu Where PadID=4
GO

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,1,'Registro de Comprobantes','AppERP','ucDocs','cnDocsSInvDes','Invoice1')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,2,'Registro de Comp. de Ajuste','AppERP','ucDocs','cnDocsSAdjustmentsAcc','Document')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,3,'Reportes de Comprobantes','AppERP','ucReps','cnRepsSInvoices','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,4,'Clientes','AppERP','ucCrud','cnCrudCustomers','BusinessMan2')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,5,'Reportes de Ctas Corriente','AppERP','ucReps','cnRepsSAccounts','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,6,'Registro de Cobranzas','AppERP','ucDocs','cnDocsSPayments','Payment2')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,7,'Reportes de Cobranzas','AppERP','ucReps','cnRepsSPayments','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,8,'Administracion de Cuentas','AppERP','ucRegs','cnRegsSAccountManagement','Document2')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,9,'Tipos de Ventas','AppERP','ucCrud','cnCrudSInvTypes','Crud')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,10,'Tipos de Facturacion','AppERP','ucCrud','cnCrudSFacTypes','Crud')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,11,'Tipos de Documentos','AppERP','ucCrud','cnCrudDocTypes','Crud')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,12,'Tipos de Clientes','AppERP','ucCrud','cnCrudCustomerTypes','Crud')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,13,'Grupos de Clientes','AppERP','ucCrud','cnCrudCustomerGroups','Crud')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,14,'Asignacion de Grupos','AppERP','ucRegs','cnRegsCustomerGroups','Document2')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,15,'Documentacion','AppERP','ucRegs','cnRegsSAdmDocTypes','Document2')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,16,'Reportes de Clientes','AppERP','ucReps','cnRepsCustomers','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,17,'Impresion de Comprobantes','AppERP','ucReps','cnRepsSInvDocs','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,18,'Nota de Debito Cheques','AppERP','ucDocs','cnDocsSInvCheck','Invoice1')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (4,19,'Asignacion de Clientes','AppERP','ucProc','cnProcUserCustomers','Gear')

Insert Into dbo.Menu
	(PadID,OrdNum,SubMenu,Header,AssemblyName,ParentControl,UserControl,Icon,Parameter)
	values (4,99,'Varios','Restricciones de Acceso','AppERP','ucRegs','cnRegsSUserAccess','KeyAccess','')
GO
