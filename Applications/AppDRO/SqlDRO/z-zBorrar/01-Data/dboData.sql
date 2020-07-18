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
	(name,skin) values ('Logo 256Bytes','SkinLogo256Bytes')
GO

Insert Into dbo.Themes 
	(name,skin) values ('Base Azul','SkinBaseBlue')
Insert Into dbo.Themes 
	(name,skin) values ('Base Oro','SkinBaseGold')
Insert Into dbo.Themes 
	(name,skin) values ('Base Gris','SkinBaseGray')
Insert Into dbo.Themes 
	(name,skin) values ('Base Verde','SkinBaseGreen')
Insert Into dbo.Themes 
	(name,skin) values ('Base Granate','SkinBaseMaroon')
Insert Into dbo.Themes 
	(name,skin) values ('Base Naranja','SkinBaseOrange')
Insert Into dbo.Themes 
	(name,skin) values ('Base Rojo','SkinBaseRed')	
Insert Into dbo.Themes 
	(name,skin) values ('Base Cielo','SkinBaseSkyBlue')
Insert Into dbo.Themes 
	(name,skin) values ('Base Violeta','SkinBaseViolet')
GO

Insert Into dbo.Themes 
	(name,skin) values ('Negro Azul','SkinBlackBlue')
Insert Into dbo.Themes 
	(name,skin) values ('Negro Oro','SkinBlackGold')
Insert Into dbo.Themes 
	(name,skin) values ('Negro Verde','SkinBlackGreen')
Insert Into dbo.Themes 
	(name,skin) values ('Negro Granate','SkinBlackMaroon')
Insert Into dbo.Themes 
	(name,skin) values ('Negro Naranja','SkinBlackOrange')
Insert Into dbo.Themes 
	(name,skin) values ('Negro Rojo','SkinBlackRed')	
Insert Into dbo.Themes 
	(name,skin) values ('Negro Cielo','SkinBlackSkyBlue')
Insert Into dbo.Themes 
	(name,skin) values ('Negro Violeta','SkinBlackViolet')
GO

Insert Into dbo.Themes 
	(name,skin) values ('Gris Azul','SkinGrayBlue')
Insert Into dbo.Themes 
	(name,skin) values ('Gris Oro','SkinGrayGold')
Insert Into dbo.Themes 
	(name,skin) values ('Gris Verde','SkinGrayGreen')
Insert Into dbo.Themes 
	(name,skin) values ('Gris Granate','SkinGrayMaroon')
Insert Into dbo.Themes 
	(name,skin) values ('Gris Naranja','SkinGrayOrange')
Insert Into dbo.Themes 
	(name,skin) values ('Gris Rojo','SkinGrayRed')	
Insert Into dbo.Themes 
	(name,skin) values ('Gris Cielo','SkinGraySkyBlue')
Insert Into dbo.Themes 
	(name,skin) values ('Gris Violeta','SkinGrayViolet')
GO

Insert Into dbo.Themes 
	(name,skin) values ('Blanco Azul','SkinWhiteBlue')
Insert Into dbo.Themes 
	(name,skin) values ('Blanco Oro','SkinWhiteGold')
Insert Into dbo.Themes 
	(name,skin) values ('Blanco Verde','SkinWhiteGreen')
Insert Into dbo.Themes 
	(name,skin) values ('Blanco Granate','SkinWhiteMaroon')
Insert Into dbo.Themes 
	(name,skin) values ('Blanco Naranja','SkinWhiteOrange')
Insert Into dbo.Themes 
	(name,skin) values ('Blanco Rojo','SkinWhiteRed')	
Insert Into dbo.Themes 
	(name,skin) values ('Blanco Cielo','SkinWhiteSkyBlue')
Insert Into dbo.Themes 
	(name,skin) values ('Blanco Violeta','SkinWhiteViolet')
GO

Insert Into dbo.Themes 
	(name,skin) values ('Bandera Argentina','SkinFlagArgentina')
Insert Into dbo.Themes 
	(name,skin) values ('Bandera Francia','SkinFlagFrance')
Insert Into dbo.Themes 
	(name,skin) values ('Bandera Mexico','SkinFlagMexico')	
GO

Insert Into dbo.Themes 
	(name,skin) values ('Logo Bosch','SkinLogoBosch')
GO

--Select * From dbo.Themes
--GO


