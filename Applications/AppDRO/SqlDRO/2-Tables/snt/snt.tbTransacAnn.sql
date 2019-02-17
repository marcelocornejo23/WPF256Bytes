IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_sntTransacAnn_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[sntTransacAnn]'))
	DROP INDEX [IX_sntTransacAnn_ID_PERIOD_COLUMNS] ON [his].[sntTransacAnn]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransacAnn' AND TABLE_SCHEMA = 'snt')
	BEGIN
		ALTER TABLE [snt].[TransacAnn] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [snt].[TransacAnn]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'sntTransacAnn' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[sntTransacAnn]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransacAnn' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[TransacAnn]
GO

CREATE TABLE [snt].[TransacAnn](
	[Doc] [gen].[Doc] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[TransNum] [snt].[TransNum] NOT NULL,
	[AnnTransNum] [snt].[TransNum] NOT NULL,
	[ErrMsg] [varchar](8000) NOT NULL,
	[Note] [varchar](250) NOT NULL Default(''),
	[CreUser] [varchar](20) NOT NULL,
	[CreDate] [datetime] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_snt.TransacAnn] PRIMARY KEY CLUSTERED 
	([Doc] ASC, [DocID] ASC, [SerialID] ASC, [TransNum] ASC)
		WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_snt.TransacAnn] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
		WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [snt].[TransacAnn] ADD CONSTRAINT [DF_TransacAnn_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [snt].[TransacAnn]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [snt].[TransacAnn]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.sntTransacAnn))   
GO

CREATE NONCLUSTERED INDEX IX_sntTransacAnn_ID_PERIOD_COLUMNS   
   ON his.sntTransacAnn (ValidFrom, ValidTo, Doc, DocID, SerialID, TransNum);   
GO
