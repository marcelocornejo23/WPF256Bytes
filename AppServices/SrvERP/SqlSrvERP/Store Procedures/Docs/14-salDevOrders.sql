IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdFromErpDevOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdFromErpDevOrders]
GO

Create Procedure [sal].[uspUpdFromErpDevOrders]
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
			Set Identity_Insert [256DRO].[sal].[DevOrders] On
			Insert Into [256DRO].[sal].[DevOrders]
				(DocID,DevLet,DevID,StockID,DocDate,CustomerID,
					AgentID,CarrierID,DOrdTypeID,DocCauseID,
					Note,FileName,CreUser,CreDate)
				Select a.DocID,DevLet=a.DevL,a.DevID,a.StockID,a.DocDate,a.CustomerID,
					AgentID=case when d.AgentID is not null then d.AgentID
						when a.DevL='R' then isnull(x.LogAgentID,88888)
						when a.DevL<>'R' then isnull(x.LogAgentID,88888) else 0 end,
					CarrierID=isnull(d.CarrierID,0),
					a.DOrdTypeID,[256SRV].[erp].[ufnGetCauseID](a.CauseID),
					a.Note,FileName='',a.UpdUser,a.UpdDate
					From [ERPBosch].[Sales].[DevOrders] a
					Left Outer Join [ERPBosch].[Sales].[Remits] b On a.DevID=b.DocID
					Left Outer Join [ERPBosch].[Sales].[Invoices] c On a.DevID=c.DocID
					Left Outer Join [256DRO].[sal].[WorkOrders] d On d.WorkID=
						case when a.DevL='R' then b.JobID else c.JobID end
					Left Outer Join [256SRV].[sal].[vLogAgentRV] x On b.DocID=x.DocID
					Left Outer Join [256SRV].[sal].[vLogAgentFV] y On c.DocID=y.DocID
					Left Outer Join [256DRO].[sal].[DevOrders] z On a.DocID=z.DocID
					Where z.DocID Is Null
			Set Identity_Insert [256DRO].[sal].[DevOrders] Off
			Insert Into [256DRO].[sal].[DevOrdersDetail]
				(DocID,PackID,ProductID,BatchID,SerialID,QtyOrd)
				Select a.DocID,PackID=0,ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID),
					BatchID=0,SerialID=0,a.QtyDev
					From [ERPBosch].[Sales].[DevOrderDetails] a
					Left Outer Join [256DRO].[sal].[DevOrdersDetail] z On a.DocID=z.DocID
						and [256SRV].[erp].[ufnGetProductID](a.ProductID)=z.ProductID 
					Where z.DocID is null
			Update [256DRO].[sal].[DevOrders]
				Set StdID=z.StdID,StdNote=z.StdNote,StdCauseID=z.StdCauseID,
					UpdDate=z.UpdDate,UpdUser=z.UpdUser
				From [256DRO].[sal].[DevOrders] y,
				(Select b.DocID,StdID=a.State,
					StdCauseID=case when a.State='A' then [256SRV].[erp].[ufnGetCauseID](a.AnnCauseID) else 0 end,
					StdNote=case when a.State='A' then a.AnnNote else '' end,
					UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
					UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end
					From [ERPBosch].[Sales].[DevOrders] a
					Left Outer Join [256DRO].[sal].[DevOrders] b On a.DocID=b.DocID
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
