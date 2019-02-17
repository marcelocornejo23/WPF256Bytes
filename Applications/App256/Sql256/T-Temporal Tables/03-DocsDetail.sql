IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_tmpDocsDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[tmpDocsDetail]'))
	DROP INDEX [IX_tmpDocsDetail_ID_PERIOD_COLUMNS] ON [his].[tmpDocsDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DocsDetail' AND TABLE_SCHEMA = 'tmp')
	Begin
		ALTER TABLE [tmp].[DocsDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [tmp].[DocsDetail]
	End
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'tmpDocsDetail' AND TABLE_SCHEMA = 'his')
	Begin
		DROP TABLE  [his].[tmpDocsDetail]
	End
GO

Create Table [tmp].[DocsDetail]
(
	DocID int not null,
	ProdID int not null,
	Quantity int not null
	CONSTRAINT [PK_tmp.DocsDetail] PRIMARY KEY CLUSTERED 
( 
	[DocID] ASC, [ProdID] ASC )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) 
GO


ALTER TABLE [tmp].[DocsDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [tmp].[DocsDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.tmpDocsDetail))   
GO

CREATE NONCLUSTERED INDEX IX_tmpDocsDetail_ID_PERIOD_COLUMNS   
   ON his.tmpDocsDetail (ValidFrom, ValidTo, DocID, ProdID);   
GO   

Insert Into tmp.DocsDetail (DocID,ProdID,Quantity) values (1,1,11)
Insert Into tmp.DocsDetail (DocID,ProdID,Quantity) values (1,2,22)
Update tmp.DocsDetail set Quantity=33 From tmp.DocsDetail
	Where docid=1 and prodid=2
Select * From tmp.DocsDetail
Select * From his.tmpDocsDetail
GO
