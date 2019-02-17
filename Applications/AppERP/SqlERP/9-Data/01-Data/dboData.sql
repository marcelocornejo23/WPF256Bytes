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

Insert Into dbo.MenuUsers 
	(UserGroupID,UserID,MenuID,OrdNum,IsOpen)
	Select 0,0,MenuID,OrdNum,0
		From dbo.Menu Where (PadID>2 and ParentControl='ucReps')
			or UserControl in ('cnDocsSInvDes','cnDocsSAdjustmentsAcc','cnCrudCustomers','cnCrudCustomerGroups',
			'cnDocsPInvDes','cnDocsPAdjustmentsAcc','cnCrudSuppliers','cnCrudSupplierGroups')
GO

Insert Into dbo.Permissions
	(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,
		IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS)	
	Select 1,a.MenuID,1,1,1,0,1,1,1,1,1,1
		From dbo.Menu a
Insert Into dbo.Permissions
	(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,
		IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD)	
	Select 2,a.MenuID,1,1,1,0,1,1,1,1,1
		From dbo.Menu a
GO

Delete From dbo.Parameters
If @@ROWCOUNT>0
	DBCC CHECKIDENT ([dbo.Parameters], reseed, 0)
GO
Insert Into dbo.Parameters (ivatasaid,ivatasa,accdeuid,accacrid) values (5,21,'1210000','2110000')
GO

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

Select * From dbo.Themes
GO

