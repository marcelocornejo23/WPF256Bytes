IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'EventsDoc' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[EventsDoc]
GO

CREATE TABLE [snt].[EventsDoc](
	[EventTypeID] [snt].[EventTypeID] NOT NULL,
	[Doc] [char](02) NOT NULL,
	[SNTInf] [bit] NOT NULL,
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_snt.EventsDoc] PRIMARY KEY CLUSTERED 
([EventTypeID] ASC,[Doc] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_snt.EventsDoc] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [snt].[EventsDoc] ADD CONSTRAINT [DF_EventsDoc_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO