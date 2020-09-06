Create Or Alter Procedure [sal].[uspUpdFromErpOrders]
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
			Set Identity_Insert [256DRO].[sal].[Orders] On
			Insert Into [256DRO].[sal].[Orders]
				(DocID,InvTypeID,FacTypeID,FacItemID,DocTypeID,StockID,
					CustomerID,CustInvID,CustPayID,LogAgentID,
					Note,PurchaseOrder,DeliveryPayment,DesID,
					PayTypeID,DaysDue,PayMethID,Priority,ColdType,CarrierID,
					PrepType,PrepMan,ResID,WorkID,CreDate,CreUser)
				Select a.DocID,InvTypeID=a.invtype,FacTypeID=a.Invtypeid,FacItemID=1,
					DocTypeID=doctype,a.StockID,a.CustomerID,a.CustInvID,a.CustPayID,
					a.LogAgentID,a.Note,PurchaseOrder=a.POrder,DeliveryPayment=a.ConReem,
					a.DesID,a.PayTypeID,DaysDue=a.DaysExp,PayMethID=1,a.Priority,
					ColdType=a.coltype,
					CarrierID=[256SRV].[erp].[ufnGetCarrierID](a.SCarrierID),
					PrepType=a.PreType,a.PrepMan,a.ResID,WorkID=a.JobID,a.CreDate,a.CreUser
					From [ERPBosch].[Sales].[Orders] a
					Left Outer Join [256DRO].[sal].[Orders] z On a.DocID=z.DocID
					Where z.DocID Is Null 
			Set Identity_Insert [256DRO].[sal].[Orders] Off
			Insert Into [256DRO].[sal].[OrdersDetail]
				(DocID,ProductID,ExpDate,Item,QtyOrd,QtyRes,QtyPro,QtyInv,
					FixPrice,UnitPrice,Disc1,Disc2,AverageCost,LastCost)
				Select a.DocID,ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID),
					a.ExpDate,Item=a.linno,
					a.QtyOrd,a.QtyRes,a.QtyPro,a.QtyInv,FixPrice=a.setprice,
					a.UnitPrice,a.Disc1,a.Disc2,AverageCost=a.acost,LastCost=a.lcost
					From [ERPBosch].[Sales].[OrderDetails] a
					Left Outer Join [256DRO].[sal].[OrdersDetail] z On a.DocID=z.DocID
						and [256SRV].[erp].[ufnGetProductID](a.ProductID)=z.ProductID 
					Where z.DocID is null
			Update [256DRO].[sal].[Orders]
				Set StdID=z.StdID,StdNote=z.StdNote,UpdDate=z.UpdDate,UpdUser=z.UpdUser
				From [256DRO].[sal].[Orders] y,
				(Select b.DocID,StdID=a.State,
					StdNote=case when a.State='A' then a.AnnNote else '' end,
					UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
					UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end
					From [ERPBosch].[Sales].[Orders] a
					Left Outer Join [256DRO].[sal].[Orders] b On a.DocID=b.DocID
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

