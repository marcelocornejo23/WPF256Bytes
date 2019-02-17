IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Boxes' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[Boxes]
GO

CREATE TABLE [log].[Boxes](
	[BoxID] [log].[BoxID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](30) NOT NULL,
	[BoxTypeID] [log].[BoxTypeID] NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[Cold] [bit] NOT NULL,
	[SizeHeight] [int] NOT NULL DEFAULT (0),
	[SizeLength] [int] NOT NULL DEFAULT (0),
	[SizeWeight] [int] NOT NULL DEFAULT (0),
	[SizeWidth] [int] NOT NULL DEFAULT (0),
	[ProductID] [pro].[ProductID] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.Boxes] PRIMARY KEY CLUSTERED 
([BoxID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.Boxes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[Boxes] ADD CONSTRAINT [DF_Boxes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO