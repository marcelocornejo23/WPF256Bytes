IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Parameters' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Parameters]
GO

CREATE TABLE [dbo].[Parameters](
	[ParameterID] [tinyint] IDENTITY(1,1) NOT NULL,
	[SRVFileName] [varchar](100) NOT NULL DEFAULT(''),
	[SRVFilePath] [varchar](100) NOT NULL DEFAULT(''),
	[IvaTasaID] [acc].[IvaTasaID] NOT NULL,
	[IvaTasa] [smallmoney] NOT NULL,
	[IdcTasa] [smallmoney] NOT NULL,
	[SirTasa] [smallmoney] NOT NULL,
	[AccDeuID] [acc].[AccountID] NOT NULL,
	[AccAcrID] [acc].[AccountID] NOT NULL,
	[AccVarID] [acc].[AccountID] NOT NULL,
	[AccIbaID] [acc].[AccountID] NOT NULL,
	[AccCheID] [acc].[AccountID] NOT NULL,
	[AccSirID] [acc].[AccountID] NOT NULL,
	[AccChrID] [acc].[AccountID] NOT NULL,
	[BExpCdpID] [int] Default(0),
	[BExpCdtID] [int] Default(0),
	[BExpIdcID] [int] Default(0),
	[DaysTol] [int] Default(0),
	[PercExp] [smallmoney] NOT NULL,
	[ValDateMin] datetime NULL,
	[ValDateMax] datetime NULL,
	[wsAfipFElect] [bit] NOT NULL DEFAULT(0),
 CONSTRAINT [PK_dbo.Parameters] PRIMARY KEY CLUSTERED 
(	[ParameterID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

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
	Add AccCrgID char(7) default('')	--comision cheque recupero de gasto
Alter Table dbo.Parameters
	Add AccIdcID char(7) default('')	--impuesto sobre debitos/creditos
Alter Table dbo.Parameters
	Add AccSirID char(7) default('')	--gasto bancario sircreb
Alter Table dbo.Parameters
	Add SirTasa money not null default(0)
GO
Update dbo.Parameters 
	Set AccCheID='1325000',AccVarID='1115000',AccIvaBID='1131100',
		AccCdtID='',AccCdpID='',AccIdcID='',AccCrgID=''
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

