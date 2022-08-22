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

Create Or Alter Trigger [snt].[fiAnmatMedicamentos] On [snt].[AnmatMedicamentos] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pro].[Products]
			Set DisposicionID=z.DisposicionID,SNTInf=z.SNTInf
			From [pro].[Products] y,
			(Select Gtin,DisposicionID,
				SNTInf=case when DisposicionID=1 then 0 else 1 end
				From Inserted) z
			Where y.Gtin=z.Gtin
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Trigger [snt].[fuAnmatMedicamentos] On [snt].[AnmatMedicamentos] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pro].[Products]
			Set DisposicionID=z.DisposicionID,SNTInf=z.SNTInf
			From [pro].[Products] y,
			(Select i.Gtin,i.DisposicionID,
				SNTInf=case when i.DisposicionID=1 then 0 else 1 end
				From Inserted i
				Left Outer Join Deleted d On i.Gtin=d.Gtin
				Where i.DisposicionID<>d.DisposicionID) z
			Where y.Gtin=z.Gtin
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

Create or Alter Trigger [snt].[fuAnmatAgentes] On [snt].[AnmatAgentes] For Update As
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
				SNTDateModi=z.FechaModi,SNTDateBaja=z.FechaBaja,
				Active=case when y.ExcepVentas=1 or y.ExcepCompras=1 then y.Active else z.Active end,
				UpdUser=z.UpdUser,UpdDate=getdate()
			From [snt].[Agents] y,
			(Select Gln,ATypeID,FechaAlta,FechaModi,FechaBaja,Active,
				UpdUser,UpdDate
				From Inserted) z
			Where y.Gln=z.Gln and
				(y.ATypeID<>z.ATypeID or y.Active<>z.Active
					or y.SNTDateAlta<>z.FechaAlta
					or y.SNTDateModi<>z.FechaModi
					or y.SNTDateBaja<>z.FechaBaja)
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
	WHERE TABLE_NAME = 'AnmatEstadoStock' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[AnmatEstadoStock]
GO
CREATE TABLE [snt].[AnmatEstadoStock](
	[EstadoID] [tinyint] NOT NULL,
	[Descripcion] [nvarchar](250) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_snt.AnmatEstadoStock] PRIMARY KEY CLUSTERED 
([EstadoID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Insert Into [snt].[AnmatEstadoStock]
	(EstadoID,Descripcion) Values (1,'INACTIVO EN DROGUERIA')
Insert Into [snt].[AnmatEstadoStock]
	(EstadoID,Descripcion) Values (2,'ACTIVO EN DROGUERIA')
Insert Into [snt].[AnmatEstadoStock]
	(EstadoID,Descripcion) Values (3,'NO ENCUENTRADO EN DROGUERIA')
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES
	WHERE TABLE_NAME = 'AnmatStockControl' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[AnmatStockControl]
GO
CREATE TABLE [snt].[AnmatStockControl](
	[GTIN] [pro].[GTIN] NOT NULL,
	[NumeroSerial] [varchar](20) NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[EstadoID] [tinyint] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_snt.AnmatStockControl] PRIMARY KEY CLUSTERED 
([GTIN] ASC, [NumeroSerial] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES
	WHERE TABLE_NAME = 'AnmatStockControlTransacciones' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[AnmatStockControlTransacciones]
GO
CREATE TABLE [snt].[AnmatStockControlTransacciones](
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
 CONSTRAINT [PK_snt.AnmatStockControlTransacciones] PRIMARY KEY CLUSTERED 
([TransNum] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Create Or Alter Trigger [snt].[fiAnmatStock] On [snt].[AnmatStock] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [snt].[AnmatStockControl]
			(GTIN,NumeroSerial,SerialID,EstadoID)
			Select a.GTIN,a.NumeroSerial,b.SerialID,EstadoID=1
			From Inserted a
			Left Outer Join [pro].[vProdSeries] b On a.Gtin=b.Gtin	
				and a.NumeroSerial=b.NumeroSerial
			Where b.NumeroSerial is not null and b.Active=0
			--stock en drogueria activo y no presente en anmat
			Union
			Select a.Gtin,a.NumeroSerial,a.SerialID,EstadoID=2
			From [pro].[vProdSeries] a
			Left Outer Join Inserted b On a.Gtin=b.Gtin	
				and a.NumeroSerial=b.NumeroSerial
			Where a.SNTInf=1 and a.Active=1 and b.NumeroSerial is null
			--stock anmat, productos no encontrados en drogueria
			Union
			Select a.GTIN,a.NumeroSerial,SerialID=0,EstadoID=3
			From Inserted a
			Left Outer Join [pro].[vProdSeries] b On a.Gtin=b.Gtin	
				and a.NumeroSerial=b.NumeroSerial
			Where b.NumeroSerial is null
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Trigger [snt].[fdAnmatStock] On [snt].[AnmatStock] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [snt].[AnmatStockControl]
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
