Delete From [acc].[PaymentTypes]
Set Identity_Insert [acc].[PaymentTypes] On
Insert Into [acc].[PaymentTypes]
	(PayTypeID,Name,LimCred) Values (1,'CUENTA CORRIENTE',1)
Insert Into [acc].[PaymentTypes]
	(PayTypeID,Name,LimCred) Values (2,'CONTRA REEMBOLSO',0)
Set Identity_Insert [acc].[PaymentTypes] Off
GO

Delete From [acc].[SubDialy]
Set Identity_Insert [acc].[SubDialy] On
Insert Into [acc].[SubDialy]
	(SubDiaID,Name,EntryNo) Values (1,'COMPRAS',1)
Insert Into [acc].[SubDialy]
	(SubDiaID,Name,EntryNo) Values (2,'FINANCIERO',1)
Insert Into [acc].[SubDialy]
	(SubDiaID,Name,EntryNo) Values (3,'VENTAS',1)
Insert Into [acc].[SubDialy]
	(SubDiaID,Name,EntryNo) Values (4,'VARIOS',1)
Set Identity_Insert [acc].[SubDialy] Off
GO

Delete From [acc].[IngBrutosTypes]
Set Identity_Insert [acc].[IngBrutosTypes] On
Insert Into [acc].[IngBrutosTypes]
	(IngBTypeID,Name) Values (1,'NO ACREDITA CONDICION')
Insert Into [acc].[IngBrutosTypes]
	(IngBTypeID,Name) Values (2,'NO INSCRIPTO')
Insert Into [acc].[IngBrutosTypes]
	(IngBTypeID,Name) Values (3,'EXENTO')
Insert Into [acc].[IngBrutosTypes]
	(IngBTypeID,Name) Values (4,'CONTRIBUYENTE DIRECTO')
Insert Into [acc].[IngBrutosTypes]
	(IngBTypeID,Name) Values (5,'INSC.CONV.MULTILATERAL')
Insert Into [acc].[IngBrutosTypes]
	(IngBTypeID,Name) Values (6,'REGIMEN SIMPLIFICADO')
Set Identity_Insert [acc].[IngBrutosTypes] Off
GO

Delete From [acc].[InscGciasTypes]
Set Identity_Insert [acc].[InscGciasTypes] On
Insert Into [acc].[InscGciasTypes]
	(GciaTypeID,Name) Values (1,'BIENES DE CAMBIO')
Insert Into [acc].[InscGciasTypes]
	(GciaTypeID,Name) Values (2,'LOCACIONES')
Insert Into [acc].[InscGciasTypes]
	(GciaTypeID,Name) Values (3,'HONORARIOS')
Set Identity_Insert [acc].[InscGciasTypes] Off
GO

Delete From [acc].[GciasInscTypes]
Set Identity_Insert [acc].[GciasInscTypes] On
Insert Into [acc].[GciasInscTypes]
	(GciaInscID,Name) Values (1,'INSCRIPTO')
Insert Into [acc].[GciasInscTypes]
	(GciaInscID,Name) Values (2,'NO INSCRIPTO')
Insert Into [acc].[GciasInscTypes]
	(GciaInscID,Name) Values (3,'EXENTO')
Set Identity_Insert [acc].[GciasInscTypes] Off
GO

Delete From [acc].[Iva]
Set Identity_Insert [acc].[Iva] On
Insert Into [acc].[Iva]
	(IvaID,Name) Values (1,'RESPONSABLE INSCRIPTO')
Insert Into [acc].[Iva]
	(IvaID,Name) Values (2,'RESPONSABLE NO INSCRIPTO')
Insert Into [acc].[Iva]
	(IvaID,Name) Values (3,'NO RESPONSABLE')
Insert Into [acc].[Iva]
	(IvaID,Name) Values (4,'SUJETO EXENTO')
Insert Into [acc].[Iva]
	(IvaID,Name) Values (5,'CONSUMIDOR FINAL')
Insert Into [acc].[Iva]
	(IvaID,Name) Values (6,'RESPONSABLE MONOTRIBUTO')
Insert Into [acc].[Iva]
	(IvaID,Name) Values (7,'SUJETO NO CATEGORIZADO')
Insert Into [acc].[Iva]
	(IvaID,Name) Values (8,'PROVEEDOR DEL EXTERIOR')
Insert Into [acc].[Iva]
	(IvaID,Name) Values (9,'CLIENTE DEL EXTERIOR')
Insert Into [acc].[Iva]
	(IvaID,Name) Values (10,'LIBERADO LEY Nº 19640')
Insert Into [acc].[Iva]
	(IvaID,Name) Values (11,'RESP. INSC. A.PERCEP')
Insert Into [acc].[Iva]
	(IvaID,Name) Values (12,'PEQUEÑO CONTRIBUYENTE EVENTUAL')
Insert Into [acc].[Iva]
	(IvaID,Name) Values (13,'MONOTRIBUTISTA SOCIAL')
Insert Into [acc].[Iva]
	(IvaID,Name) Values (14,'PEQUEÑO CONTR EVENTUAL SOCIAL')
Set Identity_Insert [acc].[Iva] Off
GO

Delete From [acc].[PaymentTypes]
Set Identity_Insert [acc].[PaymentTypes] On
Insert Into [acc].[PaymentTypes]
	(PayTypeID,Name,LimCred) Values (1,'CUENTA CORRIENTE',0)
Insert Into [acc].[PaymentTypes]
	(PayTypeID,Name,LimCred) Values (2,'CAJA DE AHORROS',0)
Set Identity_Insert [acc].[PaymentTypes] Off
GO

Delete From acc.IvaTasaTypes
Set Identity_Insert acc.IvaTasaTypes On
Insert Into acc.IvaTasaTypes
	(IvaTypeID,Name) Values (1,'CONCEPTO GRAVADO')
Insert Into acc.IvaTasaTypes
	(IvaTypeID,Name) Values (2,'CONCEPTO NO GRAVADO')
Insert Into acc.IvaTasaTypes
	(IvaTypeID,Name) Values (3,'CONCEPTO EXENTO')
Set Identity_Insert acc.IvaTasaTypes Off
GO

Delete From acc.IvaTasas
Set Identity_Insert acc.IvaTasas On
Insert Into acc.IvaTasas
	(IvaTasaID,Name,Tasa,ActiveSal,ActivePur,IvaTypeID,IvaBookGral) 
		Values (1,'EXENTO',0,0,1,3,0)
Insert Into acc.IvaTasas
	(IvaTasaID,Name,Tasa,ActiveSal,ActivePur,IvaTypeID,IvaBookGral) 
		Values (2,'NO GRAVADO',0,0,1,2,0)
Insert Into acc.IvaTasas
	(IvaTasaID,Name,Tasa,ActiveSal,ActivePur,IvaTypeID,IvaBookGral) 
		Values (3,'0%',0,0,0,1,0)
Insert Into acc.IvaTasas
	(IvaTasaID,Name,Tasa,ActiveSal,ActivePur,IvaTypeID,IvaBookGral) 
		Values (4,'10.50%',10.50,1,1,1,0)
Insert Into acc.IvaTasas
	(IvaTasaID,Name,Tasa,ActiveSal,ActivePur,IvaTypeID,IvaBookGral) 
		Values (5,'21.00%',21.00,1,1,1,1)
Insert Into acc.IvaTasas
	(IvaTasaID,Name,Tasa,ActiveSal,ActivePur,IvaTypeID,IvaBookGral) 
		Values (6,'27.00%',27.00,0,1,1,0)
Insert Into acc.IvaTasas
	(IvaTasaID,Name,Tasa,ActiveSal,ActivePur,IvaTypeID,IvaBookGral) 
		Values (8,'5%',5,0,0,1,0)
Insert Into acc.IvaTasas
	(IvaTasaID,Name,Tasa,ActiveSal,ActivePur,IvaTypeID,IvaBookGral) 
		Values (9,'2.5%',2.5,0,0,1,0)
Insert Into acc.IvaTasas
	(IvaTasaID,Name,Tasa,ActiveSal,ActivePur,IvaTypeID,IvaBookGral) 
		Values (10,'18.00%',18.00,0,0,1,1)
Set Identity_Insert acc.IvaTasas Off
GO

Delete From acc.TaxGroups
Set Identity_Insert acc.TaxGroups On
Insert Into acc.TaxGroups
	(TaxGroupID,Name) values (1,'VENTAS')
Insert Into acc.TaxGroups
	(TaxGroupID,Name) values (2,'COMPRAS')
Insert Into acc.TaxGroups
	(TaxGroupID,Name) values (3,'COBRANZAS')
Insert Into acc.TaxGroups
	(TaxGroupID,Name) values (4,'PAGOS')
Insert Into acc.TaxGroups
	(TaxGroupID,Name) values (5,'FINANZAS')
Set Identity_Insert acc.TaxGroups Off
GO

Delete From acc.TaxTypes 
Set Identity_Insert acc.TaxTypes On
Insert Into acc.TaxTypes
	(TaxTypeID,Name) Values (1,'IVA')
Insert Into acc.TaxTypes
	(TaxTypeID,Name) Values (2,'PERCEPCION IVA')
Insert Into acc.TaxTypes
	(TaxTypeID,Name) Values (3,'PERCEPCIONES INGRESOS BRUTOS')
Insert Into acc.TaxTypes
	(TaxTypeID,Name) Values (4,'PERCEPCIONES MUNICIPALES')
Insert Into acc.TaxTypes
	(TaxTypeID,Name) Values (5,'IMPUESTOS INTERNOS')
Insert Into acc.TaxTypes
	(TaxTypeID,Name) Values (6,'OTROS TRIBUTOS')
Insert Into acc.TaxTypes
	(TaxTypeID,Name) Values (7,'ADELANTOS')
Insert Into acc.TaxTypes
	(TaxTypeID,Name) Values (8,'IVA FACTURADO')
Insert Into acc.TaxTypes
	(TaxTypeID,Name) Values (9,'RETENCION DE GANANCIAS')
Insert Into acc.TaxTypes
	(TaxTypeID,Name) Values (10,'RETENCION DE INGRESOS BRUTOS')
Insert Into acc.TaxTypes
	(TaxTypeID,Name) Values (11,'OTRAS RETENCIONES')
Insert Into acc.TaxTypes
	(TaxTypeID,Name) Values (12,'GASTOS VARIOS')
Set Identity_Insert acc.TaxTypes Off
GO
