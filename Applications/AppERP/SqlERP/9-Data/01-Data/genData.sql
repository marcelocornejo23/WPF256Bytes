Delete From gen.AdmDocs
If @@ROWCOUNT>0
	DBCC CHECKIDENT ([gen.AdmDocs], reseed, 0)
GO
Insert Into gen.AdmDocs
	(name) values ('CONSTANCIA DE CUIT')
Insert Into gen.AdmDocs
	(name) values ('CONSTANCIA DE ING.BRUTOS')
Insert Into gen.AdmDocs
	(name) values ('CONSTANCIA DE INSC.GCIAS')
GO

Delete From gen.AmountGroups
If @@ROWCOUNT>0
	DBCC CHECKIDENT ([gen.AmountGroups], reseed, 0)
Set Identity_Insert [gen].[AmountGroups] On
Insert Into [gen].[AmountGroups]
	(AmountID,Name) Values (1,'FACTURACION MENSUAL')
Insert Into [gen].[AmountGroups]
	(AmountID,Name) Values (2,'SALDO EN CUENTA CORRIENTE')
Set Identity_Insert [gen].[AmountGroups] Off
GO

Delete From gen.Regions
If @@ROWCOUNT>0
	DBCC CHECKIDENT ([gen.Regions], reseed, 0)
GO
Insert Into gen.Regions
	(name) values ('NOROESTE')
Insert Into gen.Regions
	(name) values ('NORESTE')
Insert Into gen.Regions
	(name) values ('CUYO')
Insert Into gen.Regions
	(name) values ('PAMPEANA')
Insert Into gen.Regions
	(name) values ('PATAGONIA')
GO

Delete From gen.Provinces
GO
Insert Into gen.Provinces
	(ProvCode,Name,RegionID) Values ('CF','CAPITAL FEDERAL',4)
Insert Into gen.Provinces
	(ProvCode,Name,RegionID) Values ('JU','JUJUY',1)
Insert Into gen.Provinces
	(ProvCode,Name,RegionID) Values ('SA','SALTA',1)
Insert Into gen.Provinces
	(ProvCode,Name,RegionID) Values ('LR','LA RIOJA',1)
Insert Into gen.Provinces
	(ProvCode,Name,RegionID) Values ('TU','TUCUMAN',1)
Insert Into gen.Provinces
	(ProvCode,Name,RegionID) Values ('CA','CATAMARCA',1)
Insert Into gen.Provinces
	(ProvCode,Name,RegionID) Values ('SE','SANTIAGO DEL ESTERO',1)
Insert Into gen.Provinces
	(ProvCode,Name,RegionID) Values ('FO','FORMOSA',2)
Insert Into gen.Provinces
	(ProvCode,Name,RegionID) Values ('CH','CHACO',2)
Insert Into gen.Provinces
	(ProvCode,Name,RegionID) Values ('MI','MISIONES',2)
Insert Into gen.Provinces
	(ProvCode,Name,RegionID) Values ('CR','CORRIENTES',2)
Insert Into gen.Provinces
	(ProvCode,Name,RegionID) Values ('ER','ENTRE RIOS',2)
Insert Into gen.Provinces
	(ProvCode,Name,RegionID) Values ('SJ','SAN JUAN',3)
Insert Into gen.Provinces
	(ProvCode,Name,RegionID) Values ('SL','SAN LUIS',3)
Insert Into gen.Provinces
	(ProvCode,Name,RegionID) Values ('ME','MENDOZA',3)
Insert Into gen.Provinces
	(ProvCode,Name,RegionID) Values ('CO','CORDOBA',4)
Insert Into gen.Provinces
	(ProvCode,Name,RegionID) Values ('SF','SANTA FE',4)
Insert Into gen.Provinces
	(ProvCode,Name,RegionID) Values ('BA','BUENOS AIRES',4)
Insert Into gen.Provinces
	(ProvCode,Name,RegionID) Values ('LP','LA PAMPA',4)
Insert Into gen.Provinces
	(ProvCode,Name,RegionID) Values ('NE','NEUQUEN',5)
Insert Into gen.Provinces
	(ProvCode,Name,RegionID) Values ('RN','RIO NEGRO',5)
Insert Into gen.Provinces
	(ProvCode,Name,RegionID) Values ('CB','CHUBUT',5)
Insert Into gen.Provinces
	(ProvCode,Name,RegionID) Values ('SC','SANTA CRUZ',5)
Insert Into gen.Provinces
	(ProvCode,Name,RegionID) Values ('TR','TIERRA DEL FUEGO',5)
GO

Delete From gen.AppDocs
Insert Into gen.AppDocs
	(DocTyp,Name,DocType)
	Values ('AV','AJUSTE DE CUENTAS CORRIENTE','DEUDORES')
Insert Into gen.AppDocs
	(DocTyp,Name,DocType,PrintFormName)
	Values ('FV','FACTURAS DE VENTA','DEUDORES','FACTURAS')
Insert Into gen.AppDocs
	(DocTyp,Name,DocType)
	Values ('RE','RECIBOS DE COBRANZA','DEUDORES')
Insert Into gen.AppDocs
	(DocTyp,Name,DocType)
	Values ('AC','AJUSTE DE CUENTAS CORRIENTE','ACREEDORES')
Insert Into gen.AppDocs
	(DocTyp,Name,DocType)
	Values ('FC','FACTURAS DE COMPRA','ACREEDORES')
Insert Into gen.AppDocs
	(DocTyp,Name,DocType)
	Values ('OP','ORDENES DE PAGO','ACREEDORES')
Insert Into gen.AppDocs
	(DocTyp,Name,DocType)
	Values ('RG','RETENCIONES DE GANANCIAS','CONTABILIDAD')
Insert Into gen.AppDocs
	(DocTyp,Name,DocType)
	Values ('RI','RETENCIONES DE INGRESOS BRUTOS','CONTABILIDAD')
Insert Into gen.AppDocs
	(DocTyp,Name,DocType)
	Values ('IV','INGRESOS VARIOS','FINANZAS')
Insert Into gen.AppDocs
	(DocTyp,Name,DocType)
	Values ('PG','PAGOS VARIOS','FINANZAS')
Insert Into gen.AppDocs
	(DocTyp,Name,DocType)
	Values ('DP','DEPOSITOS BANCARIOS','FINANZAS')
Insert Into gen.AppDocs
	(DocTyp,Name,DocType)
	Values ('TB','TRANSFERENCIAS BANCARIAS','FINANZAS')
Insert Into gen.AppDocs
	(DocTyp,Name,DocType)
	Values ('TC','TRANSFERENCIAS CAJAS','FINANZAS')
Insert Into gen.AppDocs
	(DocTyp,Name,DocType)
	Values ('CB','CONCILIACION BANCARIA','FINANZAS')
GO

Delete From gen.DocNums
GO

Insert Into gen.DocNums
	(DocTyp,DocLet,DocPto,DocNum,Active) values ('AC','X',1,1,1)
Insert Into gen.DocNums
	(DocTyp,DocLet,DocPto,DocNum,Active) values ('AV','X',1,1,1)
Insert Into gen.DocNums
	(DocTyp,DocLet,DocPto,DocNum,Active) values ('DP','X',1,1,1)
Insert Into gen.DocNums
	(DocTyp,DocLet,DocPto,DocNum,Active) values ('FV','A',1,352,0)
Insert Into gen.DocNums
	(DocTyp,DocLet,DocPto,DocNum,Active) values ('FV','B',1,1351,0)
Insert Into gen.DocNums
	(DocTyp,DocLet,DocPto,DocNum,Active) values ('FV','C',1,3000,0)
Insert Into gen.DocNums
	(DocTyp,DocLet,DocPto,DocNum,Active) values ('FV','A',2,1,0)
Insert Into gen.DocNums
	(DocTyp,DocLet,DocPto,DocNum,Active) values ('FV','B',2,27,0)
Insert Into gen.DocNums
	(DocTyp,DocLet,DocPto,DocNum,Active) values ('IV','X',1,1,1)
Insert Into gen.DocNums
	(DocTyp,DocLet,DocPto,DocNum,Active) values ('OP','X',1,1,1)
Insert Into gen.DocNums
	(DocTyp,DocLet,DocPto,DocNum,Active) values ('PG','X',1,1,1)
Insert Into gen.DocNums
	(DocTyp,DocLet,DocPto,DocNum,Active) values ('RE','X',1,1,1)
Insert Into gen.DocNums
	(DocTyp,DocLet,DocPto,DocNum,Active) values ('RG','X',1,1,1)
Insert Into gen.DocNums
	(DocTyp,DocLet,DocPto,DocNum,Active) values ('RI','X',1,1,1)
Insert Into gen.DocNums
	(DocTyp,DocLet,DocPto,DocNum,Active) values ('TB','X',1,1,1)
Insert Into gen.DocNums
	(DocTyp,DocLet,DocPto,DocNum,Active) values ('TC','X',1,1,1)
Insert Into gen.DocNums
	(DocTyp,DocLet,DocPto,DocNum,Active) values ('CB','X',1,1,1)
Insert Into gen.DocNums
	(DocTyp,DocLet,Doc,DocPto,DocNum,Active) values ('FV','A','FC',3,1,1)
Insert Into gen.DocNums
	(DocTyp,DocLet,Doc,DocPto,DocNum,Active) values ('FV','B','FC',3,2,1)
Insert Into gen.DocNums
	(DocTyp,DocLet,Doc,DocPto,DocNum,Active) values ('FV','A','NC',3,1,1)
Insert Into gen.DocNums
	(DocTyp,DocLet,Doc,DocPto,DocNum,Active) values ('FV','B','NC',3,1,1)
Insert Into gen.DocNums
	(DocTyp,DocLet,Doc,DocPto,DocNum,Active) values ('FV','A','ND',3,1,1)
Insert Into gen.DocNums
	(DocTyp,DocLet,Doc,DocPto,DocNum,Active) values ('FV','B','ND',3,1,1)
GO

