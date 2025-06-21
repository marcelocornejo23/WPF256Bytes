IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'EstadosClientes' AND TABLE_SCHEMA = 'igm')
    DROP TABLE  [igm].[EstadosClientes]
GO

CREATE TABLE [igm].[EstadosClientes](
	[IdEstadoCliente] [int] NOT NULL,
	[Descripcion] [varchar](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [dbo].[Enabled],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_igm.EstadosClientes] PRIMARY KEY CLUSTERED 
([IdEstadoCliente] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Insert Into [igm].[EstadosClientes] (IdEstadoCliente,Descripcion)
	Values (1,'HABILITADO')
Insert Into [igm].[EstadosClientes] (IdEstadoCliente,Descripcion)
	Values (2,'CREDITO EXCEDIDO')
Insert Into [igm].[EstadosClientes] (IdEstadoCliente,Descripcion)
	Values (3,'SUSPENDIDO')
Insert Into [igm].[EstadosClientes] (IdEstadoCliente,Descripcion)
	Values (4,'PENDIENTE DE HABILITACION')
GO
