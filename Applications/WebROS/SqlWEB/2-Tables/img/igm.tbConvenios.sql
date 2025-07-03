IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Convenios' AND TABLE_SCHEMA = 'igm')
    DROP TABLE  [igm].[Convenios]
GO

CREATE TABLE [igm].[Convenios](
	[CodigoConvenio] [varchar](20) NOT NULL,
	[Descripcion] [varchar](30) NOT NULL,
	[InvTypeID] [int] NOT NULL,
	[Prv] [char](2) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [dbo].[Enabled],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_igm.Convenios] PRIMARY KEY CLUSTERED 
([CodigoConvenio] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Insert Into [igm].[Convenios] (CodigoConvenio,Descripcion,InvTypeID,Prv)	Values (102,'IAPOS TIRAS REACTIVAS',204,'SF')
Insert Into [igm].[Convenios] (CodigoConvenio,Descripcion,InvTypeID,Prv)	Values (159,'INSULINAS COLFARSFE',204,'SF')
Insert Into [igm].[Convenios] (CodigoConvenio,Descripcion,InvTypeID,Prv)	Values (161,'IAPOS INSULINAS',204,'SF')
Insert Into [igm].[Convenios] (CodigoConvenio,Descripcion,InvTypeID,Prv)	Values (191,'HIPOGLUCEMIANTES Nº2',204,'SF')

Insert Into [igm].[Convenios] (CodigoConvenio,Descripcion,InvTypeID,Prv)	Values (193,'DOSEP INSULINAS',233,'SL')
Insert Into [igm].[Convenios] (CodigoConvenio,Descripcion,InvTypeID,Prv)	Values (194,'DOSEP TIRAS REACTIVAS',233,'SL')
Insert Into [igm].[Convenios] (CodigoConvenio,Descripcion,InvTypeID,Prv)	Values (230,'DOSEP HIPOGLUCEMIANTES',233,'SL')
Insert Into [igm].[Convenios] (CodigoConvenio,Descripcion,InvTypeID,Prv)	Values (238,'DOSEP HOSPITALARIO ROSFAR',233,'SL')

Insert Into [igm].[Convenios] (CodigoConvenio,Descripcion,InvTypeID,Prv)	Values (220,'DOSPU INSULINAS',234,'SL')
Insert Into [igm].[Convenios] (CodigoConvenio,Descripcion,InvTypeID,Prv)	Values (222,'DOSPU TIRAS REACTIVAS',233,'SL')
Insert Into [igm].[Convenios] (CodigoConvenio,Descripcion,InvTypeID,Prv)	Values (232,'DOSPU HIPOGLUCEMIANTES',234,'SL')
GO

