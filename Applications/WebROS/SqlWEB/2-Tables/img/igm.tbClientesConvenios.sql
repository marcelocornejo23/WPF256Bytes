IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ClientesConvenios' AND TABLE_SCHEMA = 'igm')
    DROP TABLE  [igm].[ClientesConvenios]
GO

CREATE TABLE [igm].[ClientesConvenios](
	[CodigoCliente] int NOT NULL,
	[CodigoConvenio] [varchar](20) NOT NULL,
	[Active] [dbo].[Active],
 CONSTRAINT [PK_igm.ClientesConvenios] PRIMARY KEY CLUSTERED 
([CodigoCliente] ASC, [CodigoConvenio] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Insert Into [igm].[ClientesConvenios] (CodigoCliente,CodigoConvenio) values (450,101)
GO
