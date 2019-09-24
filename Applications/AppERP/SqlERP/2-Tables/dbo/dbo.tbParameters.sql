Alter Table dbo.Parameters
	Add IvaTasaID tinyint not null default(5) 
Alter Table dbo.Parameters
	Add IvaTasa money not null default(21.00)
Alter Table dbo.Parameters
	Add AccDeuID char(7) default('')
Alter Table dbo.Parameters
	Add AccAcrID char(7) default('')
Alter Table dbo.Parameters
	Add AccCheID char(7) default('')	-- cheque devuelto
Alter Table dbo.Parameters
	Add AccChrID char(7) default('')	-- cheque rechazado
Alter Table dbo.Parameters
	Add AccVarID char(7) default('')	--ajustes de centavos
Alter Table dbo.Parameters
	Add AccIbaID char(7) default('')	--iva credito fiscal banco
Alter Table dbo.Parameters
	Add AccCdtID char(7) default('')	--comision cheque devuelto depositado
Alter Table dbo.Parameters
	Add AccCdpID char(7) default('')	--comision cheque devuelto proprio
Alter Table dbo.Parameters
	Add AccIdcID char(7) default('')	--impuesto sobre debitos/creditos
Alter Table dbo.Parameters
	Add AccSirID char(7) default('')	--gasto bancario sircreb
Alter Table dbo.Parameters
	Add SirTasa money not null default(0)
GO
Update dbo.Parameters 
	Set AccCheID='1325000',AccVarID='1115000',AccIvaBID='1131100',
		AccCdtID='',AccCdpID='',AccIdcID=''
	From dbo.Parameters
GO

Alter Table dbo.Parameters
	Add ObsAdicionales1 varchar(500) not null default('')
Alter Table dbo.Parameters
	Add ObsAdicionales2 varchar(500) not null default('')
Alter Table dbo.Parameters
	Add ObsAdicionales3 varchar(500) not null default('')
Alter Table dbo.Parameters
	Add ObsAdicionales4 varchar(500) not null default('')
Alter Table dbo.Parameters
	Add ObsAdicionales5 varchar(500) not null default('')
Alter Table dbo.Parameters
	Add ObsAdicionales6 varchar(500) not null default('')
GO

