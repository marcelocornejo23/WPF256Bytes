IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'IvaAlicuotas' AND TABLE_SCHEMA = 'afi')
    DROP TABLE  [afi].[IvaAlicuotas]
GO

CREATE TABLE [afi].[IvaAlicuotas](
	[Id] [varchar](10) NOT NULL,
	[Tasa] [money] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_afi.IvaaAlicoutas] PRIMARY KEY CLUSTERED 
([Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Insert [afi].[IvaAlicuotas]
	(ID,Tasa) Values ('0003',0)
Insert [afi].[IvaAlicuotas]
	(ID,Tasa) Values ('0004',10.50)
Insert [afi].[IvaAlicuotas]
	(ID,Tasa) Values ('0005',21)
Insert [afi].[IvaAlicuotas]
	(ID,Tasa) Values ('0006',27)
Insert [afi].[IvaAlicuotas]
	(ID,Tasa) Values ('0008',5)
Insert [afi].[IvaAlicuotas]
	(ID,Tasa) Values ('0009',2.50)
GO
