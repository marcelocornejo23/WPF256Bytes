IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salPayments_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salPayments]'))
	DROP INDEX [IX_salPayments_ID_PERIOD_COLUMNS] ON [his].[salPayments]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Payments' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[Payments] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[Payments]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salPayments' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salPayments]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Payments' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[Payments]
GO

CREATE TABLE [sal].[Payments](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('RE'),
	[DocLet] [gen].[DocLet] NOT NULL default('X'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[PrvNum] [gen].[DocNum] NOT NULL,
	[PrvDate] [Date] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[CustPayID] [sal].[CustomerID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[AmountVar] [gen].[Amount] NOT NULL,
	[Cai] [acc].[Cai] NOT NULL,
	[CaiExp] [acc].[CaiExp] NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[NoteHeader] [gen].[Note],
	[NoteFooter] [gen].[Note],
	[Closed] [gen].[Closed],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.Payments] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.Payments] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[Payments] ADD CONSTRAINT [DF_Payments_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[Payments]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[Payments]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salPayments))   
GO

CREATE NONCLUSTERED INDEX IX_salPayments_ID_PERIOD_COLUMNS   
   ON his.salPayments (ValidFrom, ValidTo, DocID);   
GO

