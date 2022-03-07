Delete From [pro].[ConservationTemps]
GO
DBCC CHECKIDENT ('[pro].[ConservationTemps]', RESEED, 0);
GO
Set Identity_Insert [pro].[ConservationTemps] On
GO
Insert Into [pro].[ConservationTemps]
	(CTempID,Name,Note) values (1,'NATURAL','')
Insert Into [pro].[ConservationTemps]
	(CTempID,Name,Note) values (2,'CADENA DE FRIO','ENTRE MENOS DOS Y OCHO GRADOS CENTIGRADOS')
Insert Into [pro].[ConservationTemps]
	(CTempID,Name,Note) values (3,'TEMPERATURA CONTROLADA','MENOR A VEINTICINCO GRADOS CENTIGRADOS')
GO
Set Identity_Insert [pro].[ConservationTemps] Off
GO

--Delete From [pro].[IvaTasas]
--GO
--DBCC CHECKIDENT ('[pro].[IvaTasas]', RESEED, 0);
--GO
--Set Identity_Insert [pro].[IvaTasas] On
--GO
--Insert into pro.IvaTasas (ivatasaid,name,tasa,active) values (1,'SIN IVA',0,1)
--Insert into pro.IvaTasas (ivatasaid,name,tasa,active) values (2,'DESCARTABLES',21,1)
--Insert into pro.IvaTasas (ivatasaid,name,tasa,active) values (3,'IMPORTADOS',10.5,1)
--GO
--Set Identity_Insert [pro].[IvaTasas] Off
--GO

Delete From [pro].[SaleTypes]
IF @@ROWCOUNT>0
	DBCC CHECKIDENT ('[pro].[SaleTypes]', RESEED, 0);
Set Identity_Insert [pro].[SaleTypes] On
Insert Into [pro].[SaleTypes]
	(HTypeID,Name) values (1,'ETICO')
Insert Into [pro].[SaleTypes]
	(HTypeID,Name) values (2,'HOSPITALARIO')
Insert Into [pro].[SaleTypes]
	(HTypeID,Name) values (3,'INSTITUCIONAL')
Set Identity_Insert [pro].[SaleTypes] Off
GO
