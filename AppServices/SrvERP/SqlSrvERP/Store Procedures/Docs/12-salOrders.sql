Create or ALTER Procedure [sal].[uspUpdFromErpOrders]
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
					CustomerID,CustInvID,CustPayID,AgentID,
					Note,PurchaseOrder,DeliveryPayment,DesID,
					PayTypeID,DaysDue,PayMethID,Priority,ColdType,CarrierID,
					PrepType,PrepMan,WorkID,CreDate,CreUser,InvDate)
				Select distinct a.DocID,InvTypeID=a.invtype,FacTypeID=a.Invtypeid,FacItemID=1,
					DocTypeID=doctype,a.StockID,a.CustomerID,a.CustInvID,a.CustPayID,
					AgentID=isnull(y.LogAgentID,99999),
					a.Note,PurchaseOrder=a.POrder,DeliveryPayment=a.ConReem,
					a.DesID,a.PayTypeID,DaysDue=a.DaysExp,PayMethID=1,a.Priority,
					ColdType=a.coltype,
					CarrierID=[256SRV].[erp].[ufnGetCarrierID](a.SCarrierID),
					PrepType=a.PreType,a.PrepMan,WorkID=a.JobID,a.CreDate,a.CreUser,a.CreDate
					From [ERPBosch].[Sales].[Orders] a
					Left Outer Join (Select OrdID,DocID,row_number() over 
						(partition by OrdID order by OrdID,DocID) as rn 
						From [ERPBosch].[Sales].[RemitDetails]) as b 
						 On a.DocID=b.OrdID and b.rn=1
					Left Outer Join [256SRV].[sal].[vLogAgentRV] y On b.DocID=y.DocID
					Left Outer Join [256DRO].[sal].[Orders] z On a.DocID=z.DocID
					Where b.DocID is not null and z.DocID Is Null 
				Union
				Select distinct a.DocID,InvTypeID=a.invtype,FacTypeID=a.Invtypeid,FacItemID=1,
					DocTypeID=doctype,a.StockID,a.CustomerID,a.CustInvID,a.CustPayID,
					AgentID=isnull(y.LogAgentID,99999),
					a.Note,PurchaseOrder=a.POrder,DeliveryPayment=a.ConReem,
					a.DesID,a.PayTypeID,DaysDue=a.DaysExp,PayMethID=1,a.Priority,
					ColdType=a.coltype,
					CarrierID=[256SRV].[erp].[ufnGetCarrierID](a.SCarrierID),
					PrepType=a.PreType,a.PrepMan,WorkID=a.JobID,a.CreDate,a.CreUser,a.CreDate
					From [ERPBosch].[Sales].[Orders] a
					Left Outer Join (Select OrdID,DocID,row_number() over 
						(partition by OrdID order by OrdID,DocID) as rn 
						From [ERPBosch].[Sales].[RemitDetails]) as b 
						 On a.DocID=b.OrdID and b.rn=1
					Left Outer Join (Select OrdID,DocID,row_number() over 
						(partition by OrdID order by OrdID,DocID) as rn 
						From [ERPBosch].[Sales].[InvoiceDetails]) as c 
						 On a.DocID=c.OrdID and c.rn=1
					Left Outer Join [256SRV].[sal].[vLogAgentFV] y On c.DocID=y.DocID
					Left Outer Join [256DRO].[sal].[Orders] z On a.DocID=z.DocID
					Where b.DocID is null and c.DocID is not null and z.DocID Is Null 
				Union
				Select distinct a.DocID,InvTypeID=a.invtype,FacTypeID=a.Invtypeid,FacItemID=1,
					DocTypeID=doctype,a.StockID,a.CustomerID,a.CustInvID,a.CustPayID,
					AgentID=isnull(y.LogAgentID,99999),
					a.Note,PurchaseOrder=a.POrder,DeliveryPayment=a.ConReem,
					a.DesID,a.PayTypeID,DaysDue=a.DaysExp,PayMethID=1,a.Priority,
					ColdType=a.coltype,
					CarrierID=[256SRV].[erp].[ufnGetCarrierID](a.SCarrierID),
					PrepType=a.PreType,a.PrepMan,WorkID=a.JobID,a.CreDate,a.CreUser,a.CreDate
					From [ERPBosch].[Sales].[Orders] a
					Left Outer Join [ERPBosch].[Sales].[RemitDetails] b On a.DocID=b.OrdID
					Left Outer Join [ERPBosch].[Sales].[InvoiceDetails] c On a.DocID=c.OrdID
					Left Outer Join [256SRV].[sal].[vLogAgentPV] y On a.DocID=y.DocID
					Left Outer Join [256DRO].[sal].[Orders] z On a.DocID=z.DocID
					Where b.DocID is null and c.DocID is null and z.DocID Is Null 
			Set Identity_Insert [256DRO].[sal].[Orders] Off

			Insert Into [256DRO].[sal].[OrdersDetail]
				(DocID,ProductID,ExpDate,Item,QtyOrd,
					FixPrice,UnitPrice,Disc1,Disc2,AverageCost,UnitPCost)
				Select a.DocID,ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID),
					a.ExpDate,Item=a.linno,a.QtyOrd,FixPrice=a.setprice,
					a.UnitPrice,a.Disc1,a.Disc2,AverageCost=a.acost,UnitPCost=a.lcost
					From [ERPBosch].[Sales].[OrderDetails] a
					Left Outer Join [ERPBosch].[Sales].[Orders] y On a.DocID=y.DocID
					Left Outer Join [256DRO].[sal].[OrdersDetail] z On a.DocID=z.DocID
						and [256SRV].[erp].[ufnGetProductID](a.ProductID)=z.ProductID 
					Where z.DocID is null and y.DocID is not null
			Update [256DRO].[sal].[OrdersDetail]
				Set QtyOrd=z.QtyOrd
				From [256DRO].[sal].[OrdersDetail] y,
				(Select a.DocID,c.ProductID,a.QtyOrd
					From [ERPBosch].[Sales].[OrderDetails] a
					Left Outer Join [ERPBosch].[Sales].[Orders] b On a.DocID=b.DocID	
					Left Outer Join [256DRO].[sal].[OrdersDetail] c On a.DocID=c.DocID
						and [256SRV].[erp].[ufnGetProductID](a.ProductID)=c.ProductID
					Where a.QtyOrd<>c.QtyOrd) z
					Where y.DocID=z.DocID
			Delete From [256DRO].[sal].[OrdersDetail] 
				From [256DRO].[sal].[OrdersDetail] y,
				(Select a.DocID,a.ProductID
					From [256DRO].[sal].[OrdersDetail] a
					Left Outer Join [ERPBosch].[Sales].[OrderDetails] b On a.DocID=b.DocID
						and [256SRV].[erp].[ufnGetProductID](b.ProductID)=a.ProductID 
					Where b.DocID is null) z
				Where y.DocID=z.DocID and y.ProductID=z.DocID
			Insert [256DRO].[sal].[OrdersReserve]
				(DocID,ProductID,ExpDate,Quantity)
				Select a.DocID,ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID),
					a.ExpDate,a.Quantity
					From [ERPBosch].[Sales].[OrderReserve] a
					Left Outer Join [256DRO].[sal].[OrdersReserve] b On a.DocID=b.DocID
						and [256SRV].[erp].[ufnGetProductID](a.ProductID)=b.ProductID 
					Where b.DocID is null
			Delete From [256DRO].[sal].[OrdersReserve]
				From [256DRO].[sal].[OrdersReserve] y,
				(Select a.DocID,a.ProductID
					From [256DRO].[sal].[OrdersReserve] a
					Left Outer Join [ERPBosch].[Sales].[OrderReserve] b On a.DocID=b.DocID
						and [256SRV].[erp].[ufnGetProductID](b.ProductID)=a.ProductID
					Where b.DocID Is Null) z
				Where y.DocID=z.DocID and y.ProductID=z.ProductID
			Insert [256DRO].[sal].[OrdersProcess]
				(DocID,ProductID,ExpDate,Quantity)
				Select a.DocID,ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID),
					a.ExpDate,a.Quantity
					From [ERPBosch].[Sales].[OrderProduc] a
					Left Outer Join [256DRO].[sal].[OrdersProcess] b On a.DocID=b.DocID
						and [256SRV].[erp].[ufnGetProductID](a.ProductID)=b.ProductID 
					Where b.DocID is null
			Delete From [256DRO].[sal].[OrdersProcess]
				From [256DRO].[sal].[OrdersProcess] y,
				(Select a.DocID,a.ProductID
					From [256DRO].[sal].[OrdersProcess] a
					Left Outer Join [ERPBosch].[Sales].[OrderProduc] b On a.DocID=b.DocID
						and [256SRV].[erp].[ufnGetProductID](b.ProductID)=a.ProductID
					Where b.DocID Is Null) z
				Where y.DocID=z.DocID and y.ProductID=z.ProductID
			Update [256DRO].[sal].[Orders]
				Set StdID=z.StdID,StdNote=z.StdNote,StdCauseID=z.StdCauseID,
					UpdDate=z.UpdDate,UpdUser=z.UpdUser
				From [256DRO].[sal].[Orders] y,
				(Select b.DocID,StdID=a.State,
					StdCauseID=case when a.State='A' then [256SRV].[erp].[ufnGetCauseID](a.AnnCauseID) else 0 end,
					StdNote=case when a.State='A' then a.AnnNote else '' end,
					UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
					UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end
					From [ERPBosch].[Sales].[Orders] a
					Left Outer Join [256DRO].[sal].[Orders] b On a.DocID=b.DocID
					Where b.StdID<>a.State and a.State='A') z
				Where y.DocID=z.DocID
			Update [256DRO].[sal].[Orders]
				Set StdID=z.StdID,UpdDate=z.UpdDate,UpdUser=z.UpdUser
				From [256DRO].[sal].[Orders] y,
				(Select b.DocID,StdID=a.State,
					UpdDate=a.UpdDate,
					UpdUser=a.UpdUser
					From [ERPBosch].[Sales].[Orders] a
					Left Outer Join [256DRO].[sal].[Orders] b On a.DocID=b.DocID
					Where b.StdID<>a.State and a.State<>'A') z
				Where y.DocID=z.DocID
			Update [256DRO].[sal].[Orders]
				Set ResUser=z.ResUser,ResDate=z.ResDate,
					ProUser=z.ProUser,ProDate=z.ProDate
				From [256DRO].[sal].[Orders] y,
				(Select a.DocID,a.ResUser,a.ResDate,a.ProUser,a.ProDate
					From [ERPBosch].[Sales].[Orders] a
					Left Outer Join [256DRO].[sal].[Orders] b On a.DocID=b.DocID) z
				Where y.DocID=z.DocID

			--AGENTES------------------------------------------------------------------
			Insert Into [256DRO].[snt].[Agents]
				(Name,Active,AdmDoc,ATypeID,Gln,TaxName,Cuit,IvaID,
					AddressStreet,AddressNumber,AddressFloor,AddressNote,
					CityID,PostalCode,Email,Phone,Fax,Contact,Schedule,
					Note,CreUser,CreDate)
			Select d.Name,d.Active,d.AdmDoc,
				ATypeID=case when d.AgentID=1 then 4 when d.AgentID=2 then 2 
					when d.AgentID=3 then 6 when d.AgentID=4 then 5 
					when d.AgentID=5 then 1 when d.AgentID=6 then 7 
					when d.AgentID=7 then 3 when d.AgentID=8 then 8 else 0 end,
				d.Gln,d.Name,d.Cuit,IvaID=1,AddressStreet=d.Address,
				AddressNumber='',AddressFloor='',AddressNote='',
				d.CityID,d.PostalCode,d.Email,d.Phone,d.Fax,
				Contact='',Schedule='',d.Note,d.UpdUser,d.UpdDate
			From [256DRO].[sal].[Orders] a
			Left Outer Join [256DRO].[snt].[Agents] b On a.AgentID=b.AgentID
			Left Outer Join [ERPBosch].[sales].[Orders] c On a.DocID=c.DocID
			Left Outer Join [ERPBosch].[sales].[Customers] d On c.LogAgentID=d.CustomerID
			Left Outer Join [256DRO].[snt].[Agents] z On d.GLN=z.Gln
			Where a.AgentID>0 and b.AgentID is null and z.Gln is null
			Group By d.Name,d.Address,d.CityID,d.Gln,d.Cuit,d.AgentID,
				c.LogAgentID,d.Active,d.AdmDoc,d.PostalCode,d.EMail,d.Phone,
				d.Fax,d.Note,d.UpdUser,d.UpdDate

			Update [256DRO].[sal].[Orders]
				Set AgentID=z.AgentIO
				From [256DRO].[sal].[Orders] y,
				(Select DocID=a.DocID,AgentIO=b.AgentID
					From [256DRO].[sal].[Orders] a
					Left Outer Join [ERPBosch].[sales].[Orders] c On a.DocID=c.DocID
					Left Outer Join [ERPBosch].[sales].[Customers] d On c.LogAgentID=d.CustomerID
					Left Outer Join [256DRO].[snt].[Agents] b On d.GLN=b.Gln
					Where a.AgentID=99999
				) z
				Where y.DocID=z.DocID

			Insert Into [256DRO].[sal].[AgentsCust]
				(CustomerID,AgentID,Active,OrdNum)
				Select a.CustomerID,a.AgentID,Active=1,OrdNum=99
				From [256DRO].[sal].[Orders] a
				Left Outer Join [256DRO].[snt].[Agents] c On a.AgentID=c.AgentID
				Left Outer Join [256DRO].[sal].[AgentsCust] b On a.CustomerID=b.CustomerID
					and a.AgentID=b.AgentID
				Where b.AgentID is null and c.AgentID is not null
				Group By a.CustomerID,a.AgentID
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

