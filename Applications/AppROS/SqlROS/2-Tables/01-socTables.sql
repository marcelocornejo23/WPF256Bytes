Create Schema soc
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Administradoras' AND TABLE_SCHEMA = 'soc')
    DROP TABLE  [soc].[Administradoras]
GO

CREATE TABLE [soc].[Administradoras](
	[AdmID] [int] IDENTITY(1,1)  NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [dbo].[Active] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_soc.Administradoras] PRIMARY KEY CLUSTERED 
(	[AdmID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ObrasSociales' AND TABLE_SCHEMA = 'soc')
    DROP TABLE  [soc].[ObrasSociales]
GO

CREATE TABLE [soc].[ObrasSociales](
	[OSocID] [int]  NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Description] [varchar](250) NOT NULL,
	[Acronym] [varchar](20) NOT NULL,
	[Active] [dbo].[Active] NOT NULL,
	[RNOS] [varchar](10) NOT NULL,
	[AdmID] [int]  NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_soc.ObrasSociales] PRIMARY KEY CLUSTERED 
(	[OSocID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UX_soc.ObrasSociales] UNIQUE NONCLUSTERED 
(	[RNOS] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Medicos' AND TABLE_SCHEMA = 'soc')
    DROP TABLE  [soc].[Medicos]
GO

CREATE TABLE [soc].[Medicos](
	[PhysicianID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [dbo].[Active] NOT NULL,
	[OSocID] [int] NOT NULL,
	[PhysicianCode] [varchar](20) NOT NULL,
	[MatriculaNacional] [varchar](20) NOT NULL,
	[ProvinciaID] [int] NOT NULL,
	[MatriculaProvincial] [varchar](20) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_soc.Medicos] PRIMARY KEY CLUSTERED 
(	[PhysicianID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Diagnosticos' AND TABLE_SCHEMA = 'soc')
    DROP TABLE  [soc].[Diagnosticos]
GO

CREATE TABLE [soc].[Diagnosticos](
	[DiagnoseID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [dbo].[Active] NOT NULL,
	[OSocID] [int] NOT NULL,
	[DiagnoseCode] [varchar](10) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_soc.Diagnosticos] PRIMARY KEY CLUSTERED 
(	[DiagnoseID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Afiliados' AND TABLE_SCHEMA = 'soc')
    DROP TABLE  [soc].[Afiliados]
GO

CREATE TABLE [soc].[Afiliados](
	[MemberID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [dbo].[Active] NOT NULL,
	[OSocID] [int] NOT NULL,
	[MemberCode] [varchar](20) NOT NULL,
	[Sexo] [char](1) NOT NULL Default(''),
	[DNI] [varchar](8) NOT NULL Default(''),
	[CUIL] [varchar](11) NOT NULL Default(''),
	[Phone] [varchar](250) NOT NULL Default(''),
	[Codificado] [bit] NOT NULL Default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_soc.Afiliados] PRIMARY KEY CLUSTERED 
(	[MemberID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UX_soc.Afiliados] UNIQUE NONCLUSTERED 
(	[OSocID] ASC, [MemberCode] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Prescripciones' AND TABLE_SCHEMA = 'soc')
    DROP TABLE  [soc].[Prescripciones]
GO

CREATE TABLE [soc].[Prescripciones](
	[DesID] [int] IDENTITY(1,1) NOT NULL,
	[DesType] [char](2) NOT NULL Default('PM'),
	[OSocID] [int] NOT NULL,
	[Receta] [varchar](20) NOT NULL,
	[Autorizacion] [varchar](20) NOT NULL,
	[Registro] [int] NOT NULL,
	[MemberID] [int] NOT NULL,
	[APE] [bit] NOT NULL Default(0),
	[Codificado] [bit] NOT NULL Default(0),
	[RecDate] [date] NOT NULL,
	[AutDate] [date] NULL,
	[PhysicianID] [int] NOT NULL Default(0),
	[DiagnoseID] [int] NOT NULL Default(0),
	[DispensaDate] [date] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_soc.Prescripciones] PRIMARY KEY CLUSTERED 
(	[DesID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UX_soc.Prescripciones] UNIQUE NONCLUSTERED 
(	[OSocID] ASC, [Receta] ASC, [Autorizacion] ASC, [Registro] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO


IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PrescripcionesProductos' AND TABLE_SCHEMA = 'soc')
    DROP TABLE  [vta].[PrescripcionesProductos]
GO

CREATE TABLE [soc].[PrescripcionProductos](
	[DesID] [int] NOT NULL,
	[ProdCode] [varchar](100) NOT NULL Default(''),
	[Producto] [varchar](100) NOT NULL Default(''),
	[Quantity] [int] NOT NULL,
	[APE] [bit] NOT NULL Default(0),
	[Price] [money] NOT NULL Default(0),
	[AlfaBetaID] [int] NOT NULL Default(0),
	[DrugID] [int] NOT NULL Default(0),
	[DosageID] [int] NOT NULL Default(0),
	[MUnitID] [int] NOT NULL Default(0),
	[Potencia] [varchar](20) NOT NULL Default(''),
	[Gtin] [varchar](14) NOT NULL Default(''),
	[BarCode] [varchar](13) NOT NULL Default(''),
	[Troquel] [varchar](8) NOT NULL Default(''),
	[GenCode] [varchar](30) NOT NULL Default(''),
 CONSTRAINT [PK_soc.PrescripcionesProductos] PRIMARY KEY CLUSTERED 
 (	[DesID] ASC, [ProdCode] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UX_soc.PrescripcionesProductos] UNIQUE NONCLUSTERED 
(	[DesID] ASC, [AlfaBetaID] ASC, [DrugID] ASC, [DosageID] ASC,
	[MUnitID] ASC, [Potencia] ASC, 
	[Troquel] ASC, [Gtin] ASC, [BarCode] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

