Delete From pur.Orders
Delete From pur.Receivings
Delete From pur.Invoices
GO

Delete From [pur].[InvTypes]
If @@ROWCOUNT>0
	DBCC CHECKIDENT ([pur.InvTypes], reseed, 0)
GO
Set Identity_Insert [pur].[InvTypes] On
Insert Into [pur].[InvTypes]
	(InvTypeID,Name,Active) Values (1,'PUBLICO',1)
Insert Into [pur].[InvTypes]
	(InvTypeID,Name,Active) Values (2,'PRIVADO',1)	
Insert Into [pur].[InvTypes]
	(InvTypeID,Name,Active) Values (3,'SERVICIOS',1)	
Insert Into [pur].[InvTypes]
	(InvTypeID,Name,Active) Values (4,'INSUMOS',1)		
Insert Into [pur].[InvTypes]
	(InvTypeID,Name,Active) Values (5,'INSTALACIONES',1)	
Set Identity_Insert [pur].[InvTypes] Off
GO

Delete From [pur].[FacTypes]
If @@ROWCOUNT>0
	DBCC CHECKIDENT ([pur.FacTypes], reseed, 0)
GO
Set Identity_Insert [pur].[FacTypes] On
GO
Insert Into [pur].[FacTypes]
	(FacTypeID,name,active,InvTypeID) values (1,'COMPRAS GENERAL',1,1)
Insert Into [pur].[FacTypes]
	(FacTypeID,name,active,InvTypeID) values (2,'SERVICIOS GENERAL',1,2)
Insert Into [pur].[FacTypes]
	(FacTypeID,name,active,InvTypeID) values (3,'INSTALACIONES GENERAL',1,3)
Set Identity_Insert [pur].[FacTypes] Off
GO

Delete From pur.DevOrderTypes 
If @@ROWCOUNT>0
	DBCC CHECKIDENT ([pur.DevOrderTypes], reseed, 0)
GO
Set Identity_Insert [pur].[DevOrderTypes] On
Insert Into [pur].[DevOrderTypes]
	(DOrdTypeID,Name,Active) Values (1,'ORIGINADAS POR INGRESOS',1)
Insert Into [pur].[DevOrderTypes]
	(DOrdTypeID,Name,Active) Values (2,'ORIGINADAS POR DEV.CLIENTES',1)
Insert Into [pur].[DevOrderTypes]
	(DOrdTypeID,Name,Active) Values (3,'VENCIMIENTO, ROTURAS, ETC',1)
Set Identity_Insert [pur].[DevOrderTypes] Off	
GO

Delete From pur.SupplierTypes
If @@ROWCOUNT>0
	DBCC CHECKIDENT ([pur.SupplierTypes], reseed, 0)
GO
Set Identity_Insert [pur].[SupplierTypes] On
Insert Into [pur].[SupplierTypes]
	(SuppTypeID,Name) Values (1,'LABORATORIOS')		
Insert Into [pur].[SupplierTypes]
	(SuppTypeID,Name) Values (2,'DROGUERIAS')		
Insert Into [pur].[SupplierTypes]
	(SuppTypeID,Name) Values (3,'DISTRIBUIDORAS')		
Insert Into [pur].[SupplierTypes]
	(SuppTypeID,Name) Values (4,'TRANSPORTES')		
Insert Into [pur].[SupplierTypes]
	(SuppTypeID,Name) Values (5,'SERVICIOS')			
Insert Into [pur].[SupplierTypes]
	(SuppTypeID,Name) Values (6,'INSUMOS OPERATIVOS')			
Insert Into [pur].[SupplierTypes]
	(SuppTypeID,Name) Values (7,'INSUMOS GENERALES')		
Insert Into [pur].[SupplierTypes]
	(SuppTypeID,Name) Values (99,'OPERADORES LOGISTICOS')	
Set Identity_Insert [pur].[SupplierTypes] Off		
GO
DBCC CHECKIDENT ('[pur].[SupplierTypes]', RESEED, 7);
GO
