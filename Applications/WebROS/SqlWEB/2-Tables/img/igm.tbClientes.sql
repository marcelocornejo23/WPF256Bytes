IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Clientes' AND TABLE_SCHEMA = 'igm')
    DROP TABLE  [igm].[Clientes]
GO

CREATE TABLE [igm].[Clientes](
	[CodigoCliente] int NOT NULL,
	[CodigoFacturacion] [int] NOT NULL,
	[Descripcion] [varchar](100) NOT NULL Default(''),
	[Localidad] [varchar](50) NOT NULL Default(''),
	[Prv] [char](2) NOT NULL Default(''),
	[Direccion] [varchar](250) NOT NULL Default(''),
	[CustomerID] [int] NOT NULL Default(0),
	[Active] [dbo].[Active],
	[Enabled] [dbo].[Enabled],
	[Note] [varchar](250) NOT NULL Default(''),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_igm.Clientes] PRIMARY KEY CLUSTERED 
([CodigoCliente] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO