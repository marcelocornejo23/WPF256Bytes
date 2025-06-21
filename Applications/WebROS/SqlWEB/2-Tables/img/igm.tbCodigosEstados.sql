IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CodigosEstados' AND TABLE_SCHEMA = 'igm')
    DROP TABLE  [igm].[CodigosEstados]
GO

CREATE TABLE [igm].[CodigosEstados](
	[IdEstadoPedido] [int] NOT NULL,
	[Descripcion] [varchar](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [dbo].[Enabled],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_igm.MotivosEstados] PRIMARY KEY CLUSTERED 
([IdEstadoPedido] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Insert Into [igm].[CodigosEstados] (IdEstadoPedido,Descripcion)
	Values (1,'PEDIENTE')
Insert Into [igm].[CodigosEstados] (IdEstadoPedido,Descripcion)
	Values (2,'RECHAZADO')
Insert Into [igm].[CodigosEstados] (IdEstadoPedido,Descripcion)
	Values (3,'A CONFIRMAR')
Insert Into [igm].[CodigosEstados] (IdEstadoPedido,Descripcion)
	Values (4,'FACTURADO')
Insert Into [igm].[CodigosEstados] (IdEstadoPedido,Descripcion)
	Values (5,'ANULADO')
GO
