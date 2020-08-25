IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoLosses_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoLosses]'))
	DROP INDEX [IX_stoLosses_ID_PERIOD_COLUMNS] ON [his].[stoLosses]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoLossesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoLossesDetail]'))
	DROP INDEX [IX_stoLossesDetail_ID_PERIOD_COLUMNS] ON [his].[stoLossesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LossesDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[LossesDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[LossesDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Losses' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[Losses] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[Losses]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoLossesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoLossesDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoLosses' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoLosses]
GO

CREATE TABLE [sto].[Losses](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('PE'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[EventTypeID] [snt].[EventTypeID] NOT NULL,
	[DocCauseID] [gen].[StdCauseID],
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
 CONSTRAINT [PK_sto.Losses] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.Losses] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[Losses] ADD CONSTRAINT [DF_Losses_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[Losses]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[Losses]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoLosses))   
GO

CREATE NONCLUSTERED INDEX IX_stoLosses_ID_PERIOD_COLUMNS   
   ON his.stoLosses (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [sto].[LossesDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[Quantity] [int] NOT NULL,
	[SNTInf] [bit] NOT NULL default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.LossesDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [StockID] ASC, [WarehID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.LossesDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[LossesDetail] ADD CONSTRAINT [DF_LossesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[LossesDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[LossesDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoLossesDetail))   
GO

CREATE NONCLUSTERED INDEX IX_stoLossesDetail_ID_PERIOD_COLUMNS   
   ON his.stoLossesDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, StockID, WarehID, SerialID);   
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdLosses]'))
	Drop Trigger [sto].[fdLosses]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuLosses]'))
	Drop Trigger [sto].[fuLosses]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fiLossesDetail]'))
	Drop Trigger [sto].[fiLossesDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdLossesDetail]'))
	Drop Trigger [sto].[fdLossesDetail]
GO

Create Trigger [sto].[fdLosses] On [sto].[Losses] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[LossesDetail] Where DocID In 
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

Create Trigger [sto].[fuLosses] On [sto].[Losses] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Transactions] Where Doc='PE' and DocID In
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

Create Trigger [sto].[fiLossesDetail] On [sto].[LossesDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity,SNTInf)
			Select a.DocTyp,i.DocID,i.StockID,i.WarehID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,a.CreDate,i.Quantity*-1,i.SNTInf
				From Inserted i
				Left Outer Join [sto].[Losses] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,i.StockID,i.WarehID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.CreDate,c.UnitItem*-1,i.SNTInf
				From Inserted i
				Left Outer Join [sto].[Losses] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
		Insert Into [sto].[AdjustmentsNegCancel] 
			(OrdID,Doc,DocID,PackID,ProductID,BatchID,StockID,SerialID,Quantity)
			Select a.DocID,'PE',i.DocID,i.PackID,i.ProductID,i.BatchID,i.StockID,i.SerialID,i.Quantity
				From Inserted i
				Left Outer Join [sto].[AdjustmentsNegDetail] a On i.PackID=a.PackID
					and i.ProductID=a.ProductID 
					and i.BatchID=a.BatchID
					and i.StockID=a.StockID
					and i.SerialID=a.SerialID
					and i.Quantity<=a.QtyNeg-a.QtyPos
				Where a.DocID Is Not Null
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fdLossesDetail] On [sto].[LossesDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.StockID,d.WarehID,d.SerialID
				From Deleted d) z
			Where y.Doc='PE' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.StockID=z.StockID
				and y.WarehID=z.WarehID
				and y.SerialID=z.SerialID
		Delete From [sto].[AdjustmentsNegCancel] 
			From [sto].[AdjustmentsNegCancel] y,
			(Select	d.DocID,d.PackID,d.ProductID,d.BatchID,d.StockID,d.SerialID
				From Deleted d
				Group By d.DocID,d.PackID,d.ProductID,d.BatchID,d.StockID,d.SerialID) z
			Where y.Doc='PE' and y.DocID=z.DocID 
				and y.PackID=z.PackID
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

