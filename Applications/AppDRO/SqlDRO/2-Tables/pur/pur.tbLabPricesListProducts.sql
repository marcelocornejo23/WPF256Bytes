IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purLabPricesListProducts_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purLabPricesListProducts]'))
	DROP INDEX [IX_purLabPricesListProducts_ID_PERIOD_COLUMNS] ON [his].[purLabPricesListProducts]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LabPricesListProducts' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[LabPricesListProducts] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[LabPricesListProducts]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purLabPricesListProducts' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purLabPricesListProducts]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LabPricesListProducts' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[LabPricesListProducts]
GO

CREATE TABLE [pur].[LabPricesListProducts](
	[DocID] [int] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[ProductID] [int] NOT NULL Default(0),
	[LabProdID] [int] NOT NULL Default(0),
	[AlfaBetaID] [int] NOT NULL Default(0),
	[LabCode] [varchar](20) Default(''),
	[DisCode] [varchar](20) Default(''),
	[BarCode] [varchar](13) Default(''),
	[Troquel] [varchar](8) Default(''),
	[Gtin] [varchar](14) Default(''),
	[Certificate] [varchar](8) Default(''),
	[LabProduct] [varchar](100) Default(''),
	[LabDetail] [varchar](100) Default(''),
	[UnitPack] [int] NOT NULL Default(0),
	[PriceDroSI] [money] NOT NULL Default(0),
	[PriceDroCI] [money] NOT NULL Default(0),
	[PricePubSI] [money] NOT NULL Default(0),
	[PricePubCI] [money] NOT NULL Default(0),
	[PricePurSI] [money] NOT NULL Default(0),
	[PricePurCI] [money] NOT NULL Default(0),
	[PriceUniSI] [money] NOT NULL Default(0),
	[PriceUniCI] [money] NOT NULL Default(0),
	[PriceUnlSI] [money] NOT NULL Default(0),
	[PriceUnlCI] [money] NOT NULL Default(0),
	[Iva] [money] NOT NULL Default(0),
	[ImpInt] [money] NOT NULL Default(0),
	[Note] [varchar](250) Default(''),
	[DatAdic] [varchar](100) Default(''),
	[DatVar1] [varchar](100) Default(''),
	[DatVar2] [varchar](100) Default(''),
	[Discontinued] [bit] NOT NULL default(0),
	[TempLack] [bit] NOT NULL default(0),
	[IvaExento] [bit] NOT NULL default(0),
	[PPriceLis] [money] NOT NULL Default(0),
	[PDisc1] [gen].[DiscP] NOT NULL Default(0),
	[PDisc2] [gen].[DiscP] NOT NULL Default(0),
	[PDisc3] [gen].[DiscP] NOT NULL Default(0),
	[PDisc4] [gen].[DiscP] NOT NULL Default(0),
	[PQtyIng] [int] NOT NULL Default(0),
	[PQtyPay] [int] NOT NULL Default(0),
	[PPriceFix] [money] NOT NULL Default(0),
	[LPriceLis] [money] NOT NULL Default(0),
	[LDisc1] [gen].[DiscP] NOT NULL Default(0),
	[LDisc2] [gen].[DiscP] NOT NULL Default(0),
	[LDisc3] [gen].[DiscP] NOT NULL Default(0),
	[LDisc4] [gen].[DiscP] NOT NULL Default(0),
	[LQtyIng] [int] NOT NULL Default(0),
	[LQtyPay] [int] NOT NULL Default(0),
	[LPriceFix] [money] NOT NULL Default(0),
	[UpdPrice] [bit] NOT NULL Default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.LabPricesListProducts] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [ProductID] ASC, [AlfaBetaID] ASC, [LabCode] ASC,
		[DisCode] ASC, [BarCode] ASC, [Troquel] ASC, [Gtin] ASC,
		[LabProduct] ASC, [LabDetail] ASC, [DatAdic] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.LabPricesListProducts] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[LabPricesListProducts] ADD CONSTRAINT [DF_PLabPricesListProducts_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[LabPricesListProducts]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[LabPricesListProducts]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purLabPricesListProducts))   
GO

CREATE NONCLUSTERED INDEX IX_purLabPricesListProducts_ID_PERIOD_COLUMNS   
   ON his.purLabPricesListProducts (ValidFrom, ValidTo, DocID, ProductID);   
GO

Create Or Alter Trigger [pur].[fiLabPricesListProducts] On [pur].[LabPricesListProducts] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[LabPricesListLabProds]
			Where Convert(char(5),AlfaBetaID)+'*'+LabCode+'*'+DisCode+'*'+
				BarCode+'*'+Troquel+'*'+Gtin+'*'+LabProduct+'*'+LabDetail+'*'+DatAdic In 
				(Select Convert(char(5),AlfaBetaID)+'*'+LabCode+'*'+DisCode+'*'+
					BarCode+'*'+Troquel+'*'+Gtin+'*'+LabProduct+'*'+LabDetail+'*'+DatAdic
					From Deleted Where ProductID=0)
		Update [pur].[LabPricesListLabProds]
			Set AlfaBetaID=case when z.AlfaBetaID=0 then y.AlfaBetaID else z.AlfaBetaID end,
				LabCode=case when z.LabCode='' then y.LabCode else z.LabCode end,
				DisCode=case when z.DisCode='' then y.DisCode else z.DisCode end,
				BarCode=case when z.BarCode='' then y.BarCode else z.BarCode end,
				Troquel=case when z.Troquel='' then y.Troquel else z.Troquel end,
				Gtin=case when z.Gtin='' then y.Gtin else z.Gtin end,
				LabProduct=case when z.LabProduct='' then y.LabProduct else z.LabProduct end,
				LabDetail=case when z.LabDetail='' then y.LabDetail else z.LabDetail end,
				DatAdic=case when z.DatAdic='' then y.DatAdic else z.DatAdic end
			From [pur].[LabPricesListLabProds] y,
			(Select b.LaboratoryID,a.ProductID,a.AlfaBetaID,
				a.LabCode,a.DisCode,a.BarCode,a.Troquel,a.Gtin,
				a.LabProduct,a.LabDetail,a.DatAdic
				From Inserted a
				Left Outer Join [pur].[LabPricesList] b On a.DocID=b.DocID
				Group By b.LaboratoryID,a.ProductID,a.AlfaBetaID,
					a.LabCode,a.DisCode,a.BarCode,a.Troquel,a.Gtin,
					a.LabProduct,a.LabDetail,a.DatAdic) z
			Where y.LaboratoryID=z.LaboratoryID
				and y.ProductID=z.ProductID
		Insert Into [pur].[LabPricesListLabProds] 
			(LaboratoryID,ProductID,AlfaBetaID,LabCode,DisCode,
				BarCode,Troquel,Gtin,LabProduct,LabDetail,DatAdic)
			Select b.LaboratoryID,a.ProductID,a.AlfaBetaID,
				a.LabCode,a.DisCode,a.BarCode,a.Troquel,a.Gtin,
				a.LabProduct,a.LabDetail,a.DatAdic
				From Inserted a
				Left Outer Join [pur].[LabPricesList] b On a.DocID=b.DocID
				Left Outer Join [pur].[LabPricesListLabProds] c On 
					b.LaboratoryID=c.LaboratoryID and a.ProductID=c.ProductID
				Where a.ProductID<>0 and c.ProductID Is Null
				Group By b.LaboratoryID,a.ProductID,a.AlfaBetaID,
					a.LabCode,a.DisCode,a.BarCode,a.Troquel,a.Gtin,
					a.LabProduct,a.LabDetail,a.DatAdic
			Update [pro].[Products] Set Enabled=1
				Where ProductID In (Select ProductID From Inserted Where ProductID>0)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
