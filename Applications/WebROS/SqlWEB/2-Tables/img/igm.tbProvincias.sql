CREATE TABLE [igm].[Provincias](
	[CodigoProvincia] [int] IDENTITY(1,1) NOT NULL,
	[Descripcion] [varchar](20) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [dbo].[Enabled],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_igm.Provincias] PRIMARY KEY CLUSTERED 
([CodigoProvincia] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Insert Into [igm].[Provincias] (Descripcion)
	Select Provincia
		From [igm].[Farmacias]
		Group By Provincia
GO

Select * From [igm].[Provincias]
GO

