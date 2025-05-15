IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Respuesta03S' AND TABLE_SCHEMA = 'soc')
    DROP TABLE  [soc].[Respuesta03S]
GO
CREATE TABLE [soc].[Respuesta03S](
	[MsgID] [varchar](120) NOT NULL,
	[Credencial] [varchar](100) NOT NULL,
	[Fecha] [char](8) NOT NULL,
	[Hora] [varchar](10) NOT NULL,
	[PrestadorCuit] [varchar](11) NOT NULL,
	[RtaCod] [varchar](100) NOT NULL,
	[RtaDescripcion] [varchar](max) NOT NULL,
	[NroReferencia] [varchar](100) NOT NULL,
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_soc.Respuesta03S] PRIMARY KEY CLUSTERED 
(	[MsgID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Respuesta03SRecetas' AND TABLE_SCHEMA = 'soc')
    DROP TABLE  [soc].[Respuesta03SRecetas]
GO
CREATE TABLE [soc].[Respuesta03SRecetas](
	[MsgID] [varchar](120) NOT NULL,
	[FormularioNumero] [varchar](50) NOT NULL,
	[FormularioFecha] [char](8) NOT NULL,
	[FormularioTipo] [varchar](100) NOT NULL,
	[FormularioSerie] [varchar](100) NOT NULL,
	[NroReceta] [varchar](50) NOT NULL,
	[Prescriptor] [varchar](300) NOT NULL,
 CONSTRAINT [PK_soc.Respuesta03SRecetas] PRIMARY KEY CLUSTERED 
(	[MsgID] ASC, [FormularioNumero] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO


IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Respuesta03SRecetasDetalle' AND TABLE_SCHEMA = 'soc')
    DROP TABLE  [soc].[Respuesta03SRecetasDetalle]
GO
CREATE TABLE [soc].[Respuesta03SRecetasDetalle](
	[MsgID] [varchar](120) NOT NULL,
	[FormularioNumero] [varchar](50) NOT NULL,
	[Item] [varchar](500) NOT NULL,
 CONSTRAINT [PK_soc.Respuesta03SRecetasDetalle] PRIMARY KEY CLUSTERED 
(	[MsgID] ASC, [FormularioNumero] ASC, [Item]  ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Respuesta03RRecetasProductos' AND TABLE_SCHEMA = 'soc')
    DROP TABLE  [soc].[Respuesta03RRecetasProductos]
GO
CREATE TABLE [soc].[Respuesta03RRecetasProductos](
	[MsgID] [varchar](120) NOT NULL,
	[FormularioNumero] [varchar](50) NOT NULL,
	[NroLinea] [int] NOT NULL,
	[GenericoPresentacion] [varchar](300) NOT NULL,
	[CantidadPrescripta] [int] NOT NULL,
	[DrogaCodigo] [varchar](10) NOT NULL,
	[DrogaDescripcion] [varchar](300) NOT NULL,
	[NroItem] [int] NOT NULL,
	[AlfaBeta] [int] NOT NULL,
	[CodTroquel] [varchar](10) NOT NULL,
	[CodBarras] [varchar](13) NOT NULL,
	[Descripcion] [varchar](300) NOT NULL,
	[Estado] [varchar](10) NOT NULL,
 CONSTRAINT [PK_soc.Respuesta03RRecetasProductos] PRIMARY KEY CLUSTERED 
(	[MsgID] ASC, [FormularioNumero] ASC, [NroLinea] ASC, [NroItem]  ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'RespuestaProductos' AND TABLE_SCHEMA = 'soc')
    DROP TABLE  [soc].[RespuestaProductos]
GO
CREATE TABLE [soc].[RespuestaProductos](
	[AlfaBeta] [int] NOT NULL,
	[CodTroquel] [varchar](10) NOT NULL,
	[CodBarras] [varchar](13) NOT NULL,
	[Descripcion] [varchar](300) NOT NULL,
 CONSTRAINT [PK_soc.RespuestaProductos] PRIMARY KEY CLUSTERED 
(	[AlfaBeta] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO