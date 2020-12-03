IF EXISTS (select * from INFORMATION_SCHEMA.TABLES
	WHERE TABLE_NAME = 'AnmatLaboratorios' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[AnmatLaboratorios]
GO
CREATE TABLE [snt].[AnmatLaboratorios](
	[GLN] [snt].[GLN] NOT NULL,
	[Descripcion] [nvarchar](250) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_snt.AnmatLaboratorios] PRIMARY KEY CLUSTERED 
([GLN] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES
	WHERE TABLE_NAME = 'AnmatMonodrogas' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[AnmatMonodrogas]
GO
CREATE TABLE [snt].[AnmatMonodrogas](
	[MonodrogaID] [int] NOT NULL,
	[Descripcion] [nvarchar](250) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_snt.AnmatMonodrogas] PRIMARY KEY CLUSTERED 
([MonodrogaID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES
	WHERE TABLE_NAME = 'AnmatGtinMonodrogas' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[AnmatGtinMonodrogas]
GO
CREATE TABLE [snt].[AnmatGtinMonodrogas](
	[GTIN] [pro].[GTIN] NOT NULL,
	[MonodrogaID] [int] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_snt.AnmatGtinMonodrogas] PRIMARY KEY CLUSTERED 
([GTIN] ASC, [MonodrogaID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES
	WHERE TABLE_NAME = 'AnmatDisposiciones' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[AnmatDisposiciones]
GO
CREATE TABLE [snt].[AnmatDisposiciones](
	[DisposicionID] [int] IDENTITY(1,1) NOT NULL,
	[Descripcion] [nvarchar](250) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_snt.AnmatDisposiciones] PRIMARY KEY CLUSTERED 
([DisposicionID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Set Identity_Insert [snt].[AnmatDisposiciones] On
Insert Into [snt].[AnmatDisposiciones]
	(DisposicionID,Descripcion,CreUser) Values (1,'FUERA DE DISPOSICION','MC')
Set Identity_Insert [snt].[AnmatDisposiciones] Off
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES
	WHERE TABLE_NAME = 'AnmatFormasFarmaceutica' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[AnmatFormasFarmaceutica]
GO
CREATE TABLE [snt].[AnmatFormasFarmaceutica](
	[FormaID] [int] IDENTITY(1,1) NOT NULL,
	[Descripcion] [nvarchar](250) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_snt.AnmatFormasFarmaceutica] PRIMARY KEY CLUSTERED 
([FormaID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES
	WHERE TABLE_NAME = 'AnmatMedicamentos' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[AnmatMedicamentos]
GO
CREATE TABLE [snt].[AnmatMedicamentos](
	[GTIN] [pro].[GTIN] NOT NULL,
	[Descripcion] [nvarchar](250) NOT NULL,
	[Presentcion] [nvarchar](250) NOT NULL,
	[GLN] [snt].[GLN] NOT NULL,
	[DisposicionID] [int] NOT NULL,
	[FormaID] [int] NOT NULL,
	[Unidades] [int] NOT NULL,
	[FechaAlta] [nvarchar](250) NOT NULL,
	[FechaModi] [nvarchar](250) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_snt.AnmatMedicamentos] PRIMARY KEY CLUSTERED 
([GTIN] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES
	WHERE TABLE_NAME = 'AnmatLocalidades' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[AnmatLocalidades]
GO
CREATE TABLE [snt].[AnmatLocalidades](
	[LocalidadID] [int] NOT NULL,
	[Nombre] [nvarchar](250) NOT NULL,
	[CodigoPostal] [nvarchar](250) NOT NULL,
	[ProvinceID] [gen].[ProvinceID] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_snt.AnmatLocalidades] PRIMARY KEY CLUSTERED 
([LocalidadID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES
	WHERE TABLE_NAME = 'AnmatAgentes' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[AnmatAgentes]
GO
CREATE TABLE [snt].[AnmatAgentes](
	[GLN] [snt].[GLN] NOT NULL,
	[Nombre] [nvarchar](250) NOT NULL,
	[ATypeID] [snt].[ATypeID] NOT NULL,
	[Cuit] [acc].[Cuit] NOT NULL,
	[LocalidadID] [int] NOT NULL,
	[Direccion] [nvarchar](250) NOT NULL,
	[Numero] [nvarchar](250) NOT NULL,
	[EntreCalle1] [nvarchar](250) NOT NULL,
	[EntreCalle2] [nvarchar](250) NOT NULL,
	[CodigoPostal] [nvarchar](250) NOT NULL,
	[Telefono] [nvarchar](250) NOT NULL,
	[Email] [nvarchar](250) NOT NULL,
	[FechaAlta] [nvarchar](250) NOT NULL,
	[FechaModi] [nvarchar](250) NOT NULL,
	[FechaBaja] [nvarchar](250) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_snt.AnmatAgentes] PRIMARY KEY CLUSTERED 
([GLN] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES
	WHERE TABLE_NAME = 'AnmatStock' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[AnmatStock]
GO
CREATE TABLE [snt].[AnmatStock](
	[GTIN] [pro].[GTIN] NOT NULL,
	[NumeroSerial] [varchar](20) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
 CONSTRAINT [PK_snt.AnmatStock] PRIMARY KEY CLUSTERED 
([GTIN] ASC, [NumeroSerial] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES
	WHERE TABLE_NAME = 'AnmatTransaccionesNoConfirmadas' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[AnmatTransaccionesNoConfirmadas]
GO
CREATE TABLE [snt].[AnmatTransaccionesNoConfirmadas](
	[TransNum] [snt].[TransNum] NOT NULL,
	[TransNumGlobal] [snt].[TransNum] NOT NULL,
	[GLNOrigen] [snt].[GLN] NOT NULL,
	[RazonSocialOrigen] [nvarchar](250) NOT NULL,
	[GLNDestino] [snt].[GLN] NOT NULL,
	[RazonSocialDestino] [nvarchar](250) NOT NULL,
	[GTIN] [pro].[GTIN] NOT NULL,
	[NumeroSerial] [varchar](20) NOT NULL,
	[Vencimiento] [nvarchar](250) NOT NULL,
	[Lote] [nvarchar](250) NOT NULL,
	[FechaTransaccion] [nvarchar](250) NOT NULL,
	[id_evento] [nvarchar](250) NOT NULL,
	[d_evento] [nvarchar](250) NOT NULL,
	[f_evento] [nvarchar](250) NOT NULL,
	[n_remito] [char](20) NOT NULL,
	[n_factura] [char](20) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
 CONSTRAINT [PK_snt.AnmatTransaccionesNoConfirmadas] PRIMARY KEY CLUSTERED 
([TransNum] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

