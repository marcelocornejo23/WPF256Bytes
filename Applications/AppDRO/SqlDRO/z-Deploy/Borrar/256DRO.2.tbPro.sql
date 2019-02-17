IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_proBatchs_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[proBatchs]'))
	DROP INDEX [IX_proBatchs_ID_PERIOD_COLUMNS] ON [his].[proBatchs]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Batchs' AND TABLE_SCHEMA = 'pro')
	BEGIN
		ALTER TABLE [pro].[Batchs] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pro].[Batchs]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'proBatchs' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[proBatchs]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Batchs' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[Batchs]
GO

CREATE TABLE [pro].[Batchs](
	[BatchID] [pro].[BatchID] IDENTITY(1,1) NOT NULL,
	[Batch] [pro].[Batch] NOT NULL,
	[VtoDate] [pro].[VtoDate] NOT NULL,
	[ExpDate] AS (substring(Right('00'+Convert(varchar(4),YEAR(VtoDate)),4),3,2)+
		Right('00'+Convert(varchar(2),month(VtoDate)),2)) PERSISTED, 
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[ProductID] [pro].[ProductID] NOT NULL,
	[Gtin] [pro].[Gtin] NOT NULL,
	[BarCode] [pro].[BarCode] NOT NULL,
	[Troquel] [pro].[Troquel] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pro.Batchs] PRIMARY KEY CLUSTERED 
([BatchID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pro.Batchs] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pro].[Batchs] ADD CONSTRAINT [DF_Batchs_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pro].[Batchs]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pro].[Batchs]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.proBatchs))   
GO

CREATE NONCLUSTERED INDEX IX_proBatchs_ID_PERIOD_COLUMNS   
   ON his.proBatchs (ValidFrom, ValidTo, BatchID);   
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ConservationTemps' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[ConservationTemps]
GO

CREATE TABLE [pro].[ConservationTemps](
	[CTempID] [pro].[CTempID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Note] [varchar](50) NOT NULL DEFAULT(''),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pro.ConservationTemps] PRIMARY KEY CLUSTERED 
([CTempID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pro.ConservationTemps] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pro].[ConservationTemps] ADD CONSTRAINT [DF_ConservationTemps_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS(SELECT 1 from sys.views where name='vProdDrugs' and type='v')
	DROP VIEW [pro].[vProdDrugs]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProdDrugs' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[ProdDrugs]
GO

CREATE TABLE [pro].[ProdDrugs](
	[DrugID] [alf].[DrugID] NOT NULL,
	[DosageID] [alf].[DosageID] NOT NULL,
	[MUnitID] [alf].[MUnitID] NOT NULL,
	[Power] [alf].[Power] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pro.ProdDrugs] PRIMARY KEY CLUSTERED 
	([DrugID] ASC, [DosageID] ASC, [MUnitID] ASC, [Power] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pro.ProdDrugs] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pro].[ProdDrugs] ADD CONSTRAINT [DF_ProdDrugs_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO


Create View [pro].[vProdDrugs]
As
Select DrugName=isnull(c.Name,''),DosageName=isnull(d.Name,''),
	a.Power,MUnitName=isnull(e.Name,''),
	a.DrugID,a.DosageID,a.MUnitID
	From [pro].[ProdDrugs] a
	Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
	Left Outer Join [alf].[DosageForms] d On a.DosageID=d.DosageID
	Left Outer Join [alf].[UnitsOfMeasurement] e On a.MUnitID=e.MUnitID
GO	

IF EXISTS(SELECT 1 from sys.views where name='vProdLaboratories' and type='v')
	DROP VIEW [pro].[vProdLaboratories]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProdLaboratories' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[ProdLaboratories]
GO

CREATE TABLE [pro].[ProdLaboratories](
	[LaboratoryID] [alf].[LaboratoryID] NOT NULL,
	[Name] [Varchar](50) NOT NULL,
	[DrugID] [alf].[DrugID] NOT NULL,
	[DosageID] [alf].[DosageID] NOT NULL,
	[MUnitID] [alf].[MUnitID] NOT NULL,
	[Power] [alf].[Power] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pro.ProdLaboratories] PRIMARY KEY CLUSTERED 
	([LaboratoryID] ASC, [DrugID] ASC, [DosageID] ASC, [MUnitID] ASC, [Power] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pro.ProdLaboratories] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pro].[ProdLaboratories] ADD CONSTRAINT [DF_ProdLaboratories_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

Create View [pro].[vProdLaboratories]
As
Select LaboratoryName=isnull(b.Name,''),a.Name,
	DrugName=isnull(c.Name,''),DosageName=isnull(d.Name,''),
	a.Power,MUnitName=isnull(e.Name,''),
	a.LaboratoryID,a.DrugID,a.DosageID,a.MUnitID
	From [pro].[ProdLaboratories] a
	Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
	Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
	Left Outer Join [alf].[DosageForms] d On a.DosageID=d.DosageID
	Left Outer Join [alf].[UnitsOfMeasurement] e On a.MUnitID=e.MUnitID
	
GO
	
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_proProdPackSerials_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[proProdPackSerials]'))
	DROP INDEX [IX_proProdPackSerials_ID_PERIOD_COLUMNS] ON [his].[proProdPackSerials]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProdPackSerials' AND TABLE_SCHEMA = 'pro')
	BEGIN
		ALTER TABLE [pro].[ProdPackSerials] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pro].[ProdPackSerials]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'proProdPackSerials' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[proProdPackSerials]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_proProdPacks_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[proProdPacks]'))
	DROP INDEX [IX_proProdPacks_ID_PERIOD_COLUMNS] ON [his].[proProdPacks]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProdPacks' AND TABLE_SCHEMA = 'pro')
	BEGIN
		ALTER TABLE [pro].[ProdPacks] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pro].[ProdPacks]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'proProdPacks' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[proProdPacks]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProdPackSerials' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[ProdPackSerials]	
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProdPacks' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[ProdPacks]
GO

CREATE TABLE [pro].[ProdPacks](
	[PackID] [pro].[PackID] IDENTITY(1,1) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[Cancel] bit NOT NULL DEFAULT(0),
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,	
	[WareHID] [sto].[WareHID] NOT NULL,	
	[LabelCode] [pro].[LabelCode] NOT NULL,	
	[UnitPack] [pro].[UnitPack] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pro.ProdPacks] PRIMARY KEY CLUSTERED 
([PackID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pro.ProdPacks] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pro].[ProdPacks] ADD CONSTRAINT [DF_ProdPacks_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pro].[ProdPacks]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pro].[ProdPacks]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.proProdPacks))   
GO

CREATE NONCLUSTERED INDEX IX_proProdPacks_ID_PERIOD_COLUMNS   
   ON his.proProdPacks (ValidFrom, ValidTo, PackID);   
GO

CREATE TABLE [pro].[ProdPackSerials](
	[PackID] [pro].[PackID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pro.ProdPackSerials] PRIMARY KEY CLUSTERED 
( [PackID] ASC, [SerialID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pro.ProdPackSerials] UNIQUE NONCLUSTERED 
( [rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pro].[ProdPackSerials] ADD CONSTRAINT [DF_ProdPackSerials_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pro].[ProdPackSerials]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pro].[ProdPackSerials]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.proProdPackSerials))   
GO

CREATE NONCLUSTERED INDEX IX_proProdPackSerials_ID_PERIOD_COLUMNS   
   ON his.proProdPackSerials (ValidFrom, ValidTo, PackID, SerialID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_proProdSerials_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[proProdSerials]'))
	DROP INDEX [IX_proProdSerials_ID_PERIOD_COLUMNS] ON [his].[proProdSerials]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProdSerials' AND TABLE_SCHEMA = 'pro')
	BEGIN
		ALTER TABLE [pro].[ProdSerials] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pro].[ProdSerials]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'proProdSerials' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[proProdSerials]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProdSerials' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[ProdSerials]
GO

CREATE TABLE [pro].[ProdSerials](
	[SerialID] [pro].[SerialID] IDENTITY(1,1) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,	
	[WareHID] [sto].[WareHID] NOT NULL,	
	[Doc] [gen].[Doc] NOT NULL,
	[IngID] [gen].[DocID] NOT NULL,	
	[SerieLength] [tinyint] NOT NULL,
	[TraceCode] [pro].[TraceCode] NOT NULL,	
	[LabelCode] [pro].[LabelCode] NOT NULL,	
	[UnitItem] [pro].[UnitItem] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL DEFAULT (0),
	[Labelled] [bit] NOT NULL DEFAULT (0),
	[SNTInf] [snt].[SNTInf] NOT NULL,	
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pro.ProdSerials] PRIMARY KEY CLUSTERED 
([SerialID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_pro.ProdSerials_TraceCode] UNIQUE NONCLUSTERED 
(	[TraceCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_pro.ProdSerials_LabelCode] UNIQUE NONCLUSTERED 
(	[LabelCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pro.ProdSerials] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pro].[ProdSerials] ADD CONSTRAINT [DF_ProdSerials_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pro].[ProdSerials]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pro].[ProdSerials]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.proProdSerials))   
GO

CREATE NONCLUSTERED INDEX IX_proProdSerials_ID_PERIOD_COLUMNS   
   ON his.proProdSerials (ValidFrom, ValidTo, SerialID);   
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductGroups' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[ProductGroups]
GO
CREATE TABLE [pro].[ProductGroups](
	[ProdGroupID] [pro].[ProdGroupID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pro.ProductGroups] PRIMARY KEY CLUSTERED 
([ProdGroupID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pro.ProductGroups] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pro].[ProductGroups] ADD CONSTRAINT [DF_ProductGroups_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductGroupUser' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[ProductGroupUser]
GO
CREATE TABLE [pro].[ProductGroupUser](
	[ProdGroupID] [pro].[ProdGroupID] NOT NULL,
	[UserGroupID] [tinyint] NOT NULL default (0),
	[UserLevelID] [tinyint] NOT NULL default (0),
	[UserID] [int] NOT NULL default (0),
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pro.ProductGroupUser] PRIMARY KEY CLUSTERED 
	([ProdGroupID] ASC, [UserGroupID] ASC, [UserLevelID] ASC, [UserID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pro.ProductGroupUser] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pro].[ProductGroupUser] ADD CONSTRAINT [DF_ProductGroupUser_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductGroupLabo' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[ProductGroupLabo]
GO
CREATE TABLE [pro].[ProductGroupLabo](
	[ProdGroupID] [pro].[ProdGroupID] NOT NULL,
	[LaboratoryID] [alf].[LaboratoryID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pro.ProductGroupLabo] PRIMARY KEY CLUSTERED 
	([ProdGroupID] ASC, [LaboratoryID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pro.ProductGroupLabo] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pro].[ProductGroupLabo] ADD CONSTRAINT [DF_ProductGroupLabo_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductGroupDrug' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[ProductGroupDrug]
GO
CREATE TABLE [pro].[ProductGroupDrug](
	[ProdGroupID] [pro].[ProdGroupID] NOT NULL,
	[DrugID] [alf].[DrugID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pro.ProductGroupDrug] PRIMARY KEY CLUSTERED 
	([ProdGroupID] ASC, [DrugID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pro.ProductGroupDrug] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pro].[ProductGroupDrug] ADD CONSTRAINT [DF_ProductGroupDrug_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductGroupProT' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[ProductGroupProT]
GO
CREATE TABLE [pro].[ProductGroupProT](
	[ProdGroupID] [pro].[ProdGroupID] NOT NULL,
	[PTypeID] [pro].[PTypeID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pro.ProductGroupProT] PRIMARY KEY CLUSTERED 
	([ProdGroupID] ASC, [PTypeID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pro.ProductGroupProT] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pro].[ProductGroupProT] ADD CONSTRAINT [DF_ProductGroupProT_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductGroupCTem' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[ProductGroupCTem]
GO
CREATE TABLE [pro].[ProductGroupCTem](
	[ProdGroupID] [pro].[ProdGroupID] NOT NULL,
	[CTempID] [pro].[CTempID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pro.ProductGroupCTem] PRIMARY KEY CLUSTERED 
	([ProdGroupID] ASC, [CTempID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pro.ProductGroupCTem] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pro].[ProductGroupCTem] ADD CONSTRAINT [DF_ProductGroupCTem_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductGroupAmoG' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[ProductGroupAmoG]
GO
CREATE TABLE [pro].[ProductGroupAmoG](
	[ProdGroupID] [pro].[ProdGroupID] NOT NULL,
	[AmountID] [gen].[AmountID] NOT NULL,
	[AmountMin] [money] NOT NULL default(0),
	[AmountMax] [money] NOT NULL default(0),
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pro.ProductGroupAmoG] PRIMARY KEY CLUSTERED 
	([ProdGroupID] ASC, [AmountID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pro.ProductGroupAmoG] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pro].[ProductGroupAmoG] ADD CONSTRAINT [DF_ProductGroupAmoG_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductGroupProd' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[ProductGroupProd]
GO
CREATE TABLE [pro].[ProductGroupProd](
	[ProdGroupID] [pro].[ProdGroupID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pro.ProductGroupProd] PRIMARY KEY CLUSTERED 
	([ProdGroupID] ASC, [ProductID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pro.ProductGroupProd] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pro].[ProductGroupProd] ADD CONSTRAINT [DF_ProductGroupProd_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_proProducts_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[proProducts]'))
	DROP INDEX [IX_proProducts_ID_PERIOD_COLUMNS] ON [his].[proProducts]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Products' AND TABLE_SCHEMA = 'pro')
	BEGIN
		ALTER TABLE [pro].[Products] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pro].[Products]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'proProducts' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[proProducts]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Products' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[Products]
GO

CREATE TABLE [pro].[Products](
	[ProductID] [pro].[ProductID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Detail] [varchar](50) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[Troquel] [pro].[Troquel] NOT NULL,
	[BarCode] [pro].[BarCode] NOT NULL,
	[Gtin] [pro].[Gtin] NOT NULL,
	[Certificate] [pro].[Certificate] NOT NULL,
	[AlfaBetaID] [alf].[AlfaBetaID] NOT NULL DEFAULT (0),
	[PTypeID] [pro].[PTypeID] NOT NULL DEFAULT (0),
	[LaboratoryID] [alf].[LaboratoryID] NOT NULL DEFAULT (0),
	[DrugID] [alf].[DrugID] NOT NULL DEFAULT (0),
	[DosageID] [alf].[DosageID] NOT NULL DEFAULT (0),
	[AMethID] [alf].[AMethID] NOT NULL DEFAULT (0),
	[TClassID] [alf].[TClassID] NOT NULL DEFAULT (0),
	[MUnitID] [alf].[MUnitID] NOT NULL DEFAULT (0),
	[CTypeID] [alf].[CTypeID] NOT NULL DEFAULT (0),
	[STypeID] [alf].[STypeID] NOT NULL DEFAULT (0),
	[UTypeID] [alf].[UTypeID] NOT NULL DEFAULT (0),
	[ZTypeID] [alf].[ZTypeID] NOT NULL DEFAULT (0),
	[Power] [alf].[Power] NOT NULL DEFAULT (''),
	[CTempID] [pro].[CTempID] NOT NULL,
	[CTempNote] [varchar](50) NOT NULL DEFAULT(''),
	[Fragile] [pro].[Fragile] NOT NULL,
	[Units] [pro].[Units] NOT NULL,
	[UnitPack] [pro].[UnitPack] NOT NULL,
	[UnitItem] [pro].[UnitItem] NOT NULL,
	[UnitFrac] [pro].[UnitFrac] NOT NULL,
	[AnexoID] [snt].[AnexoID] NOT NULL DEFAULT (0),
	[SNTInf] [snt].[SNTInf] NOT NULL DEFAULT (0),
	[IvaTasaID] [tinyint] NOT NULL DEFAULT (1),
	[PriceList] [bit] NOT NULL DEFAULT (0),
	[PPrice] [money] NOT NULL DEFAULT (0),
	[PPriceDate] [date] NULL,
	[UPrice] [money] NOT NULL DEFAULT (0),
	[UPriceDate] [date] NULL,
	[LastCost] [money] NOT NULL DEFAULT (0),
	[LastCostDate] [date] NULL,
	[AverageCost] [money] NOT NULL DEFAULT (0),
	[EspecialCost] [money] NOT NULL DEFAULT (0),
	[EspecialCostDate] [date] NULL,
	[SizeHeight] [int] NOT NULL DEFAULT (0),
	[SizeLength] [int] NOT NULL DEFAULT (0),
	[SizeWeight] [int] NOT NULL DEFAULT (0),
	[SizeWidth] [int] NOT NULL DEFAULT (0),
	[Discontinued] [bit] NOT NULL DEFAULT (0),
	[TempLack] [bit] NOT NULL DEFAULT (0),
	[Labelled] [bit] NOT NULL DEFAULT (0),
	[Serialized] [bit] NOT NULL DEFAULT (0),
	[Imported] [bit] NOT NULL DEFAULT (0),
	[AlfUser] [varchar](20) NULL,
	[AlfDate] [datetime] NULL,
	[PriceUnit] [bit] NOT NULL DEFAULT (0),
	[TasaIva] [smallmoney] NOT NULL DEFAULT (0),
	[TasaImpInt] [smallmoney] NOT NULL DEFAULT (0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pro.Products] PRIMARY KEY CLUSTERED 
([ProductID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pro.Products] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pro].[Products] ADD CONSTRAINT [DF_Products_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pro].[Products]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pro].[Products]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.proProducts))   
GO

CREATE NONCLUSTERED INDEX IX_proProducts_ID_PERIOD_COLUMNS   
   ON his.proProducts (ValidFrom, ValidTo, ProductID);   
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductTypes' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[ProductTypes]
GO

CREATE TABLE [pro].[ProductTypes](
	[PTypeID] [pro].[PTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pro.ProductTypes] PRIMARY KEY CLUSTERED 
([PTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_pro.ProductTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pro.ProductTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pro].[ProductTypes] ADD CONSTRAINT [DF_ProductTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO
