Alter Table dbo.Parameters
	Add SNTDateIni DateTime Null
Alter Table dbo.Parameters
	Add SNTPassword VarBinary(500) Null
Alter Table dbo.Parameters
	Add SNTMaxTransmits int null
Alter Table dbo.Parameters
	Add GastoAdmFactura money null
Alter Table dbo.Parameters
	Add GastoAdmCheques money null
Alter Table dbo.Parameters
	Add ObsAdicionales1 varchar(500) null
Alter Table dbo.Parameters
	Add ObsAdicionales2 varchar(500) null
Alter Table dbo.Parameters
	Add ObsAdicionales3 varchar(500) null
Alter Table dbo.Parameters
	Add ObsAdicionales4 varchar(500) null
Alter Table dbo.Parameters
	Add ObsAdicionales5 varchar(500) null
Alter Table dbo.Parameters
	Add ObsAdicionales6 varchar(500) null
Alter Table dbo.Parameters
	Add PrnNum int not null default(1)
Alter Table dbo.Parameters
	Add ResNum int not null default(1)
GO
Alter Table dbo.Parameters
	Add PerAvgCtrlProd int not null default(5)
GO


Alter Table [dbo].[Parameters]
	Add GS1CodePack varchar(3) not null default('415')
Alter Table [dbo].[Parameters]
	Add GS1CodeCant varchar(2) not null default('37')
Alter Table [dbo].[Parameters]
	Add GS1CodeSerie varchar(2) not null default('21')
Alter Table [dbo].[Parameters]
	Add GLN char(13) not null default('')
GO
Alter Table [256DRO].[dbo].[Parameters]
	Add SNTShipments Bit Not Null Default(1)
Alter Table [256DRO].[dbo].[Parameters]
	Add SNTUnlook Bit Not Null Default(0)
GO

alter TABLE dbo.pARAMETERS
ADD CtrlGlnPedidos bit not null default(1)
alter TABLE dbo.pARAMETERS
ADD CtrlGlnEnvios bit not null default(0)
GO



Update [256DRO].dbo.Parameters 
	Set SNTDateIni='20170101',SNTMaxTransmits=1000,GastoAdmFactura=150,GastoAdmCheques=250,
		SNTPassword=EncryptByPassPhrase('Serre-Montauban 24 de julio de 1916','TRAZA1605'),
		SNTShipments=1,SNTUnlock=0,GLN='7798168090003'
	From [256DRO].dbo.Parameters
GO


Select SNTDateIni,SNTMaxTransmits,GastoAdmFactura,GastoAdmCheques,
	SNTPassword=Convert(varchar(257),DecryptByPassPhrase(
			'Serre-Montauban 24 de julio de 1916',SNTPassword)) 
	From dbo.Parameters
GO

Update dbo.Parameters 
	Set ObsAdicionales1='Los cheques deben emitirse a la orden de',
		ObsAdicionales2='Vencido el plazo de pago se devengará un interes punitorio equivalente a 2 (dos) veces la tasa activa para operaciones de descuentos de documentos a 30 (treinta) días del Banco Nacion capitalizable mensualmente mas 150.00 $ por gastos administrativos.',
		ObsAdicionales3='Para todos los efectos judiciales derivados de la presente las partes se someten a la juridiscción de los tribunales ordinarios de Rosario (Santa Fe) con renuncia a cualquier otro fuero inclusive el federal.',
		ObsAdicionales4='(F) Cadena de Frio, (T) Temperatura Controlada, (E) Estupefaciente, (P) Psicofarmacos, (S) Informados al SNT',
		ObsAdicionales5='',
		ObsAdicionales6='IMPORTE A ABONAR POR PAGO ANTES DEL ',
		wsAfipFElect=1
	From dbo.Parameters
GO

Alter Table [dbo].[Parameters]
	Add [StockCri] [int] NOT NULL DEFAULT(0)


Update dbo.Parameters Set StockCri=10,ProUpdDays=30
GO

Alter Table dbo.Parameters
	Add DaysBud int not null default(3)
GO
Alter Table dbo.Parameters
	Add [PAdjPrec] [SmallMoney] NOT NULL DEFAULT (0)
GO
Alter Table dbo.Parameters
	Add [DiscDrog] [SmallMoney] NOT NULL DEFAULT (0)
Alter Table dbo.Parameters
	Add [DaysUpdCostTroq] [int] NOT NULL DEFAULT (0)
Alter Table dbo.Parameters
	Add [DaysUpdCostHosp] [int] NOT NULL DEFAULT (0)
Alter Table dbo.Parameters
	Add [PerVarPrice] [int] NOT NULL DEFAULT (0)
GO
Alter Table dbo.Parameters
	Add [DayVarPrice] [int] NOT NULL DEFAULT (0)
GO

Alter Table dbo.Parameters
	Add [DaysDel] [int] NOT NULL DEFAULT (0)
GO
Alter Table dbo.Parameters
	Add [ExpMonth] [int] NOT NULL DEFAULT (0)
GO
