IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Conflictos' AND TABLE_SCHEMA = 'igm')
    DROP TABLE  [igm].[Conflictos]
GO

CREATE TABLE [igm].[Conflictos](
	[IdConflicto] [int] NOT NULL,
	[Descripcion] [varchar](50) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [dbo].[Enabled],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_igm.Conflictos] PRIMARY KEY CLUSTERED 
([IdConflicto] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Insert Into [igm].[Conflictos] (IdConflicto,Descripcion)
	Values (100,'PRODUCTO NO IDENTIFICADO')
Insert Into [igm].[Conflictos] (IdConflicto,Descripcion)
	Values (101,'PRODUCTO NO DISPONIBLE PARA LA VENTA')
Insert Into [igm].[Conflictos] (IdConflicto,Descripcion)
	Values (102,'CLIENTE CON CREDITO EXCEDIDO')
GO
