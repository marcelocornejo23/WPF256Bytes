IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Respuesta03S' AND TABLE_SCHEMA = 'soc')
    DROP TABLE  [soc].[Respuesta03S]
GO
CREATE TABLE [soc].[Respuesta03S](
	[IDMsj] [varchar](100) NOT NULL,
	[Fecha] [char](8) NOT NULL,
	[Hora] [varchar](10) NOT NULL,
	[PrestadorCuit] [varchar](11) NOT NULL,
	[RtaCod] [varchar](100) NOT NULL,
	[RtaDescripcion] [varchar](max) NOT NULL,
	[NroReferencia] [varchar](100) NOT NULL,
	[Credencial] [varchar](100) NOT NULL,
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_soc.Respuesta03S] PRIMARY KEY CLUSTERED 
(	[IDMsj] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Respuesta03SRecetas' AND TABLE_SCHEMA = 'soc')
    DROP TABLE  [soc].[Respuesta03SRecetas]
GO
CREATE TABLE [soc].[Respuesta03SRecetas](
	[IDMsj] [varchar](100) NOT NULL,
	[FormularioNumero] [varchar](50) NOT NULL,
	[FormularioFecha] [char](8) NOT NULL,
	[FormularioTipo] [varchar](100) NOT NULL,
	[FormularioSerie] [varchar](100) NOT NULL,
	[NroReceta] [varchar](50) NOT NULL,
	[Prescriptor] [varchar](300) NOT NULL,
 CONSTRAINT [PK_soc.Respuesta03SRecetas] PRIMARY KEY CLUSTERED 
(	[IDMsj] ASC, [FormularioNumero] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO


IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Respuesta03SRecetasDetalle' AND TABLE_SCHEMA = 'soc')
    DROP TABLE  [soc].[Respuesta03SRecetasDetalle]
GO
CREATE TABLE [soc].[Respuesta03SRecetasDetalle](
	[IDMsj] [varchar](100) NOT NULL,
	[FormularioNumero] [varchar](50) NOT NULL,
	[Item] [varchar](500) NOT NULL,
 CONSTRAINT [PK_soc.Respuesta03SRecetasDetalle] PRIMARY KEY CLUSTERED 
(	[IDMsj] ASC, [FormularioNumero] ASC, [Item]  ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
