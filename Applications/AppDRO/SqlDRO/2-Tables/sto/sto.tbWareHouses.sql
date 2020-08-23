IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Warehouses' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[Warehouses]
GO

CREATE TABLE [sto].[Warehouses](
	[WarehID] [sto].[WarehID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[ColName] [char] (7) NOT NULL,
	[OrdNum] [tinyint] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.Warehouses] PRIMARY KEY CLUSTERED 
([WarehID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.Warehouses_ColName] UNIQUE NONCLUSTERED 
(	[ColName] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.Warehouses] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[Warehouses] ADD CONSTRAINT [DF_Warehouses_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO