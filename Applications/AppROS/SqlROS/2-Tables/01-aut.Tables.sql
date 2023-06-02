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
	[Format] [varchar](20) NOT NULL Default(''),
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

Insert Into  [aut].[ArchivosAdministradoras] (Name,CreUser) Values ('ROSFAR','MC')
Insert Into  [aut].[ArchivosAdministradoras] (Name,CreUser) Values ('CAMOYTE','MC')
Insert Into  [aut].[ArchivosAdministradoras] (Name,CreUser) Values ('COL.FARM.STA.FE','MC')
Insert Into  [aut].[ArchivosAdministradoras] (Name,CreUser) Values ('OSE','MC')
Insert Into  [aut].[ArchivosAdministradoras] (Name,CreUser) Values ('MEDIFE','MC')
GO
Insert Into [aut].[ArchivosOperaciones] (Name,CreUser) Values ('REGISTRO DE PEDIDOS','MC')
GO
Insert Into [aut].[ArchivosTipos] (Name,CreUser) Values ('TEXTO','MC')
Insert Into [aut].[ArchivosTipos] (Name,CreUser) Values ('EXCEL','MC')
GO
Insert Into [aut].[Archivos] (Name,Active,FileAdmID,FileOperID,FileTypeID,Extensiones,CreUser) Values ('PEDIDOS ESTANDARD ALFABETA',1,1,1,1,'TXT','MC')
Insert Into [aut].[Archivos] (Name,Active,FileAdmID,FileOperID,FileTypeID,Extensiones,CreUser) Values ('PEDIDOS ESTANDARD GENERICO',1,1,1,1,'TXT','MC')
Insert Into [aut].[Archivos] (Name,Active,FileAdmID,FileOperID,FileTypeID,Extensiones,CreUser) Values ('PEDIDOS CAMOYTE',1,2,1,1,'TXT','MC')
Insert Into [aut].[Archivos] (Name,Active,FileAdmID,FileOperID,FileTypeID,Extensiones,CreUser) Values ('PEDIDOS COL.FARM.STA.FE',1,3,1,1,'NOV','MC')
Insert Into [aut].[Archivos] (Name,Active,FileAdmID,FileOperID,FileTypeID,Extensiones,CreUser) Values ('PEDIDOS OSDE METRO',1,4,1,2,'XLS','MC')
Insert Into [aut].[Archivos] (Name,Active,FileAdmID,FileOperID,FileTypeID,Extensiones,CreUser) Values ('PEDIDOS OSDE INTERIOR',1,4,1,2,'XLS','MC')
Insert Into [aut].[Archivos] (Name,Active,FileAdmID,FileOperID,FileTypeID,Extensiones,CreUser) Values ('PEDIDOS MEDIFE',1,5,1,2,'XLS','MC')
GO
Insert Into [aut].[ArchivosCampos] (FileID,Name,OrdNum,CreUser) Values (5,'FILIAL',1,'MC')
Insert Into [aut].[ArchivosCampos] (FileID,Name,OrdNum,CreUser) Values (5,'DELEGACION',2,'MC')
Insert Into [aut].[ArchivosCampos] (FileID,Name,OrdNum,CreUser) Values (6,'FILIAL',1,'MC')
Insert Into [aut].[ArchivosCampos] (FileID,Name,OrdNum,CreUser) Values (6,'ORIGEN',2,'MC')
Insert Into [aut].[ArchivosCampos] (FileID,Name,OrdNum,CreUser) Values (7,'FACTURACION',1,'MC')
GO
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('PAMI',1,3,3,0,'PAMI',0,'',0,'','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('PAMI',0,3,4,0,'IOMA',0,'',0,'','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('PAMI337',1,3,113,0,'PAMI337',0,'',0,'','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('PAMILIC',1,3,186,0,'PAMILIC',0,'',0,'','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('IAPOS',1,4,5,0,'IAPOS',0,'',0,'','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('OSPAC',1,4,114,0,'ARTE DE CURAR',0,'',0,'','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('CAJA FORENSE',1,4,120,0,'CAJA FORENSE',0,'',0,'','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('DOSEP',1,4,205,0,'DOSEP',0,'',0,'','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('IPS CAMARA',1,2,119,11136,'PEDCAMARA',0,'',0,'','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('IPS COLEGIO',1,2,119,11137,'PEDCOLEGIO',0,'',0,'','MC')
GO
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('OSDE METRO',1,5,1,11134,'',1,'06',0,'','MC')
GO
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('OSDE 02 CORDOBA',1,6,1,1458,'',3,'200',4,'','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('OSDE 02 CORDOBA',1,6,1,1458,'',3,'200',4,'3913','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('OSDE 02 CORDOBA',1,6,1,1458,'',3,'200',4,'4001','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('OSDE 04 CHACO',1,6,1,608,'',3,'400',4,'','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('OSDE 04 CORRIENTES',1,6,1,21747,'',3,'400',4,'300','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('OSDE 04 MISIONES',1,6,1,21720,'',3,'400',4,'1200','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('OSDE 11 MENDOZA',1,6,1,1827,'',3,'1100',4,'','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('OSDE 11 SAN JUAN',1,6,1,21713,'',3,'1100',4,'1600','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('OSDE 11 SAN LUIS',1,6,1,1826,'',3,'1100',4,'1700','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('OSDE 11 SAN LUIS',1,6,1,1826,'',3,'1100',4,'1703','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('OSDE 24 BS.AS',1,6,1,560,'',3,'2400',4,'','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('OSDE 24 BS.AS',1,6,1,560,'',3,'2400',4,'1400','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('OSDE 24 BS.AS',1,6,1,560,'',3,'2400',4,'2500','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('OSDE 24 BS.AS',1,6,1,560,'',3,'2400',4,'2504','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('OSDE 24 BS.AS',1,6,1,560,'',3,'2400',4,'3100','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('OSDE 24 BS.AS',1,6,1,560,'',3,'2400',4,'3200','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('OSDE 24 BS.AS',1,6,1,560,'',3,'2400',4,'3201','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('OSDE 24 BS.AS',1,6,1,560,'',3,'2400',4,'3210','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('OSDE 26 CHUBUT',1,6,1,15081,'',3,'2600',4,'','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('OSDE 26 CHUBUT',1,6,1,15081,'',3,'2600',4,'500','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('OSDE 26 CHUBUT',1,6,1,15081,'',3,'2600',4,'504','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('OSDE 33 BS.AS.',1,6,1,579,'',3,'3300',4,'','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('OSDE 33 BS.AS',1,6,1,579,'',3,'3300',4,'3706','MC')
GO
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('MEDIFE-ASE',1,7,1,1691,'',5,'Emitir Factura a Nombre de Obra Social A.S.E.',0,'','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('MEDIFE-AC-INTERIOR',1,7,1,19327,'',5,'Emitir Factura a Nombre de Medifé A.C. (Interior)',0,'','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('MEDIFE-AC-METROPOLITANO',1,7,1,19182,'',5,'Emitir Factura a Nombre de Medifé A.C. (Metropol)',0,'','MC')
Insert Into [aut].[ArchivosConvenios] (Name,Active,FileID,InvTypeID,EntityID,IdFileName,IdField1,IdValue1,IdField2,IdValue2,CreUser) Values ('MEDIFE-OSPM',1,7,1,21424,'',5,'Emitir Factura a Nombre de OS Prog Med (O.S.P.M.)',0,'','MC')
GO

Select * From [aut].[vArchivosConvenios]
GO
