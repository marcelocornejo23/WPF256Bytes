IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Farmacias' AND TABLE_SCHEMA = 'igm')
    DROP TABLE  [igm].[Farmacias]
GO

CREATE TABLE [igm].[Farmacias](
	[IdCliente] varchar(10) NOT NULL,
	[IdPraxys] [int] NOT NULL,
	[Nombre] [varchar](100) NOT NULL Default(''),
	[Provincia] [varchar](20) NOT NULL Default(''),
	[Localidad] [varchar](50) NOT NULL Default(''),
	[Direccion] [varchar](250) NOT NULL Default(''),
	[CodigoPami] varchar(9) NOT NULL,
	[GLN] char(13) NOT NULL,
	[Cuit] char(11) NOT NULL,
	[UltimoPedido] date NULL,
	[CustomerID] [int] NOT NULL Default(0),
	[Active] [dbo].[Active],
	[Enabled] [dbo].[Enabled],
	[Note] [varchar](250) NOT NULL Default(''),
	[ERPVinculado] [bit] NOT NULL default(0),
	[ERPDiferencias] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_igm.Farmacias] PRIMARY KEY CLUSTERED 
([IdCliente] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
