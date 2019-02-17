IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_log.PreDispatchsBoxes_Packages')
	ALTER TABLE [log].[PreDispatchsBoxes] DROP CONSTRAINT [FK_log.PreDispatchsBoxes_Packages]
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_log.PreDispatchsReEnt_Packages')
	ALTER TABLE [log].[PreDispatchsReEnt] DROP CONSTRAINT [FK_log.PreDispatchsReEnt_Packages]
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_log.PackagesBoxes_Packages')
	ALTER TABLE [log].[PackagesBoxes] DROP CONSTRAINT [FK_log.PackagesBoxes_Packages]
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_log.PackagesDetail_Packages')
	ALTER TABLE [log].[PackagesDetail] DROP CONSTRAINT [FK_log.PackagesDetail_Packages]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PackagesBoxes' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[PackagesBoxes]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PackagesDetail' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[PackagesDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Packages' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[Packages]
GO

CREATE TABLE [log].[Packages](
	[PackID] [log].[PackID] IDENTITY(1,1) NOT NULL,
	[CarrierID] [log].[CarrierID] NOT NULL,
	[ServiceTypeID] [log].[ServiceTypeID] NOT NULL,
	[ShipTypeID] [log].[ShipTypeID] NOT NULL,
	[Boxes] [log].[Boxes] NOT NULL,
	[BoxGeneric] [bit] NOT NULL DEFAULT(0),
	[EntityName] [varchar](60) NOT NULL,
	[LogAgentID] [int] NOT NULL,
	[LogAgentName] [varchar](60) NOT NULL,
	[Address] [varchar](100) NOT NULL,
	[CityID] [gen].[CityID] NOT NULL,
	[PostalCode] [gen].[PostalCode] NOT NULL,
	[AddressNote] [gen].[AddressNote] NOT NULL,
	[Priority] [tinyint] NOT NULL,
	[DeliveryPayment] [bit] NOT NULL,
	[NotDispatch] [bit] NOT NULL,
	[ColdType] [gen].[ColdType] NOT NULL,
	[LargeVolume] [bit] NOT NULL,
	[Note] [gen].[Note] NOT NULL,
	[State] [gen].[State] NOT NULL,
	[ReEntry] [tinyint] NOT NULL Default(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.Packages] PRIMARY KEY CLUSTERED 
([PackID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.Packages] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[Packages] ADD CONSTRAINT [DF_Packages_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [log].[PackagesDetail](
	[PackID] [log].[PackID] NOT NULL,
	[SendID] [gen].[DocID] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.PackagesDetail] PRIMARY KEY CLUSTERED 
([PackID] ASC, [SendID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.PackagesDetail] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[PackagesDetail] ADD CONSTRAINT [DF_PackagesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

Alter Table [log].[PackagesDetail] With Check
	Add Constraint [FK_log.PackagesDetail_Packages] Foreign Key ([PackID])
	References [log].[Packages] ([PackID])
	On Delete Cascade
GO

CREATE TABLE [log].[PackagesBoxes](
	[PackID] [log].[PackID] NOT NULL,
	[BoxNum] [log].[BoxNum] NOT NULL,
	[ShipID] [log].[ShipID] NOT NULL DEFAULT(0),
	[BoxID] [log].[BoxID] NOT NULL DEFAULT(0),
	[Weight] [int] NOT NULL DEFAULT (0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.PackagesBoxes] PRIMARY KEY CLUSTERED 
([PackID] ASC, [BoxNum] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.PackagesBoxes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[PackagesBoxes] ADD CONSTRAINT [DF_PackagesBoxes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

Alter Table [log].[PackagesBoxes] With Check
	Add Constraint [FK_log.PackagesBoxes_Packages] Foreign Key ([PackID])
	References [log].[Packages] ([PackID])
	On Delete Cascade
GO