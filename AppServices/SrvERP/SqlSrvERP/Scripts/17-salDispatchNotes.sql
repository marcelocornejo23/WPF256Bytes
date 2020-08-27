IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDispatchNotes_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDispatchNotes]'))
	DROP INDEX [IX_salDispatchNotes_ID_PERIOD_COLUMNS] ON [his].[salDispatchNotes]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDispatchNotesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDispatchNotesDetail]'))
	DROP INDEX [IX_salDispatchNotesDetail_ID_PERIOD_COLUMNS] ON [his].[salDispatchNotesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DispatchNotesDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DispatchNotesDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[DispatchNotesDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DispatchNotes' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DispatchNotes] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[DispatchNotes]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salDispatchNotesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salDispatchNotesDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salDispatchNotes' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salDispatchNotes]
GO

CREATE TABLE [sal].[DispatchNotes](
	[DocID] [gen].[DocID] IDENTITY(1,1) NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[FacItemID] [gen].[FacItemID] NOT NULL,
	[DocTypeID] [gen].[DocTypeID] NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('RV'),
	[DocLet] [gen].[DocLet] NOT NULL default('R'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[Trans] [tinyint] NOT NULL,	
	[DocDate] [gen].[DocDate] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[CustInvID] [sal].[CustomerID] NOT NULL,	
	[CustPayID] [sal].[CustomerID] NOT NULL,	
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[DaysDue] [int] NOT NULL Default(0),
	[PayMethID] [acc].[PayMethID] NOT NULL,
	[DaysVal] [int] NOT NULL Default(0),
	[WorkID] [gen].[WorkID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL Default(1),
	[EventTypeID] [snt].[EventTypeID] NOT NULL default(1),
	[LogAgentID] [sal].[CustomerID] NOT NULL,
	[TemplateID] [sal].[TemplateID] NOT NULL Default(0),
	[FixPrice] [tinyint] NOT NULL Default(1),
	[DecPrice] [tinyint] NOT NULL Default(2),
	[Cai] [acc].[Cai] NOT NULL,
	[CaiExp] [acc].[CaiExp] NULL,	
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Copies] [tinyint] NOT NULL DEFAULT(0),
	[SignDispatchNotes] [bit] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.DispatchNotes] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.DispatchNotesDocLet] UNIQUE NONCLUSTERED 
	([DocLet] ASC, [DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.DispatchNotes] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[DispatchNotes] ADD CONSTRAINT [DF_DispatchNotes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[DispatchNotes]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[DispatchNotes]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDispatchNotes))   
GO

CREATE NONCLUSTERED INDEX IX_salDispatchNotes_ID_PERIOD_COLUMNS   
   ON his.salDispatchNotes (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [sal].[DispatchNotesDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[OrdID] [gen].[DocID] NOT NULL,
	[DesID] [gen].[DocID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[UnitPrice] [money] NOT NULL,
	[Disc1] [gen].[Disc1] NOT NULL,
	[Disc2] [gen].[Disc2] NOT NULL,
	[DecPrice] [tinyint] NOT NULL Default(2),
	[FixPrice] [bit] NOT NULL Default(0),
	[AverageCost] [money] NOT NULL,
	[LastCost] [money] NOT NULL,
	[Quantity] [int] NOT NULL,
	[SNTInf] [bit] NOT NULL default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.DispatchNotesDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [Item] ASC, [OrdID] ASC, 
		[PackID] ASC, [ProductID] ASC, [BatchID] ASC, [SerialID] ASC,
		[UnitPrice] ASC, [Disc1] ASC, [Disc2] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.DispatchNotesDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sal].[DispatchNotesDetail] ADD CONSTRAINT [DF_DispatchNotesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[DispatchNotesDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[DispatchNotesDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDispatchNotesDetail))   
GO

CREATE NONCLUSTERED INDEX IX_salDispatchNotesDetail_ID_PERIOD_COLUMNS   
   ON his.salDispatchNotesDetail (ValidFrom, ValidTo, DocID, ProductID);   
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiDispatchNotesDetail]'))
	Drop Trigger [sal].[fiDispatchNotesDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdDispatchNotesDetail]'))
	Drop Trigger [sal].[fdDispatchNotesDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiDispatchNotes]'))
	Drop Trigger [sal].[fiDispatchNotes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdDispatchNotes]'))
	Drop Trigger [sal].[fdDispatchNotes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuDispatchNotes]'))
	Drop Trigger [sal].[fuDispatchNotes]
GO

Create Trigger [sal].[fiDispatchNotes] On [sal].[DispatchNotes] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[WorkOrders]
			Set UpdDate=z.UpdDate,UpdUser=z.UpdUser,
				PrnDate=case when y.PrepType=2 then z.UpdDate else y.PrnDate end,
				PrnUser=case when y.PrepType=2 then 'AUTOMATICO' else y.PrnUser end,
				PreDate=case when y.PrepType=2 then z.UpdDate else y.PreDate end,
				PreUser=case when y.PrepType=2 then 'AUTOMATICO' else y.PreUser end
			From [sal].[WorkOrders] y, Inserted z
			Where y.WorkID=z.WorkID								
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fdDispatchNotes] On [sal].[DispatchNotes] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[DispatchNotesDetail] Where DocID In 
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

Create Trigger [sal].[fuDispatchNotes] On [sal].[DispatchNotes] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			If (Select Count(docid) From Inserted Where StdID='A')>0
				Begin
					Delete From [sto].[Transactions] Where Doc='RV' and DocID In
						(Select i.DocID From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Update [sal].[OrdersDetail] Set QtyInv=y.QtyInv-z.QtyInv
						From [sal].[OrdersDetail] y,
						(Select a.OrdID,a.ProductID,QtyInv=sum(a.Quantity)
							From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Left Outer Join [sal].[DispatchNotesDetail] a On i.DocID=a.DocID
							Where i.StdID='A' and d.StdID<>'A'
							Group By a.OrdID,a.ProductID) z
						Where y.DocID=z.OrdID and y.ProductID=z.ProductID
				End
			Else
				Update [sal].[Invoices] Set StdID=z.StdID From [sal].[Invoices] y,
					(Select a.DocID,StdID=case when i.StdID='X' then ' ' else i.StdID end
						From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Left Outer Join [sal].[InvoicesDetail] a On i.DocID=a.DisID
						Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
						Where (i.StdID In ('D','V','W')) or (d.StdID In ('D','V','W'))
							and a.DocID is not null and b.StdID<>'A'
						Group By a.DocID,i.StdID) z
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

Create Trigger [sal].[fiDispatchNotesDetail] On [sal].[DispatchNotesDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,i.WarehID,i.ProductID,i.BatchID,i.SerialID,
				a.CreDate,i.Quantity*-1
				From Inserted i
				Left Outer Join [sal].[DispatchNotes] a On i.DocID=a.DocID
		Update [sal].[OrdersDetail] Set QtyInv=y.QtyInv+z.QtyInv
			From [sal].[OrdersDetail] y,
			(Select OrdID,ProductID,QtyInv=sum(Quantity)
				From Inserted Group By OrdID,ProductID) z
			Where y.DocID=z.OrdID and y.ProductID=z.ProductID
		Delete From [sal].[OrdersReserve] Where DocID In
			(Select OrdID From Inserted Group By OrdID)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sal].[fdDispatchNotesDetail] On [sal].[DispatchNotesDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.SerialID
				From Deleted d) z
			Where y.Doc='RV' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.SerialID=z.SerialID
		Update [sal].[OrdersDetail] Set QtyInv=y.QtyInv-z.QtyInv
			From [sal].[OrdersDetail] y,
			(Select OrdID,ProductID,QtyInv=sum(Quantity)
				From Deleted Group By OrdID,ProductID) z
			Where y.DocID=z.OrdID and y.ProductID=z.ProductID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
