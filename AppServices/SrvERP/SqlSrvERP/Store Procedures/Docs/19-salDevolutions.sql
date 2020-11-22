Create Or Alter Procedure [sal].[uspUpdFromErpDevolutions]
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
			Set Identity_Insert [256DRO].[sal].[Devolutions] On
			Insert Into [256DRO].[sal].[Devolutions]
				(DocID,OrdID,StockID,DocDate,CustomerID,LogAgentID,
					DOrdTypeID,EventTypeID,DocCauseID,
					Note,CreUser,CreDate)
				Select a.DocID,a.OrdID,a.StockID,a.UpdDate,
					a.CustomerID,LogAgentID=isnull(y.LogAgentID,88888),
					b.DOrdTypeID,[256SRV].[erp].[ufnGetEventTypeID](a.EventID),
					DocCauseID=a.CauseID,a.Note,a.UpdUser,
					CreDate=case when w.UpdDate<a.UpdDate then DateAdd(s,1,w.UpdDate) else DateAdd(s,1,a.UpdDate) end
					From [ERPBosch].[Sales].[Devolutions] a
					Left Outer Join [ERPBosch].[Sales].[DevOrders] b On a.OrdID=b.DocID
					Left Outer Join [256SRV].[sal].[vLogAgentDV] y On a.DocID=y.DocID
					Left Outer Join [256DRO].[sal].[Devolutions] z On a.DocID=z.DocID
					Left Outer Join (Select a.DocID,a.UpdDate,row_number()
						over (partition by DocID Order By a.DocID,a.UpdDate) as rn
						From [ERPBosch].[Products].[StockItems] a Where a.Doc='DV') as w 
							On a.DocID=w.DocID
					Where z.DocID Is Null and (w.rn=1 or w.rn is null)
			Set Identity_Insert [256DRO].[sal].[Devolutions] Off
			Insert Into [256DRO].[sal].[DevolutionsDetail]
				(DocID,PackID,ProductID,BatchID,SerialID,QtyDis,QtyDes,QtyRev,QtyRdv)
				Select a.DocID,PackID=0,
					ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID),
					a.BatchID,a.ItemID,QtyDis=a.QtyMan+a.QtyVal+a.QtyPsc+a.QtyDev+a.QtyCli,
					a.QtyDes,a.QtySeg,QtyRdv=0
					From [ERPBosch].[Sales].[DevolutionDetails] a
					Left Outer Join [256DRO].[sal].[DevolutionsDetail] z On a.DocID=z.DocID
						and [256SRV].[erp].[ufnGetProductID](a.ProductID)=z.ProductID 
					Where z.DocID is null
			Update [256DRO].[sal].[Devolutions]
				Set StdID=z.StdID,StdNote=z.StdNote,UpdDate=z.UpdDate,UpdUser=z.UpdUser
				From [256DRO].[sal].[Devolutions] y,
				(Select b.DocID,StdID=a.State,
					StdNote=case when a.State='A' then a.AnnNote else '' end,
					UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
					UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end
					From [ERPBosch].[Sales].[Devolutions] a
					Left Outer Join [256DRO].[sal].[Devolutions] b On a.DocID=b.DocID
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

