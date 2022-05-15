Use [256SRV]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FoxProducts' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[FoxProducts]
GO

CREATE TABLE [pro].[FoxProducts](
	[ProductID] [int] IDENTITY(1,1) NOT NULL,
	[FoxProductID] [int] NOT NULL,
 CONSTRAINT [PK_pro.FoxProducts] PRIMARY KEY CLUSTERED 
([ProductID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

DBCC CHECKIDENT ('[pro].[FoxProducts]', RESEED, 90001)
GO

Use [256DRO]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoIncomesControl_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoIncomesControl]'))
	DROP INDEX [IX_stoIncomesControl_ID_PERIOD_COLUMNS] ON [his].[stoIncomesControl]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'IncomesControl' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[IncomesControl] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoIncomesControl' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoIncomesControl]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'IncomesControl' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[IncomesControl]
GO

CREATE TABLE [sto].[IncomesControl](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('CI'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[Ing] [gen].[Doc] NOT NULL,
	[IngID] [gen].[DocID] NOT NULL,
	[Serialized] [bit] NOT NULL,
	[QtyIng] [int] NOT NULL,
	[QtyRet] [int] NOT NULL,
	[Incidence] [bit] NOT NULL default(0),
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_sto.IncomesControl] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[IncomesControl]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[IncomesControl]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoIncomesControl))   
GO

CREATE NONCLUSTERED INDEX IX_stoIncomesControl_ID_PERIOD_COLUMNS   
   ON his.stoIncomesControl (ValidFrom, ValidTo, DocID);   
GO

Create Or Alter Trigger [sto].[fiIncomesControl] On [sto].[IncomesControl] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Declare @WStoConID tinyint=(Select WarehID From [sto].[Warehouses] Where ColName='WStoCon') -- CONTROL DE INGRESOS
		Declare @WRetIngID tinyint=(Select WarehID From [sto].[Warehouses] Where ColName='WRetIng') -- INGRESOS RETENIDOS
		Insert Into [sto].[Transactions]
			(UpdDate,StockID,WarehID,ProductID,BatchID,SerialID,Doc,DocID,DocTyp,DocTypID,Quantity)
			Select i.CreDate,i.StockID,@WStoConID,i.ProductID,i.BatchID,SerialID=0,
				i.DocTyp,i.DocID,i.Ing,i.IngID,(i.QtyIng+i.QtyRet)*-1
				From Inserted i
				Where i.Serialized=0
		Insert Into [sto].[Transactions]
			(UpdDate,StockID,WarehID,ProductID,BatchID,SerialID,Doc,DocID,DocTyp,DocTypID,Quantity)
			Select DateAdd(s,1,i.CreDate),i.StockID,i.WarehID,i.ProductID,
				i.BatchID,SerialID=0,i.DocTyp,i.DocID,i.Ing,i.IngID,i.QtyIng
				From Inserted i
				Where i.Serialized=0 and i.QtyIng>0
		Insert Into [sto].[Transactions]
			(UpdDate,StockID,WarehID,ProductID,BatchID,SerialID,Doc,DocID,DocTyp,DocTypID,Quantity)
			Select DateAdd(s,2,i.CreDate),i.StockID,i.WarehID,i.ProductID,
				i.BatchID,SerialID=0,i.DocTyp,i.DocID,i.Ing,i.IngID,i.QtyRet
				From Inserted i
				Where i.Serialized=0 and i.QtyRet>0
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Or Alter Trigger [sto].[fdIncomesControl] On [sto].[IncomesControl] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Transactions] 
			Where Doc='CI' and SerialID=0
				and DocID In (Select docid From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO


IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoIncomesManagement_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoIncomesManagement]'))
	DROP INDEX [IX_stoIncomesManagement_ID_PERIOD_COLUMNS] ON [his].[stoIncomesManagement]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'IncomesManagement' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[IncomesManagement] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoIncomesManagement' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoIncomesManagement]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'IncomesManagement' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[IncomesManagement]
GO

CREATE TABLE [sto].[IncomesManagement](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('IM'),
	[Ing] [gen].[Doc] NOT NULL,
	[IngID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[DocCauseID] [gen].[StdCauseID],
	[Controlled] [bit] NOT NULL Default(0),
	[Trf] [gen].[Doc] NOT NULL Default(''),
	[TrfID] [gen].[DocID] NOT NULL Default(0),
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_sto.IncomesManagement] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[IncomesManagement]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[IncomesManagement]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoIncomesManagement))   
GO

CREATE NONCLUSTERED INDEX IX_stoIncomesManagement_ID_PERIOD_COLUMNS   
   ON his.stoIncomesManagement (ValidFrom, ValidTo, DocID);   
GO

Create Or Alter Trigger [sto].[fiIncomesManagement] On [sto].[IncomesManagement] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[ReceivingsDetail]
			Set Incidence=1,
				Controlled=case when z.Controlled=1 then 1 else y.Controlled end,
				ConUser=case when z.Controlled=1 then z.ConUser else y.ConUser end,
				ConDate=case when z.Controlled=1 then z.ConDate else y.ConDate end
			From [pur].[ReceivingsDetail] y,
			(Select IngID,ProductID,BatchID,Controlled,
				ConUser=CreUser,ConDate=CreDate
				From Inserted Where Ing='IC') z
			Where y.DocID=z.IngID 
				and y.ProductID=z.ProductID 
				and y.BatchID=z.BatchID
		Update [sto].[InventoriesDetail]
			Set Incidence=1,
				Controlled=case when z.Controlled=1 then 1 else y.Controlled end,
				ConUser=case when z.Controlled=1 then z.ConUser else y.ConUser end,
				ConDate=case when z.Controlled=1 then z.ConDate else y.ConDate end
			From [sto].[InventoriesDetail] y,
			(Select IngID,ProductID,BatchID,Controlled,
				ConUser=CreUser,ConDate=CreDate
				From Inserted Where Ing='IN') z
			Where y.DocID=z.IngID
				and y.ProductID=z.ProductID 
				and y.BatchID=z.BatchID		
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Or Alter Trigger [sto].[fdIncomesManagement] On [sto].[IncomesManagement] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[ReceivingsDetail]
			Set Incidence=z.Incidence,Controlled=z.Controlled,
				ConUser=case when z.Controlled=0 then '' else y.ConUser end,
				ConDate=case when z.Controlled=0 then null else y.ConDate end
			From [pur].[ReceivingsDetail] y,
			(Select a.IngID,a.ProductID,a.BatchID,
				Incidence=case when x.IngID is null then 0 else 1 end,
				Controlled=case when x.IngID is null then 0 
					when sum(case when x.Controlled=1 then 1 
					else 0 end)>1 then 1 else 0 end
				From Deleted a
				Left Outer Join [sto].[IncomesManagement] x On a.Ing=x.Ing
					and a.IngID=x.IngID and a.ProductID=x.ProductID
					and a.BatchID=x.BatchID and a.DocID<>x.DocID
				Where a.Ing='IC'
				Group By a.IngID,a.ProductID,a.BatchID,x.IngID) z
			Where y.DocID=z.IngID 
				and y.ProductID=z.ProductID 
				and y.BatchID=z.BatchID
		Update [sto].[InventoriesDetail]
			Set Incidence=z.Incidence,Controlled=z.Controlled,
				ConUser=case when z.Controlled=0 then '' else y.ConUser end,
				ConDate=case when z.Controlled=0 then null else y.ConDate end
			From [sto].[InventoriesDetail] y,
			(Select a.IngID,a.ProductID,a.BatchID,
				Incidence=case when x.IngID is null then 0 else 1 end,
				Controlled=case when x.IngID is null then 0 
					when sum(case when x.Controlled=1 then 1 
					else 0 end)>1 then 1 else 0 end
				From Deleted a
				Left Outer Join [sto].[IncomesManagement] x On a.Ing=x.Ing
					and a.IngID=x.IngID and a.ProductID=x.ProductID
					and a.BatchID=x.BatchID and a.DocID<>x.DocID
				Where a.Ing='IN'
				Group By a.IngID,a.ProductID,a.BatchID,x.IngID) z
			Where y.DocID=z.IngID 
				and y.ProductID=z.ProductID 
				and y.BatchID=z.BatchID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Or Alter Trigger [sto].[fuIncomesManagement] On [sto].[IncomesManagement] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID) or Update(Controlled)
			Begin
				Update [pur].[ReceivingsDetail]
					Set Incidence=z.Incidence,Controlled=z.Controlled,
						ConUser=case when z.ConUser<>'' then z.ConUser else y.ConUser end,
						ConDate=case when z.ConUser<>'' then z.ConDate else y.ConDate end
					From [pur].[ReceivingsDetail] y,
					(Select a.IngID,a.ProductID,a.BatchID,
						Incidence=case when a.StdID<>'A' then 1
							when x.IngID is not null then 1 else 0 end,
						Controlled=case when a.StdID<>'A' and a.Controlled=1 then 1
							when x.IngID is null then 0 
							when sum(case when x.Controlled=1 then 1 
							else 0 end)>1 then 1 else 0 end,
						ConUser=case when a.StdID<>'A' and a.Controlled=1 then a.UpdUser else '' end,
						ConDate=case when a.StdID<>'A' and a.Controlled=1 then a.UpdDate else null end
						From Inserted a
						Left Outer Join Deleted b On a.DocID=b.DocID
						Left Outer Join [sto].[IncomesManagement] x On a.Ing=x.Ing
							and a.IngID=x.IngID and a.ProductID=x.ProductID
							and a.BatchID=x.BatchID and a.DocID<>x.DocID
						Where a.Ing='IC'
						Group By a.IngID,a.ProductID,a.BatchID,
							a.StdID,a.Controlled,a.UpdUser,a.UpdDate,x.IngID) z
					Where y.DocID=z.IngID 
						and y.ProductID=z.ProductID 
						and y.BatchID=z.BatchID
				Update [sto].[InventoriesDetail]
					Set Incidence=z.Incidence,Controlled=z.Controlled,
						ConUser=case when z.ConUser<>'' then z.ConUser else y.ConUser end,
						ConDate=case when z.ConUser<>'' then z.ConDate else y.ConDate end
					From [sto].[InventoriesDetail] y,
					(Select a.IngID,a.ProductID,a.BatchID,
						Incidence=case when a.StdID<>'A' then 1
							when x.IngID is not null then 1 else 0 end,
						Controlled=case when a.StdID<>'A' and a.Controlled=1 then 1
							when x.IngID is null then 0 
							when sum(case when x.Controlled=1 then 1 
							else 0 end)>1 then 1 else 0 end,
						ConUser=case when a.StdID<>'A' and a.Controlled=1 then a.UpdUser else '' end,
						ConDate=case when a.StdID<>'A' and a.Controlled=1 then a.UpdDate else null end
						From Inserted a
						Left Outer Join Deleted b On a.DocID=b.DocID
						Left Outer Join [sto].[IncomesManagement] x On a.Ing=x.Ing
							and a.IngID=x.IngID and a.ProductID=x.ProductID
							and a.BatchID=x.BatchID and a.DocID<>x.DocID
						Where a.Ing='IN'
						Group By a.IngID,a.ProductID,a.BatchID,
							a.StdID,a.Controlled,a.UpdUser,a.UpdDate,x.IngID) z
					Where y.DocID=z.IngID 
						and y.ProductID=z.ProductID 
						and y.BatchID=z.BatchID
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


IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'WorkOrdersDev' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[WorkOrdersDev]
GO

CREATE TABLE [pur].[WorkOrdersDev](
	[WorkID] [gen].[WorkID] IDENTITY(1,1)NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
    [AgentID] [snt].[AgentID] NOT NULL ,	
	[CarrierID] [log].[CarrierID] NOT NULL,
	[Priority] [tinyint] NOT NULL,
	[ColdType] [gen].[ColdType] NOT NULL,
	[ShipTypeID] [log].[ShipTypeID] NOT NULL DEFAULT(2),
	[PackID] [log].[PackID] NOT NULL DEFAULT(0),
	[ShipID] [log].[ShipID] NOT NULL DEFAULT(0),
	[ShipDate] [datetime] NULL,
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.WorkOrdersDev] PRIMARY KEY CLUSTERED 
	([WorkID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.WorkOrdersDev] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[WorkOrdersDev] ADD CONSTRAINT [DF_WorkOrdersDev_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'WorkOrdersDevReEnt' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[WorkOrdersDevReEnt]
GO

CREATE TABLE [pur].[WorkOrdersDevReEnt](
	[WorkID] [gen].[WorkID] NOT NULL,
	[Item] [int] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.WorkOrdersDevReEnt] PRIMARY KEY CLUSTERED 
	([WorkID] ASC, [Item] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.WorkOrdersDevReEnt] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[WorkOrdersDevReEnt] ADD CONSTRAINT [DF_WorkOrdersDevReEnt_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'WorkOrdersDes' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[WorkOrdersDes]
GO

CREATE TABLE [sto].[WorkOrdersDes](
	[WorkID] [gen].[WorkID] IDENTITY(1,1)NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
    [AgentID] [snt].[AgentID] NOT NULL ,	
	[CarrierID] [log].[CarrierID] NOT NULL,
	[Priority] [tinyint] NOT NULL,
	[ColdType] [gen].[ColdType] NOT NULL,
	[ShipTypeID] [log].[ShipTypeID] NOT NULL DEFAULT(3),
	[PackID] [log].[PackID] NOT NULL DEFAULT(0),
	[ShipID] [log].[ShipID] NOT NULL DEFAULT(0),
	[ShipDate] [datetime] NULL,
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.WorkOrdersDes] PRIMARY KEY CLUSTERED 
	([WorkID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.WorkOrdersDes] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[WorkOrdersDes] ADD CONSTRAINT [DF_WorkOrdersDes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'WorkOrdersDesReEnt' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[WorkOrdersDesReEnt]
GO

CREATE TABLE [sto].[WorkOrdersDesReEnt](
	[WorkID] [gen].[WorkID] NOT NULL,
	[Item] [int] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.WorkOrdersDesReEnt] PRIMARY KEY CLUSTERED 
	([WorkID] ASC, [Item] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.WorkOrdersDesReEnt] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[WorkOrdersDesReEnt] ADD CONSTRAINT [DF_WorkOrdersDesReEnt_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO


IF  EXISTS (SELECT * FROM sys.check_constraints WHERE object_id = 
	OBJECT_ID(N'[pro].[CK_pro.Products_Troquel]') 
	AND parent_object_id = OBJECT_ID(N'[pro].[Products]'))
	ALTER TABLE [pro].[Products] DROP CONSTRAINT [CK_pro.Products_Troquel]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pro].[ufnChkProductsTroquel]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION  [pro].[ufnChkProductsTroquel]
IF  EXISTS (SELECT * FROM sys.check_constraints WHERE object_id = 
	OBJECT_ID(N'[pro].[CK_pro.Products_BarCode]') 
	AND parent_object_id = OBJECT_ID(N'[pro].[Products]'))
	ALTER TABLE [pro].[Products] DROP CONSTRAINT [CK_pro.Products_BarCode]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pro].[ufnChkProductsBarCode]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION  [pro].[ufnChkProductsBarCode]
IF  EXISTS (SELECT * FROM sys.check_constraints WHERE object_id = 
	OBJECT_ID(N'[pro].[CK_pro.Products_Gtin]') 
	AND parent_object_id = OBJECT_ID(N'[pro].[Products]'))
	ALTER TABLE [pro].[Products] DROP CONSTRAINT [CK_pro.Products_Gtin]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pro].[ufnChkProductsGtin]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION  [pro].[ufnChkProductsGtin]
IF  EXISTS (SELECT * FROM sys.check_constraints WHERE object_id = 
	OBJECT_ID(N'[pro].[CK_pro.Products_AlfaBetaID]') 
	AND parent_object_id = OBJECT_ID(N'[pro].[Products]'))
	ALTER TABLE [pro].[Products] DROP CONSTRAINT [CK_pro.Products_AlfaBetaID]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pro].[ufnChkProductsAlfaBetaID]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION  [pro].[ufnChkProductsAlfaBetaID]
 GO

Delete From pur.DevOrders
Delete From pur.WorkOrdersDev
Delete From pur.Devolutions
Delete From pur.Receivings
Delete From sto.AdjustmentsNeg
Delete From sto.AdjustmentsPos
Delete From sto.Losses
Delete From sto.IncomesControl
Delete From sto.Transfers
Delete From sto.DesOrders
Delete From sto.WorkOrdersDes
Delete From sto.Destructions
Delete From sto.Inventories
Delete From sal.DispatchNotes Where FromERP=1
Delete From sal.Invoices Where FromERP=1
Delete From sal.DispatchNotesDetail
Delete From sal.InvoicesDetail
Delete From sal.WorkOrders
Delete From sal.Orders
Delete From sal.DevOrders
Delete From sal.DevReceivings
Delete From sal.WorkOrdersRej
Delete From sal.Devolutions
Delete From sal.DevRejected
Delete From snt.TransacInf
Delete From snt.TransacErr
Delete From snt.TransacAnn
Delete From sto.DispatchNotes
GO

Delete From sto.ProductBatchs
Delete From sto.ProdExpBatchs
Delete From sto.ProductStock
Delete From pro.ProdSerials
Delete From sto.Transactions
Delete From pro.Batchs
GO

Update pur.Invoices Set FacItemID=1
From pur.Invoices where FacItemID=0
GO
Update sal.Invoices Set FacItemID=1
From sal.Invoices where FacItemID=0
GO
Update pur.FacTypesEnt set FacItemID=1 
Where FacItemID=0
GO
Update sal.FacTypesEnt set FacItemID=1 
Where FacItemID=0
GO

Update [pro].[Products]
	Set Active=0,Serialized=0,Labelled=0
	From [pro].[Products]
GO
Update [pro].[Products]
	Set Active=1
	From [pro].[Products]
	Where ProductID In (Select a.ProductID
	From [ERPBosch].[Products].[ProductStock] a
	Left Outer Join [ERPBosch].[Products].[Products] b On a.Productid=b.ProductID
	Where b.Active=1)
GO
Update [pro].[Products]
	Set Serialized=1
	From [pro].[Products]
	Where ProductID In (Select ProductID
		From [ERPBosch].[Products].[ProdItems] Group By ProductID)
		Or SntInf=1
GO

 
Create Function [pro].[ufnChkProductsTroquel]
	(@Troquel char(7),@Active bit,@ProductID int)
Returns char(7)
AS
Begin
	Declare @RetVal char(7)
	Set @RetVal=(Select Top 1 Troquel From [pro].[Products]
		Where Troquel=@Troquel and Active=1 and ProductID<>@ProductID
			and @Active=1)
	If @RetVal is null Set @RetVal='99999999'
	Return (@RetVal)
End
GO
Alter Table [pro].[Products]
	With NoCheck Add Constraint [CK_pro.Products_Troquel]
	Check (rtrim([Troquel])='' Or [Troquel]<>[pro].[ufnChkProductsTroquel]([Troquel],[Active],[ProductID]))
GO
ALTER TABLE [pro].[Products] CHECK CONSTRAINT [CK_pro.Products_Troquel]
GO

Create Function [pro].[ufnChkProductsBarCode]
	(@BarCode char(13),@Active bit,@ProductID int)
Returns char(13)
AS
Begin
	Declare @RetVal char(13)
	Set @RetVal=(Select Top 1 BarCode From [pro].[Products]
		Where BarCode=@BarCode and Active=1 and ProductID<>@ProductID
			and @Active=1)
	If @RetVal is null Set @RetVal='XXXXXXXXXXXXX'
	Return (@RetVal)
End
GO
Alter Table [pro].[Products]
	With NoCheck Add Constraint [CK_pro.Products_BarCode]
	Check ([BarCode]='' Or [BarCode]=space(13) Or 
		[BarCode]<>[pro].[ufnChkProductsBarCode]([BarCode],[Active],[ProductID]))
GO
ALTER TABLE [pro].[Products] CHECK CONSTRAINT [CK_pro.Products_BarCode]
GO

Create Function [pro].[ufnChkProductsGtin]
	(@Gtin char(14),@Active bit,@ProductID int)
Returns char(14)
AS
Begin
	Declare @RetVal char(14)
	Set @RetVal=(Select Top 1 Gtin From [pro].[Products]
		Where Gtin=@Gtin and Active=1 and ProductID<>@ProductID
			and @Active=1)
	If @RetVal is null Set @RetVal='XXXXXXXXXXXXXX'
	Return (@RetVal)
End
GO
Alter Table [pro].[Products]
	With NoCheck Add Constraint [CK_pro.Products_Gtin]
	Check ([Gtin]='' Or [Gtin]=space(14) Or 
		[Gtin]<>[pro].[ufnChkProductsGtin]([Gtin],[Active],[ProductID]))
GO
ALTER TABLE [pro].[Products] CHECK CONSTRAINT [CK_pro.Products_Gtin]
GO

           
Create Function [pro].[ufnChkProductsAlfaBetaID]
	(@AlfaBetaID int,@Active bit,@ProductID int)
Returns Int
AS
Begin
	Declare @RetVal Int
	Set @RetVal=(Select Top 1 AlfaBetaID From [pro].[Products]
		Where AlfaBetaID=@AlfaBetaID and Active=1 and ProductID<>@ProductID
			and @Active=1)
	If @RetVal is null Set @RetVal=99999999
	Return (@RetVal)
End
GO
Alter Table [pro].[Products]
	With NoCheck Add Constraint [CK_pro.Products_AlfaBetaID]
	Check ([AlfaBetaID]=0 Or [AlfaBetaID]<>[pro].[ufnChkProductsAlfaBetaID]([AlfaBetaID],[Active],[ProductID]))
GO
ALTER TABLE [pro].[Products] CHECK CONSTRAINT [CK_pro.Products_AlfaBetaID]
GO
           
USE [256DRO]
GO
ALTER DATABASE [256DRO]
SET RECOVERY SIMPLE;
GO
DBCC SHRINKFILE ([256DRO_Log], 1);
GO
ALTER DATABASE [256DRO]
SET RECOVERY FULL;
GO

DBCC SHRINKDATABASE(N'256DRO' )
GO

