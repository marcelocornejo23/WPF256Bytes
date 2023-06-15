Create Schema aut
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ArchivosAdministradoras' AND TABLE_SCHEMA = 'aut')
    DROP TABLE  [aut].[ArchivosAdministradoras]
GO

CREATE TABLE [aut].[ArchivosAdministradoras](
	[FileAdmID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_aut.ArchivosAdministradoras] PRIMARY KEY CLUSTERED 
(	[FileAdmID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ArchivosOperaciones' AND TABLE_SCHEMA = 'aut')
    DROP TABLE  [aut].[ArchivosOperaciones]
GO

CREATE TABLE [aut].[ArchivosOperaciones](
	[FileOperID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_aut.ArchivosOperaciones] PRIMARY KEY CLUSTERED 
(	[FileOperID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ArchivosTipos' AND TABLE_SCHEMA = 'aut')
    DROP TABLE  [aut].[ArchivosTipos]
GO

CREATE TABLE [aut].[ArchivosTipos](
	[FileTypeID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_aut.ArchivosTipos] PRIMARY KEY CLUSTERED 
(	[FileTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Archivos' AND TABLE_SCHEMA = 'aut')
    DROP TABLE  [aut].[Archivos]
GO

CREATE TABLE [aut].[Archivos](
	[FileID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [dbo].[Active] NOT NULL,
	[FileAdmID] [int] NOT NULL,
	[FileOperID] [tinyint] NOT NULL,
	[FileTypeID] [tinyint] NOT NULL,
	[Extensiones] [varchar](20) NOT NULL,
	[Delimitador] [char](1) NOT NULL Default(''),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_aut.Archivos] PRIMARY KEY CLUSTERED 
(	[FileID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ArchivosCampos' AND TABLE_SCHEMA = 'aut')
    DROP TABLE  [aut].[ArchivosCampos]
GO

CREATE TABLE [aut].[ArchivosCampos](
	[FieldID] [int] IDENTITY(1,1) NOT NULL,
	[FileID] [int] NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[OrdNum] [tinyint] NOT NULL,
	[Position] [int] NOT NULL default(0),
	[Length] [int] NOT NULL default(0),
	[Format] [varchar](50) NOT NULL Default(''),
	[Note] [varchar](250) NOT NULL Default(''),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_aut.ArchivosCampos] PRIMARY KEY CLUSTERED 
(	[FieldID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ArchivosConvenios' AND TABLE_SCHEMA = 'aut')
    DROP TABLE  [aut].[ArchivosConvenios]
GO

CREATE TABLE [aut].[ArchivosConvenios](
	[FileConvID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [dbo].[Active] NOT NULL,
	[FileID] [int] NOT NULL,
	[IdFileName] [varchar](20) NOT NULL default(''),
	[IdField1] [int] NOT NULL default(0),
	[IdValue1] [varchar](100) NOT NULL default(''),
	[IdField2] [int] NOT NULL default(0),
	[IdValue2] [varchar](100) NOT NULL default(''),
	[InvTypeID] [int] NOT NULL,
	[EntityID] [int] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_aut.ArchivosConvenios] PRIMARY KEY CLUSTERED 
(	[FileConvID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UX_aut.ArchivosConvenios] UNIQUE NONCLUSTERED 
(	[IdFileName] ASC, [IdField1] Asc, [IdValue1] ASC,[IdField2] ASC, [IdValue2] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS(SELECT 1 from sys.views where name='vArchivos' and type='v')
	DROP VIEW [aut].[vArchivos]
GO

Create View [aut].[vArchivos]
As
Select a.FileID,a.Name,a.Active,
	a.FileAdmID,FileAdmName=isnull(b.Name,''),
	a.FileOperID,FileOperName=isnull(c.Name,''),
	a.FileTypeID,FileTypeName=isnull(d.Name,''),
	a.Extensiones,a.Delimitador,
	a.UpdUser,a.UpdDate,a.CreUSer,a.CreDate
	From [aut].[Archivos] a
	Left Outer Join [aut].[ArchivosAdministradoras] b On a.FileAdmID=b.FileAdmID
	Left Outer Join [aut].[ArchivosOperaciones] c On a.FileOperID=c.FileOperID
	Left Outer Join [aut].[ArchivosTipos] d On a.FileTypeID=d.FileTypeID
GO


IF EXISTS(SELECT 1 from sys.views where name='vArchivosConvenios' and type='v')
	DROP VIEW [aut].[vArchivosConvenios]
GO

Create View [aut].[vArchivosConvenios]
As
Select a.FileConvID,a.Name,a.Active,a.FileID,FileName=b.Name,
	b.FileAdmID,b.FileAdmName,b.FileOperID,b.FileOperName,
	b.FileTypeID,b.FileTypeName,b.Extensiones,b.Delimitador,
	a.InvTypeID,a.EntityID,a.IdFileName,
	a.IdField1,IdField1Name=isnull(c.Name,''),a.IdValue1,
	a.IdField2,IdField2Name=isnull(d.Name,''),a.IdValue2,
	a.UpdUser,a.UpdDate,a.CreUSer,a.CreDate
	From [aut].[ArchivosConvenios] a
	Left Outer Join [aut].[vArchivos] b On a.FileID=b.FileID
	Left Outer Join [aut].[ArchivosCampos] c On a.IdField1=c.FieldID
	Left Outer Join [aut].[ArchivosCampos] d On a.IdField2=d.FieldID
GO


IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ArchivosVentasPedidos' AND TABLE_SCHEMA = 'aut')
    DROP TABLE  [aut].[ArchivosVentasPedidos]
GO

CREATE TABLE [aut].[ArchivosVentasPedidos](
	[FileID] [int] NOT NULL,
	[OSocID] [int] NOT NULL,
	[Receta] [int] NOT NULL,
	[RecDate] [int] NOT NULL,
	[Autorizacion] [int] NOT NULL,
	[AutDate] [int] NOT NULL,
	[APE] [int] NOT NULL,
	[Codificado] [int] NOT NULL,

	[AgentCode] [int] NOT NULL,
	[AgentName] [int] NOT NULL,
	[MemberCode] [int] NOT NULL,
	[MemberName] [int] NOT NULL,
	[Sexo] [int] NOT NULL,
	[DNI] [int] NOT NULL,
	[CUIL] [int] NOT NULL,
	[PhysicianCode] [int] NOT NULL,
	[PhysicianName] [int] NOT NULL,
	[MatriculaNacional] [int] NOT NULL,
	[ProvinciaID] [int] NOT NULL,
	[MatriculaProvincial] [int] NOT NULL,
	[DiagnoseCode] [int] NOT NULL,
	[DiagnoseName] [int] NOT NULL,
	[ProdCode] [int] NOT NULL,
	[Producto] [int] NOT NULL,
	[Quantity] [int] NOT NULL,
	[Price] [int] NOT NULL,
	[AlfaBetaID] [int] NOT NULL,
	[DrugID] [int] NOT NULL,
	[DrugName] [int] NOT NULL,
	[DosageID] [int] NOT NULL,
	[DosageName] [int] NOT NULL,
	[MUnitID] [int] NOT NULL,
	[MUnitName] [int] NOT NULL,
	[Potencia] [int] NOT NULL,
	[Gtin] [int] NOT NULL,
	[BarCode] [int] NOT NULL,
	[Troquel] [int] NOT NULL,
	[GenCode] [int] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_aut.ArchivosVentasPedidos] PRIMARY KEY CLUSTERED 
(	[FileID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


