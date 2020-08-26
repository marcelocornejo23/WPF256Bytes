IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevRejected_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevRejected]'))
	DROP INDEX [IX_salDevRejected_ID_PERIOD_COLUMNS] ON [his].[salDevRejected]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevRejectedDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevRejectedDetail]'))
	DROP INDEX [IX_salDevRejectedDetail_ID_PERIOD_COLUMNS] ON [his].[salDevRejectedDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevRejectedDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DevRejectedDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[DevRejectedDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevRejected' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DevRejected] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[DevRejected]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salDevRejectedDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salDevRejectedDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salDevRejected' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salDevRejected]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevRejectedDetail' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[DevRejectedDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevRejected' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[DevRejected]
GO

CREATE TABLE [sal].[DevRejected](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('RD'),
	[DocLet] [gen].[DocLet] NOT NULL default('R'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[OrdID] [gen].[DocID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[DOrdTypeID] [sal].[DOrdTypeID] NOT NULL,
	[DocCauseID] [gen].[StdCauseID],
	[EventTypeID] [snt].[EventTypeID] NOT NULL,
	[LogAgentID] [sal].[CustomerID] NOT NULL,
	[ShipTypeID] [log].[ShipTypeID] NOT NULL DEFAULT(4),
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
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Cai] [acc].[Cai] NOT NULL,
	[CaiExp] [acc].[CaiExp] NULL,	
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.DevRejected] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.DevRejected] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[DevRejected] ADD CONSTRAINT [DF_DevRejected_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[DevRejected]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[DevRejected]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevRejected))   
GO

CREATE NONCLUSTERED INDEX IX_salDevRejected_ID_PERIOD_COLUMNS   
   ON his.salDevRejected (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [sal].[DevRejectedDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Quantity] [int] NOT NULL,
	[SNTInf] [bit] NOT NULL default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.DevRejectedDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.DevRejectedDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sal].[DevRejectedDetail] ADD CONSTRAINT [DF_DevRejectedDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[DevRejectedDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[DevRejectedDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevRejectedDetail))   
GO

CREATE NONCLUSTERED INDEX IX_salDevRejectedDetail_ID_PERIOD_COLUMNS   
   ON his.salDevRejectedDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, SerialID);   
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdDevRejected]'))
	Drop Trigger [sal].[fdDevRejected]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuDevRejected]'))
	Drop Trigger [sal].[fuDevRejected]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiDevRejectedDetail]'))
	Drop Trigger [sal].[fiDevRejectedDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdDevRejectedDetail]'))
	Drop Trigger [sal].[fdDevRejectedDetail]
GO

Create Trigger [sal].[fdDevRejected] On [sal].[DevRejected] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[DevRejectedDetail] Where DocID In 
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

Create Trigger [sal].[fuDevRejected] On [sal].[DevRejected] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Transactions] Where Doc='RD' and DocID In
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

Create Trigger [sal].[fiDevRejectedDetail] On [sal].[DevRejectedDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Declare @WarehID int=(Select WarehID From [sto].[Warehouses] Where ColName='WRetRdv')
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,@WarehID,i.ProductID,i.BatchID,i.SerialID,
				a.CreDate,i.Quantity*-1 From Inserted i 
				Left Outer Join [sal].[DevRejected] a On i.DocID=a.DocID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sal].[fdDevRejectedDetail] On [sal].[DevRejectedDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.SerialID
				From Deleted d) z
			Where y.Doc='RD' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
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

