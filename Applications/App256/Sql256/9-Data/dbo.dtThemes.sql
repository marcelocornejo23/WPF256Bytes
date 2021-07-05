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

Select * From dbo.Themes
GO

