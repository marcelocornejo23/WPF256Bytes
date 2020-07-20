IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'OrdPriorities' AND TABLE_SCHEMA = 'pla')
    DROP TABLE  [pla].[OrdPriorities]
GO

CREATE TABLE [pla].[OrdPriorities](
	[OrdPrioID] [pla].[OrdPrioID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[PriorityIni] [tinyint] NOT NULL,
	[PriorityEnd] [tinyint] NOT NULL,
	[GroupID] [int] NOT NULL default (0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pla.OrdPriorities] PRIMARY KEY CLUSTERED 
([OrdPrioID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pla.OrdPriorities] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pla].[OrdPriorities] ADD CONSTRAINT [DF_OrdPriorities_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO