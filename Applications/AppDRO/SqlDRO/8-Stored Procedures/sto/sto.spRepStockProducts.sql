IF EXISTS(SELECT 1 from sys.views where name='vStockMovProdB' and type='v')
	DROP VIEW [sto].[vStockMovProdB]
GO
Create Or Alter View [sto].[vStockMovProdB]
As
	Select a.UpdDate,a.Doc,a.DocID,a.StockID,a.WarehID,
		StockName=isnull(b.Name,''),WarehName=isnull(c.Name,''),
		a.ProductID,a.BatchID,
		ProductName=isnull(e.Name,''),Detail=isnull(e.Detail,''),
		BatchName=isnull(f.Batch,''),ExpDate=isnull(f.ExpDate,''),
		Quantity=SUM(a.Quantity),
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
	Group By a.UpdDate,a.Doc,a.DocID,a.StockID,a.WarehID,
		a.ProductID,a.BatchID,b.Name,c.Name,e.Name,e.Detail,f.Batch,f.ExpDate,
		dk.DocLet,do.DocLet,dp.DocLet,dl.DocLet,dm.DocLet,dn.DocLet,
		dk.DocTip,do.DocTip,dp.DocTip,dl.DocTip,dm.DocTip,dn.DocTip,
		dk.DocPto,do.DocPto,dp.DocPto,dl.DocPto,dm.DocPto,dn.DocPto,
		dk.DocNum,do.DocNum,dp.DocNum,dl.DocNum,dm.DocNum,dn.DocNum,
		dk.EntityID,do.EntityID,dp.EntityID,di.EntityID,dj.EntityID,
			dl.EntityID,dm.EntityID,dn.EntityID,
		dk.EntityName,do.EntityName,dp.EntityName,di.EntityName,
			dj.EntityName,dl.EntityName,dm.EntityName,dn.EntityName,
		dk.LogAgentID,do.LogAgentID,dp.LogAgentID,di.LogAgentID,dj.LogAgentID,
			dl.LogAgentID,dm.LogAgentID,dn.LogAgentID,
		dk.LogAgentName,do.LogAgentName,dp.LogAgentName,di.LogAgentName,
			dj.LogAgentName,dl.LogAgentName,dm.LogAgentName,dn.LogAgentName,
		dk.UpdUser,do.UpdUser,dp.UpdUser,di.UpdUser,dj.UpdUser,dl.UpdUser,
		dm.UpdUser,dn.UpdUser,da.UpdUser,db.UpdUser,dc.UpdUser,dd.UpdUser,
		de.UpdUser,df.UpdUser,dg.UpdUser,dh.UpdUser
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockMovProdB]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockMovProdB]
GO
Create Or Alter Procedure [sto].[uspRepStockMovProdB]
(
	@ProductID int,@BatchID int,@StockID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		--Select STOCKINICIAL
		--Union
		Select UpdDate,Doc,DocID,StockID,WarehID,StockName,WarehName,
			ProductID,BatchID,ProductName,Detail,BatchName,ExpDate,
			Quantity,DocLet,DocTip,DocPto,DocNum,
			EntityID,EntityName,LogAgentID,LogAgentName,UpdUser
			From [sto].[vStockMovProdB]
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