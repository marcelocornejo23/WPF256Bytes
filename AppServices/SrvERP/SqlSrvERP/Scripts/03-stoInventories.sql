IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoInventories_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoInventories]'))
	DROP INDEX [IX_stoInventories_ID_PERIOD_COLUMNS] ON [his].[stoInventories]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoInventoriesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoInventoriesDetail]'))
	DROP INDEX [IX_stoInventoriesDetail_ID_PERIOD_COLUMNS] ON [his].[stoInventoriesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InventoriesDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[InventoriesDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[InventoriesDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Inventories' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[Inventories] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[Inventories]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoInventoriesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoInventoriesDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoInventories' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoInventories]
GO

CREATE TABLE [sto].[Inventories](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('IN'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[LaboratoryID] [alf].[LaboratoryID] NOT NULL,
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
 CONSTRAINT [PK_sto.Inventories] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.Inventories] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[Inventories] ADD CONSTRAINT [DF_Inventories_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[Inventories]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[Inventories]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoInventories))   
GO

CREATE NONCLUSTERED INDEX IX_stoInventories_ID_PERIOD_COLUMNS   
   ON his.stoInventories (ValidFrom, ValidTo, DocID);   
GO 

CREATE TABLE [sto].[InventoriesDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[QtyInv] [int] NOT NULL,
	[QtySer] [int] NOT NULL,
	[QtySnt] [int] NOT NULL default(0),
	[Controlled] [bit] NOT NULL default(0),
	[Retained] [bit] NOT NULL default(0),
	[Serialized] [bit] NOT NULL default(0),
	[Labelled] [bit] NOT NULL default(0),
	[SNTInf] [bit] NOT NULL default(0),
	[ConUser] [dbo].[UserName] NOT NULL,
	[ConDate] [datetime] NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.InventoriesDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [ProductID] ASC, [BatchID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.InventoriesDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[InventoriesDetail] ADD CONSTRAINT [DF_InventoriesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[InventoriesDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[InventoriesDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoInventoriesDetail))   
GO

CREATE NONCLUSTERED INDEX IX_stoInventoriesDetail_ID_PERIOD_COLUMNS   
   ON his.stoInventoriesDetail (ValidFrom, ValidTo, DocID, ProductID, BatchID);   
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdInventories]'))
	Drop Trigger [sto].[fdInventories]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuInventories]'))
	Drop Trigger [sto].[fuInventories]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fiInventoriesDetail]'))
	Drop Trigger [sto].[fiInventoriesDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdInventoriesDetail]'))
	Drop Trigger [sto].[fdInventoriesDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuInventoriesDetail]'))
	Drop Trigger [sto].[fuInventoriesDetail]
GO


Create Trigger [sto].[fdInventories] On [sto].[Inventories] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[InventoriesDetail] Where DocID In 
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

Create Trigger [sto].[fuInventories] On [sto].[Inventories] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Transactions] Where Doc='IN' and DocID In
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

Create Trigger [sto].[fiInventoriesDetail] On [sto].[InventoriesDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Declare @WarehID tinyint=1 -- CONTROL DE INGRESO
		Insert Into [sto].[Transactions]
			(StockID,WarehID,ProductID,BatchID,SerialID,Doc,DocID,Quantity,UpdDate,SNTInf)
			Select a.StockID,@WarehID,
				i.ProductID,i.BatchID,0,a.DocTyp,i.DocID,i.QtyInv,a.CreDate,i.SNTInf
				From Inserted i
				Left Outer Join [sto].[Inventories] a On i.DocID=a.DocID
				Where a.StdID<>'R'
		Update [sto].[Inventories]
			Set StdID=z.StdID
			From [sto].[Inventories] y,
			(Select a.DocID,StdID=case when sum(a.QtyInv)>sum(case 
					when b.Serialized=1 then a.QtySer else a.QtyInv end)
				then ' ' else 'X' end
				From [sto].[InventoriesDetail] a
				Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
				Where a.DocID In (Select DocID From Inserted)
				Group By a.DocID) z
			Where y.DocID=z.DocID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fdInventoriesDetail] On [sto].[InventoriesDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	DocID,ProductID,BatchID	From Deleted) z
			Where y.Doc='IN' and y.DocID=z.DocID and 
				y.ProductID=z.ProductID	and y.BatchID=z.BatchID

		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	DocID,ProductID,BatchID	From Deleted) z
			Where y.Ing='IN' and y.IngID=z.DocID and 
				y.ProductID=z.ProductID	and y.BatchID=z.BatchID

		Update [sto].[Inventories]
			Set StdID=z.StdID
			From [sto].[Inventories] y,
			(Select a.DocID,StdID=case when sum(a.QtyInv)>sum(case 
				when b.Serialized=1 then a.QtySer else a.QtyInv end)
				then ' ' else 'X' end
				From [sto].[InventoriesDetail] a
				Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
				Where a.DocID In (Select DocID From Deleted)
				Group By a.DocID) z
			Where y.DocID=z.DocID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fuInventoriesDetail] On [sto].[InventoriesDetail] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(QtyInv)
			Begin
				Update [sto].[Transactions]
					Set Quantity=z.QtyInv
					From [sto].[Transactions] y,
					(Select	Doc='IN',DocID,ProductID,BatchID,QtyInv
						From Inserted Where QtyInv>QtySer) z
					Where y.Doc=z.Doc and y.DocID=z.DocID
						and y.ProductID=z.ProductID
						and y.BatchID=z.BatchID
			End

		If UpDate(Controlled)
			Begin
				Delete From [sto].[Transactions] 
					From [sto].[Transactions] y,
					(Select	DocID,ProductID,BatchID
						From Inserted 
						Where Controlled=0
						Group By DocID,ProductID,BatchID) z
					Where y.Doc='CI' and y.DocID=z.DocID and 
						y.ProductID=z.ProductID	and y.BatchID=z.BatchID
				Declare @WStoCon tinyint=01 -- CONTROL DE INGRESO
				Declare @WStoRet tinyint=14 -- INGRESO RETENIDO
				Declare @WStoEti tinyint=02	-- ETIQUETADO
				Declare @WStoSer tinyint=03 -- SERIALIZADO
				Declare @WStoMan tinyint=07 -- DISTRIBUCION
				Insert Into [sto].[Transactions]
					(StockID,ProductID,BatchID,Doc,DocID,Quantity,UpdDate,SNTInf,Ing,IngID,WarehID)
					Select a.StockID,i.ProductID,i.BatchID,'CI',
						i.DocID,i.QtyInv*-1,i.ConDate,i.SNTInf,'IN',i.DocID,@WStoCon
						From Inserted i 
						Left Outer Join [sto].[Inventories] a On i.DocID=a.DocID
						Where i.Controlled=1
				Insert Into [sto].[Transactions]
					(StockID,ProductID,BatchID,Doc,DocID,Quantity,UpdDate,SNTInf,Ing,IngID,WarehID)
					Select a.StockID,i.ProductID,i.BatchID,'CI',
						i.DocID,i.QtyInv,DateAdd(s,1,i.ConDate),i.SNTInf,'IN',i.DocID,
						case when i.Retained=1 then @WStoRet
							when i.Labelled=1 then @WStoEti
							when i.Serialized=1 then @WStoSer else @WStoMan end
						From Inserted i 
						Left Outer Join [sto].[Inventories] a On i.DocID=a.DocID
						Where i.Controlled=1
			End

		Update [sto].[Inventories]
			Set StdID=z.StdID
			From [sto].[Inventories] y,
			(Select a.DocID,StdID=case when sum(a.QtyInv)>sum(case 
 					when b.Serialized=1 then a.QtySer else a.QtyInv end)
				then ' ' else 'X' end
				From [sto].[InventoriesDetail] a
				Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
				Where a.DocID In (Select DocID From Inserted)
				Group By a.DocID) z
			Where y.DocID=z.DocID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
