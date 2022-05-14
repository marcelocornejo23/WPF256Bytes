Create or Alter Procedure [sto].[uspUpdFromErpStoLosses]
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
			Set Identity_Insert [256DRO].[sto].[Losses] On
			Insert Into [256DRO].[sto].[Losses]
				(DocID,StockID,DocDate,DocCauseID,EventTypeID,Note,CreUser,CreDate)
				Select DocID=a.DocNo,a.StockID,a.DocDate,[256SRV].[erp].[ufnGetCauseID](a.CauseID),
					EventTypeID=[256SRV].[erp].[ufnGetEventTypeID](a.EventID),
					a.Note,a.UpdUser,a.UpdDate
					From [ERPBosch].[Products].[StockPerd] a
					Left Outer Join [256DRO].[sto].[Losses] z On a.DocNo=z.DocID
					Where z.DocID is null
			Set Identity_Insert [256DRO].[sto].[Losses] Off
			Insert Into [256DRO].[sto].[LossesDetail]
				(DocID,PackID,ProductID,BatchID,StockID,WarehID,
					SerialID,Quantity,SNTInf)
				Select DocID=b.DocNo,PackID=0,
					ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID),
					a.BatchID,b.StockID,WarehID=[256SRV].[erp].[ufnGetWarehID](b.SDepID),
					SerialID=isnull(c.ItemID,0),
					QtyPos=case when c.ItemID Is null then a.Quantity else 1 end,
					SNTInf=isnull(case when c.Anmat is not null then c.Anmat
						else d.SNTInf end,0)
					From [ERPBosch].[Products].[StockPerdDetails] a
					Left Outer Join [ERPBosch].[Products].[StockPerd] b On a.DocID=b.DocID
					Left Outer Join [ERPBosch].[Products].[vStockItems] c On c.Doc='PE'
						and a.DocID=c.DocID and a.ProductID=c.productid
						and a.BatchID=c.batchid
					Left Outer Join [256DRO].[pro].[Products] d On a.ProductID=d.ProductID
					Left Outer Join [256DRO].[sto].[LossesDetail] z On b.DocNo=z.DocID
						and [256SRV].[erp].[ufnGetProductID](a.ProductID)=z.ProductID 
						and a.BatchID=z.BatchID
						and isnull(c.ItemID,0)=z.SerialID
					Where z.DocID is null
					Group By b.DocNo,a.ProductID,a.BatchID,b.StockID,
						b.SDepID,c.ItemID,c.Anmat,a.Quantity,d.SNTInf
			Update [256DRO].[sto].[Losses]
				Set StdID=z.StdID,StdNote=z.StdNote,StdCauseID=z.StdCauseID,
					UpdDate=z.UpdDate,UpdUser=z.UpdUser
				From [256DRO].[sto].[Losses] y,
				(Select b.DocID,StdID=a.State,
					StdCauseID=case when a.State='A' then [256SRV].[erp].[ufnGetCauseID](a.AnnCauseID) else 0 end,
					StdNote=case when a.State='A' then a.AnnNote else '' end,
					UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
					UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end
					From [ERPBosch].[Products].[StockPerd] a
					Left Outer Join [256DRO].[sto].[Losses] b On a.DocNo=b.DocID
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
