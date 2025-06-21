IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DisponibilidadStock' AND TABLE_SCHEMA = 'igm')
    DROP TABLE  [igm].[DisponibilidadStock]
GO

CREATE TABLE [igm].[DisponibilidadStock](
	[IdDisponibilidad] [int] NOT NULL,
	[Descripcion] [varchar](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [dbo].[Enabled],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_igm.DisponibilidadStock] PRIMARY KEY CLUSTERED 
([IdDisponibilidad] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Insert Into [igm].[DisponibilidadStock] (IdDisponibilidad,Descripcion)
	Values (1,'DISPONIBLE')
Insert Into [igm].[DisponibilidadStock] (IdDisponibilidad,Descripcion)
	Values (2,'FALTA')
Insert Into [igm].[DisponibilidadStock] (IdDisponibilidad,Descripcion)
	Values (3,'STOCK CRITICO')
GO
