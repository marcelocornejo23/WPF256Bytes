Delete From dbo.MenuUsers
Delete From dbo.Permissions
Delete From dbo.Users
If @@ROWCOUNT>0
	DBCC CHECKIDENT ('[Users]', RESEED, 0)
GO

Insert Into dbo.Users (username,email,active,themeid,usergroupid,userlevelid) values 
	('MARCELO.CORNEJO','marcelo.cornejo@256Bytes.com.ar',1,0,1,1)	
Insert Into dbo.Users (username,email,active,themeid,usergroupid,userlevelid) values 
	('CLAUDIA.MARSHALL','claudia.marshall@256Bytes.com.ar',1,6,2,4)	
GO

Delete From dbo.UserGroups
If @@ROWCOUNT>0
	DBCC CHECKIDENT ('[dbo].[UserGroups]', RESEED, 0)
Insert Into dbo.UserGroups
	(Name) values ('SISTEMAS')
Insert Into dbo.UserGroups
	(Name) values ('ADMINISTRACION')	
Insert Into dbo.UserGroups
	(Name) values ('FINANZAS')
Insert Into dbo.UserGroups
	(Name) values ('DEUDORES')
Insert Into dbo.UserGroups
	(Name) values ('PROVEEDORES')
Insert Into dbo.UserGroups
	(Name) values ('VENDEDORES')	
Insert Into dbo.UserGroups
	(Name) values ('COMPRAS')
Insert Into dbo.UserGroups
	(Name) values ('VENTAS')
Insert Into dbo.UserGroups
	(Name) values ('DIRECCION')	
Insert Into dbo.UserGroups
	(Name) values ('OPERACIONES')	
Insert Into dbo.UserGroups
	(Name) values ('PRODUCCCION')
Insert Into dbo.UserGroups
	(Name) values ('LOGISTICA')
Insert Into dbo.UserGroups
	(Name) values ('DIRECCION TECNICA')	
Insert Into dbo.UserGroups
	(Name) values ('GERENCIA OPERATIVA')			
GO

Update dbo.Menu set Icon='Crud' From dbo.Menu Where ParentControl='ucCrud' and icon=''
Update dbo.Menu set Icon='Report' From dbo.Menu Where ParentControl='ucReps' and icon=''
Update dbo.Menu set Icon='Process' From dbo.Menu Where ParentControl='ucProc' and icon=''
Update dbo.Menu set Icon='Document' From dbo.Menu Where ParentControl='ucDocs' and icon=''
Update dbo.Menu set Icon='Gear' From dbo.Menu Where ParentControl='ucRegs' and icon=''
GO

Delete From dbo.Permissions
GO
Insert Into dbo.Permissions
	(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,
		IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS)	
	Select 1,a.MenuID,1,1,1,0,1,1,1,1,1,1
		From dbo.Menu a
		Left Outer Join dbo.Permissions b On b.userid=2 and a.menuid=b.menuid 
Insert Into dbo.Permissions
	(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,
		IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD)	
	Select 2,a.MenuID,1,1,1,0,1,1,1,1,1
		From dbo.Menu a
		Left Outer Join dbo.Permissions b On b.userid=2 and a.menuid=b.menuid 
		--Where a.MenuID in (1,4,7,8)
		--	and b.MenuID is null
GO

Delete From dbo.MenuUsers 
Insert into dbo.MenuUsers 
	(usergroupid,userid,menuid,ordnum,isopen) 
	Select  TOP 30 0,1,menuid,ordnum,0
		From dbo.Menu Where ParentControl in ('ucReps','ucRegs','ucProc','ucDocs')
			and PadID in (13,14,21,31,32,34)
	Union
	Select  TOP 30 0,2,menuid,ordnum,0
		From dbo.Menu Where ParentControl in ('ucReps','ucDocs')
			and PadID in (13,14,21,31,32,34)
GO


Delete From [dbo].[Process]
IF @@ROWCOUNT>0
	DBCC CHECKIDENT ('[dbo].[Process]', RESEED, 0);
Set Identity_Insert [dbo].[Process] On
Insert Into [dbo].[Process]
	(ProcID,Name,Folder) values (1,'ACTUALIZACION DE ALFABETA','C:\ARCHIVOS\ALFABETA')
Insert Into [dbo].[Process]
	(ProcID,Name,Folder) values (2,'ARCHIVOS DE DESPACHOS','C:\ARCHIVOS\DESPACHOS')
Set Identity_Insert [dbo].[Process] Off
GO

Delete From dbo.Parameters
If @@ROWCOUNT>0
	DBCC CHECKIDENT ([dbo.Parameters], reseed, 0)
Insert Into dbo.Parameters (ivatasaid,ivatasa,accdeuid,accacrid) values (5,21,'1121000','2110000')
Update dbo.Parameters 
	Set SNTDateIni='20170101',SNTMaxTransmits=1000,
		SNTPassword=EncryptByPassPhrase('Serre-Montauban 24 de julio de 1916','1234*Indico')
	From dbo.Parameters
GO

--Select SNTDateIni,SNTMaxTransmits,
--	SNTPassword=Convert(varchar(257),DecryptByPassPhrase(
--			'Serre-Montauban 24 de julio de 1916',SNTPassword)) 
--GO

Delete From dbo.Themes
IF @@ROWCOUNT>0
	DBCC CHECKIDENT ('[Themes]', RESEED, 0)
GO

Insert Into dbo.Themes 
	(name,skin) values ('Logo 256Bytes',Logo256Bytes')
GO

Insert Into dbo.Themes 
	(name,skin) values ('Base Azul',BaseBlue')
Insert Into dbo.Themes 
	(name,skin) values ('Base Oro',BaseGold')
Insert Into dbo.Themes 
	(name,skin) values ('Base Gris',BaseGray')
Insert Into dbo.Themes 
	(name,skin) values ('Base Verde',BaseGreen')
Insert Into dbo.Themes 
	(name,skin) values ('Base Granate',BaseMaroon')
Insert Into dbo.Themes 
	(name,skin) values ('Base Naranja',BaseOrange')
Insert Into dbo.Themes 
	(name,skin) values ('Base Rojo',BaseRed')	
Insert Into dbo.Themes 
	(name,skin) values ('Base Cielo',BaseSkyBlue')
Insert Into dbo.Themes 
	(name,skin) values ('Base Violeta',BaseViolet')
GO

Insert Into dbo.Themes 
	(name,skin) values ('Negro Azul',BlackBlue')
Insert Into dbo.Themes 
	(name,skin) values ('Negro Oro',BlackGold')
Insert Into dbo.Themes 
	(name,skin) values ('Negro Verde',BlackGreen')
Insert Into dbo.Themes 
	(name,skin) values ('Negro Granate',BlackMaroon')
Insert Into dbo.Themes 
	(name,skin) values ('Negro Naranja',BlackOrange')
Insert Into dbo.Themes 
	(name,skin) values ('Negro Rojo',BlackRed')	
Insert Into dbo.Themes 
	(name,skin) values ('Negro Cielo',BlackSkyBlue')
Insert Into dbo.Themes 
	(name,skin) values ('Negro Violeta',BlackViolet')
GO

Insert Into dbo.Themes 
	(name,skin) values ('Gris Azul',GrayBlue')
Insert Into dbo.Themes 
	(name,skin) values ('Gris Oro',GrayGold')
Insert Into dbo.Themes 
	(name,skin) values ('Gris Verde',GrayGreen')
Insert Into dbo.Themes 
	(name,skin) values ('Gris Granate',GrayMaroon')
Insert Into dbo.Themes 
	(name,skin) values ('Gris Naranja',GrayOrange')
Insert Into dbo.Themes 
	(name,skin) values ('Gris Rojo',GrayRed')	
Insert Into dbo.Themes 
	(name,skin) values ('Gris Cielo',GraySkyBlue')
Insert Into dbo.Themes 
	(name,skin) values ('Gris Violeta',GrayViolet')
GO

Insert Into dbo.Themes 
	(name,skin) values ('Blanco Azul',WhiteBlue')
Insert Into dbo.Themes 
	(name,skin) values ('Blanco Oro',WhiteGold')
Insert Into dbo.Themes 
	(name,skin) values ('Blanco Verde',WhiteGreen')
Insert Into dbo.Themes 
	(name,skin) values ('Blanco Granate',WhiteMaroon')
Insert Into dbo.Themes 
	(name,skin) values ('Blanco Naranja',WhiteOrange')
Insert Into dbo.Themes 
	(name,skin) values ('Blanco Rojo',WhiteRed')	
Insert Into dbo.Themes 
	(name,skin) values ('Blanco Cielo',WhiteSkyBlue')
Insert Into dbo.Themes 
	(name,skin) values ('Blanco Violeta',WhiteViolet')
GO

Insert Into dbo.Themes 
	(name,skin) values ('Bandera Argentina',FlagArgentina')
Insert Into dbo.Themes 
	(name,skin) values ('Bandera Francia',FlagFrance')
Insert Into dbo.Themes 
	(name,skin) values ('Bandera Mexico',FlagMexico')	
GO

Insert Into dbo.Themes 
	(name,skin) values ('Logo Bosch',LogoBosch')
GO

Insert Into dbo.Themes 
	(name,skin) values ('Negro Blanco Azul',BlackWhiteBlue')
Insert Into dbo.Themes 
	(name,skin) values ('Negro Blanco Oro',BlackWhiteGold')
Insert Into dbo.Themes 
	(name,skin) values ('Negro Blanco Verde',BlackWhiteGreen')
Insert Into dbo.Themes 
	(name,skin) values ('Negro Blanco Granate',BlackWhiteMaroon')
Insert Into dbo.Themes 
	(name,skin) values ('Negro Blanco Naranja',BlackWhiteOrange')
Insert Into dbo.Themes 
	(name,skin) values ('Negro Blanco Rojo',BlackWhiteRed')
Insert Into dbo.Themes 
	(name,skin) values ('Negro Blanco Cielo',BlackWhitSkyBlue')
Insert Into dbo.Themes 
	(name,skin) values ('Negro Blanco Violeta',BlackWhiteViolet')
GO

--Select * From dbo.Themes
--GO


