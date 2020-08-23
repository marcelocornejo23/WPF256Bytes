IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoMovements_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoMovements]'))
	DROP INDEX [IX_stoMovements_ID_PERIOD_COLUMNS] ON [his].[stoMovements]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Movements' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[Movements] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[Movements]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoMovements' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoMovements]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Movements' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[Movements]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoTransactions_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoTransactions]'))
	DROP INDEX [IX_stoTransactions_ID_PERIOD_COLUMNS] ON [his].[stoTransactions]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Transactions' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[Transactions] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[Transactions]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoTransactions' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoTransactions]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Transactions' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[Transactions]
GO

CREATE TABLE [sto].[Transactions](
	[Doc] [gen].[Doc] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL Default(0),
	[Ing] [gen].[Doc] NOT NULL default(''),
	[IngID] [gen].[DocID] NOT NULL default(0),
	[Quantity] [int] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL Default(0),
	[SNTInf] [bit] NOT NULL Default(0),
	[TransNum] [snt].[TransNum] NOT NULL Default(0),
	[UpdDate] [datetime] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.Transactions] PRIMARY KEY CLUSTERED 
(	[Doc] ASC, [DocID] ASC, [StockID] ASC, [WarehID] ASC, 
	[ProductID] ASC, [BatchID] ASC, [SerialID] ASC,
	[Ing] ASC, [IngID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.Transactions] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sto].[Transactions] ADD CONSTRAINT [DF_Transactions_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[Transactions]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[Transactions]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoTransactions))   
GO

CREATE NONCLUSTERED INDEX IX_stoTransactions_ID_PERIOD_COLUMNS   
   ON his.stoTransactions (ValidFrom, ValidTo, Doc, DocID, StockID, WarehID, ProductID, BatchID, SerialID, Ing, IngID);   
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fiTransactions]'))
	Drop Trigger [sto].[fiTransactions]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdTransactions]'))
	Drop Trigger [sto].[fdTransactions]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuTransactions]'))
	Drop Trigger [sto].[fuTransactions]
GO

Create Trigger [sto].[fiTransactions] On [sto].[Transactions] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[ProductBatchs]
			Set Units=y.Units+z.Units,WStoCon=y.WStoCon+z.WStoCon,
				WStoEti=y.WStoEti+z.WStoEti,WStoSer=y.WStoSer+z.WStoSer,
				WStoSnt=y.WStoSnt+z.WStoSnt,WStoRep=y.WStoRep+z.WStoRep,
				WStoRev=y.WStoRev+z.WStoRev,WStoAut=y.WStoAut+z.WStoAut,
				WRetDev=y.WRetDev+z.WRetDev,WRetSnv=y.WRetSnv+z.WRetSnv,
				WRetDec=y.WRetDec+z.WRetDec,WRetDes=y.WRetDes+z.WRetDes,
				WRetFal=y.WRetFal+z.WRetFal,WRetIng=y.WRetIng+z.WRetIng,
				WRetRdv=y.WRetRdv+z.WRetRdv,WRetSnt=y.WRetSnt+z.WRetSnt
			From [sto].[ProductBatchs] y,
			(Select StockID,ProductID,BatchID,
				Units=sum(Units),WStoCon=sum(WStoCon),
				WStoEti=sum(WStoEti),WStoSer=sum(WStoSer),
				WStoSnt=sum(WStoSnt),WStoRep=sum(WStoRep),
				WStoRev=sum(WStoRev),WStoAut=sum(WStoAut),
				WRetDev=sum(WRetDev),WRetSnv=sum(WRetSnv),
				WRetDec=sum(WRetDec),WRetDes=sum(WRetDes),
				WRetFal=sum(WRetFal),WRetIng=sum(WRetIng),
				WRetRdv=sum(WRetRdv),WRetSnt=sum(WRetSnt)
				From (Select i.StockID,i.ProductID,i.BatchID,Units=sum(i.Quantity),
					WStoCon=case when i.WarehID=01 then sum(i.Quantity) else 0 end,
					WStoEti=case when i.WarehID=02 then sum(i.Quantity) else 0 end,
					WStoSer=case when i.WarehID=03 then sum(i.Quantity) else 0 end,
					WStoSnt=case when i.WarehID=04 then sum(i.Quantity) else 0 end,
					WStoRep=case when i.WarehID=05 then sum(i.Quantity) else 0 end,
					WStoRev=case when i.WarehID=06 then sum(i.Quantity) else 0 end,
					WStoAut=case when i.WarehID=08 then sum(i.Quantity) else 0 end,
					WRetDev=case when i.WarehID=09 then sum(i.Quantity) else 0 end,
					WRetSnv=case when i.WarehID=10 then sum(i.Quantity) else 0 end,
					WRetDec=case when i.WarehID=11 then sum(i.Quantity) else 0 end,
					WRetDes=case when i.WarehID=12 then sum(i.Quantity) else 0 end,
					WRetFal=case when i.WarehID=13 then sum(i.Quantity) else 0 end,
					WRetIng=case when i.WarehID=14 then sum(i.Quantity) else 0 end,
					WRetRdv=case when i.WarehID=15 then sum(i.Quantity) else 0 end,
					WRetSnt=case when i.WarehID=16 then sum(i.Quantity) else 0 end
					From Inserted i
					Group By i.StockID,i.WarehID,i.ProductID,i.BatchID) x
				Group By StockID,ProductID,BatchID) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID		
				and y.BatchID=z.BatchID
		Insert Into [sto].[ProductBatchs] 
			(stockid,productid,batchid,batch,expdate,
				units,wstocon,wstoeti,wstoser,
				wstosnt,wstorep,wstorev,wstoaut,
				wretdev,wretsnv,wretdec,wretdes,
				wretfal,wreting,wretrdv,wretsnt)
			Select StockID,ProductID,BatchID,Batch,ExpDate,
				Units=sum(Units),WStoCon=sum(WStoCon),
				WStoEti=sum(WStoEti),WStoSer=sum(WStoSer),
				WStoSnt=sum(WStoSnt),WStoRep=sum(WStoRep),
				WStoRev=sum(WStoRev),WStoAut=sum(WStoAut),
				WRetDev=sum(WRetDev),WRetSnv=sum(WRetSnv),
				WRetDec=sum(WRetDec),WRetDes=sum(WRetDes),
				WRetFal=sum(WRetFal),WRetIng=sum(WRetIng),
				WRetRdv=sum(WRetRdv),WRetSnt=sum(WRetSnt)
				From (Select i.stockid,i.productid,i.batchid,b.batch,
						ExpDate=Convert(varchar(4),b.VtoDate,12),Units=sum(i.Quantity),
						WStoCon=case when i.WarehID=01 then sum(i.Quantity) else 0 end,
						WStoEti=case when i.WarehID=02 then sum(i.Quantity) else 0 end,
						WStoSer=case when i.WarehID=03 then sum(i.Quantity) else 0 end,
						WStoSnt=case when i.WarehID=04 then sum(i.Quantity) else 0 end,
						WStoRep=case when i.WarehID=05 then sum(i.Quantity) else 0 end,
						WStoRev=case when i.WarehID=06 then sum(i.Quantity) else 0 end,
						WStoAut=case when i.WarehID=08 then sum(i.Quantity) else 0 end,
						WRetDev=case when i.WarehID=09 then sum(i.Quantity) else 0 end,
						WRetSnv=case when i.WarehID=10 then sum(i.Quantity) else 0 end,
						WRetDec=case when i.WarehID=11 then sum(i.Quantity) else 0 end,
						WRetDes=case when i.WarehID=12 then sum(i.Quantity) else 0 end,
						WRetFal=case when i.WarehID=13 then sum(i.Quantity) else 0 end,
						WRetIng=case when i.WarehID=14 then sum(i.Quantity) else 0 end,
						WRetRdv=case when i.WarehID=15 then sum(i.Quantity) else 0 end,
						WRetSnt=case when i.WarehID=16 then sum(i.Quantity) else 0 end
						From Inserted i
						Left Outer Join [pro].[Batchs] b On i.batchid=b.batchid
						Left Outer Join [sto].[ProductBatchs] p On i.stockid=p.stockid and 
							i.productid=p.productid and i.batchid=p.batchid
						Where p.stockid is null
						Group By i.stockid,i.WarehID,i.productid,i.batchid,
							b.batch,Convert(varchar(4),b.VtoDate,12)) x
				Group By StockID,ProductID,BatchID,Batch,ExpDate
		Update [pro].[ProdSerials]
			Set WarehID=z.WarehID,Active=z.Active
			From [pro].[ProdSerials] y,
			(Select SerialID,WarehID,
				Active=case when Quantity>0 then 1 else 0 end
				From [sto].[Transactions] 
					Where SerialID in (Select SerialID From Inserted) 
						and Convert(varchar(20),SerialID)+Convert(varchar,UpdDate,121) In 	
						(Select Max(Convert(varchar(20),SerialID)+Convert(varchar,UpdDate,121)) 
						From [sto].[Transactions] 
						Where SerialID in (Select SerialID From Inserted)
						Group By SerialID)) z
			Where y.SerialID=z.SerialID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fdTransactions] On [sto].[Transactions] For Delete
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[ProductBatchs]
			Set Units=y.Units-z.Units,WStoCon=y.WStoCon-z.WStoCon,
				WStoEti=y.WStoEti-z.WStoEti,WStoSer=y.WStoSer-z.WStoSer,
				WStoSnt=y.WStoSnt-z.WStoSnt,WStoRep=y.WStoRep-z.WStoRep,
				WStoRev=y.WStoRev-z.WStoRev,WStoAut=y.WStoAut-z.WStoAut,
				WRetDev=y.WRetDev-z.WRetDev,WRetSnv=y.WRetSnv-z.WRetSnv,
				WRetDec=y.WRetDec-z.WRetDec,WRetDes=y.WRetDes-z.WRetDes,
				WRetFal=y.WRetFal-z.WRetFal,WRetIng=y.WRetIng-z.WRetIng,
				WRetRdv=y.WRetRdv-z.WRetRdv,WRetSnt=y.WRetSnt-z.WRetSnt
			From [sto].[ProductBatchs] y,
			(Select StockID,ProductID,BatchID,
				Units=sum(Units),WStoCon=sum(WStoCon),
				WStoEti=sum(WStoEti),WStoSer=sum(WStoSer),
				WStoSnt=sum(WStoSnt),WStoRep=sum(WStoRep),
				WStoRev=sum(WStoRev),WStoAut=sum(WStoAut),
				WRetDev=sum(WRetDev),WRetSnv=sum(WRetSnv),
				WRetDec=sum(WRetDec),WRetDes=sum(WRetDes),
				WRetFal=sum(WRetFal),WRetIng=sum(WRetIng),
				WRetRdv=sum(WRetRdv),WRetSnt=sum(WRetSnt)
				From (Select d.StockID,d.ProductID,d.BatchID,Units=sum(d.Quantity),
					WStoCon=case when d.WarehID=01 then sum(d.Quantity) else 0 end,
					WStoEti=case when d.WarehID=02 then sum(d.Quantity) else 0 end,
					WStoSer=case when d.WarehID=03 then sum(d.Quantity) else 0 end,
					WStoSnt=case when d.WarehID=04 then sum(d.Quantity) else 0 end,
					WStoRep=case when d.WarehID=05 then sum(d.Quantity) else 0 end,
					WStoRev=case when d.WarehID=06 then sum(d.Quantity) else 0 end,
					WStoAut=case when d.WarehID=08 then sum(d.Quantity) else 0 end,
					WRetDev=case when d.WarehID=09 then sum(d.Quantity) else 0 end,
					WRetSnv=case when d.WarehID=10 then sum(d.Quantity) else 0 end,
					WRetDec=case when d.WarehID=11 then sum(d.Quantity) else 0 end,
					WRetDes=case when d.WarehID=12 then sum(d.Quantity) else 0 end,
					WRetFal=case when d.WarehID=13 then sum(d.Quantity) else 0 end,
					WRetIng=case when d.WarehID=14 then sum(d.Quantity) else 0 end,
					WRetRdv=case when d.WarehID=15 then sum(d.Quantity) else 0 end,
					WRetSnt=case when d.WarehID=16 then sum(d.Quantity) else 0 end
					From Deleted d
					Group By d.StockID,d.WarehID,d.ProductID,d.BatchID) x
				Group By StockID,ProductID,BatchID) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID		
				and y.BatchID=z.BatchID
		Update [pro].[ProdSerials]
			Set WarehID=z.WarehID,Active=z.Active
			From [pro].[ProdSerials] y,
			(Select SerialID,WarehID,
				Active=case when Quantity>0 then 1 else 0 end
				From [sto].[Transactions] 
					Where SerialID in (Select SerialID From Deleted) 
						and Convert(varchar(20),SerialID)+Convert(varchar,UpdDate,121) In 	
						(Select Max(Convert(varchar(20),SerialID)+Convert(varchar,UpdDate,121)) 
						From [sto].[Transactions] 
						Where SerialID in (Select SerialID From Deleted)
						Group By SerialID)) z
			Where y.SerialID=z.SerialID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fuTransactions] On [sto].[Transactions] For Update
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[ProductBatchs]
			Set Units=y.Units+z.Units,WStoCon=y.WStoCon+z.WStoCon,
				WStoEti=y.WStoEti+z.WStoEti,WStoSer=y.WStoSer+z.WStoSer,
				WStoSnt=y.WStoSnt+z.WStoSnt,WStoRep=y.WStoRep+z.WStoRep,
				WStoRev=y.WStoRev+z.WStoRev,WStoAut=y.WStoAut+z.WStoAut,
				WRetDev=y.WRetDev+z.WRetDev,WRetSnv=y.WRetSnv+z.WRetSnv,
				WRetDec=y.WRetDec+z.WRetDec,WRetDes=y.WRetDes+z.WRetDes,
				WRetFal=y.WRetFal+z.WRetFal,WRetIng=y.WRetIng+z.WRetIng,
				WRetRdv=y.WRetRdv+z.WRetRdv,WRetSnt=y.WRetSnt+z.WRetSnt
			From [sto].[ProductBatchs] y,
			(Select StockID,ProductID,BatchID,
				Units=sum(Units),WStoCon=sum(WStoCon),
				WStoEti=sum(WStoEti),WStoSer=sum(WStoSer),
				WStoSnt=sum(WStoSnt),WStoRep=sum(WStoRep),
				WStoRev=sum(WStoRev),WStoAut=sum(WStoAut),
				WRetDev=sum(WRetDev),WRetSnv=sum(WRetSnv),
				WRetDec=sum(WRetDec),WRetDes=sum(WRetDes),
				WRetFal=sum(WRetFal),WRetIng=sum(WRetIng),
				WRetRdv=sum(WRetRdv),WRetSnt=sum(WRetSnt)
				From (Select i.StockID,i.ProductID,i.BatchID,Units=sum(i.Quantity-d.Quantity),
					WStoCon=case when i.WarehID=01 then sum(i.Quantity-d.Quantity) else 0 end,
					WStoEti=case when i.WarehID=02 then sum(i.Quantity-d.Quantity) else 0 end,
					WStoSer=case when i.WarehID=03 then sum(i.Quantity-d.Quantity) else 0 end,
					WStoSnt=case when i.WarehID=04 then sum(i.Quantity-d.Quantity) else 0 end,
					WStoRep=case when i.WarehID=05 then sum(i.Quantity-d.Quantity) else 0 end,
					WStoRev=case when i.WarehID=06 then sum(i.Quantity-d.Quantity) else 0 end,
					WStoAut=case when i.WarehID=08 then sum(i.Quantity-d.Quantity) else 0 end,
					WRetDev=case when i.WarehID=09 then sum(i.Quantity-d.Quantity) else 0 end,
					WRetSnv=case when i.WarehID=10 then sum(i.Quantity-d.Quantity) else 0 end,
					WRetDec=case when i.WarehID=11 then sum(i.Quantity-d.Quantity) else 0 end,
					WRetDes=case when i.WarehID=12 then sum(i.Quantity-d.Quantity) else 0 end,
					WRetFal=case when i.WarehID=13 then sum(i.Quantity-d.Quantity) else 0 end,
					WRetIng=case when i.WarehID=14 then sum(i.Quantity-d.Quantity) else 0 end,
					WRetRdv=case when i.WarehID=15 then sum(i.Quantity-d.Quantity) else 0 end,
					WRetSnt=case when i.WarehID=16 then sum(i.Quantity-d.Quantity) else 0 end
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.WarehID=d.WarehID
						and i.ProductID=d.ProductID
						and i.BatchID=d.BatchID
					Group By i.StockID,i.WarehID,i.ProductID,i.BatchID) x
				Group By StockID,ProductID,BatchID) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID		
				and y.BatchID=z.BatchID			
		Update [pro].[ProdSerials]
			Set WarehID=z.WarehID,Active=z.Active
			From [pro].[ProdSerials] y,
			(Select SerialID,WarehID,
				Active=case when Quantity>0 then 1 else 0 end
				From [sto].[Transactions] 
					Where SerialID in (Select SerialID From Inserted) 
						and Convert(varchar(20),SerialID)+Convert(varchar,UpdDate,121) In 	
						(Select Max(Convert(varchar(20),SerialID)+Convert(varchar,UpdDate,121)) 
						From [sto].[Transactions] 
						Where SerialID in (Select SerialID From Inserted)
						Group By SerialID)) z
			Where y.SerialID=z.SerialID							
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_sto.Transactions_SerialIDUpdDate' 
    AND object_id = OBJECT_ID('[sto].[Transactions]'))
	DROP INDEX [IN_sto.Transactions_SerialIDUpdDate] ON [sto].[Transactions]
CREATE NONCLUSTERED INDEX [IN_sto.Transactions_SerialIDUpdDate]
	ON [sto].[Transactions] ([SerialID]) INCLUDE ([UpdDate])		
GO
