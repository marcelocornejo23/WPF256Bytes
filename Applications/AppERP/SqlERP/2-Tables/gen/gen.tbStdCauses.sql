IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'StdCauseDocs' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[StdCauseDocs]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'StdCauses' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[StdCauses]
GO

CREATE TABLE [gen].[StdCauses](
	[StdCauseID] [gen].[StdCauseID] IDENTITY(1,1) NOT NULL,
	[Name] [char](40) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.StdCauses] PRIMARY KEY CLUSTERED 
(	[StdCauseID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
  CONSTRAINT [UN_gen_StdCauses] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_gen.StdCauses] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [gen].[StdCauses] ADD  CONSTRAINT [DF_StdCauses_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [gen].[StdCauseDocs](
	[StdCauseID] [gen].[StdCauseID] NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL,
	[StdD] [bit] NULL,
	[StdR] [bit] NULL,
	[StdP] [bit] NULL,
	[StdC] [bit] NULL,
	[StdA] [bit] NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.StdCauseDocs] PRIMARY KEY CLUSTERED 
(	[StdCauseID] ASC, [DocTyp] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_gen.StdCauseDocs] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [gen].[StdCauseDocs] ADD  CONSTRAINT [DF_StdCauseDocs_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO