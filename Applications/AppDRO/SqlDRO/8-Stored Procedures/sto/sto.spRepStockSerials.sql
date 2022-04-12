Create Or Alter View [sto].[vSerOrdersSto]
AS
Select b.DocID,b.CreDate,b.CreUser,DocLet='R',DocTip='RC',DocPto=b.RemPto,DocNum=b.RemNum,
	EntityID=b.SupplierID,EntityName=isnull(c.Name,''),
	b.AgentID,AgentName=isnull(d.Name,''),a.Ing
	From [sto].[SerOrders] a
	Left Outer Join [pur].[Receivings] b On a.IngID=b.DocID
	Left Outer Join [pur].[Suppliers] c On b.SupplierID=c.SupplierID
	Left Outer Join [snt].[Agents] d On b.AgentID=d.AgentID
	Where a.Ing='IC'
Union
Select b.DocID,b.CreDate,b.CreUser,DocLet='',DocTip='',DocPto=0,DocNum=0,
	EntityID=0,EntityName='',AgentID=0,AgentName='',a.Ing
	From [sto].[SerOrders] a
	Left Outer Join [sto].[Inventories] b On a.IngID=b.DocID
	Where a.Ing='IN'
GO


Create Or Alter View [pur].[vDevolutionsSto]
AS
Select a.DocID,a.CreDate,a.CreUser,DocLet='',DocTip='',DocPto=0,DocNum=0,
	EntityID=b.SupplierID,EntityName=isnull(c.Name,''),
	b.AgentID,AgentName=isnull(d.Name,'')
	From [pur].[Devolutions] a
	Left Outer Join [pur].[WorkOrdersDev] b On a.WorkID=b.WorkID
	Left Outer Join [pur].[Suppliers] c On b.SupplierID=c.SupplierID
	Left Outer Join [snt].[Agents] d On b.AgentID=d.AgentID
GO

Create Or Alter View [pur].[vDevOrdersSto]
AS
Select a.DocID,a.CreDate,a.CreUser,DocLet='',DocTip='',DocPto=0,DocNum=0,
	EntityID=a.SupplierID,EntityName=isnull(b.Name,''),
	AgentID=0,AgentName=''
	From [pur].[DevOrders] a
	Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
GO

Create Or Alter View [pur].[vReceivingsSto]
AS
Select a.DocID,a.CreDate,a.CreUser,DocLet='R',DocTip='RC',DocPto=a.RemPto,DocNum=a.RemNum,
	EntityID=a.SupplierID,EntityName=isnull(b.Name,''),
	a.AgentID,AgentName=isnull(c.Name,'')
	From [pur].[Receivings] a
	Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
	Left Outer Join [snt].[Agents] c On a.AgentID=c.AgentID
GO



Create Or Alter View [sal].[vDevolutionsSto]
AS
Select a.DocID,a.CreDate,a.CreUser,DocLet=d.DevLet,
	DocTip=case when d.DevLet='R' then 'RV' else f.Doc end,
	DocPto=case when d.DevLet='R' then e.DocPto else f.DocPto end,
	DocNum=case when d.DevLet='R' then e.DocNum else f.DocNum end,
	EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
	AgentID=0,AgentName=''
	From [sal].[Devolutions] a
	Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
	Left Outer Join [sal].[DevOrders] d On a.OrdID=d.DocID
	Left Outer Join [sal].[DispatchNotes] e On d.DevLet='R' and d.DevID=e.DocID
	Left Outer Join [sal].[Invoices] f On d.DevLet<>'R' and d.DevID=f.DocID
GO

--REHACER ESTAN MAL
Create Or Alter View [sal].[vDevRejectedSto]
AS
Select a.DocID,a.CreDate,a.CreUser,DocLet=e.DevLet,
	DocTip=case when e.DevLet='R' then 'RV' else g.Doc end,
	DocPto=case when e.DevLet='R' then f.DocPto else g.DocPto end,
	DocNum=case when e.DevLet='R' then f.DocNum else g.DocNum end,
	EntityID=b.CustomerID,EntityName=isnull(c.Name,''),
	b.AgentID,AgentName=isnull(d.Name,'')
	From [sal].[DevRejected] a
	Left Outer Join [sal].[WorkOrdersRej] b On a.WorkID=b.WorkID
	Left Outer Join [sal].[Customers] c On b.CustomerID=c.CustomerID
	Left Outer Join [snt].[Agents] d On b.AgentID=d.AgentID
	Left Outer Join [sal].[DevOrders] e On e.DocID=1---a.OrdID=e.DocID
	Left Outer Join [sal].[DispatchNotes] f On e.DevLet='R' and e.DevID=f.DocID
	Left Outer Join [sal].[Invoices] g On e.DevLet<>'R' and e.DevID=g.DocID
GO

--REHACER ESTAN MAL
Create Or Alter View [sal].[vDevReceivingsSto]
AS
Select a.DocID,a.CreDate,a.CreUser,DocLet=e.DevLet,
	DocTip=case when e.DevLet='R' then 'RV' else g.Doc end,
	DocPto=case when e.DevLet='R' then f.DocPto else g.DocPto end,
	DocNum=case when e.DevLet='R' then f.DocNum else g.DocNum end,
	EntityID=b.CustomerID,EntityName=isnull(c.Name,''),
	b.AgentID,AgentName=isnull(d.Name,'')
	From [sal].[DevReceivings] a
	Left Outer Join [sal].[WorkOrdersDev] b On a.WorkID=b.WorkID
	Left Outer Join [sal].[Customers] c On b.CustomerID=c.CustomerID
	Left Outer Join [snt].[Agents] d On b.AgentID=d.AgentID
	Left Outer Join [sal].[DevOrders] e On e.DocID=1---a.OrdID=e.DocID
	Left Outer Join [sal].[DispatchNotes] f On e.DevLet='R' and e.DevID=f.DocID
	Left Outer Join [sal].[Invoices] g On e.DevLet<>'R' and e.DevID=g.DocID
GO

Create Or Alter View [sal].[vDispatchNotesSto]
AS
Select a.DocID,a.CreDate,a.CreUser,DocLet='R',
	DocTip='RV',DocPto=a.DocPto,DocNum=a.DocNum,
	EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
	a.AgentID,AgentName=isnull(c.Name,'')
	From [sal].[DispatchNotes] a
	Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
	Left Outer Join [snt].[Agents] c On a.AgentID=c.AgentID
GO

Create Or Alter View [sal].[vInvoicesSto]
AS
Select a.DocID,a.CreDate,a.CreUser,DocLet=a.DocLet,
	DocTip='FV',DocPto=a.DocPto,DocNum=a.DocNum,
	EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
	a.AgentID,AgentName=isnull(c.Name,'')
	From [sal].[Invoices] a
	Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
	Left Outer Join [snt].[Agents] c On a.AgentID=c.AgentID
GO

Create Or Alter View [sto].[vStockSerialsTra]
As
	Select a.UpdDate,
		Doc=case when a.Doc='OS' then a.DocTyp else a.Doc end,
		DocID=case when a.Doc='OS' then a.DocTypID else a.DocID end,
		a.StockID,a.WarehID,a.SerialID,
		StockName=isnull(b.Name,''),WarehName=isnull(c.Name,''),
		UnitItem=a.Quantity,d.TraceCode,d.LabelCode,
		d.ProductID,d.BatchID,d.Active,
		ProductName=isnull(e.Name,''),Detail=isnull(e.Detail,''),
		BatchName=isnull(f.Batch,''),VtoDate=f.VtoDate,
	DocLet=case 
		when a.Doc='OS' then dg.DocLet
		when a.Doc='RV' then do.DocLet
		when a.Doc='FV' then dp.DocLet
		when a.Doc='DV' then dl.DocLet
		when a.Doc='ID' then dm.DocLet
		when a.Doc='RD' then dn.DocLet
		else '' end,
	DocTip=case 
		when a.Doc='OS' then dg.DocTip
		when a.Doc='RV' then do.DocTip
		when a.Doc='FV' then dp.DocTip
		when a.Doc='DV' then dl.DocTip
		when a.Doc='ID' then dm.DocTip
		when a.Doc='RD' then dn.DocTip
		else '' end,
	DocPto=case 
		when a.Doc='OS' then dg.DocPto
		when a.Doc='RV' then do.DocPto
		when a.Doc='FV' then dp.DocPto
		when a.Doc='DV' then dl.DocPto
		when a.Doc='ID' then dm.DocPto
		when a.Doc='RD' then dn.DocPto
		else 0 end,
	DocNum=case 
		when a.Doc='OS' then dg.DocNum
		when a.Doc='RV' then do.DocNum
		when a.Doc='FV' then dp.DocNum
		when a.Doc='DV' then dl.DocNum
		when a.Doc='ID' then dm.DocNum
		when a.Doc='RD' then dn.DocNum
		else 0 end,
	EntityID=case 
		when a.Doc='OS' then dg.EntityID
		when a.Doc='RV' then do.EntityID
		when a.Doc='FV' then dp.EntityID
		when a.Doc='DC' then di.EntityID
		when a.Doc='OD' then dj.EntityID
		when a.Doc='DV' then dl.EntityID
		when a.Doc='ID' then dm.EntityID
		when a.Doc='RD' then dn.EntityID
		else 0 end,
	EntityName=case 
		when a.Doc='OS' then dg.EntityName
		when a.Doc='RV' then do.EntityName
		when a.Doc='FV' then dp.EntityName
		when a.Doc='DC' then di.EntityName
		when a.Doc='OD' then dj.EntityName
		when a.Doc='DV' then dl.EntityName
		when a.Doc='ID' then dm.EntityName
		when a.Doc='RD' then dn.EntityName
		else '' end,
	AgentID=case 
		when a.Doc='OS' then dg.AgentID
		when a.Doc='RV' then do.AgentID
		when a.Doc='FV' then dp.AgentID
		when a.Doc='DC' then di.AgentID
		when a.Doc='ID' then dm.AgentID
		when a.Doc='RD' then dn.AgentID
		else 0 end,
	AgentName=case 
		when a.Doc='OS' then dg.AgentName
		when a.Doc='RV' then do.AgentName
		when a.Doc='FV' then dp.AgentName
		when a.Doc='DC' then di.AgentName
		when a.Doc='ID' then dm.AgentName
		when a.Doc='RD' then dn.AgentName
		else '' end,
	UpdUser=case 
		when a.Doc='OS' then dg.CreUser
		when a.Doc='RV' then do.CreUser
		when a.Doc='FV' then dp.CreUser
		when a.Doc='DC' then di.CreUser
		when a.Doc='OD' then dj.CreUser
		when a.Doc='DV' then dl.CreUser
		when a.Doc='ID' then dm.CreUser
		when a.Doc='RD' then dn.CreUser
		when a.Doc='AN' then da.CreUser
		when a.Doc='AP' then db.CreUser
		when a.Doc='OT' then dc.CreUser
		when a.Doc='DE' then dd.CreUser
		when a.Doc='PE' then df.CreUser
		when a.Doc='OS' then dg.CreUser
		when a.Doc='TR' then dh.CreUser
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
	Left Outer Join [sto].[Losses] df On a.Doc='PE' and a.DocID=df.DocID
	Left Outer Join [sto].[vSerOrdersSto] dg On a.Doc='OS' and a.DocTypID=dg.DocID
	Left Outer Join [sto].[Transfers] dh On a.Doc='TR' and a.DocID=dh.DocID
	Left Outer Join [pur].[vDevolutionsSto] di On a.Doc='DC' and a.DocID=di.DocID
	Left Outer Join [pur].[vDevOrdersSto] dj On a.Doc='OD' and a.DocID=dj.DocID
	Left Outer Join [sal].[vDevolutionsSto] dl On a.Doc='DV' and a.DocID=dl.DocID
	Left Outer Join [sal].[vDevReceivingsSto] dm On a.Doc='ID' and a.DocID=dm.DocID
	Left Outer Join [sal].[vDevRejectedSto] dn On a.Doc='RD' and a.DocID=dn.DocID
	Left Outer Join [sal].[vDispatchNotesSto] do On a.Doc='RV' and a.DocID=do.DocID
	Left Outer Join [sal].[vInvoicesSto] dp On a.Doc='ID' and a.DocID=dp.DocID
	Where case when a.Doc In ('AN','AP','OS','OT','TR','OD','DV') 
		and a.Quantity<0 then 0 else 1 end=1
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
			From [sto].[vStockSerialsTra]
			Where SerialID=@SerialID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter View [sto].[vStockSerialsMov]
As
	Select a.UpdDate,a.Doc,a.DocID,a.StockID,a.WarehID,a.SerialID,
		StockName=isnull(b.Name,''),WarehName=isnull(c.Name,''),
		UnitItem=a.Quantity,a.ProductID,a.BatchID,
		ProductName=isnull(e.Name,''),Detail=isnull(e.Detail,''),
		BatchName=isnull(f.Batch,''),VtoDate=f.VtoDate,
		TraceCode=isnull(d.TraceCode,''),
		LabelCode=isnull(d.LabelCode,''),
		Active=isnull(d.Active,0),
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
	AgentID=case 
		when a.Doc='IC' then dk.AgentID
		when a.Doc='RV' then do.AgentID
		when a.Doc='FV' then dp.AgentID
		when a.Doc='DC' then di.AgentID
		when a.Doc='ID' then dm.AgentID
		when a.Doc='RD' then dn.AgentID
		else 0 end,
	AgentName=case 
		when a.Doc='IC' then dk.AgentName
		when a.Doc='RV' then do.AgentName
		when a.Doc='FV' then dp.AgentName
		when a.Doc='DC' then di.AgentName
		when a.Doc='ID' then dm.AgentName
		when a.Doc='RD' then dn.AgentName
		else '' end,
	UpdUser=case 
		when a.Doc='IC' then dk.CreUser
		when a.Doc='RV' then do.CreUser
		when a.Doc='FV' then dp.CreUser
		when a.Doc='DC' then di.CreUser
		when a.Doc='OD' then dj.CreUser
		when a.Doc='DV' then dl.CreUser
		when a.Doc='ID' then dm.CreUser
		when a.Doc='RD' then dn.CreUser
		when a.Doc='AN' then da.CreUser
		when a.Doc='AP' then db.CreUser
		when a.Doc='OT' then dc.CreUser
		when a.Doc='DE' then dd.CreUser
		when a.Doc='IN' then de.CreUser
		when a.Doc='PE' then df.CreUser
		when a.Doc='OS' then dg.CreUser
		when a.Doc='TR' then dh.CreUser
		else '' end
	From [sto].[Transactions] a
	Left Outer Join [sto].[Stocks] b On a.StockID=b.StockID
	Left Outer Join [sto].[Warehouses] c On a.WarehID=c.WarehID
	Left Outer Join [pro].[ProdSerials] d On a.SerialID=d.SerialID
	Left Outer Join [pro].[Products] e On a.ProductID=e.ProductID
	Left Outer Join [pro].[Batchs] f On a.BatchID=f.BatchID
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
			Where StockID=@StockID and ProductID=@ProductID
				and UpdDate>=@DateIni and UpdDate<dateadd(dd,1,@DateEnd)
				and (@BatchID=0 or BatchID=@BatchID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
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
			a.TraceCode,a.LabelCode,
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
