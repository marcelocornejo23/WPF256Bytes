IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoAdjustmentsNeg_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoAdjustmentsNeg]'))
	DROP INDEX [IX_stoAdjustmentsNeg_ID_PERIOD_COLUMNS] ON [his].[stoAdjustmentsNeg]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoAdjustmentsNegDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoAdjustmentsNegDetail]'))
	DROP INDEX [IX_stoAdjustmentsNegDetail_ID_PERIOD_COLUMNS] ON [his].[stoAdjustmentsNegDetail]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoAdjustmentsNegCancel_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoAdjustmentsNegCancel]'))
	DROP INDEX [IX_stoAdjustmentsNegCancel_ID_PERIOD_COLUMNS] ON [his].[stoAdjustmentsNegCancel]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsNegCancel' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[AdjustmentsNegCancel] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[AdjustmentsNegCancel]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsNegDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[AdjustmentsNegDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[AdjustmentsNegDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsNeg' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[AdjustmentsNeg] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[AdjustmentsNeg]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoAdjustmentsNegCancel' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoAdjustmentsNegCancel]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoAdjustmentsNegDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoAdjustmentsNegDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoAdjustmentsNeg' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoAdjustmentsNeg]
GO

CREATE TABLE [sto].[AdjustmentsNeg](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('AN'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL default(13),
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
 CONSTRAINT [PK_sto.AdjustmentsNeg] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.AdjustmentsNeg] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[AdjustmentsNeg] ADD CONSTRAINT [DF_AdjustmentsNeg_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[AdjustmentsNeg]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[AdjustmentsNeg]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoAdjustmentsNeg))   
GO

CREATE NONCLUSTERED INDEX IX_stoAdjustmentsNeg_ID_PERIOD_COLUMNS   
   ON his.stoAdjustmentsNeg (ValidFrom, ValidTo, DocID);   
GO 

CREATE TABLE [sto].[AdjustmentsNegDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[QtyNeg] [int] NOT NULL,
	[QtyPos] [int] NOT NULL default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.AdjustmentsNegDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [StockID] ASC, [WarehID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.AdjustmentsNegDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[AdjustmentsNegDetail] ADD CONSTRAINT [DF_AdjustmentsNegDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[AdjustmentsNegDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[AdjustmentsNegDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoAdjustmentsNegDetail))   
GO

CREATE NONCLUSTERED INDEX IX_stoAdjustmentsNegDetail_ID_PERIOD_COLUMNS   
   ON his.stoAdjustmentsNegDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, StockID, WarehID, SerialID);   
GO 

CREATE TABLE [sto].[AdjustmentsNegCancel](
	[OrdID] [gen].[DocID] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.AdjustmentsNegCancel] PRIMARY KEY CLUSTERED 
	([OrdID] ASC, [Doc] ASC, [DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [StockID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.AdjustmentsNegCancel] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[AdjustmentsNegCancel] ADD CONSTRAINT [DF_AdjustmentsNegCancel_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[AdjustmentsNegCancel]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[AdjustmentsNegCancel]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoAdjustmentsNegCancel))   
GO

CREATE NONCLUSTERED INDEX IX_stoAdjustmentsNegCancel_ID_PERIOD_COLUMNS   
   ON his.stoAdjustmentsNegCancel (ValidFrom, ValidTo, OrdID, Doc, DocID, PackID, ProductID, BatchID, StockID, SerialID);   
GO 

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fiAdjustmentsNegCancel]'))
	Drop Trigger [sto].[fiAdjustmentsNegCancel]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdAdjustmentsNegCancel]'))
	Drop Trigger [sto].[fdAdjustmentsNegCancel]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdAdjustmentsNeg]'))
	Drop Trigger [sto].[fdAdjustmentsNeg]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuAdjustmentsNeg]'))
	Drop Trigger [sto].[fuAdjustmentsNeg]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fiAdjustmentsNegDetail]'))
	Drop Trigger [sto].[fiAdjustmentsNegDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdAdjustmentsNegDetail]'))
	Drop Trigger [sto].[fdAdjustmentsNegDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuAdjustmentsNegDetail]'))
	Drop Trigger [sto].[fuAdjustmentsNegDetail]
GO

Create Trigger [sto].[fdAdjustmentsNeg] On [sto].[AdjustmentsNeg] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[AdjustmentsNegCancel] 
			Where DocID In (Select DocID From Deleted)
		Delete From [sto].[AdjustmentsNegDetail] 
			Where DocID In (Select DocID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fuAdjustmentsNeg] On [sto].[AdjustmentsNeg] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Transactions] Where Doc='AN' and DocID In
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

Create Trigger [sto].[fiAdjustmentsNegDetail] On [sto].[AdjustmentsNegDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,i.StockID,i.WarehID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,a.CreDate,i.QtyNeg*-1
				From Inserted i
				Left Outer Join [sto].[AdjustmentsNeg] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,i.StockID,i.WarehID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.CreDate,c.UnitItem*-1
				From Inserted i
				Left Outer Join [sto].[AdjustmentsNeg] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,i.StockID,a.WarehID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,DateAdd(s,1,a.CreDate),i.QtyNeg
				From Inserted i
				Left Outer Join [sto].[AdjustmentsNeg] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,i.StockID,a.WarehID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.CreDate,c.UnitItem
				From Inserted i
				Left Outer Join [sto].[AdjustmentsNeg] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fdAdjustmentsNegDetail] On [sto].[AdjustmentsNegDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	a.DocID,a.ProductID,a.BatchID,a.StockID,a.WarehID,a.SerialID
				From Deleted a) z
			Where y.Doc='AN' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.StockID=z.StockID
				and y.WarehID=z.WarehID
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

Create Trigger [sto].[fuAdjustmentsNegDetail] On [sto].[AdjustmentsNegDetail] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(QtyPos)
			Begin
				Update [sto].[AdjustmentsNeg] 
					Set StdID=z.StdID
					From [sto].[AdjustmentsNeg] y,
					(Select DocID,StdID=case when sum(QtyNeg)>sum(QtyPos) then ' ' else 'X' end
						From [sto].[AdjustmentsNegDetail] 
						Where DocID In (Select DocID From Inserted Group By DocID)
						Group By DocID) z
					Where y.DocID=z.DocID and y.StdID<>'A'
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

Create Trigger [sto].[fiAdjustmentsNegCancel] On [sto].[AdjustmentsNegCancel] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[AdjustmentsNegDetail]
			Set QtyPos=y.QtyPos+z.Quantity
			From [sto].[AdjustmentsNegDetail] y,Inserted z
			Where y.DocID=z.OrdID 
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

Create Trigger [sto].[fdAdjustmentsNegCancel] On [sto].[AdjustmentsNegCancel] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[AdjustmentsNegDetail]
			Set QtyPos=y.QtyPos-z.Quantity
			From [sto].[AdjustmentsNegDetail] y,Deleted z
			Where y.DocID=z.OrdID 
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
