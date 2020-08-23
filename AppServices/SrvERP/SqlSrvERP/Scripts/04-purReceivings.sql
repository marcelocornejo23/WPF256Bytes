IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purReceivings_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purReceivings]'))
	DROP INDEX [IX_purReceivings_ID_PERIOD_COLUMNS] ON [his].[purReceivings]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purReceivingsDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purReceivingsDetail]'))
	DROP INDEX [IX_purReceivingsDetail_ID_PERIOD_COLUMNS] ON [his].[purReceivingsDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ReceivingsDetail' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[ReceivingsDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[ReceivingsDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Receivings' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[Receivings] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[Receivings]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purReceivingsDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purReceivingsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purReceivings' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purReceivings]
GO

CREATE TABLE [pur].[Receivings](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('IC'),
	[RemLet] [gen].[DocLet] NOT NULL,
	[RemPto] [gen].[DocPto] NOT NULL,
	[RemNum] [gen].[DocNum] NOT NULL,
	[InvLet] [gen].[DocLet] NOT NULL,
	[InvPto] [gen].[DocPto] NOT NULL,
	[InvNum] [gen].[DocNum] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[FacItemID] [gen].[FacItemID] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[SuppPayID] [pur].[SupplierID] NOT NULL,	
	[LaboratoryID] [alf].[LaboratoryID] NOT NULL,
	[Priority] [tinyint] NOT NULL DEFAULT(3),
	[CarrierID] [log].[CarrierID] NOT NULL,
	[LogAgentID] [pur].[SupplierID] NOT NULL,
	[EventTypeID] [snt].[EventTypeID] NOT NULL default(2),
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
 CONSTRAINT [PK_pur.Receivings] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.Receivings] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[Receivings] ADD CONSTRAINT [DF_Receivings_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[Receivings]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[Receivings]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purReceivings))   
GO

CREATE NONCLUSTERED INDEX IX_purReceivings_ID_PERIOD_COLUMNS   
   ON his.purReceivings (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [pur].[ReceivingsDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[QtyRem] [int] NOT NULL,
	[QtyIng] [int] NOT NULL,
	[QtyDev] [int] NOT NULL default(0),
	[QtySer] [int] NOT NULL default(0),
	[QtySnt] [int] NOT NULL default(0),
	[Controlled] [bit] NOT NULL default(0),
	[Retained] [bit] NOT NULL default(0),
	[Serialized] [bit] NOT NULL default(0),
	[Labelled] [bit] NOT NULL default(0),
	[SNTInf] [bit] NOT NULL default(0),
	[ConUser] [dbo].[UserName] NOT NULL,
	[ConDate] [datetime] NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.ReceivingsDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [ProductID] ASC, [BatchID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.ReceivingsDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [pur].[ReceivingsDetail] ADD CONSTRAINT [DF_ReceivingsDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[ReceivingsDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[ReceivingsDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purReceivingsDetail))   
GO

CREATE NONCLUSTERED INDEX IX_purReceivingsDetail_ID_PERIOD_COLUMNS   
   ON his.purReceivingsDetail (ValidFrom, ValidTo, DocID, ProductID, BatchID);   
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdReceivings]'))
	Drop Trigger [pur].[fdReceivings]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuReceivings]'))
	Drop Trigger [pur].[fuReceivings]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiReceivingsDetail]'))
	Drop Trigger [pur].[fiReceivingsDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdReceivingsDetail]'))
	Drop Trigger [pur].[fdReceivingsDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuReceivingsDetail]'))
	Drop Trigger [pur].[fuReceivingsDetail]
GO

Create Trigger [pur].[fdReceivings] On [pur].[Receivings] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[ReceivingsDetail] Where DocID In 
			(Select docid From Deleted)
		Delete From [pur].[OrdersCancel] Where DocID In
			(Select docid From Deleted)	
		Delete From [sal].[SegOrders] Where DocID In
			(Select docid From Deleted)		
		Delete From [sto].[Transactions] Where Doc='IN' and DocID In 
			(Select docid From Deleted)
		Delete From [sto].[Transactions] Where Doc='CI' and Ing='IN' and IngID In 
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

Create Trigger [pur].[fuReceivings] On [pur].[Receivings] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StockID)
			Begin
				Update [sto].[Transactions]
					Set StockID=z.StockID
					From [sto].[Transactions] y,
					(Select DocID,StockID From Inserted) z
					Where y.Doc='IC' and y.DocID=z.DocID
			End
		If Update(StdID)
			Begin
				Delete From [pur].[OrdersCancel] Where DocID In
					(Select i.DocID From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.StdID='A' and d.StdID<>'A')
				Delete From [sal].[SegOrders] Where DocID In
					(Select i.DocID From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.StdID='A' and d.StdID<>'A')
				Delete From [sto].[Transactions] Where Doc='IC' and DocID In
					(Select i.DocID From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.StdID='A' and d.StdID<>'A')
			End
		If Update(RemPto) or Update(RemNum) or Update(SupplierID)
			Update [pur].[DispatchNotes]
				Set DocPto=z.RemPto,DocNum=z.RemNum,SupplierID=z.SupplierID
				From [pur].[DispatchNotes] y,
				(Select r.DocID,i.RemPto,i.RemNum,i.SupplierID
					From Inserted i
					Left Outer Join Deleted d On i.DocID=d.DocID
					Left Outer Join [pur].[DispatchNotes] r On 
						d.SupplierID=r.SupplierID and d.DocDate=r.DocDate
						and d.RemPto=r.DocPto and d.RemNum=r.DocNum) z
				Where y.DocID=z.DocID
		If Update(InvLet) or Update(InvPto) or Update(InvNum) 
			or Update(SupplierID) or Update(SuppPayID)
			Update [pur].[Invoices]
				Set DocLet=z.InvLet,DocPto=z.InvPto,DocNum=z.InvNum,
					SupplierID=z.SupplierID,SuppPayID=z.SuppPayID
				From [pur].[Invoices] y,
				(Select r.DocID,i.InvLet,i.InvPto,i.InvNum,
					i.SupplierID,i.SuppayID
					From Inserted i
					Left Outer Join Deleted d On i.DocID=d.DocID
					Left Outer Join [inv].[Invoices] r On 
						d.SupplierID=r.SupplierID and d.DocDate=r.DocDate
						and d.InvPto=r.DocPto and d.InvNum=r.DocNum) z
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

Create Trigger [pur].[fiReceivingsDetail] On [pur].[ReceivingsDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Declare @WarehID tinyint=1 -- CONTROL DE INGRESO
	Begin Try
		Insert Into [sto].[Transactions]
			(StockID,WarehID,ProductID,BatchID,Doc,DocID,Quantity,UpdDate,SNTInf)
			Select a.StockID,@WarehID,i.ProductID,i.BatchID,a.DocTyp,
				i.DocID,i.QtyRem,a.CreDate,i.SNTInf
				From Inserted i
				Left Outer Join [pur].[Receivings] a On i.DocID=a.DocID
				Where a.StdID<>'R'
		Update [pur].[Receivings]
			Set StdID=z.StdID
			From [pur].[Receivings] y,
			(Select a.DocID,StdID=case when sum(a.QtyIng)>sum(case 
					when b.SntInf=1 then a.QtySnt 
					when b.Serialized=1 then a.QtySer else a.QtyIng end)
				then ' ' else 'X' end
				From [pur].[ReceivingsDetail] a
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

Create Trigger [pur].[fdReceivingsDetail] On [pur].[ReceivingsDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	DocID,ProductID,BatchID
				From Deleted
				Group By DocID,ProductID,BatchID) z
			Where y.Doc='IC' and y.DocID=z.DocID and 
				y.ProductID=z.ProductID	and y.BatchID=z.BatchID

		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	DocID,ProductID,BatchID
				From Deleted
				Group By DocID,ProductID,BatchID) z
			Where y.Ing='IC' and y.IngID=z.DocID and 
				y.ProductID=z.ProductID	and y.BatchID=z.BatchID

		Update [pur].[Receivings]
			Set StdID=z.StdID
			From [pur].[Receivings] y,
			(Select a.DocID,StdID=case when sum(a.QtyIng)>sum(case 
					when b.SntInf=1 then a.QtySnt 
					when b.Serialized=1 then a.QtySer else a.QtyIng end)
				then ' ' else 'X' end
				From [pur].[ReceivingsDetail] a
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

Create Trigger [pur].[fuReceivingsDetail] On [pur].[ReceivingsDetail] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(QtyRem)
			Begin
				Update [sto].[Transactions]
					Set Quantity=z.QtyRem
					From [sto].[Transactions] y,
					(Select	Doc='IC',DocID,ProductID,BatchID,QtyRem
						From Inserted) z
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
						i.DocID,i.QtyRem*-1,i.ConDate,i.SNTInf,'IC',i.DocID,@WStoCon
						From Inserted i 
						Left Outer Join [pur].[Receivings] a On i.DocID=a.DocID
						Where i.Controlled=1
				Insert Into [sto].[Transactions]
					(StockID,ProductID,BatchID,Doc,DocID,Quantity,UpdDate,SNTInf,Ing,IngID,WarehID)
					Select a.StockID,i.ProductID,i.BatchID,'CI',
						i.DocID,i.QtyIng,DateAdd(s,1,i.ConDate),i.SNTInf,'IC',i.DocID,
						case when i.Retained=1 then @WStoRet
							when i.Labelled=1 then @WStoEti
							when i.Serialized=1 then @WStoSer else @WStoMan end
						From Inserted i 
						Left Outer Join [pur].[Receivings] a On i.DocID=a.DocID
						Where i.Controlled=1
			End

		Update [pur].[Receivings]
			Set StdID=z.StdID
			From [pur].[Receivings] y,
			(Select a.DocID,StdID=case when sum(a.QtyIng)>sum(case 
					when b.SntInf=1 then a.QtySnt 
					when b.Serialized=1 then a.QtySer else a.QtyIng end)
				then ' ' else 'X' end
				From [pur].[ReceivingsDetail] a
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

