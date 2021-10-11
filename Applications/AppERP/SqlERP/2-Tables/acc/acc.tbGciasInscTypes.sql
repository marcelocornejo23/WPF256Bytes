IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'GciasInscTypes' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[GciasInscTypes]
GO

CREATE TABLE [acc].[GciasInscTypes](
	[GciaInscID] [acc].[GciaInscID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_acc.GciasInscTypes] PRIMARY KEY CLUSTERED 
([GciaInscID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

