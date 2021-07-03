IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'OrdersSisCauses' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[OrdersSisCauses]
GO

CREATE TABLE [sal].[OrdersSisCauses](
	[SisCauseID] [gen].[StdCauseID] IDENTITY(1,1) NOT NULL,
	[Name] [char](40) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.OrdersSisCauses] PRIMARY KEY CLUSTERED 
(	[SisCauseID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
  CONSTRAINT [UN_sal_OrdersSisCauses] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.OrdersSisCauses] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[OrdersSisCauses] ADD  CONSTRAINT [DF_OrdersSisCauses_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO

Set Identity_Insert [sal].[OrdersSisCauses] On
Insert Into [sal].[OrdersSisCauses]
	(SisCauseID,Name,Active) Values (01,'RETENIDO POR EL USUARIO',1)
Insert Into [sal].[OrdersSisCauses]
	(SisCauseID,Name,Active) Values (02,'RETENIDO LIMITE DE CREDITO',1)
Insert Into [sal].[OrdersSisCauses]
	(SisCauseID,Name,Active) Values (03,'AGENTE SANITARIO PENDIENTE',1)

Insert Into [sal].[OrdersSisCauses]
	(SisCauseID,Name,Active) Values (11,'FACTURACION FECHA DIFERIDA',1)
Insert Into [sal].[OrdersSisCauses]
	(SisCauseID,Name,Active) Values (12,'AGENTE SANITARIO VACACIONES',1)


Insert Into [sal].[OrdersSisCauses]
	(SisCauseID,Name,Active) Values (21,'TRANSPORTE NO DISPONIBLE',1)
Insert Into [sal].[OrdersSisCauses]
	(SisCauseID,Name,Active) Values (22,'TRANSPORTE ENTREGA DIFERIDA',1)
Insert Into [sal].[OrdersSisCauses]
	(SisCauseID,Name,Active) Values (23,'TRANSPORTE DIFERIDO FRIO',1)

Insert Into [sal].[OrdersSisCauses]
	(SisCauseID,Name,Active) Values (31,'PROD STOCK INSUFICIENTE',1)
Insert Into [sal].[OrdersSisCauses]
	(SisCauseID,Name,Active) Values (32,'PROD CONTROL PENDIENTE',1)
Insert Into [sal].[OrdersSisCauses]
	(SisCauseID,Name,Active) Values (33,'PROD ETIQUETADO PENDIENTE',1)
Insert Into [sal].[OrdersSisCauses]
	(SisCauseID,Name,Active) Values (34,'PROD SERIALIZADO PENDIENTE',1)
Insert Into [sal].[OrdersSisCauses]
	(SisCauseID,Name,Active) Values (35,'PROD SNT PENDIENTE',1)
Insert Into [sal].[OrdersSisCauses]
	(SisCauseID,Name,Active) Values (36,'PROD REPOSICION PENDIENTE',0)
Insert Into [sal].[OrdersSisCauses]
	(SisCauseID,Name,Active) Values (37,'PROD PREPARADO PENDIENTE',0)

Insert Into [sal].[OrdersSisCauses]
	(SisCauseID,Name,Active) Values (40,'AFIP SERVICIO SUSPENDIDO',0)
Set Identity_Insert [sal].[OrdersSisCauses] Off
GO


Select * From [sal].[OrdersSisCauses]
GO
