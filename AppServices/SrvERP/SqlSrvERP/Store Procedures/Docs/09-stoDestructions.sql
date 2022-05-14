Use [256SRV]
GO

Create or Alter Procedure [sto].[uspUpdFromErpStoDestructions]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Set @Flag=1
		Begin Transaction
			Declare @WRetDesID tinyint=(Select WarehID From [256DRO].[sto].[Warehouses] Where ColName='WRetDes') -- DESTRUCCION
			Insert Into [256DRO].[sto].[WorkOrdersDes]
				(SupplierID,AgentID,CarrierID,Priority,ColdType,
					PackID,ShipID,ShipDate,CreUser,CreDate)
				Select 
					SupplierID=[256SRV].[erp].[ufnGetSupplierID](a.SupplierID),
					AgentID=0,
					CarrierID=[256SRV].[erp].[ufnGetCarrierID](a.SCarrierID),
					Priority=3,
					ColdType=case when a.Cold=0 then 1 else 2 end,
					PackID=a.SPackID,ShipID=isnull(b.ShipID,0),ShipDate=b.UpdDate,
					a.UpdUser,DateAdd(s,2,a.UpdDate)
					From [ERPBosch].[Products].[StockDest] a
					Left Outer Join [256DRO].[log].[Shipments] b On a.ShipID=b.ERPShipID
						and [256SRV].[erp].[ufnGetCarrierID](a.SCarrierID)=b.CarrierID
					Left Outer Join [256DRO].[sto].[Destructions] z On a.DocNo=z.DocID
					Where z.DocID is null
			Set Identity_Insert [256DRO].[sto].[Destructions] On
			Insert Into [256DRO].[sto].[Destructions]
				(DocID,StockID,DocDate,EventTypeID,Note,CreUser,CreDate,WorkID)
				Select DocID=a.DocNo,a.StockID,a.DocDate,
					EventTypeID=[256SRV].[erp].[ufnGetEventTypeID](a.EventID),
					a.Note,a.UpdUser,DateAdd(s,2,a.UpdDate),x.WorkID
					From [ERPBosch].[Products].[StockDest] a
					Left Outer Join [256DRO].[log].[Shipments] b On a.ShipID=b.ERPShipID
						and [256SRV].[erp].[ufnGetCarrierID](a.SCarrierID)=b.CarrierID
					Left Outer Join [256DRO].[sto].[Destructions] z On a.DocNo=z.DocID
					Left Outer Join [256DRO].[sto].[WorkOrdersDes] x On 
						x.SupplierID=[256SRV].[erp].[ufnGetSupplierID](a.SupplierID) and
						x.CarrierID=[256SRV].[erp].[ufnGetCarrierID](a.SCarrierID) and
						x.CreDate=DateAdd(s,2,a.UpdDate) and x.CreUser=a.UpdUser
					Where z.DocID is null
			Set Identity_Insert [256DRO].[sto].[Destructions] Off
			Insert Into [256DRO].[sto].[DestructionsDetail]
				(DocID,OrdID,PackID,ProductID,BatchID,WarehID,
					SerialID,Quantity,SNTInf)
				Select DocID=b.DocNo,OrdID=b.DocNo,PackID=0,
					ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID),
					a.BatchID,@WRetDesID,SerialID=isnull(c.ItemID,0),
					Quantity=case when c.ItemID Is null then a.Quantity else 1 end,
					SNTInf=isnull(case when c.Anmat is not null then c.Anmat
						else d.SNTInf end,0)
					From [ERPBosch].[Products].[StockDestDetails] a
					Left Outer Join [ERPBosch].[Products].[StockDest] b On a.DocID=b.DocID
					Left Outer Join [ERPBosch].[Products].[vStockItems] c On c.Doc='DE'
						and a.DocID=c.DocID and a.ProductID=c.productid
						and a.BatchID=c.batchid
					Left Outer Join [256DRO].[pro].[Products] d On a.ProductID=d.ProductID
					Left Outer Join [256DRO].[sto].[DestructionsDetail] z On b.DocNo=z.DocID
						and [256SRV].[erp].[ufnGetProductID](a.ProductID)=z.ProductID 
						and a.BatchID=z.BatchID
						and isnull(c.ItemID,0)=z.SerialID
					Where z.DocID is null
					Group By b.DocNo,a.ProductID,a.BatchID,b.StockID,
						c.ItemID,c.Anmat,a.Quantity,d.SNTInf,b.UpdDate
			Update [256DRO].[sto].[Destructions]
				Set StdID=z.StdID,StdNote=z.StdNote,StdCauseID=z.StdCauseID,
					UpdDate=z.UpdDate,UpdUser=z.UpdUser
				From [256DRO].[sto].[Destructions] y,
				(Select b.DocID,StdID=a.State,
					StdCauseID=case when a.State='A' then [256SRV].[erp].[ufnGetCauseID](a.AnnCauseID) else 0 end,
					StdNote=case when a.State='A' then a.AnnNote else '' end,
					UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
					UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end
					From [ERPBosch].[Products].[StockDest] a
					Left Outer Join [256DRO].[sto].[Destructions] b On a.DocNo=b.DocID
					Where b.StdID<>a.State and a.State='A') z
				Where y.DocID=z.DocID
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO
