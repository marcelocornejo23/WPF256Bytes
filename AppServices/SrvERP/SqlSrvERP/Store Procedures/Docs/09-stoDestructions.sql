IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspUpdFromErpStoDestructions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdFromErpStoDestructions]
GO

Create Procedure [sto].[uspUpdFromErpStoDestructions]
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
			Set Identity_Insert [256DRO].[sto].[Destructions] On
			Insert Into [256DRO].[sto].[Destructions]
				(DocID,DocPto,DocNum,StockID,DocDate,SupplierID,
					LogAgentID,Priority,NotDispatch,EventTypeID,
					ColdType,LargeVolumes,FixCarrier,CarrierID,PackID,ShipID,ShipDate,
					Cai,Note,CreUser,CreDate)
				Select DocID=a.DocNo,DocPto=0,DocNum=0,a.StockID,a.DocDate,
					SupplierID=[256SRV].[erp].[ufnGetSupplierID](a.SupplierID),
					LogAgentID=0,Priority=3,
					NoteDispacht=case when a.SCarrierID in (2,58) then 1 else 0 end,
					EventTypeID=[256SRV].[erp].[ufnGetEventTypeID](a.EventID),
					ColdType=case when a.Cold=0 then 1 else 2 end,LargeVolumes=0,
					FixCarrier=0,CarrierID=[256SRV].[erp].[ufnGetCarrierID](a.SCarrierID),
					PackID=a.SPackID,ShipID=isnull(b.ShipID,0),ShipDate=b.UpdDate,
					Cai='',a.Note,a.UpdUser,DateAdd(s,2,a.UpdDate)
					From [ERPBosch].[Products].[StockDest] a
					Left Outer Join [256DRO].[log].[Shipments] b On a.ShipID=b.ERPShipID
						and [256SRV].[erp].[ufnGetCarrierID](a.SCarrierID)=b.CarrierID
					Left Outer Join [256DRO].[sto].[Destructions] z On a.DocNo=z.DocID
					Where z.DocID is null
			Set Identity_Insert [256DRO].[sto].[Destructions] Off
			Insert Into [256DRO].[sto].[DestructionsDetail]
				(DocID,OrdID,PackID,ProductID,BatchID,StockID,WarehID,
					SerialID,Quantity,SNTInf)
				Select DocID=b.DocNo,OrdID=b.DocNo,PackID=0,
					ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID),
					a.BatchID,b.StockID,WarehID=12,SerialID=isnull(c.ItemID,0),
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
				Set StdID=z.StdID,StdNote=z.StdNote,UpdDate=z.UpdDate,UpdUser=z.UpdUser
				From [256DRO].[sto].[Destructions] y,
				(Select b.DocID,StdID=a.State,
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
