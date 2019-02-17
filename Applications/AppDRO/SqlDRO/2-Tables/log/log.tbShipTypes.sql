IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ShipTypes' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[ShipTypes]
GO

CREATE TABLE [log].[ShipTypes](
	[ShipTypeID] [log].[ShipTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](40) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.ShipTypes] PRIMARY KEY CLUSTERED 
([ShipTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.ShipTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[ShipTypes] ADD CONSTRAINT [DF_ShipTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO