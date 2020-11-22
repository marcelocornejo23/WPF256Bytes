Use [256SRV]
GO

Create Or Alter Procedure [sal].[uspUpdFromErpDevReceivings]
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
			Set Identity_Insert [256DRO].[sal].[DevReceivings] On
			Insert Into [256DRO].[sal].[DevReceivings]
				(DocID,OrdID,StockID,DocDate,CustomerID,LogAgentID,
					DOrdTypeID,EventTypeID,DocCauseID,
					Note,CreUser,CreDate)
				Select a.DocID,a.OrdID,a.StockID,a.UpdDate,
					a.CustomerID,LogAgentID=isnull(y.LogAgentID,88888),
					b.DOrdTypeID,[256SRV].[erp].[ufnGetEventTypeID](a.EventID),
					DocCauseID=a.CauseID,a.Note,a.UpdUser,
					CreDate=case when w.UpdDate<a.UpdDate then w.UpdDate else a.UpdDate end
					From [ERPBosch].[Sales].[Devolutions] a
					Left Outer Join [ERPBosch].[Sales].[DevOrders] b On a.OrdID=b.DocID
					Left Outer Join [256SRV].[sal].[vLogAgentDV] y On a.DocID=y.DocID
					Left Outer Join [256DRO].[sal].[DevReceivings] z On a.DocID=z.DocID
					Left Outer Join (Select a.DocID,a.UpdDate,row_number()
						over (partition by DocID Order By a.DocID,a.UpdDate) as rn
						From [ERPBosch].[Products].[StockItems] a Where a.Doc='DV') as w 
							On a.DocID=w.DocID
					Where z.DocID Is Null and (w.rn=1 or w.rn is null)
			Set Identity_Insert [256DRO].[sal].[DevReceivings] Off
			Insert Into [256DRO].[sal].[DevReceivingsDetail]
				(DocID,PackID,ProductID,BatchID,SerialID,SerialPD,QtyRdv,QtySnv,QtyDev)
				Select a.DocID,PackID=0,ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID),
					a.BatchID,a.ItemID,a.ItemID,QtyRdv=0,
					QtySnv=case when b.Anmat=0 then 0 else a.QtySeg+a.QtyMan+a.QtyVal+a.QtyPsc+a.QtyDev+a.QtyCli end,
					QtyDev=case when b.Anmat=1 then 0 else a.QtySeg+a.QtyMan+a.QtyVal+a.QtyPsc+a.QtyDev+a.QtyCli end
					From [ERPBosch].[Sales].[DevolutionDetails] a
					Left Outer Join [ERPBosch].[Products].[ProdItems] b On a.ItemID=b.ItemID
					Left Outer Join [256DRO].[sal].[DevReceivingsDetail] z On a.DocID=z.DocID
						and [256SRV].[erp].[ufnGetProductID](a.ProductID)=z.ProductID 
					Where z.DocID is null
			Update [256DRO].[sal].[DevReceivings]
				Set StdID=z.StdID,StdNote=z.StdNote,UpdDate=z.UpdDate,UpdUser=z.UpdUser
				From [256DRO].[sal].[Devolutions] y,
				(Select b.DocID,StdID=a.State,
					StdNote=case when a.State='A' then a.AnnNote else '' end,
					UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
					UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end
					From [ERPBosch].[Sales].[Devolutions] a
					Left Outer Join [256DRO].[sal].[DevReceivings] b On a.DocID=b.DocID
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

