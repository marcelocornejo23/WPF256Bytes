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
