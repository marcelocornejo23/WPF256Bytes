IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_medMembers_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[medMembers]'))
	DROP INDEX [IX_medMembers_ID_PERIOD_COLUMNS] ON [his].[medMembers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Members' AND TABLE_SCHEMA = 'med')
	BEGIN
		ALTER TABLE [med].[Members] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'medMembers' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[medMembers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Members' AND TABLE_SCHEMA = 'med')
    DROP TABLE  [med].[Members]
GO

CREATE TABLE [med].[Members](
	[MemberID] [med].[MemberID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[MembCode] [med].[MembCode] NOT NULL,
	[MedInsID] [med].[MedInsID] NOT NULL,
	[AgentID] [snt].[AgentID] NOT NULL, 
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[AddressStreet] [gen].[AddressStreet] NOT NULL,
	[AddressNumber] [gen].[AddressNumber] NOT NULL,
	[AddressFloor] [gen].[AddressFloor] NOT NULL,
	[AddressNote] [gen].[AddressNote] NOT NULL,
	[CityID] [gen].[CityID] NOT NULL,
	[PostalCode] [gen].[PostalCode] NOT NULL,
	[Email] [gen].[Email] NOT NULL,
	[Phone] [gen].[Phone] NOT NULL,
	[WhatsApp] [gen].[WhatsApp] NOT NULL,
	[DNI] [gen].[DNI] NOT NULL,
	[CUIL] [acc].[CUIL] NOT NULL, 
	[Contact] [gen].[Contact] NOT NULL,
	[Note] [gen].[Note] NOT NULL,
	[PhysicianID] [med].[PhysicianID] NOT NULL Default(0),
	[DiagnoseID] [med].[DiagnoseID] NOT NULL Default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_med.Members] PRIMARY KEY CLUSTERED 
([MedInsID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
CONSTRAINT [UQ_med.Members] UNIQUE NONCLUSTERED 
([MedInsID] ASC,[MembCode] ASC,[Active] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO


ALTER TABLE [med].[Members]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [med].[Members]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.medMembers))   
GO
