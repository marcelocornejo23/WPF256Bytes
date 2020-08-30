IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdFromErpDispatchNotes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdFromErpDispatchNotes]
GO

Create Procedure [sal].[uspUpdFromErpDispatchNotes]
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
			Set Identity_Insert [256DRO].[sal].[DispatchNotes] On
			Insert Into [256DRO].[sal].[DispatchNotes]
				(DocID,DocDate,InvTypeID,FacTypeID,FacItemID,DocTypeID,DocPto,DocNum,Trans,
					CustomerID,CustInvID,CustPayID,PayTypeID,PayMethID,WorkID,StockID,
					EventTypeID,LogAgentID,Cai,CaiExp,
					Note,Copies,SignDispatchNotes,CreUser,CreDate)
				Select a.DocID,a.DocDate,a.InvTypeID,FacTypeID=1,FacItemID=1,DocTypeID=a.DocType,
					DocPto=a.SucNo,DocNum=a.DocNo,a.Trans,a.CustomerID,
					a.CustInvID,a.CustPayID,a.PayTypeID,PayMethID=1,WorkID=a.JobID,a.StockID,
					EventTypeID=1,a.LogAgentID,a.Cai,a.CaiExp,a.Note,Copies=a.RemCop,
					SignDispatchNotes=0,CreUser=a.UpdUser,
					CreDate=case when a.DocDate<a.UpdDate then a.DocDate else a.UpdDate end
					From [ERPBosch].[Sales].[Remits] a
					Left Outer Join [256DRO].[sal].[DispatchNotes] z On a.DocID=z.DocID
					Where z.DocID is null
			Set Identity_Insert [256DRO].[sal].[DispatchNotes] Off
			Insert Into [256DRO].[sal].[DispatchNotesDetail]
				(DocID,OrdID,DesID,PackID,ProductID,BatchID,SerialID,WarehID,
					Quantity,UnitPrice,Disc1,Disc2,AverageCost,LastCost,SNTInf)
				Select a.DocID,a.OrdID,DesID=0,PackID=0,
					ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID),
					a.BatchID,SerialID=a.ItemID,WarehID=7,
					a.Quantity,a.UnitPrice,a.Disc1,a.Disc2,AverageCost=0,LastCost=0,
					SNTInf=isnull(case when c.ItemID is not null then 1 
						else d.SNTInf end,0)
					From [ERPBosch].[Sales].[RemitDetails] a
					Left Outer Join [ERPBosch].[Products].[StockItems] c On c.Doc='RV'
						and a.DocID=c.DocID and a.ItemID=c.ItemID
					Left Outer Join [256DRO].[pro].[Products] d On a.ProductID=d.ProductID
					Left Outer Join [256DRO].[sal].[DispatchNotesDetail] z On a.DocID=z.DocID
						and [256SRV].[erp].[ufnGetProductID](a.ProductID)=z.ProductID 
						and a.BatchID=z.BatchID
						and a.ItemID=z.SerialID and a.UnitPrice=z.UnitPrice
						and a.Disc1=z.Disc1 and a.Disc2=z.Disc2
					Where z.DocID Is null
			Update [256DRO].[sal].[DispatchNotes]
				Set StdID=z.StdID,StdNote=z.StdNote,UpdDate=z.UpdDate,UpdUser=z.UpdUser
				From [256DRO].[sal].[DispatchNotes] y,
				(Select b.DocID,StdID=a.State,
					StdNote=case when a.State='A' then a.AnnNote else '' end,
					UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
					UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end
					From [ERPBosch].[Sales].[Remits] a
					Left Outer Join [256DRO].[sal].[DispatchNotes] b On a.DocID=b.DocID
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

