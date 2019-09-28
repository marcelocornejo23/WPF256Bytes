Delete From dbo.AssemblyMenu Where AssemblyID>1
Delete From dbo.Menu Where PadID>2
Delete From dbo.MenuUsers
Delete From dbo.PadMenu
Delete From dbo.UserGroups Where UserGroupID>2
GO
DBCC CHECKIDENT ('[Menu]', RESEED, 24)
GO

Set Identity_Insert dbo.AssemblyMenu On
Insert Into dbo.AssemblyMenu	
	(assemblyid,name)
	Values (2,'AppERP')
Set Identity_Insert dbo.AssemblyMenu Off
GO
	
DBCC CHECKIDENT ('[PadMenu]', RESEED, 0)
GO
Set Identity_Insert dbo.PadMenu On
Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (4,'Deudores','BusinessMan1',1)
Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (5,'Acreedores','BusinessMan3',2)
Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (6,'Contabilidad','Accounting1',3)
Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (7,'Finanzas','Finance1',4)
Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (8,'Calidad','Certificate',6)
Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (9,'Estadisticas','Statistics',5)
Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (3,'General','Pinned1',7)
Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (1,'Utilidades','Gear',8)
Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (2,'Sistema','Windows',9)
Set Identity_Insert dbo.PadMenu Off
GO

Set Identity_Insert dbo.UserGroups On
Insert Into dbo.UserGroups
	(UserGroupID,Name) values (3,'DEUDORES')
Insert Into dbo.UserGroups
	(UserGroupID,Name) values (4,'ACREEDORES')
Insert Into dbo.UserGroups
	(UserGroupID,Name) values (5,'FINANZAS')		
Set Identity_Insert dbo.UserGroups Off
GO