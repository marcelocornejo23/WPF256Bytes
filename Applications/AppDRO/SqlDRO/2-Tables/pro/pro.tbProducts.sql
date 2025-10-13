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
	[UnitName] [varchar](100) NOT NULL DEFAULT(''),
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[Troquel] [pro].[Troquel] NOT NULL,
	[BarCode] [pro].[BarCode] NOT NULL,
	[Gtin] [pro].[Gtin] NOT NULL,
	[Certificate] [pro].[Certificate] NOT NULL,
	[AlfaBetaID] [alf].[AlfaBetaID] NOT NULL DEFAULT (0),
	[UpdUPrice] [bit] NOT NULL DEFAULT(1),
	[UpdLPrice] [bit] NOT NULL DEFAULT(1),
	[UpdBaseCost] [bit] NOT NULL DEFAULT(1),
	[UpdReplCost] [bit] NOT NULL DEFAULT(0),
	[UpdReplCosN] [bit] NOT NULL DEFAULT(0),
	[PTypeID] [pro].[PTypeID] NOT NULL DEFAULT (0),
	[HTypeID] [pro].[HTypeID] NOT NULL DEFAULT (1),
	[LaboratoryID] [alf].[LaboratoryID] NOT NULL DEFAULT (0),
	[DrugID] [alf].[DrugID] NOT NULL DEFAULT (0),
	[DosageID] [alf].[DosageID] NOT NULL DEFAULT (0),
	[Power] [alf].[Power] NOT NULL DEFAULT (''),
	[MUnitID] [alf].[MUnitID] NOT NULL DEFAULT (0),
	[PriceUnq] [bit] NOT NULL DEFAULT(0),
	[AMethID] [alf].[AMethID] NOT NULL DEFAULT (0),
	[TClassID] [alf].[TClassID] NOT NULL DEFAULT (0),
	[CTypeID] [alf].[CTypeID] NOT NULL DEFAULT (0),
	[STypeID] [alf].[STypeID] NOT NULL DEFAULT (0),
	[UTypeID] [alf].[UTypeID] NOT NULL DEFAULT (0),
	[ZTypeID] [alf].[ZTypeID] NOT NULL DEFAULT (0),
	[CTempID] [pro].[CTempID] NOT NULL,
	[CTempNote] [varchar](50) NOT NULL DEFAULT(''),
	[Fragile] [pro].[Fragile] NOT NULL,
	[Units] [pro].[Units] NOT NULL,
	[UnitPack] [pro].[UnitPack] NOT NULL,
	[UnitItem] [pro].[UnitItem] NOT NULL,
	[DisposicionID] [snt].[DisposicionID] NOT NULL DEFAULT (0),
	[SNTInf] [snt].[SNTInf] NOT NULL DEFAULT (0),
	[IvaTasaID] [tinyint] NOT NULL DEFAULT (1),
	[PriceList] [bit] NOT NULL DEFAULT (0),
	[PPrice] [money] NOT NULL DEFAULT (0),
	[PPriceDate] [date] NULL,
	[LPrice] [money] NOT NULL DEFAULT (0),
	[LPriceDate] [date] NULL,
	[UPrice] [money] NOT NULL DEFAULT (0),
	[UPriceDate] [date] NULL,
	[UPriceUser] [dbo].[UpdUser],
	[UPriceUpdID] [tinyint] NOT NULL DEFAULT (0),
	[LastCost] [money] NOT NULL DEFAULT (0),
	[LastCostDate] [date] NULL,
	[AverageCost] [money] NOT NULL DEFAULT (0),
	[BaseCost] [money] NOT NULL DEFAULT (0),
	[BaseCostDate] [date] NULL,
	[ReplCostDate] [date] NULL,
	[ReplCostUser] [dbo].[UpdUser],
	[ReplCostUpdID] [tinyint] NOT NULL DEFAULT (0),
	[ReplCostUpdDays] [int] NOT NULL DEFAULT (0),
	[CostCtrlNote] [varchar](250) DEFAULT(''),
	[CostCtrlUser] [dbo].[UpdUser],
	[CostCtrlDate] [dbo].[UpdDate],
	[PAdjCost] [decimal](19,7) NOT NULL DEFAULT (0),
	[PAdjPrec] [decimal](19,7) NOT NULL DEFAULT (0),
	[PUtiCost] [smallmoney] NOT NULL DEFAULT (0),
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
	[TasaIva] [smallmoney] NOT NULL DEFAULT (0),
	[TasaImpInt] [smallmoney] NOT NULL DEFAULT (0),
	[ExpMinMonth] [tinyint] NOT NULL DEFAULT (3),
	[StockCri] [int] NOT NULL DEFAULT(0),
	[StockMin] [int] NOT NULL DEFAULT(0),
	[AllowChg] [bit] NOT NULL DEFAULT(0),
	[AllowDev] [bit] NOT NULL DEFAULT(0),
	[QuoteReq] [bit] NOT NULL DEFAULT(0),
	[Marketed] [bit] NOT NULL DEFAULT(0),
	[InPriceList] [bit] NOT NULL DEFAULT (0),
	[PDisc1] [decimal](19,7) NOT NULL DEFAULT (0),
	[PDisc2] [decimal](19,7) NOT NULL DEFAULT (0),
	[PDisc3] [smallmoney] NOT NULL Default(0),
	[PDiscDate] [date] NULL,
	[InfNote] [varchar](250) DEFAULT(''),
	[InfUser] [dbo].[UpdUser],
	[InfDate] [dbo].[UpdDate],
	[ProdFraID] [int] NOT NULL DEFAULT (0),
	[ProdCliID] [int] NOT NULL DEFAULT (0),
	[UnitsCli] [int] NOT NULL DEFAULT (0),
	[UCostCli] [bit] NOT NULL DEFAULT(0),
	[UNameCli] [varchar](30) NOT NULL DEFAULT(''),
	[ProdClnID] [int] NOT NULL DEFAULT (0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_pro.Products] PRIMARY KEY CLUSTERED 
([ProductID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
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

EXEC sys.sp_addextendedproperty 
  @name=N'MS_Description'
 ,@value=N'Representa el Porcentaje de Distorsion entre el Ultimo Costo (LastCost) y el Costo Base (BaseCost)'
 ,@level0type=N'SCHEMA',@level0name=N'pro'
 ,@level1type=N'TABLE',@level1name=N'Products' 
 ,@level2type=N'COLUMN',@level2name=N'PAdjCost'
GO
EXEC sys.sp_addextendedproperty 
  @name=N'MS_Description'
 ,@value=N'Representa el Porcentaje de Distorsion entre el Costo Base (BaseCost) y el Precio Unitario Base (UPrice)'
 ,@level0type=N'SCHEMA',@level0name=N'pro'
 ,@level1type=N'TABLE',@level1name=N'Products' 
 ,@level2type=N'COLUMN',@level2name=N'PAdjPrec'
GO
EXEC sys.sp_addextendedproperty 
  @name=N'MS_Description'
 ,@value=N'Representa el Porcentaje de Utilidad que se Aplica sobre el Costo Base (BaseCost) para Obtener el Precio Final de Venta'
 ,@level0type=N'SCHEMA',@level0name=N'pro'
 ,@level1type=N'TABLE',@level1name=N'Products' 
 ,@level2type=N'COLUMN',@level2name=N'PUtiCost'
GO
