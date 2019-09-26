IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FCEPadron' AND TABLE_SCHEMA = 'afi')
    DROP TABLE  [afi].[FCEPadron]
GO

CREATE TABLE [afi].[FCEPadron](
	[Cuit] [char](11) NOT NULL,
	[Active] [bit] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_afi.FCEPadron] PRIMARY KEY CLUSTERED 
([Cuit] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FCECronograma' AND TABLE_SCHEMA = 'afi')
    DROP TABLE  [afi].[FCECronograma]
GO

CREATE TABLE [afi].[FCECronograma](
	[Fecha] [date] NOT NULL,
	[Importe] [money] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_afi.FCECronograma] PRIMARY KEY CLUSTERED 
([Fecha] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Insert Into [afi].[FCECronograma]
	(Fecha,Importe,UpdUser) Values ('20190501',6000000,'MARCELO.CORNEJO')
Insert Into [afi].[FCECronograma]
	(Fecha,Importe,UpdUser) Values ('20190601',6000000,'MARCELO.CORNEJO')
Insert Into [afi].[FCECronograma]
	(Fecha,Importe,UpdUser) Values ('20190701',2000000,'MARCELO.CORNEJO')
Insert Into [afi].[FCECronograma]
	(Fecha,Importe,UpdUser) Values ('20190801',1000000,'MARCELO.CORNEJO')
Insert Into [afi].[FCECronograma]
	(Fecha,Importe,UpdUser) Values ('20190901',100000,'MARCELO.CORNEJO')
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FCEOpcionales' AND TABLE_SCHEMA = 'afi')
    DROP TABLE  [afi].[FCEOpcionales]
GO

CREATE TABLE [afi].[FCEOpcionales](
	[id] [varchar](10) NOT NULL,
	[valor] [varchar](250) NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_afi.FCEOpcionales] PRIMARY KEY CLUSTERED 
([id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Insert Into [afi].[FCEOpcionales]
	(id,valor) values ('2101','3300004410040004121063')
Insert Into [afi].[FCEOpcionales]
	(id,valor) values ('2102','GRUPO.BOSCH.BSF')
GO
