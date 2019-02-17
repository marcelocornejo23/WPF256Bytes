IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_log.ReEntriesBoxes_ReEntries')
	ALTER TABLE [log].[ReEntriesBoxes] DROP CONSTRAINT [FK_log.ReEntriesBoxes_ReEntries]
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_log.ReEntriesReEnt_ReEntries')
	ALTER TABLE [log].[ReEntriesReEnt] DROP CONSTRAINT [FK_log.ReEntriesReEnt_ReEntries]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ReEntriesBoxes' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[ReEntriesBoxes]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ReEntriesReEnt' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[ReEntriesReEnt]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ReEntries' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[ReEntries]
GO

CREATE TABLE [log].[ReEntries](
	[REntID] [log].[REntID] IDENTITY(1,1) NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.ReEntries] PRIMARY KEY CLUSTERED 
([RentID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.ReEntries] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[ReEntries] ADD CONSTRAINT [DF_ReEntries_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [log].[ReEntriesBoxes](
	[REntID] [log].[REntID] NOT NULL,
	[PackCode] [char](13) NOT NULL,
	[ShipID] [log].[ShipID] NOT NULL,
	[ShipDate] [datetime] NOT NULL,
	[PackID] As Convert(int,substring(PackCode,2,9)) PERSISTED,
	[BoxNum] As Convert(int,substring(PackCode,11,3)) PERSISTED,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.ReEntriesBoxes] PRIMARY KEY CLUSTERED 
([REntID] ASC, [PackCode] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.ReEntriesBoxes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[ReEntriesBoxes] ADD CONSTRAINT [DF_ReEntriesBoxes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

Alter Table [log].[ReEntriesBoxes] With Check
	Add Constraint [FK_log.ReEntriesBoxes_Packages] Foreign Key ([REntID])
	References [log].[ReEntries] ([REntID])
	On Delete Cascade
GO

CREATE TABLE [log].[ReEntriesReEnt](
	[REntID] [log].[REntID] NOT NULL,
	[PackCode] [char](13) NOT NULL,
	[Note] [gen].[Note] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.ReEntriesReEnt] PRIMARY KEY CLUSTERED 
([REntID] ASC, [PackCode] ASC, [Note] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.ReEntriesReEnt] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[ReEntriesReEnt] ADD CONSTRAINT [DF_ReEntriesReEnt_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

Alter Table [log].[ReEntriesReEnt] With Check
	Add Constraint [FK_log.ReEntriesReEnt_Packages] Foreign Key ([REntID])
	References [log].[ReEntries] ([REntID])
	On Delete Cascade
GO