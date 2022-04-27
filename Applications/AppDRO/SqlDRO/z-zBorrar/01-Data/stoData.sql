Delete From [sto].[Stocks]
If @@ROWCOUNT>0
	DBCC CHECKIDENT ('[sto].[Stocks]', RESEED, 0);
Set Identity_Insert [sto].[Stocks] On
Insert Into [sto].[Stocks]
	(StockID,Name,Active) Values (1,'GENERAL',1)
Insert Into [sto].[Stocks]
	(StockID,Name,Active) Values (2,'INSTITUCIONAL',1)
Set Identity_Insert [sto].[Stocks] Off
GO
Delete From [sto].[Warehouses]
If @@ROWCOUNT>0
	DBCC CHECKIDENT ('[sto].[Warehouses]', RESEED, 0);
Set Identity_Insert [sto].[Warehouses] On
Insert Into [sto].[Warehouses]
	(WarehID,Name,ColName,OrdNum) values (01,'CONTROL INGRESOS','WStoCon',12)
Insert Into [sto].[Warehouses]
	(WarehID,Name,ColName,OrdNum) values (02,'SNT INGRESOS','WStoSnt',3)
Insert Into [sto].[Warehouses]
	(WarehID,Name,ColName,OrdNum) values (03,'REPOSICION','WStoRep',6)
Insert Into [sto].[Warehouses]
	(WarehID,Name,ColName,OrdNum) values (04,'REVISION','WStoRev',7)
Insert Into [sto].[Warehouses]
	(WarehID,Name,ColName,OrdNum) values (05,'DISTRIBUCION','WStoMan',1)
--Insert Into [sto].[Warehouses]
--	(WarehID,Name,ColName,OrdNum) values (06,'AUTOMATICO','WStoAut',2)
Insert Into [sto].[Warehouses]
	(WarehID,Name,ColName,OrdNum) values (07,'DEV.VENTAS','WRetDev',5)
Insert Into [sto].[Warehouses]
	(WarehID,Name,ColName,OrdNum) values (08,'SNT.DEV.VTAS','WRetSnv',10)
Insert Into  [sto].[Warehouses]
	(WarehID,Name,ColName,OrdNum) values (09,'DEV.COMPRAS','WRetDec',4)
Insert Into [sto].[Warehouses]
	(WarehID,Name,ColName,OrdNum) values (10,'DESTRUCCION','WRetDes',8)
Insert Into [sto].[Warehouses]
	(WarehID,Name,ColName,OrdNum) values (11,'FALTANTES','WRetFal',9)
Insert Into [sto].[Warehouses]
	(WarehID,Name,ColName,OrdNum) values (12,'INGRESOS RETENIDOS','WRetIng',13)
Insert Into [sto].[Warehouses]
	(WarehID,Name,ColName,OrdNum) values (13,'DEV.VTA. RECHAZADOS','WRetRdv',14)
Insert Into [sto].[Warehouses]
	(WarehID,Name,ColName,OrdNum) values (14,'SNT RECHAZADOS','WRetSnt',11)
Set Identity_Insert [sto].[Warehouses] Off
GO
--Select * From [sto].[Stocks]
--Select * From [sto].[Warehouses]
--GO
