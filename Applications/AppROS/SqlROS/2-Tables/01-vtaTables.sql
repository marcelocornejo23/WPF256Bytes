Create Schema vta
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Pedidos' AND TABLE_SCHEMA = 'vta')
    DROP TABLE  [vta].[Pedidos]
GO

CREATE TABLE [vta].[Pedidos](
	[DocID] [int] IDENTITY(1,1) NOT NULL,
	[PedidoID] [varchar](50) NOT NULL,
	[CustomerID] [int] NOT NULL,
	[AgentID] [int] NOT NULL,
	[InvTypeID] [int] NOT NULL,
	[FacTypeID] [int] NOT NULL,
	[DesType] [char](2) NOT NULL,
	[DesID] [int] NOT NULL,
	[DispensaDate] [date] NOT NULL,
	[PriceType] [tinyint] NOT NULL Default(2),
	[FileID] [int] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_vta.Pedidos] PRIMARY KEY CLUSTERED 
(	[DocID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PedidosProductos' AND TABLE_SCHEMA = 'vta')
    DROP TABLE  [vta].[PedidosProductos]
GO

CREATE TABLE [vta].[PedidosProductos](
	[DocID] [int] NOT NULL,
	[ProductID] [int] NOT NULL,
	[Quantity] [int] NOT NULL,
	[APE] [bit] NOT NULL Default(0),
	[Cobertura] [decimal](6, 2) NOT NULL Default(0),
	[UnitPrice] [money] NOT NULL Default(0),
	[Disc1] [decimal](19, 7) NOT NULL Default(0),
	[Disc2] [decimal](9, 2) NOT NULL Default(0),
 CONSTRAINT [PK_vta.PedidosProductos] PRIMARY KEY CLUSTERED 
(	[DocID] ASC, [ProductID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
