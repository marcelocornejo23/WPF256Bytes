IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_logCarrierDelivery_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[logCarrierDelivery]'))
	DROP INDEX [IX_logCarrierDelivery_ID_PERIOD_COLUMNS] ON [his].[logCarrierDelivery]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CarrierDelivery' AND TABLE_SCHEMA = 'log')
	BEGIN
		ALTER TABLE [log].[CarrierDelivery] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [log].[CarrierDelivery]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'logCarrierDelivery' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[logCarrierDelivery]
GO


IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CarrierDelivery' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[CarrierDelivery]
GO

CREATE TABLE [log].[CarrierDelivery](
	[CarrierID] [log].[CarrierID] NOT NULL,
	[EntityType] [char](1) NOT NULL,
	[EntityID] [int] NOT NULL,
	[OrdNum] [tinyint] NOT NULL,
	[Active] [bit] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.CarrierDelivery] PRIMARY KEY CLUSTERED 
(	[CarrierID] ASC, [EntityType] ASC, [EntityID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.CarrierDelivery] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[CarrierDelivery] ADD CONSTRAINT [DF_CarrierDelivery_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [log].[CarrierDelivery]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [log].[CarrierDelivery]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.logCarrierDelivery))   
GO

CREATE NONCLUSTERED INDEX IX_logCarrierDelivery_ID_PERIOD_COLUMNS   
   ON his.logCarrierDelivery (ValidFrom, ValidTo, CarrierID, EntityType, EntityID);   
GO

