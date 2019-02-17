IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Events' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[Events]
GO

CREATE TABLE [snt].[Events](
	[EventID] [snt].[EventID] NOT NULL,
	[EventTypeID] [snt].[EventTypeID] NOT NULL,
	[ATypeNID] [snt].[ATypeID] NOT NULL,
	[ATypeSID] [snt].[ATypeID] NOT NULL,
	[ATypeTID] [snt].[ATypeID] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_snt.Events] PRIMARY KEY CLUSTERED 
([EventID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_snt.Events] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [snt].[Events] ADD CONSTRAINT [DF_Events_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO