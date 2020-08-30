IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdFromErpDevReceivings]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdFromErpDevReceivings]
GO

Create Procedure [sal].[uspUpdFromErpDevReceivings]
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
					a.CustomerID,a.LogAgentID,b.DOrdTypeID,
					[256SRV].[erp].[ufnGetEventTypeID](a.EventID),
					DocCauseID=a.CauseID,a.Note,a.UpdUser,a.UpdDate
					From [ERPBosch].[Sales].[Devolutions] a
					Left Outer Join [ERPBosch].[Sales].[DevOrders] b On a.OrdID=b.DocID
					Left Outer Join [256DRO].[sal].[Devolutions] z On a.DocID=z.DocID
					Where z.DocID Is Null
			Set Identity_Insert [256DRO].[sal].[Devolutions] Off
			Insert Into [256DRO].[sal].[DevReceivingsDetail]
				(DocID,PackID,ProductID,BatchID,SerialID,WarehID,QtyIng,QtyRdv,QtySnv,QtyDev,SerialPD)
				Select a.DocID,PackID=0,ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID),
					a.BatchID,a.SerialID,
					From [ERPBosch].[Sales].[DevolutionDetails] a
					Left Outer Join [256DRO].[sal].[DevReceivingsDetail] z On a.DocID=z.DocID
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

