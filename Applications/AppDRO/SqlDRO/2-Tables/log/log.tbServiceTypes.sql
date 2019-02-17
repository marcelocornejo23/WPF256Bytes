IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ServiceTypesCarr' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[ServiceTypesCarr]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ServiceTypes' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[ServiceTypes]
GO

CREATE TABLE [log].[ServiceTypes](
	[ServiceTypeID] [log].[ServiceTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[ServiceCode] [varchar](10) NOT NULL,
	[ShipTypeID] [log].[ShipTypeID] NOT NULL,
	[ColdType] [gen].[ColdType] NOT NULL,
	[Urgent] [bit] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.ServiceTypes] PRIMARY KEY CLUSTERED 
([ServiceTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.ServiceTypes_ServiceCode] UNIQUE NONCLUSTERED 
(	[ServiceCode] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.ServiceTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[ServiceTypes] ADD CONSTRAINT [DF_ServiceTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [log].[ServiceTypesCarr](
	[CarrierID] [log].[CarrierID] NOT NULL,
	[ServiceTypeID] [log].[ServiceTypeID] NOT NULL,
	[ServiceCode] [varchar](10) NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.ServiceTypesCarr] PRIMARY KEY CLUSTERED 
([CarrierID] ASC ,[ServiceTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.ServiceTypesCarr] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[ServiceTypesCarr] ADD CONSTRAINT [DF_ServiceTypesCarr_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO
