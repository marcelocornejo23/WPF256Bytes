IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'EventGroups' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[EventGroups]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'EventGroupTypes' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[EventGroupTypes]
GO

CREATE TABLE [snt].[EventGroups](
	[EventGroupID] [snt].[EventGroupID] NOT NULL,
	[TransTypeID] [tinyint] NOT NULL Default (1),
	[Name] [varchar](100) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_snt.EventGroups] PRIMARY KEY CLUSTERED 
([EventGroupID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_snt.EventGroups] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [snt].[EventGroups] ADD CONSTRAINT [DF_EventGroups_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [snt].[EventGroupTypes](
	[EventGroupID] [snt].[EventGroupID] NOT NULL,
	[EventTypeID] [snt].[EventTypeID] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_snt.EventGroupTypes] PRIMARY KEY CLUSTERED 
([EventGroupID] ASC, [EventTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_snt.EventGroupTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [snt].[EventGroupTypes] ADD CONSTRAINT [DF_EventGroupTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO