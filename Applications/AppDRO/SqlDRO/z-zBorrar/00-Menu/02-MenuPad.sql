Delete From dbo.AssemblyMenu
If @@ROWCOUNT>0
	DBCC CHECKIDENT ('[AssemblyMenu]', RESEED, 0)
Set Identity_Insert dbo.AssemblyMenu On
Insert Into dbo.AssemblyMenu	
	(assemblyid,name)
	Values (1,'AppWPF')
Insert Into dbo.AssemblyMenu	
	(assemblyid,name)
	Values (2,'AppERP')
Insert Into dbo.AssemblyMenu	
	(assemblyid,name)
	Values (3,'AppDRO')
Set Identity_Insert dbo.AssemblyMenu Off
GO

Delete From dbo.PadMenu
If @@ROWCOUNT>0
	DBCC CHECKIDENT ('[PadMenu]', RESEED, 0)
Set Identity_Insert dbo.PadMenu On
--Insert Into dbo.PadMenu	
--	(padid,name,icon,OrdNum)
--	Values (10,'Direccion','BarGraphic',01)
--Insert Into dbo.PadMenu	
--	(padid,name,icon,OrdNum)
--	Values (11,'Gerencia Operativa','Sergeant',02)
Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (34,'Calidad','Certificate',90)


Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (14,'Compras','Cart1',11)
Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (13,'Ventas','Invoice3',12)
--Insert Into dbo.PadMenu	
--	(padid,name,icon,OrdNum)
--	Values (12,'Produccion','Industry',13)

Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (33,'Logistica','TransportVan',21)
Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (4,'Deudores','BusinessMan1',22)
Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (5,'Acreedores','BusinessMan3',23)


Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (22,'Administracion','Student',31)
Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (6,'Contabilidad','Accounting1',32)
Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (7,'Finanzas','Finance1',33)

Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (31,'Productos','Medicine',41)
Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (32,'Stock','StockIndex',42)
Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (35,'Trazabilidad','QRCode',43)

Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (8,'Calidad','Certificate',90)
Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (9,'Estadisticas','Statistics',89)

Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (3,'General','Pinned1',91)
Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (1,'Utilidades','Gear',92)
Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (2,'Sistema','Windows',93)
Set Identity_Insert dbo.PadMenu Off
GO

Delete From dbo.Permissions
Delete From dbo.MenuUsers
Delete From dbo.Menu Where PadID>2
--Update dbo.Menu Set SubMenu='' 
--	From dbo.Menu Where SubMenu='Impresoras'
GO
DBCC CHECKIDENT ('[dbo].[Menu]', RESEED, 24)
GO
