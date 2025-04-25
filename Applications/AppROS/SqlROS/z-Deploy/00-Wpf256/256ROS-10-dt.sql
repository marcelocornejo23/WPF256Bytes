Delete From dbo.Parameters
If @@ROWCOUNT>0
	DBCC CHECKIDENT ([dbo.Parameters], reseed, 0)
GO
Insert Into dbo.Parameters (SRVFileName,SRVFilePath) values ('','')
GO

Delete From [dbo].[AssemblyMenu]
Delete From [dbo].[PadMenu]
Delete From [dbo].[Menu]
GO

Set Identity_Insert [dbo].[AssemblyMenu] On
Insert Into [dbo].[AssemblyMenu]	
	(assemblyid,name)
	Values (1,'AppWPF')
Set Identity_Insert [dbo].[AssemblyMenu] Off
GO

Set Identity_Insert [dbo].[PadMenu] On
Insert Into [dbo].[PadMenu]	
	(padid,name,icon,OrdNum)
	Values (1,'Utilidades','Gear',1)
Insert Into [dbo].[PadMenu]	
	(padid,name,icon,OrdNum)
	Values (2,'Sistema','Windows',2)
Set Identity_Insert [dbo].[PadMenu] Off
GO

Delete From [dbo].[Menu]
DBCC CHECKIDENT ('[Menu]', RESEED, 0)
GO

Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (1,1,'Usuarios','AppWPF','ucCrud','cnCrudUsers','User1')
Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (1,2,'Usuarios Grupos','AppWPF','ucCrud','cnCrudUserGroups','UserGroup')
Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (1,3,'Usuarios Perfiles','AppWPF','ucCrud','cnCrudUserProfiles','UserProfile')
Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (1,4,'Usuarios Niveles','AppWPF','ucCrud','cnCrudUserLevels','UserLevel')
Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (1,5,'Permisos Grupos','AppWPF','ucRegs','cnRegsPermisGroup','Lock2')	
Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (1,6,'Permisos Usuarios','AppWPF','ucRegs','cnRegsPermissions','KeyAccess')	
Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (1,9,'Reporte de Usuarios','AppWPF','ucReps','cnRepsUsers','Report')
Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (1,10,'Reporte de Permisos','AppWPF','ucReps','cnRepsPermissions','Report')	

Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (1,11,'Registro de Computadoras','AppWPF','ucRegs','cnRegsComputers','Gear','Computadoras')
Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (1,12,'Computadoras','AppWPF','ucCrud','cnCrudComputers','Computer1','Computadoras')
Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (1,13,'Reporte de Computadoras','AppWPF','ucReps','cnRepsComputers','Report','Computadoras')

Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (1,21,'Registro de Impresoras','AppWPF','ucRegs','cnRegsPrinters','Gear','Impresoras')
Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (1,22,'Servidores de Impresion','AppWPF','ucCrud','cnCrudPrintServers','CPU','Impresoras')
Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (1,23,'Impresoras','AppWPF','ucCrud','cnCrudPrinters','Printer','Impresoras')
Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (1,24,'Formularios','AppWPF','ucCrud','cnCrudPrintForms','Document','Impresoras')
Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (1,25,'Tamaños de Papel','AppWPF','ucCrud','cnCrudPaperSizes','Crud','Impresoras')
Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (1,26,'Tipos de Papel','AppWPF','ucCrud','cnCrudPaperTypes','Crud','Impresoras')
Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (1,27,'Reporte de Impresoras','AppWPF','ucReps','cnRepsPrinters','Report','Impresoras')


Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (2,1,'Assemblies','AppWPF','ucRegs','cnRegsAssemblyMenu','Nuclear')
Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (2,2,'PadMenu','AppWPF','ucRegs','cnRegsPadMenu','PadMenu')	
Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (2,3,'Menu','AppWPF','ucRegs','cnRegsMenu','Menu')	
Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (2,4,'Templates','AppWPF','ucCrud','cnCrudTemplates','Crud')	
Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (2,5,'Temas','AppWPF','ucCrud','cnCrudThemes','Film')
Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (2,6,'Filtro de Accesos','AppWPF','ucRegs','cnRegsAccessFilters','KeyAccess')	
Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (2,7,'Reporte Menu','AppWPF','ucReps','cnRepsMenu','Report')
Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (2,8,'Procesos','AppWPF','ucCrud','cnCrudProcess','Crud')
Insert Into [dbo].[Menu]	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (2,9,'Servicios','AppWPF','ucProc','cnProcServices','Process')
GO

Update [dbo].[Menu] set Icon='Crud' From [dbo].[Menu] Where ParentControl='ucCrud' and icon=''
Update [dbo].[Menu] set Icon='Report' From [dbo].[Menu] Where ParentControl='ucReps' and icon=''
Update [dbo].[Menu] set Icon='Process' From [dbo].[Menu] Where ParentControl='ucProc' and icon=''
Update [dbo].[Menu] set Icon='Document' From [dbo].[Menu] Where ParentControl='ucDocs' and icon=''
Update [dbo].[Menu] set Icon='Gear' From [dbo].[Menu] Where ParentControl='ucRegs' and icon=''
GO

Delete From [dbo].[MenuUsers]
Delete From [dbo].[Permissions]
Delete From [dbo].[Users]
If @@ROWCOUNT>0
	DBCC CHECKIDENT ('[Users]', RESEED, 0)
GO

Insert Into [dbo].[Users] (username,email,active,themeid,usergroupid,userprofileid) values 
	('MARCELO.CORNEJO','marcelo.cornejo@256Bytes.com.ar',1,0,1,1)	
Insert Into [dbo].[Users] (username,email,active,themeid,usergroupid,userprofileid) values 
	('CLAUDIA.MARSHALL','claudia.marshall@256Bytes.com.ar',1,6,2,4)	
GO
Update [dbo].[Users] Set Resolution='1280 X 768'
GO

Delete From [dbo].[UserProfiles]
Set Identity_Insert [dbo].[UserProfiles] On
Insert Into [dbo].[UserProfiles] (UserProfileID,Name) values (1,'ADMINISTRADOR')
Insert Into [dbo].[UserProfiles] (UserProfileID,Name) values (2,'DIRECTOR')
Insert Into [dbo].[UserProfiles] (UserProfileID,Name) values (3,'GERENTE')
Insert Into [dbo].[UserProfiles] (UserProfileID,Name) values (4,'SUPERVISOR')
Insert Into [dbo].[UserProfiles] (UserProfileID,Name) values (5,'SENIOR')
Insert Into [dbo].[UserProfiles] (UserProfileID,Name) values (6,'JUNIOR')
Set Identity_Insert [dbo].[UserProfiles] Off

Delete From [dbo].[UserLevels]
Set Identity_Insert [dbo].[UserLevels] On
Insert Into [dbo].[UserLevels] (UserLevelID,Name) values (1,'ALTO')
Insert Into [dbo].[UserLevels] (UserLevelID,Name) values (2,'MEDIO')
Insert Into [dbo].[UserLevels] (UserLevelID,Name) values (3,'BASICO')
Set Identity_Insert [dbo].[UserLevels] Off
GO

Delete From [dbo].[UserGroups]
If @@ROWCOUNT>0
	DBCC CHECKIDENT ('[dbo].[UserGroups]', RESEED, 0)
Insert Into [dbo].[UserGroups]
	(Name) values ('SISTEMAS')
Insert Into [dbo].[UserGroups]
	(Name) values ('ADMINISTRACION')	
Insert Into [dbo].[UserGroups]
	(Name) values ('FINANZAS')
Insert Into [dbo].[UserGroups]
	(Name) values ('DEUDORES')
Insert Into [dbo].[UserGroups]
	(Name) values ('PROVEEDORES')
Insert Into [dbo].[UserGroups]
	(Name) values ('VENDEDORES')	
Insert Into [dbo].[UserGroups]
	(Name) values ('COMPRAS')
Insert Into [dbo].[UserGroups]
	(Name) values ('VENTAS')
Insert Into [dbo].[UserGroups]
	(Name) values ('DIRECCION')	
Insert Into [dbo].[UserGroups]
	(Name) values ('OPERACIONES')	
Insert Into [dbo].[UserGroups]
	(Name) values ('PRODUCCCION')
Insert Into [dbo].[UserGroups]
	(Name) values ('LOGISTICA')
Insert Into [dbo].[UserGroups]
	(Name) values ('DIRECCION TECNICA')	
Insert Into [dbo].[UserGroups]
	(Name) values ('GERENCIA OPERATIVA')			
GO

Delete From [dbo].[Permissions]
GO
Insert Into [dbo].[Permissions]
	(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,
		IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS)	
	Select 1,a.MenuID,1,1,1,0,1,1,1,1,1,1
		From [dbo].[Menu] a
		Left Outer Join [dbo].[Permissions] b On b.userid=2 and a.menuid=b.menuid 
Insert Into [dbo].[Permissions]
	(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,
		IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD)	
	Select 2,a.MenuID,1,1,1,0,1,1,1,1,1
		From [dbo].[Menu] a
		Left Outer Join [dbo].[Permissions] b On b.userid=2 and a.menuid=b.menuid 
GO

Delete From [dbo].[MenuUsers] 
Insert into [dbo].[MenuUsers] 
	(userid,menuid,ordnum,isopen) 
	Select a.UserID,b.MenuID,b.OrdNum,0
		From [dbo].[Users] a
		Left Outer Join [dbo].[Menu] b On b.MenuID<>0
GO


Delete From [dbo].[Process]
IF @@ROWCOUNT>0
	DBCC CHECKIDENT ('[dbo].[Process]', RESEED, 0);
Set Identity_Insert [dbo].[Process] On
Insert Into [dbo].[Process]
	(ProcID,Name,Folder) values (1,'ACTUALIZACION DE ALFABETA','C:\ARCHIVOS\ALFABETA')
Insert Into [dbo].[Process]
	(ProcID,Name,Folder) values (2,'ARCHIVOS DE DESPACHOS','C:\ARCHIVOS\DESPACHOS')
Insert Into [dbo].[Process]
	(ProcID,Name,Folder) values (3,'ARCHIVOS DE PEDIDOS','C:\ARCHIVOS\PEDIDOS')
Set Identity_Insert [dbo].[Process] Off
GO

Delete From [dbo].[Themes]
IF @@ROWCOUNT>0
	DBCC CHECKIDENT ('[Themes]', RESEED, 0)
GO

Insert Into [dbo].[Themes] 
	(name,skin) values ('Logo 256Bytes','Logo256Bytes')
GO

Insert Into [dbo].[Themes] 
	(name,skin) values ('Base Azul','BaseBlue')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Base Oro','BaseGold')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Base Gris','BaseGray')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Base Verde','BaseGreen')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Base Granate','BaseMaroon')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Base Naranja','BaseOrange')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Base Rojo','BaseRed')	
Insert Into [dbo].[Themes] 
	(name,skin) values ('Base Cielo','BaseSkyBlue')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Base Violeta','BaseViolet')
GO

Insert Into [dbo].[Themes] 
	(name,skin) values ('Negro Azul','BlackBlue')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Negro Oro','BlackGold')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Negro Verde','BlackGreen')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Negro Granate','BlackMaroon')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Negro Naranja','BlackOrange')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Negro Rojo','BlackRed')	
Insert Into [dbo].[Themes] 
	(name,skin) values ('Negro Cielo','BlackSkyBlue')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Negro Violeta','BlackViolet')
GO

Insert Into [dbo].[Themes] 
	(name,skin) values ('Gris Azul','GrayBlue')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Gris Oro','GrayGold')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Gris Verde','GrayGreen')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Gris Granate','GrayMaroon')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Gris Naranja','GrayOrange')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Gris Rojo','GrayRed')	
Insert Into [dbo].[Themes] 
	(name,skin) values ('Gris Cielo','GraySkyBlue')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Gris Violeta','GrayViolet')
GO

Insert Into [dbo].[Themes] 
	(name,skin) values ('Blanco Azul','WhiteBlue')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Blanco Oro','WhiteGold')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Blanco Verde','WhiteGreen')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Blanco Granate','WhiteMaroon')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Blanco Naranja','WhiteOrange')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Blanco Rojo','WhiteRed')	
Insert Into [dbo].[Themes] 
	(name,skin) values ('Blanco Cielo','WhiteSkyBlue')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Blanco Violeta','WhiteViolet')
GO

Insert Into [dbo].[Themes] 
	(name,skin) values ('Negro Blanco Azul','BlackWhiteBlue')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Negro Blanco Oro','BlackWhiteGold')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Negro Blanco Verde','BlackWhiteGreen')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Negro Blanco Granate','BlackWhiteMaroon')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Negro Blanco Naranja','BlackWhiteOrange')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Negro Blanco Rojo','BlackWhiteRed')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Negro Blanco Cielo','BlackWhitSkyBlue')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Negro Blanco Violeta','BlackWhiteViolet')
GO

Insert Into [dbo].[Themes] 
	(name,skin) values ('Bandera Argentina','FlagArgentina')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Bandera Francia','FlagFrance')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Bandera Mexico','FlagMexico')	
Insert Into [dbo].[Themes] 
	(name,skin) values ('Bandera Estonia','FlagEstonia')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Bandera Egipto','FlagEgypt')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Bandera Alemania','FlagGermany')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Bandera Palestina','FlagPalestine')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Bandera Portugal','FlagPortugal')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Bandera Sudafrica','FlagSothAfrica')
Insert Into [dbo].[Themes] 
	(name,skin) values ('Bandera España','FlagSpain')
GO


Select * From [dbo].[Themes]
Select * From [dbo].[Users]
Select * From [dbo].[Menu]
GO



