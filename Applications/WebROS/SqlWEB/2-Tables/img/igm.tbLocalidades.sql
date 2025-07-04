IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Localidades' AND TABLE_SCHEMA = 'igm')
    DROP TABLE  [igm].[Localidades]
GO

CREATE TABLE [igm].[Localidades](
	[CodigoLocalidad] [int] IDENTITY(1,1) NOT NULL,
	[Descripcion] [varchar](50) NOT NULL,
	[CodigoProvincia] [int] NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [dbo].[Enabled],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_igm.Localidades] PRIMARY KEY CLUSTERED 
([CodigoLocalidad] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_igm.Localidades] UNIQUE NONCLUSTERED 
(	[CodigoProvincia],[Descripcion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
) ON [PRIMARY]
GO

Insert Into [igm].[Localidades] (Descripcion,CodigoProvincia)
	Select a.Localidad,b.CodigoProvincia
		From [igm].[Clientes] a
		Left Outer Join [igm].[Provincias] b On 
		case when a.Prv='SF' then 'SANTA FE' 
		when a.Prv='SL' then 'SAN LUIS' else '' end=b.Descripcion
		Group By a.Localidad,b.CodigoProvincia
GO

Select * From [igm].[Localidades]
GO
