IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspUpdFromErpStoTransfers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdFromErpStoTransfers]
GO

Create Procedure [sto].[uspUpdFromErpStoTransfers]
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
			Set Identity_Insert [256DRO].[sto].[Transfers] On
			Insert Into [256DRO].[sto].[Transfers]
				(DocID,StockID,StockProdID,DocDate,DocCauseID,WarehID,Note,CreUser,CreDate)
				Select DocID=a.DocNo,a.StockID2,a.StockID1,a.DocDate,DocCauseID=0,
					WarehID=[256SRV].[erp].[ufnGetWarehID](a.SDepID2),
					a.Note,a.UpdUser,a.UpdDate
					From [ERPBosch].[Products].[StockTransf] a
					Left Outer Join [256DRO].[sto].[Transfers] z On a.DocNo=z.DocID
					Where z.DocID is null and a.SDepID2<>1 and a.SDepID1<>6 and
						[256SRV].[erp].[ufnGetWarehID](a.SDepID1)<>
						[256SRV].[erp].[ufnGetWarehID](a.SDepID2)
			Set Identity_Insert [256DRO].[sto].[Transfers] Off
			Insert Into [256DRO].[sto].[TransfersDetail]
				(DocID,PackID,ProductID,BatchID,StockID,WarehID,SerialID,Quantity)
				Select DocID=b.DocNo,PackID=0,
					ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID),
					a.BatchID,b.StockID1,WarehID=[256SRV].[erp].[ufnGetWarehID](b.SDepID1),
					SerialID=isnull(c.ItemID,0),
					Quantity=case when c.ItemID Is null then a.Quantity else 1 end
					From [ERPBosch].[Products].[StockTransfDetails] a
					Left Outer Join [ERPBosch].[Products].[StockTransf] b On a.DocID=b.DocID
					Left Outer Join [ERPBosch].[Products].[vStockItems] c On c.Doc='TR'
						and a.DocID=c.DocID and a.ProductID=c.productid
						and a.BatchID=c.batchid
					Left Outer Join [256DRO].[sto].[Transfers] y On b.DocNo=y.DocID
					Left Outer Join [256DRO].[sto].[TransfersDetail] z On b.DocNo=z.DocID
						and [256SRV].[erp].[ufnGetProductID](a.ProductID)=z.ProductID 
						and a.BatchID=z.BatchID
						and isnull(c.ItemID,0)=z.SerialID
					Where y.DocID is not null and z.DocID is null 
					Group By b.DocNo,a.ProductID,a.BatchID,b.StockID1,b.SDepID1,
						c.ItemID,a.Quantity
			Update [256DRO].[sto].[Transfers]
				Set StdID=z.StdID,StdNote=z.StdNote,StdCauseID=z.StdCauseID,
					UpdDate=z.UpdDate,UpdUser=z.UpdUser
				From [256DRO].[sto].[Transfers] y,
				(Select b.DocID,StdID=a.State,
					StdCauseID=case when a.State='A' then [256SRV].[erp].[ufnGetCauseID](a.AnnCauseID) else 0 end,
					StdNote=case when a.State='A' then a.AnnNote else '' end,
					UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
					UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end
					From [ERPBosch].[Products].[StockTransf] a
					Left Outer Join [256DRO].[sto].[Transfers] b On a.DocNo=b.DocID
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
