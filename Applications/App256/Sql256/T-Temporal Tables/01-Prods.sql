IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_tmpProds_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[tmpProds]'))
	DROP INDEX [IX_tmpProds_ID_PERIOD_COLUMNS] ON [his].[tmpProds]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Prods' AND TABLE_SCHEMA = 'tmp')
	Begin
		ALTER TABLE [tmp].[Prods] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [tmp].[Prods]
	End
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'tmpProds' AND TABLE_SCHEMA = 'his')
	Begin
		DROP TABLE  [his].[tmpProds]
	End
GO

Create Table [tmp].[Prods]
(
	ProdID int not null identity(1,1),
	Name varchar(30) not null,
	Stock int not null,
	CONSTRAINT [PK_tmp.Prods] PRIMARY KEY CLUSTERED 
( 
	[ProdID] ASC )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) 
GO


ALTER TABLE [tmp].[Prods]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [tmp].[Prods]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.tmpProds))   
GO

CREATE NONCLUSTERED INDEX IX_tmpProds_ID_PERIOD_COLUMNS   
   ON his.tmpProds (ValidFrom, ValidTo, ProdID);   
GO   

Insert Into tmp.Prods (Name,Stock) values ('NARANJAS',4)
Insert Into tmp.Prods (Name,Stock) values ('MANZANAS',2)
Insert Into tmp.Prods (Name,Stock) values ('SANDIAS',2)
-- crea un registro en la tabla his por cada update 
-- sin evaluar si efectivamente hubo un cambio
Update tmp.Prods set Stock=8 From tmp.Prods where prodid=1
Update tmp.Prods set Stock=8 From tmp.Prods where prodid=1
-- agrega un registro en la tabla his con el registro borrado
Delete From tmp.Prods Where prodid=3
Select * From tmp.Prods
Select * From his.tmpProds
GO
