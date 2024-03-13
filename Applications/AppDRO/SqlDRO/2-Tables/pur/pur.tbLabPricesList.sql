IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purLabPricesList_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purLabPricesList]'))
	DROP INDEX [IX_purLabPricesList_ID_PERIOD_COLUMNS] ON [his].[purLabPricesList]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LabPricesList' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[LabPricesList] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[LabPricesList]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purLabPricesList' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purLabPricesList]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LabPricesList' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[LabPricesList]
GO

CREATE TABLE [pur].[LabPricesList](
	[DocID] [int] IDENTITY(1,1) NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('LL'),
	[LaboratoryID] [alf].[LaboratoryID] NOT NULL,
	[PTypeID] [pro].[PTypeID] NOT NULL,
	[LListID] [int] NOT NULL,
	[PListID] [int] NOT NULL,
	[DocDate] [date] NOT NULL,
	[ListNum] [varchar](20) NOT NULL,
	[Disc1] [smallmoney] NOT NULL,
	[Disc2] [smallmoney] NOT NULL,
	[Disc3] [smallmoney] NOT NULL,
	[Disc4] [smallmoney] NOT NULL,
	[Formula] [varchar](250) Default(''),
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.LabPricesList] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.LabPricesList] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[LabPricesList] ADD CONSTRAINT [DF_PLabPricesList_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[LabPricesList]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[LabPricesList]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purLabPricesList))   
GO

CREATE NONCLUSTERED INDEX IX_purLabPricesList_ID_PERIOD_COLUMNS   
   ON his.purLabPricesList (ValidFrom, ValidTo, DocID);   
GO

Create Or Alter Trigger [pur].[fdLabPricesList] On [pur].[LabPricesList] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[LabPricesListProducts] Where DocID In 
			(Select DocID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
