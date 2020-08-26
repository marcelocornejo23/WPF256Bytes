IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevolutions_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevolutions]'))
	DROP INDEX [IX_salDevolutions_ID_PERIOD_COLUMNS] ON [his].[salDevolutions]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevolutionsDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevolutionsDetail]'))
	DROP INDEX [IX_salDevolutionsDetail_ID_PERIOD_COLUMNS] ON [his].[salDevolutionsDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevolutionsDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DevolutionsDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[DevolutionsDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Devolutions' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[Devolutions] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[Devolutions]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevolutionsDetail' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[DevolutionsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Devolutions' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[Devolutions]
GO

CREATE TABLE [sal].[Devolutions](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('DV'),
	[OrdID] [gen].[DocID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[DOrdTypeID] [sal].[DOrdTypeID] NOT NULL,
	[EventTypeID] [snt].[EventTypeID] NOT NULL,
	[LogAgentID] [sal].[CustomerID] NOT NULL,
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
 CONSTRAINT [PK_sal.Devolutions] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.Devolutions] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[Devolutions] ADD CONSTRAINT [DF_Devolutions_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[Devolutions]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[Devolutions]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevolutions))   
GO

CREATE NONCLUSTERED INDEX IX_salDevolutions_ID_PERIOD_COLUMNS   
   ON his.salDevolutions (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [sal].[DevolutionsDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[QtyDev] [int] NOT NULL,
	[QtyApp] [int] NOT NULL,
	[QtyRev] [int] NOT NULL,
	[QtyRdv] [int] NOT NULL,
	[SerialPD] [pro].[SerialID] NOT NULL,
	[SNTInf] [bit] NOT NULL default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.DevolutionsDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.DevolutionsDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sal].[DevolutionsDetail] ADD CONSTRAINT [DF_DevolutionsDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[DevolutionsDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[DevolutionsDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevolutionsDetail))   
GO

CREATE NONCLUSTERED INDEX IX_salDevolutionsDetail_ID_PERIOD_COLUMNS   
   ON his.salDevolutionsDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, SerialID);   
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdDevolutions]'))
	Drop Trigger [sal].[fdDevolutions]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuDevolutions]'))
	Drop Trigger [sal].[fuDevolutions]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiDevolutionsDetail]'))
	Drop Trigger [sal].[fiDevolutionsDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdDevolutionsDetail]'))
	Drop Trigger [sal].[fdDevolutionsDetail]
GO

Create Trigger [sal].[fdDevolutions] On [sal].[Devolutions] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[DevolutionsDetail] Where DocID In 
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

Create Trigger [sal].[fuDevolutions] On [sal].[Devolutions] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Transactions] Where Doc='DV' and DocID In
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

Create Trigger [sal].[fiDevolutionsDetail] On [sal].[DevolutionsDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Declare @WRetDevID int=(Select WarehID From [sto].[Warehouses] Where ColName='WRetDev')
		Declare @WStoManID int=(Select WarehID From [sto].[Warehouses] Where ColName='WStoMan')
		Declare @WStoRevID int=(Select WarehID From [sto].[Warehouses] Where ColName='WStoRev')
		Declare @WRetRdvID int=(Select WarehID From [sto].[Warehouses] Where ColName='WRetRdv')
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,@WRetDevID,i.ProductID,i.BatchID,i.SerialID,
				a.CreDate,i.QtyDev*-1 From Inserted i 
				Left Outer Join [sal].[Devolutions] a On i.DocID=a.DocID
				Where i.QtyApp>0
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,@WStoManID,i.ProductID,i.BatchID,i.SerialID,
				DateAdd(s,1,a.CreDate),i.QtyApp From Inserted i 
				Left Outer Join [sal].[Devolutions] a On i.DocID=a.DocID
				Where i.QtyApp>0
			Union
			Select a.DocTyp,i.DocID,a.StockID,@WStoRevID,i.ProductID,i.BatchID,i.SerialID,
				DateAdd(s,1,a.CreDate),i.QtyRev	From Inserted i 
				Left Outer Join [sal].[Devolutions] a On i.DocID=a.DocID
				Where i.QtyRev>0
			Union
			Select a.DocTyp,i.DocID,a.StockID,@WRetRdvID,i.ProductID,i.BatchID,i.SerialID,
				DateAdd(s,1,a.CreDate),i.QtyRdv	From Inserted i 
				Left Outer Join [sal].[Devolutions] a On i.DocID=a.DocID
				Where i.QtyRdv>0
		Insert Into [sal].[DevOrdersCancel] 
			(OrdID,Doc,DocID,ProductID,BatchID,SerialID,QtyRdv,QtyApp,QtyDev)
			Select a.OrdID,a.DocTyp,i.DocID,i.ProductID,i.BatchID,i.SerialPD,
				i.QtyRdv,i.QtyApp+i.QtyRev,(i.QtyRdv+i.QtyApp+i.QtyRev)*-1
				From Inserted i
				Left Outer Join [sal].[Devolutions] a On i.DocID=a.DocID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sal].[fdDevolutionsDetail] On [sal].[DevolutionsDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.SerialID
				From Deleted d) z
			Where y.Doc='DV' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.SerialID=z.SerialID
		Delete From [sal].[DevOrdersCancel] 
			From [sal].[DevOrdersCancel] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.SerialPD
				From Deleted d
				Group By d.DocID,d.ProductID,d.BatchID,d.SerialPD) z
			Where y.Doc='DV' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.SerialID=z.SerialPD
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO


