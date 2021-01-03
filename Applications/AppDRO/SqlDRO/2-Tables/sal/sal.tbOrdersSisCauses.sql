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

Insert Into [sal].[OrdersSisCauses]
	(Name,Active) Values ('RETENIDO POR EL USUARIO',1)
Insert Into [sal].[OrdersSisCauses]
	(Name,Active) Values ('RETENIDO LIMITE DE CREDITO',1)
Insert Into [sal].[OrdersSisCauses]
	(Name,Active) Values ('PEDIDO NO RESERVADO',1)
Insert Into [sal].[OrdersSisCauses]
	(Name,Active) Values ('AGENTE SANITARIO PENDIENTE',1)
Insert Into [sal].[OrdersSisCauses]
	(Name,Active) Values ('AGENTE SANITARIO VACACIONES',1)
Insert Into [sal].[OrdersSisCauses]
	(Name,Active) Values ('NO SE PUEDE RESERVAR COMPLETO',1)
Insert Into [sal].[OrdersSisCauses]
	(Name,Active) Values ('NO SE PUEDE FACTURAR COMPLETO',1)
Insert Into [sal].[OrdersSisCauses]
	(Name,Active) Values ('STOCK INSUFICIENTE',1)
Insert Into [sal].[OrdersSisCauses]
	(Name,Active) Values ('CONTROL PRODUCTOS PENDIENTE',1)
Insert Into [sal].[OrdersSisCauses]
	(Name,Active) Values ('ETIQUETADO PRODUCTOS PENDIENTE',1)
Insert Into [sal].[OrdersSisCauses]
	(Name,Active) Values ('SERIALIZADO PRODUCTOS PENDIENTE',1)
Insert Into [sal].[OrdersSisCauses]
	(Name,Active) Values ('SNT PRODUCTOS PENDIENTE',1)
Insert Into [sal].[OrdersSisCauses]
	(Name,Active) Values ('REPOSICION PRODUCTOS PENDIENTE',1)
Insert Into [sal].[OrdersSisCauses]
	(Name,Active) Values ('ENTREGA DIFERIDA',1)
Insert Into [sal].[OrdersSisCauses]
	(Name,Active) Values ('TRANSPORTE PENDIENTE',1)
Insert Into [sal].[OrdersSisCauses]
	(Name,Active) Values ('TRANSPORTE DIFERIDO',1)
Insert Into [sal].[OrdersSisCauses]
	(Name,Active) Values ('TRANSPORTE DIFERIDO FRIO',1)
GO

Select * From [sal].[OrdersSisCauses]
GO
