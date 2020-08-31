IF EXISTS(SELECT 1 from sys.views where name='vDevolutionsSto' and type='v')
	DROP VIEW [pur].[vDevolutionsSto]
GO
Create Or Alter View [pur].[vDevolutionsSto]
AS
Select a.DocID,a.UpdDate,a.UpdUser,DocLet='',DocTip='',DocPto=0,DocNum=0,
	EntityID=a.SupplierID,EntityName=isnull(b.Name,''),
	a.LogAgentID,LogAgentName=isnull(c.Name,'')
	From [pur].[Devolutions] a
	Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
	Left Outer Join [pur].[Suppliers] c On a.LogAgentID=c.SupplierID
GO
IF EXISTS(SELECT 1 from sys.views where name='vDevOrdersSto' and type='v')
	DROP VIEW [pur].[vDevOrdersSto]
GO
Create Or Alter View [pur].[vDevOrdersSto]
AS
Select a.DocID,a.UpdDate,a.UpdUser,DocLet='',DocTip='',DocPto=0,DocNum=0,
	EntityID=a.SupplierID,EntityName=isnull(b.Name,''),
	LogAgentID=0,LogAgentName=''
	From [pur].[DevOrders] a
	Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
GO
IF EXISTS(SELECT 1 from sys.views where name='vReceivingsSto' and type='v')
	DROP VIEW [pur].[vReceivingsSto]
GO
Create Or Alter View [pur].[vReceivingsSto]
AS
Select a.DocID,a.UpdDate,a.UpdUser,DocLet='R',DocTip='RC',DocPto=a.RemPto,DocNum=a.RemNum,
	EntityID=a.SupplierID,EntityName=isnull(b.Name,''),
	a.LogAgentID,LogAgentName=isnull(c.Name,'')
	From [pur].[Receivings] a
	Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
	Left Outer Join [pur].[Suppliers] c On a.LogAgentID=c.SupplierID
GO
IF EXISTS(SELECT 1 from sys.views where name='vDevolutionsSto' and type='v')
	DROP VIEW [sal].[vDevolutionsSto]
GO
Create Or Alter View [sal].[vDevolutionsSto]
AS
Select a.DocID,a.UpdDate,a.UpdUser,DocLet=d.DevLet,
	DocTip=case when d.DevLet='R' then 'RV' else f.Doc end,
	DocPto=case when d.DevLet='R' then e.DocPto else f.DocPto end,
	DocNum=case when d.DevLet='R' then e.DocNum else f.DocNum end,
	EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
	a.LogAgentID,LogAgentName=isnull(c.Name,'')
	From [sal].[Devolutions] a
	Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
	Left Outer Join [sal].[Customers] c On a.LogAgentID=c.CustomerID
	Left Outer Join [sal].[DevOrders] d On a.OrdID=d.DocID
	Left Outer Join [sal].[DispatchNotes] e On d.DevLet='R' and d.DevID=e.DocID
	Left Outer Join [sal].[Invoices] f On d.DevLet<>'R' and d.DevID=f.DocID
GO
IF EXISTS(SELECT 1 from sys.views where name='vDevRejectedSto' and type='v')
	DROP VIEW [sal].[vDevRejectedSto]
GO
Create Or Alter View [sal].[vDevRejectedSto]
AS
Select a.DocID,a.UpdDate,a.UpdUser,DocLet=d.DevLet,
	DocTip=case when d.DevLet='R' then 'RV' else f.Doc end,
	DocPto=case when d.DevLet='R' then e.DocPto else f.DocPto end,
	DocNum=case when d.DevLet='R' then e.DocNum else f.DocNum end,
	EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
	a.LogAgentID,LogAgentName=isnull(c.Name,'')
	From [sal].[DevRejected] a
	Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
	Left Outer Join [sal].[Customers] c On a.LogAgentID=c.CustomerID
	Left Outer Join [sal].[DevOrders] d On a.OrdID=d.DocID
	Left Outer Join [sal].[DispatchNotes] e On d.DevLet='R' and d.DevID=e.DocID
	Left Outer Join [sal].[Invoices] f On d.DevLet<>'R' and d.DevID=f.DocID
GO
IF EXISTS(SELECT 1 from sys.views where name='vDevReceivingsSto' and type='v')
	DROP VIEW [sal].[vDevReceivingsSto]
GO
Create Or Alter View [sal].[vDevReceivingsSto]
AS
Select a.DocID,a.UpdDate,a.UpdUser,DocLet=d.DevLet,
	DocTip=case when d.DevLet='R' then 'RV' else f.Doc end,
	DocPto=case when d.DevLet='R' then e.DocPto else f.DocPto end,
	DocNum=case when d.DevLet='R' then e.DocNum else f.DocNum end,
	EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
	a.LogAgentID,LogAgentName=isnull(c.Name,'')
	From [sal].[DevReceivings] a
	Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
	Left Outer Join [sal].[Customers] c On a.LogAgentID=c.CustomerID
	Left Outer Join [sal].[DevOrders] d On a.OrdID=d.DocID
	Left Outer Join [sal].[DispatchNotes] e On d.DevLet='R' and d.DevID=e.DocID
	Left Outer Join [sal].[Invoices] f On d.DevLet<>'R' and d.DevID=f.DocID
GO
IF EXISTS(SELECT 1 from sys.views where name='vDispatchNotesSto' and type='v')
	DROP VIEW [sal].[vDispatchNotesSto]
GO
Create Or Alter View [sal].[vDispatchNotesSto]
AS
Select a.DocID,a.UpdDate,a.UpdUser,DocLet='R',
	DocTip='RV',DocPto=a.DocPto,DocNum=a.DocNum,
	EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
	a.LogAgentID,LogAgentName=isnull(c.Name,'')
	From [sal].[DispatchNotes] a
	Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
	Left Outer Join [sal].[Customers] c On a.LogAgentID=c.CustomerID
GO
IF EXISTS(SELECT 1 from sys.views where name='vInvoicesSto' and type='v')
	DROP VIEW [sal].[vInvoicesSto]
GO
Create Or Alter View [sal].[vInvoicesSto]
AS
Select a.DocID,a.UpdDate,a.UpdUser,DocLet=a.DocLet,
	DocTip='FV',DocPto=a.DocPto,DocNum=a.DocNum,
	EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
	a.LogAgentID,LogAgentName=isnull(c.Name,'')
	From [sal].[Invoices] a
	Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
	Left Outer Join [sal].[Customers] c On a.LogAgentID=c.CustomerID
GO
IF EXISTS(SELECT 1 from sys.views where name='vStockSerialsMov' and type='v')
	DROP VIEW [sto].[vStockSerialsMov]
GO
Create Or Alter View [sto].[vStockSerialsMov]
As
	Select a.UpdDate,a.Doc,a.DocID,a.StockID,a.WarehID,a.SerialID,
		StockName=isnull(b.Name,''),WarehName=isnull(c.Name,''),
		UnitItem=a.Quantity,d.TraceCode,d.LabelCode,d.ProductID,d.BatchID,
		ProductName=isnull(e.Name,''),Detail=isnull(e.Detail,''),
		BatchName=isnull(f.Batch,''),VtoDate=f.VtoDate,
	DocLet=case 
		when a.Doc='IC' then dk.DocLet
		when a.Doc='RV' then do.DocLet
		when a.Doc='FV' then dp.DocLet
		when a.Doc='DV' then dl.DocLet
		when a.Doc='ID' then dm.DocLet
		when a.Doc='RD' then dn.DocLet
		else '' end,
	DocTip=case 
		when a.Doc='IC' then dk.DocTip
		when a.Doc='RV' then do.DocTip
		when a.Doc='FV' then dp.DocTip
		when a.Doc='DV' then dl.DocTip
		when a.Doc='ID' then dm.DocTip
		when a.Doc='RD' then dn.DocTip
		else '' end,
	DocPto=case 
		when a.Doc='IC' then dk.DocPto
		when a.Doc='RV' then do.DocPto
		when a.Doc='FV' then dp.DocPto
		when a.Doc='DV' then dl.DocPto
		when a.Doc='ID' then dm.DocPto
		when a.Doc='RD' then dn.DocPto
		else 0 end,
	DocNum=case 
		when a.Doc='IC' then dk.DocNum
		when a.Doc='RV' then do.DocNum
		when a.Doc='FV' then dp.DocNum
		when a.Doc='DV' then dl.DocNum
		when a.Doc='ID' then dm.DocNum
		when a.Doc='RD' then dn.DocNum
		else 0 end,
	EntityID=case 
		when a.Doc='IC' then dk.EntityID
		when a.Doc='RV' then do.EntityID
		when a.Doc='FV' then dp.EntityID
		when a.Doc='DC' then di.EntityID
		when a.Doc='OD' then dj.EntityID
		when a.Doc='DV' then dl.EntityID
		when a.Doc='ID' then dm.EntityID
		when a.Doc='RD' then dn.EntityID
		else 0 end,
	EntityName=case 
		when a.Doc='IC' then dk.EntityName
		when a.Doc='RV' then do.EntityName
		when a.Doc='FV' then dp.EntityName
		when a.Doc='DC' then di.EntityName
		when a.Doc='OD' then dj.EntityName
		when a.Doc='DV' then dl.EntityName
		when a.Doc='ID' then dm.EntityName
		when a.Doc='RD' then dn.EntityName
		else '' end,
	LogAgentID=case 
		when a.Doc='IC' then dk.LogAgentID
		when a.Doc='RV' then do.LogAgentID
		when a.Doc='FV' then dp.LogAgentID
		when a.Doc='DC' then di.LogAgentID
		when a.Doc='OD' then dj.LogAgentID
		when a.Doc='DV' then dl.LogAgentID
		when a.Doc='ID' then dm.LogAgentID
		when a.Doc='RD' then dn.LogAgentID
		else 0 end,
	LogAgentName=case 
		when a.Doc='IC' then dk.LogAgentName
		when a.Doc='RV' then do.LogAgentName
		when a.Doc='FV' then dp.LogAgentName
		when a.Doc='DC' then di.LogAgentName
		when a.Doc='OD' then dj.LogAgentName
		when a.Doc='DV' then dl.LogAgentName
		when a.Doc='ID' then dm.LogAgentName
		when a.Doc='RD' then dn.LogAgentName
		else '' end,
	UpdUser=case 
		when a.Doc='IC' then dk.UpdUser
		when a.Doc='RV' then do.UpdUser
		when a.Doc='FV' then dp.UpdUser
		when a.Doc='DC' then di.UpdUser
		when a.Doc='OD' then dj.UpdUser
		when a.Doc='DV' then dl.UpdUser
		when a.Doc='ID' then dm.UpdUser
		when a.Doc='RD' then dn.UpdUser
		when a.Doc='AN' then da.UpdUser
		when a.Doc='AP' then db.UpdUser
		when a.Doc='OT' then dc.UpdUser
		when a.Doc='DE' then dd.UpdUser
		when a.Doc='IN' then de.UpdUser
		when a.Doc='PE' then df.UpdUser
		when a.Doc='OS' then dg.UpdUser
		when a.Doc='TR' then dh.UpdUser
		else '' end
	From [sto].[Transactions] a
	Left Outer Join [sto].[Stocks] b On a.StockID=b.StockID
	Left Outer Join [sto].[Warehouses] c On a.WarehID=c.WarehID
	Left Outer Join [pro].[ProdSerials] d On a.SerialID=d.SerialID
	Left Outer Join [pro].[Products] e On d.ProductID=e.ProductID
	Left Outer Join [pro].[Batchs] f On d.BatchID=f.BatchID
	Left Outer Join [sto].[AdjustmentsNeg] da On a.Doc='AN' and a.DocID=da.DocID
	Left Outer Join [sto].[AdjustmentsPos] db On a.Doc='AP' and a.DocID=db.DocID
	Left Outer Join [sto].[DesOrders] dc On a.Doc='OT' and a.DocID=dc.DocID
	Left Outer Join [sto].[Destructions] dd On a.Doc='DE' and a.DocID=dd.DocID
	Left Outer Join [sto].[Inventories] de On a.Doc='IN' and a.DocID=de.DocID
	Left Outer Join [sto].[Losses] df On a.Doc='PE' and a.DocID=df.DocID
	Left Outer Join [sto].[SerOrders] dg On a.Doc='OS' and a.DocID=dg.DocID
	Left Outer Join [sto].[Transfers] dh On a.Doc='TR' and a.DocID=dh.DocID
	Left Outer Join [pur].[vDevolutionsSto] di On a.Doc='DC' and a.DocID=di.DocID
	Left Outer Join [pur].[vDevOrdersSto] dj On a.Doc='OD' and a.DocID=dj.DocID
	Left Outer Join [pur].[vReceivingsSto] dk On a.Doc='IC' and a.DocID=dk.DocID
	Left Outer Join [sal].[vDevolutionsSto] dl On a.Doc='DV' and a.DocID=dl.DocID
	Left Outer Join [sal].[vDevReceivingsSto] dm On a.Doc='ID' and a.DocID=dm.DocID
	Left Outer Join [sal].[vDevRejectedSto] dn On a.Doc='RD' and a.DocID=dn.DocID
	Left Outer Join [sal].[vDispatchNotesSto] do On a.Doc='RV' and a.DocID=do.DocID
	Left Outer Join [sal].[vInvoicesSto] dp On a.Doc='ID' and a.DocID=dp.DocID
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockSerialsTra]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockSerialsTra]
GO
Create Or Alter Procedure [sto].[uspRepStockSerialsTra]
(
	@SerialID int,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select *
			From [sto].[vStockSerialsMov]
			Where SerialID=@SerialID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockSerialsPro]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockSerialsPro]
GO
Create Or Alter Procedure [sto].[uspRepStockSerialsPro]
(
	@ProductID int,@BatchID int,@StockID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select *
			From [sto].[vStockSerialsMov]
			Where StockID=@StockID
				and UpdDate>=@DateIni and UpdDate<dateadd(dd,1,@DateEnd)
				and (ProductID=@ProductID or BatchID=@BatchID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockSerialsAct]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockSerialsAct]
GO
Create Or Alter Procedure [sto].[uspRepStockSerialsAct]
(
	@ProductID int,@BatchID int,
	@StockID tinyint,@WarehID tinyint,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@GroupID tinyint,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.SerialID,a.UnitItem,a.PackID,a.ProductID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
			a.BatchID,BatchName=isnull(c.Batch,''),VtoDate=c.VtoDate,
			a.StockID,StockName=isnull(d.Name,''),
			a.WarehID,WarehName=isnull(e.Name,''),
			LaboratoryName=isnull(f.Name,'SIN CLASIFICAR'),
			DrugName=isnull(g.Name,'SIN CLASIFICAR'),
			PTypeName=isnull(h.Name,'SIN CLASIFICAR'),
			CTempName=isnull(i.Name,'SIN CLASIFICAR')
			From [pro].[ProdSerials] a
			Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
			Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
			Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
			Left Outer Join [sto].[Warehouses] e On a.WarehID=e.WarehID
			Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
			Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
			Left Outer Join [pro].[ProductTypes] h On b.PTypeID=h.PTypeID
			Left Outer Join [pro].[ConservationTemps] i On b.CTempID=i.CTempID
			Where a.Active=1
				and (@ProductID=0 or @ProductID=a.ProductID)
				and (@BatchID=0 or @BatchID=a.BatchID)
				and (@StockID=0 or @StockID=a.StockID)
				and (@WarehID=0 or @WarehID=a.WarehID)
				and (@LaboratoryID=0 or @LaboratoryID=b.LaboratoryID or (@LaboratoryID=10000 and f.Name Is Null))
				and (@DrugID=0 or @DrugID=b.DrugID or (@DrugID=10000 and g.Name Is Null))
				and (@PTypeID=0 or @PTypeID=b.PTypeID or (@PTypeID=100 and h.Name Is Null))
				and (@CTempID=0 or @CTempID=b.CTempID or (@CTempID=100 and i.Name Is Null))
				and (@GroupID=0 or a.ProductID In (Select ProductID From [pro].[ufnGetProductGroups](@GroupID)))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
