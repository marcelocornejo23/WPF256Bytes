IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'MotivosRechazos' AND TABLE_SCHEMA = 'igm')
    DROP TABLE  [igm].[MotivosRechazos]
GO

CREATE TABLE [igm].[MotivosRechazos](
	[IdMotivoRechazo] [int] NOT NULL,
	[Descripcion] [varchar](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [dbo].[Enabled],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_igm.MotivosRechazos] PRIMARY KEY CLUSTERED 
([IdMotivoRechazo] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Insert Into [igm].[MotivosRechazos] (IdMotivoRechazo,Descripcion)
	Values (1,'CLIENTE NO IDENTIFICADO')
Insert Into [igm].[MotivosRechazos] (IdMotivoRechazo,Descripcion)
	Values (2,'CLIENTE CON CREDITO EXCEDIDO')
Insert Into [igm].[MotivosRechazos] (IdMotivoRechazo,Descripcion)
	Values (3,'CLIENTE SUSPENDIDO')
Insert Into [igm].[MotivosRechazos] (IdMotivoRechazo,Descripcion)
	Values (4,'CLIENTE NO HABILITADO')
Insert Into [igm].[MotivosRechazos] (IdMotivoRechazo,Descripcion)
	Values (995,'PRODUCTOS NO HABILITADOS')
Insert Into [igm].[MotivosRechazos] (IdMotivoRechazo,Descripcion)
	Values (996,'FALTANTES DE STOCK')
Insert Into [igm].[MotivosRechazos] (IdMotivoRechazo,Descripcion)
	Values (997,'CONVENIO NO HABILITADO')
Insert Into [igm].[MotivosRechazos] (IdMotivoRechazo,Descripcion)
	Values (998,'PEDIDO YA SOLICITADO')
Insert Into [igm].[MotivosRechazos] (IdMotivoRechazo,Descripcion)
	Values (999,'ERROR DEL SISTEMA')
GO
