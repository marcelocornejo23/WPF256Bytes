IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_tmpDocs_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[tmpDocs]'))
	DROP INDEX [IX_tmpDocs_ID_PERIOD_COLUMNS] ON [his].[tmpDocs]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Docs' AND TABLE_SCHEMA = 'tmp')
	Begin
		ALTER TABLE [tmp].[Docs] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [tmp].[Docs]
	End
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'tmpDocs' AND TABLE_SCHEMA = 'his')
	Begin
		DROP TABLE  [his].[tmpDocs]
	End
GO

Create Table [tmp].[Docs]
(
	DocID int not null identity(1,1),
	DocDate datetime not null,
	DocNum int not null,
	State char(1) not null
	CONSTRAINT [PK_tmp.Docs] PRIMARY KEY CLUSTERED 
( 
	[DocID] ASC )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) 
GO


ALTER TABLE [tmp].[Docs]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [tmp].[Docs]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.tmpDocs))   
GO

CREATE NONCLUSTERED INDEX IX_tmpDocs_ID_PERIOD_COLUMNS   
   ON his.tmpDocs (ValidFrom, ValidTo, DocID);   
GO   

Insert Into tmp.Docs (DocDate,DocNum,State) values (getdate(),2,' ')
Update tmp.Docs set DocNum=18 From tmp.Docs
Select * From tmp.Docs
Select * From his.tmpDocs
GO
