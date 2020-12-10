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
	[Presentacion] [nvarchar](250) NOT NULL,
	[GLN] [snt].[GLN] NOT NULL,
	[DisposicionID] [int] NOT NULL,
	[FormaID] [int] NOT NULL,
	[Unidades] [int] NOT NULL,
	[FechaAlta] [date] NULL,
	[FechaModi] [date] NULL,
	[Active] [bit] NOT NULL DEFAULT(1),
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
	WHERE TABLE_NAME = 'AnmatProvincias' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[AnmatProvincias]
GO
CREATE TABLE [snt].[AnmatProvincias](
	[ProvinciaID] [int] NOT NULL,
	[Nombre] [nvarchar](30) NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_snt.AnmatProvincias] PRIMARY KEY CLUSTERED 
([ProvinciaID] ASC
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
	[ProvinciaID] [int] NOT NULL,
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
	WHERE TABLE_NAME = 'AnmatStock' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[AnmatStock]
GO
CREATE TABLE [snt].[AnmatStock](
	[GTIN] [pro].[GTIN] NOT NULL,
	[NumeroSerial] [varchar](20) NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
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
	[FechaTransaccion] [DateTime] NOT NULL,
	[id_evento] [nvarchar](250) NOT NULL,
	[d_evento] [nvarchar](250) NOT NULL,
	[FechaEvento] [DateTime] NOT NULL,
	[n_remito] [char](20) NOT NULL,
	[n_factura] [char](20) NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_snt.AnmatTransaccionesNoConfirmadas] PRIMARY KEY CLUSTERED 
([TransNum] ASC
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
	[ProvinciaID] [int] NOT NULL,
	[Direccion] [nvarchar](250) NOT NULL,
	[Numero] [nvarchar](250) NOT NULL,
	[EntreCalle1] [nvarchar](250) NOT NULL,
	[EntreCalle2] [nvarchar](250) NOT NULL,
	[CodigoPostal] [nvarchar](250) NOT NULL,
	[Telefono] [nvarchar](250) NOT NULL,
	[Email] [nvarchar](250) NOT NULL,
	[FechaAlta] [date] NULL,
	[FechaModi] [date] NULL,
	[FechaBaja] [date] NULL,
	[Active] [bit] NOT NULL DEFAULT(1),
	[Agente] [bit] NOT NULL DEFAULT(0),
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

Create Or Alter Trigger [snt].[fiAnmatAgentes] On [snt].[AnmatAgentes] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [snt].[AnmatAgentes]	
			Set Agente=1
			From [snt].[AnmatAgentes] y,
			(Select i.GLN
				From Inserted i
				Left Outer Join [snt].[Agents] b On i.Gln=b.Gln
				Where b.GLN is not null) z
			Where y.GLN=z.GLN
		Update [snt].[Agents]
			Set ATypeID=z.ATypeID,SNTDateAlta=z.FechaAlta,
				SNTDateModi=z.FechaModi,SNTDateBaja=z.FechaBaja
			From [snt].[Agents] y,
			(Select Gln,ATypeID,FechaAlta,FechaModi,FechaBaja From Inserted) z
			Where y.Gln=z.Gln
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Trigger [snt].[fuAnmatAgentes] On [snt].[AnmatAgentes] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [snt].[Agents]
			(Name,Active,ATypeID,Gln,TaxName,Cuit,
				Email,Phone,AddressNote,CityID,CreUser)
			Select i.Nombre,i.Active,i.ATypeID,i.Gln,i.Nombre,i.Cuit,
				Email=case when len(rtrim(i.Email))>200 
					then substring(i.Email,1,200) else i.Email end,
				Phone=case when len(rtrim(i.Telefono))>200 
					then substring(i.Telefono,1,200) else i.Telefono end,
				AddressNote=case when 
					len(rtrim(i.Direccion)+' '+rtrim(i.Numero)+' '+
					rtrim(isnull(b.Nombre,''))+' '+isnull(d.ProvCode,'')+' '+
					rtrim(i.EntreCalle1)+' '+rtrim(i.EntreCalle2))>200 then
					substring(rtrim(i.Direccion)+' '+rtrim(i.Numero)+' '+
					rtrim(isnull(b.Nombre,''))+' '+isnull(d.ProvCode,'')+' '+
					rtrim(i.EntreCalle1)+' '+rtrim(i.EntreCalle2),1,200) else
					rtrim(i.Direccion)+' '+rtrim(i.Numero)+' '+
					rtrim(isnull(b.Nombre,''))+' '+isnull(d.ProvCode,'')+' '+
					rtrim(i.EntreCalle1)+' '+rtrim(i.EntreCalle2) end,
					CityID=0,i.CreUser
				From Inserted i
				Left Outer Join [snt].[AnmatLocalidades] b On i.LocalidadID=b.LocalidadID
				Left Outer Join [snt].[AnmatProvincias] c On i.ProvinciaID=c.ProvinciaID
				Left Outer Join [gen].[Provinces] d On rtrim(c.Nombre)=rtrim(d.Name)
				Left Outer Join [snt].[Agents] z On i.GLN=z.GLN
				Where i.Agente=1 and z.AgentID is null
		Update [snt].[Agents]
			Set ATypeID=z.ATypeID,SNTDateAlta=z.FechaAlta,
				SNTDateModi=z.FechaModi,SNTDateBaja=z.FechaBaja
			From [snt].[Agents] y,
			(Select Gln,ATypeID,FechaAlta,FechaModi,FechaBaja From Inserted) z
			Where y.Gln=z.Gln
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES
	WHERE TABLE_NAME = 'AnmatTransaccionesAlertadas' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[AnmatTransaccionesAlertadas]
GO
CREATE TABLE [snt].[AnmatTransaccionesAlertadas](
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
	[FechaTransaccion] [DateTime] NOT NULL,
	[id_evento] [nvarchar](250) NOT NULL,
	[d_evento] [nvarchar](250) NOT NULL,
	[FechaEvento] [DateTime] NOT NULL,
	[n_remito] [char](20) NOT NULL,
	[n_factura] [char](20) NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_snt.AnmatTransaccionesAlertadas] PRIMARY KEY CLUSTERED 
([TransNum] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO


