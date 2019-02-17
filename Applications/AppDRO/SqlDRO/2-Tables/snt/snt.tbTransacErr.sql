IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_sntTransacErr_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[sntTransacErr]'))
	DROP INDEX [IX_sntTransacErr_ID_PERIOD_COLUMNS] ON [his].[sntTransacErr]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransacErr' AND TABLE_SCHEMA = 'snt')
	BEGIN
		ALTER TABLE [snt].[TransacErr] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [snt].[TransacErr]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'sntTransacErr' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[sntTransacErr]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransacErr' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[TransacErr]
GO

CREATE TABLE [snt].[TransacErr](
	[Doc] [gen].[Doc] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[TransNum] [snt].[TransNum] NOT NULL,
	[ErrDate] [datetime] NOT NULL,
	[ErrMsg] [varchar](8000) NOT NULL,
	[Note] [varchar](250) NOT NULL Default(''),
	[ErrState] [varchar](15) NOT NULL,
	[CreUser] [varchar](20) NOT NULL,
	[CreDate] [datetime] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_snt.TransacErr] PRIMARY KEY CLUSTERED 
	([Doc] ASC, [DocID] ASC, [SerialID] ASC, [TransNum] ASC, [ErrDate] ASC)
		WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_snt.TransacErr] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
		WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [snt].[TransacErr] ADD CONSTRAINT [DF_TransacErr_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [snt].[TransacErr]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [snt].[TransacErr]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.sntTransacErr))   
GO

CREATE NONCLUSTERED INDEX IX_sntTransacErr_ID_PERIOD_COLUMNS   
   ON his.sntTransacErr (ValidFrom, ValidTo, Doc, DocID, SerialID, TransNum);   
GO
