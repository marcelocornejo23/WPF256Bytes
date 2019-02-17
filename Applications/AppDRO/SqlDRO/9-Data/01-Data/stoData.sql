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

Delete From [sto].[WareHouses]
If @@ROWCOUNT>0
	DBCC CHECKIDENT ('[sto].[WareHouses]', RESEED, 0);
Set Identity_Insert [sto].[WareHouses] On
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (01,'CONTROL INGRESOS','WStoCon',12)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (02,'ETIQUETADO','WStoEti',13)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (03,'SERIALIZACION','WStoSer',14)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (04,'SNT INGRESOS','WStoSnt',3)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (05,'REPOSICION','WStoRep',6)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (06,'REVISION','WStoRev',7)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (07,'DISTRIBUCION','WStoMan',1)
--Insert Into [sto].[WareHouses]
--	(WareHID,Name,ColName,OrdNum) values (08,'AUTOMATICO','WStoAut',2)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (09,'DEV.VENTAS','WRetDev',5)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (10,'SNT.DEV.VTAS','WRetSnv',10)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (11,'DEV.COMPRAS','WRetDec',4)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (12,'DESTRUCCION','WRetDes',8)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (13,'FALTANTES','WRetFal',9)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (14,'INGRESOS RETENIDOS','WRetIng',15)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (15,'DEV.VTA. RECHAZADOS','WRetRdv',16)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (16,'SNT RECHAZADOS','WRetSnt',11)
Set Identity_Insert [sto].[WareHouses] Off
GO
--Select * From [sto].[Stocks]
--Select * From [sto].[WareHouses]
--GO
