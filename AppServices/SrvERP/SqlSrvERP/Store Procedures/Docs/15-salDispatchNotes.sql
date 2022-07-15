Use [256SRV]
GO

Create Or Alter Procedure [sal].[uspUpdFromErpDispatchNotes]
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
			Update [256DRO].[sal].[DispatchNotes]
				Set AgentID=z.AgentID
				From [256DRO].[sal].[DispatchNotes] y,
				(Select a.DocID,AgentID=isnull(y.LogAgentID,0)
					From [256DRO].[sal].[DispatchNotes] a
					Left Outer Join [ERPBosch].[Sales].[Remits] b On a.docpto=b.sucno and a.DocNum=b.docno
					Left Outer Join [256SRV].[sal].[vLogAgentRV] y On b.DocID=y.DocID
					Where b.DocID is not null
				Union	
				Select a.DocID,AgentID=isnull(x.AgentID,isnull(y.AgentID,0))
					From [256DRO].[sal].[DispatchNotes] a
					Left Outer Join [ERPBosch].[Sales].[Remits] b On a.docpto=b.sucno and a.DocNum=b.docno
					Left Outer Join [256SRV].[sal].[GLN] w On b.LogAgentID=w.ERPLogAgentID
					Left Outer Join [ERPBosch].[Sales].[Customers] c On 
						isnull(w.LogAgentID,b.LogAgentID)=c.CustomerID
					Left Outer Join [ERPBosch].[Sales].[Customers] d On c.CustomerID=d.CustomerID
					Left Outer Join [256DRO].[snt].[Agents] x On 
						x.Cuit=case when c.gln='' then d.cuit else c.cuit end
						and x.Gln=case when c.gln='' then d.gln else c.gln end
					Left Outer Join [256DRO].[snt].[Agents] y On c.cuit=y.cuit and y.gln=''
					Where b.DocID is null) z
				Where y.DocID=z.DocID and y.AgentID<>z.AgentID


			Insert Into [256DRO].[sal].[DispatchNotes]
				(DocDate,InvTypeID,FacTypeID,FacItemID,DocTypeID,DocPto,DocNum,Trans,
					CustomerID,CustInvID,CustPayID,PayTypeID,PayMethID,WorkID,StockID,
					EventTypeID,AgentID,Cai,CaiExp,
					Note,Copies,SignDispatchNotes,CreUser,CreDate,FromERP)
				Select Distinct a.DocDate,b.InvTypeID,b.FacTypeID,FacItemID=1,
					DocTypeID=case when a.InvType=255 then 99 else a.DocType end,
					DocPto=a.SucNo,DocNum=a.DocNo,a.Trans,a.CustomerID,
					a.CustInvID,a.CustPayID,a.PayTypeID,PayMethID=1,WorkID=a.JobID,a.StockID,
					EventTypeID=1,AgentID=isnull(y.LogAgentID,99999),
					a.Cai,a.CaiExp,a.Note,Copies=a.RemCop,
					SignDispatchNotes=0,CreUser=a.UpdUser,
					CreDate=case when w.UpdDate is null or w.UpdDate<a.DocDate 
						then a.DocDate else w.UpdDate end,FromERP=1
					From [ERPBosch].[Sales].[Remits] a
					Left Outer Join [256DRO].[sal].[vCustomersBase] b On a.CustomerID=b.Customerid
					Left Outer Join [256SRV].[sal].[vLogAgentRV] y On a.DocID=y.DocID
					Left Outer Join [256DRO].[sal].[DispatchNotes] z On a.SucNo=z.DocPto
						and a.DocNo=z.DocNum
					Left Outer Join (Select a.DocID,a.UpdDate,row_number()
						over (partition by DocID Order By a.DocID,a.UpdDate Desc) as rn
						From [ERPBosch].[Products].[StockItems] a Where a.Doc='RV') as w 
							On a.DocID=w.DocID
					Where z.DocID is null
						and (w.rn=1 or w.rn is null)

			Update [256DRO].[sal].[DispatchNotes]
				Set CreDate=z.CreDate
				From [256DRO].[sal].[DispatchNotes] y,
				(Select Distinct a.DocID,
					CreDate=case when w.UpdDate is null or w.UpdDate<b.DocDate 
						then b.DocDate else w.UpdDate end
				From [256DRO].[sal].[DispatchNotes] a
				Left Outer Join [ERPBosch].[Sales].[Remits] b On a.DocPto=b.SucNo
					and a.DocNum=b.DocNo
				Left Outer Join (Select a.DocID,a.UpdDate,row_number()
					over (partition by DocID Order By a.DocID,a.UpdDate Desc) as rn
					From [ERPBosch].[Products].[StockItems] a Where a.Doc='RV') as w 
					On b.DocID=w.DocID
				Where a.FromERP=0 
					and a.CreDate<case when w.UpdDate is null or w.UpdDate<b.DocDate 
						then b.DocDate else w.UpdDate end) z
				Where y.DocID=z.DocID

			Insert Into [256DRO].[sal].[DispatchNotesDetail]
				(DocID,OrdID,DesID,PackID,ProductID,BatchID,SerialID,WarehID,
					Quantity,UnitPrice,Disc1,Disc2,AverageCost,UnitPCost,SNTInf)
				Select y.DocID,a.OrdID,DesID=0,PackID=0,
					ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID),
					a.BatchID,SerialID=a.ItemID,@WStoManID,
					a.Quantity,a.UnitPrice,a.Disc1,a.Disc2,AverageCost=0,UnitPCost=0,
					SNTInf=isnull(case when c.Anmat is not null then c.Anmat
						else d.SNTInf end,0)
					From [ERPBosch].[Sales].[RemitDetails] a
					Left Outer Join [ERPBosch].[Products].[vStockItems] c On c.Doc='RV'
						and a.DocID=c.DocID and a.ItemID=c.ItemID
					Left Outer Join [256DRO].[pro].[Products] d On a.ProductID=d.ProductID
					Left Outer Join [ERPBosch].[Products].[ProdItems] e On a.ItemID=e.ItemID
					Left Outer Join [ERPBosch].[Sales].[Remits] x On a.DocID=x.DocID
					Left Outer Join [256DRO].[sal].[DispatchNotes] y On x.SucNo=y.DocPto
						and x.DocNo=y.DocNum
					Left Outer Join [256DRO].[sal].[DispatchNotesDetail] z On y.DocID=z.DocID
						and [256SRV].[erp].[ufnGetProductID](a.ProductID)=z.ProductID 
						and a.BatchID=z.BatchID
						and a.ItemID=z.SerialID and a.UnitPrice=z.UnitPrice
						and a.Disc1=z.Disc1 and a.Disc2=z.Disc2
					Where z.DocID Is null and e.ItemID is not null
			Update [256DRO].[sal].[DispatchNotes]
				Set StdID=z.StdID,StdNote=z.StdNote,StdCauseID=z.StdCauseID,
					UpdDate=z.UpdDate,UpdUser=z.UpdUser
				From [256DRO].[sal].[DispatchNotes] y,
				(Select b.DocID,StdID=a.State,
					StdCauseID=case when a.State='A' then [256SRV].[erp].[ufnGetCauseID](a.AnnCauseID) else 0 end,
					StdNote=case when a.State='A' then a.AnnNote else '' end,
					UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
					UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end
					From [ERPBosch].[Sales].[Remits] a
					Left Outer Join [256DRO].[sal].[DispatchNotes] b On a.SucNo=b.DocPto
						and a.DocNo=b.DocNum
					Where b.StdID<>a.State and a.State='A') z
				Where y.DocID=z.DocID

			Update [256DRO].[sto].[ProductStock]
				Set QtySOrd=z.QtySOrd
				From [256DRO].[sto].[ProductStock] y,
				(Select a.StockID,b.ProductID,QtySOrd=sum(b.QtyOrd-b.QtyInv)
					From [256DRO].[sal].[Orders] a
					Left Outer Join [256DRO].[sal].[OrdersDetail] b On a.DocID=b.DocID
					Group By a.StockID,b.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
					and y.QtySOrd<>z.QtySOrd

			Update [256DRO].sal.DispatchNotes 
				Set WorkID=z.JobID
				From [256DRO].sal.DispatchNotes y
				Left Outer Join ERPBosch.Sales.Remits z On y.DocPto=z.SucNo and y.DocNum=z.DocNo
				Where y.WorkID<>z.JobID

			--AGENTES--------------------------------------------------------------------------------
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
				From [256DRO].[sal].[DispatchNotes] a
				Left Outer Join [256DRO].[snt].[Agents] b On a.AgentID=b.AgentID
				Left Outer Join [ERPBosch].[sales].[Remits] c On a.DocPto=c.SucNo and a.DocNum=c.DocNo
				Left Outer Join [ERPBosch].[sales].[Customers] d On c.LogAgentID=d.CustomerID
				Left Outer Join [256DRO].[snt].[Agents] z On d.GLN=z.Gln
				Where a.AgentID>0 and b.AgentID is null and z.Gln is null
				Group By d.Name,d.Address,d.CityID,d.Gln,d.Cuit,d.AgentID,
					c.LogAgentID,d.Active,d.AdmDoc,d.PostalCode,d.EMail,d.Phone,
					d.Fax,d.Note,d.UpdUser,d.UpdDate

			Update [256DRO].[sal].[DispatchNotes]
				Set AgentID=z.AgentIO
				From [256DRO].[sal].[DispatchNotes] y,
				(Select DocID=a.DocID,AgentIO=b.AgentID
					From [256DRO].[sal].[DispatchNotes] a
					Left Outer Join [ERPBosch].[sales].[Remits] c On a.DocPto=c.SucNo and a.DocNum=c.DocNo
					Left Outer Join [ERPBosch].[sales].[Customers] d On c.LogAgentID=d.CustomerID
					Left Outer Join [256DRO].[snt].[Agents] b On d.GLN=b.Gln
					Where a.AgentID=99999
				) z
				Where y.DocID=z.DocID

			Insert Into [256DRO].[sal].[AgentsCust]
				(CustomerID,AgentID,Active,OrdNum)
				Select a.CustomerID,a.AgentID,Active=1,OrdNum=99
				From [256DRO].[sal].[DispatchNotes] a
				Left Outer Join [256DRO].[sal].[AgentsCust] b On a.CustomerID=b.CustomerID
					and a.AgentID=b.AgentID
				Left Outer Join [256DRO].[snt].[Agents] c On a.AgentID=c.AgentID
				Where a.AgentID>0 and b.AgentID is null and c.AgentID is not null
				Group By a.CustomerID,a.AgentID

			Update [256DRO].[sal].[DispatchNotes] 
				Set FacItemID=2 Where DocID=71104

			Set Identity_Insert [256DRO].[sal].[WorkOrders] On
			Insert Into [256DRO].[sal].[WorkOrders]
				(WorkID,InvTypeID,FacTypeID,FacItemID,
					CustomerID,AgentID,CarrierID,
					PrepType,ColdType,Priority,
					PackID,ShipID,ShipDate,
					PrnNum,PrnUser,PrnDate,PreUser,PreDate,
					UpdUser,UpdDate,CreUser,CreDate)
				Select a.WorkID,a.InvTypeID,a.FacTypeID,a.FacItemID,
					a.CustomerID,a.AgentID,CarrierID=b.SCarrierID,
					b.PreType,b.ColType,b.Priority,
					b.SPackID,b.ShipID,c.UpdDate,
					b.PrnID,b.PrnUser,b.PrnDate,b.PreUser,b.PreDate,
					b.UpdUser,b.UpdDate,b.ProUser,b.ProDate
					From [256DRO].[sal].[DispatchNotes] a
					Left Outer Join [ERPBosch].[Sales].[JobOrders] b On a.WorkID=b.JobID
					Left Outer Join [ERPBosch].[Logistics].[Shipments] c On b.ShipID=c.ShipID
					Left Outer Join [256DRO].[sal].[WorkOrders] z On a.WorkID=z.WorkID
					Where a.WorkID>0 and z.WorkID is null and b.JobID is not null
					Group By a.WorkID,a.InvTypeID,a.FacTypeID,a.FacItemID,
						a.CustomerID,a.AgentID,b.SCarrierID,
						b.PreType,b.ColType,b.Priority,
						b.SPackID,b.ShipID,c.UpdDate,
						b.PrnID,b.PrnUser,b.PrnDate,b.PreUser,b.PreDate,
						b.UpdUser,b.UpdDate,b.ProUser,b.ProDate
			Set Identity_Insert [256DRO].[sal].[WorkOrders] Off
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

