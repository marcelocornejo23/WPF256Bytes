Delete From [pur].[PricesList]
If @@ROWCOUNT>0
	DBCC CHECKIDENT ('[pur].[PricesList]', RESEED, 0);
Set Identity_Insert [pur].[PricesList] On
Insert Into [pur].[PricesList]
	(PListID,Name,Active) Values (1,'GENERAL',1)
Insert Into [pur].[PricesList]
	(PListID,Name,Active) Values (2,'INSTITUCIONAL',1)
Insert Into [pur].[PricesList]
	(PListID,Name,Active) Values (3,'LICITACIONES',1)
Set Identity_Insert [pur].[PricesList] Off
GO

Delete From [pur].[ListTypes]
Set Identity_Insert [pur].[ListTypes] On
Insert Into [pur].[ListTypes]
	(LTypeID,Name) Values (1,'LISTA DE PRECIOS')
Insert Into [pur].[ListTypes]
	(LTypeID,Name) Values (2,'LISTA DE DESCUENTOS')
Insert Into [pur].[ListTypes]
	(LTypeID,Name) Values (3,'LISTA DE COSTOS')
Set Identity_Insert [pur].[ListTypes] Off
GO

Delete From [pur].[PriceListCols]
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (01,'AlfaBetaID','CODIGO DE ALFABETA',40,0)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (02,'LabCode','CODIGO DEL LABORATORIO',75,0)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (03,'DisCode','CODIGO DE DISTRIBUIDORA',75,0)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (04,'BarCode','CODIGO DE BARRAS',90,0)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (05,'Troquel','TROQUEL',50,0)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (06,'Gtin','GTIN',100,0)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (07,'Certificate','CERTIFICADO',50,0)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (08,'LabProduct','PRODUCTO',180,2)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (09,'LabDetail','PRESENTACION',150,3)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (10,'UnitPack','UNIDADES POR PACK',30,0)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (11,'PriceDroSI','PRECIO DROGUERIA SIN IVA',80,0)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (12,'PriceDroCI','PRECIO DROGUERIA CON IVA',80,0)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (13,'PricePubSI','PRECIO PUBLICO SIN IVA',80,0)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (14,'PricePubCI','PRECIO PUBLICO CON IVA',80,5)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (15,'PricePurSI','PRECIO COMPRA SIN IVA',80,0)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (16,'PricePurSI','PRECIO COMPRA CON IVA',80,12)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (17,'PriceUniSI','PRECIO FINAL UNITARIO SIN IVA',80,0)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (18,'PriceUniCI','PRECIO FINAL UNITARIO CON IVA',80,13)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (19,'PriceUnlSI','PRECIO LISTA UNITARIO SIN IVA',80,0)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (20,'PriceUnlCI','PRECIO LISTA UNITARIO CON IVA',80,0)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (21,'LDisc1','PRIMER DESCUENTO',50,6)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (22,'LDisc2','SEGUNDO DESCUENTO',50,7)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (23,'LDisc3','TERCER DESCUENTO',50,8)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (24,'LDisc4','CUARTO DESCUENTO',50,9)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (25,'Iva','IVA',60,0)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (26,'ImpInt','IMPUESTO INTERNO',60,0)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (27,'DatAdic','DATOS ADICIONALES',150,0)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (28,'LQtyIng','OFERTA POR CANTIDAD (ING)',40,10)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (29,'LQtyPay','OFERTA POR CANTIDAD (PAG)',40,11)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (30,'Units','UNIDADES',40,4)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (31,'Note','OBSERVACIONES',200,14)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (32,'Discontinued','DISCONTINUADO',30,0)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (33,'IvaExento','IVA EXENTO',30,0)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (34,'DatVar1','DATOS VARIOS 1',200,0)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (35,'DatVar2','DATOS VARIOS 2',200,0)
Insert Into  [pur].[PriceListCols] (ColID,Name,Descrip,ColWid,ColOrd) Values (36,'ProductID','CODIGO DE PRODUCTO',40,1)
GO

