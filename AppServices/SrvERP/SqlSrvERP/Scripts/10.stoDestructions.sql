IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoDestructions_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoDestructions]'))
	DROP INDEX [IX_stoDestructions_ID_PERIOD_COLUMNS] ON [his].[stoDestructions]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoDestructionsDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoDestructionsDetail]'))
	DROP INDEX [IX_stoDestructionsDetail_ID_PERIOD_COLUMNS] ON [his].[stoDestructionsDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DestructionsDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[DestructionsDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[DestructionsDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Destructions' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[Destructions] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[Destructions]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoDestructionsDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoDestructionsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoDestructions' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoDestructions]
GO

CREATE TABLE [sto].[Destructions](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('DE'),
	[DocLet] [gen].[DocLet] NOT NULL default('R'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[LogAgentID] [pur].[SupplierID] NOT NULL,
	[EventTypeID] [snt].[EventTypeID] NOT NULL,
	[ShipTypeID] [log].[ShipTypeID] NOT NULL DEFAULT(3),
	[SignDispatchNotes] [bit] NOT NULL DEFAULT(0),
	[DeliveryPayment] [bit] NOT NULL DEFAULT(0),
	[Priority] [tinyint] NOT NULL,
	[NotDispatch] [bit] NOT NULL,
	[ColdType] [gen].[ColdType] NOT NULL,
	[LargeVolumes] [bit] NOT NULL,
	[FixCarrier] [bit] NOT NULL,
	[CarrierID] [log].[CarrierID] NOT NULL,
	[PackID] [log].[PackID] NOT NULL DEFAULT(0),
	[ShipID] [log].[ShipID] NOT NULL DEFAULT(0),
	[ShipDate] [datetime] NULL,
	[Cai] [acc].[Cai] NOT NULL,
	[CaiExp] [acc].[CaiExp] NULL,	
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.Destructions] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.Destructions] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[Destructions] ADD CONSTRAINT [DF_Destructions_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[Destructions]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[Destructions]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoDestructions))   
GO

CREATE NONCLUSTERED INDEX IX_stoDestructions_ID_PERIOD_COLUMNS   
   ON his.stoDestructions (ValidFrom, ValidTo, DocID);   
GO 

CREATE TABLE [sto].[DestructionsDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Quantity] [int] NOT NULL,
	[SNTInf] [bit] NOT NULL default(0),
	[OrdID] [gen].[DocID] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.DestructionsDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [StockID] ASC, [WarehID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.DestructionsDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[DestructionsDetail] ADD CONSTRAINT [DF_DestructionsDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[DestructionsDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[DestructionsDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoDestructionsDetail))   
GO

CREATE NONCLUSTERED INDEX IX_stoDestructionsDetail_ID_PERIOD_COLUMNS   
   ON his.stoDestructionsDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, StockID, WarehID, SerialID);   
GO 

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdDestructions]'))
	Drop Trigger [sto].[fdDestructions]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuDestructions]'))
	Drop Trigger [sto].[fuDestructions]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fiDestructionsDetail]'))
	Drop Trigger [sto].[fiDestructionsDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdDestructionsDetail]'))
	Drop Trigger [sto].[fdDestructionsDetail]
GO

Create Trigger [sto].[fdDestructions] On [sto].[Destructions] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[DestructionsDetail] Where DocID In 
			(Select docid From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fuDestructions] On [sto].[Destructions] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Transactions] Where Doc='DE' and DocID In
					(Select i.DocID From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.StdID='A' and d.StdID<>'A')
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fiDestructionsDetail] On [sto].[DestructionsDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity,SNTInf)
			Select a.DocTyp,i.DocID,i.StockID,i.WarehID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,a.CreDate,i.Quantity*-1,i.SNTInf
				From Inserted i
				Left Outer Join [sto].[Destructions] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,i.StockID,i.WarehID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.CreDate,c.UnitItem*-1,i.SNTInf
				From Inserted i
				Left Outer Join [sto].[Destructions] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
		Update [sto].[DesOrdersDetail]
			Set QtyDes=y.QtyDes+z.Quantity
			From [sto].[DesOrdersDetail] y,
			(Select OrdID,ProductID,BatchID,StockID,WarehID,SerialID,Quantity
				From Inserted) z
			Where y.DocID=z.OrdID
				and y.ProductID=z.ProductID
				and y.BatchID=z.BatchID
				and y.StockID=z.StockID
				and y.SerialID=z.SerialID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fdDestructionsDetail] On [sto].[DestructionsDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.StockID,d.WarehID,d.SerialID
				From Deleted d) z
			Where y.Doc='DE' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.StockID=z.StockID
				and y.WarehID=z.WarehID
				and y.SerialID=z.SerialID
		Update [sto].[DesOrdersDetail]
			Set QtyDes=y.QtyDes-z.Quantity
			From [sto].[DesOrdersDetail] y,
			(Select OrdID,ProductID,BatchID,StockID,WarehID,SerialID,Quantity
				From Deleted) z
			Where y.DocID=z.OrdID
				and y.ProductID=z.ProductID
				and y.BatchID=z.BatchID
				and y.StockID=z.StockID
				and y.SerialID=z.SerialID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

