IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Productos' AND TABLE_SCHEMA = 'igm')
    DROP TABLE  [igm].[Productos]
GO

CREATE TABLE [igm].[Productos](
	[CodigoAlfabeta] int NOT NULL,
	[CodigoBarras] char(13) NOT NULL,
	[Troquel] varchar(8) NOT NULL,
	[Descripcion] [varchar](100) NOT NULL Default(''),
	[Laboratorio] [varchar](50) NOT NULL Default(''),
	[Stock] int NOT NULL default(0),
	[Reservado] int NOT NULL default(0),
	[CantidadDisponible] As (Stock-Reservado) Persisted,
	[IdDisponibilidad] [int] NOT NULL default(0),
	[PrecioAFacturar] money NOT NULL default(0),
	[StoDate] [datetime] NULL,
	[SinFalta] [bit] NOT NULL Default(0),
	[NoComercializado] [bit] NOT NULL Default(0),
	[ProductID] [int] NOT NULL Default(0),
	[Active] [dbo].[Active],
	[Enabled] [dbo].[Enabled],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_igm.Productos] PRIMARY KEY CLUSTERED 
([CodigoAlfaBeta] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
