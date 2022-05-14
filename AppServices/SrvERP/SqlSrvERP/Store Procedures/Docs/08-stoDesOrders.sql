IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspUpdFromErpStoDesOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdFromErpStoDesOrders]
GO

Create Procedure [sto].[uspUpdFromErpStoDesOrders]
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
			Declare @WStoManID tinyint=(Select WarehID From [256DRO].[sto].[Warehouses] Where ColName='WStoMan') -- DISTRIBUCION
			Set Identity_Insert [256DRO].[sto].[DesOrders] On
			Insert Into [256DRO].[sto].[DesOrders]
				(DocID,StockID,DocDate,DocCauseID,EventTypeID,Note,CreUser,CreDate)
				Select DocID=a.DocNo,a.StockID,a.DocDate,[256SRV].[erp].[ufnGetCauseID](a.CauseID),
					EventTypeID=[256SRV].[erp].[ufnGetEventTypeID](a.EventID),
					a.Note,a.UpdUser,a.UpdDate
					From [ERPBosch].[Products].[StockDest] a
					Left Outer Join [256DRO].[sto].[DesOrders] z On a.DocNo=z.DocID
					Where z.DocID is null
			Set Identity_Insert [256DRO].[sto].[DesOrders] Off
			Insert Into [256DRO].[sto].[DesOrdersDetail]
				(DocID,OrdID,PackID,ProductID,BatchID,StockID,WarehID,
					SerialID,QtyRet)
				Select DocID=b.DocNo,OrdID=0,PackID=0,ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID),
					a.BatchID,b.StockID,@WStoManID,SerialID=isnull(c.ItemID,0),
					QtyRet=case when c.ItemID Is null then a.Quantity else 1 end
					From [ERPBosch].[Products].[StockDestDetails] a
					Left Outer Join [ERPBosch].[Products].[StockDest] b On a.DocID=b.DocID
					Left Outer Join [ERPBosch].[Products].[vStockItems] c On c.Doc='DE'
						and a.DocID=c.DocID and a.ProductID=c.productid
						and a.BatchID=c.batchid
					Left Outer Join [256DRO].[sto].[DesOrdersDetail] z On b.DocNo=z.DocID
						and [256SRV].[erp].[ufnGetProductID](a.ProductID)=z.ProductID 
						and a.BatchID=z.BatchID
						and isnull(c.ItemID,0)=z.SerialID
					Where z.DocID is null
					Group By b.DocNo,a.ProductID,a.BatchID,b.StockID,
						c.ItemID,a.Quantity
			Update [256DRO].[sto].[DesOrders]
				Set StdID=z.StdID,StdNote=z.StdNote,StdCauseID=z.StdCauseID,
					UpdDate=z.UpdDate,UpdUser=z.UpdUser
				From [256DRO].[sto].[DesOrders] y,
				(Select b.DocID,StdID=a.State,
					StdCauseID=case when a.State='A' then [256SRV].[erp].[ufnGetCauseID](a.AnnCauseID) else 0 end,
					StdNote=case when a.State='A' then a.AnnNote else '' end,
					UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
					UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end
					From [ERPBosch].[Products].[StockDest] a
					Left Outer Join [256DRO].[sto].[DesOrders] b On a.DocNo=b.DocID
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
