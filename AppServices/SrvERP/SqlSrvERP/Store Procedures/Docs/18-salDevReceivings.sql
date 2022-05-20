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
			Insert Into [256DRO].[sal].[WorkOrdersDev]
				(CustomerID,AgentID,CreUser,CreDate)
				Select a.CustomerID,AgentID=isnull(y.LogAgentID,99999),a.UpdUser,
					CreDate=case when w.UpdDate<a.UpdDate then w.UpdDate else a.UpdDate end
					From [ERPBosch].[Sales].[Devolutions] a
					Left Outer Join [ERPBosch].[Sales].[DevOrders] b On a.OrdID=b.DocID
					Left Outer Join [256SRV].[sal].[vLogAgentDV] y On a.DocID=y.DocID
					Left Outer Join [256DRO].[sal].[DevReceivings] z On a.DocID=z.DocID
					Left Outer Join (Select a.DocID,a.UpdDate,row_number()
						over (partition by DocID Order By a.DocID,a.UpdDate) as rn
						From [ERPBosch].[Products].[StockItems] a Where a.Doc='DV') as w 
							On a.DocID=w.DocID
					Group By a.CustomerID,isnull(y.LogAgentID,99999),a.UpdUser,
						case when w.UpdDate<a.UpdDate then w.UpdDate else a.UpdDate end
			Set Identity_Insert [256DRO].[sal].[DevReceivings] On
			Insert Into [256DRO].[sal].[DevReceivings]
				(DocID,StockID,DocDate,EventTypeID,CreUser,CreDate,WorkID)
				Select a.DocID,a.StockID,a.UpdDate,[256SRV].[erp].[ufnGetEventTypeID](a.EventID),
					a.UpdUser,CreDate=case when w.UpdDate<a.UpdDate then w.UpdDate else a.UpdDate end,
					x.WorkID
					From [ERPBosch].[Sales].[Devolutions] a
					Left Outer Join [ERPBosch].[Sales].[DevOrders] b On a.OrdID=b.DocID
					Left Outer Join [256SRV].[sal].[vLogAgentDV] y On a.DocID=y.DocID
					Left Outer Join [256DRO].[sal].[DevReceivings] z On a.DocID=z.DocID
					Left Outer Join (Select a.DocID,a.UpdDate,row_number()
						over (partition by DocID Order By a.DocID,a.UpdDate) as rn
						From [ERPBosch].[Products].[StockItems] a Where a.Doc='DV') as w 
							On a.DocID=w.DocID
					Left Outer Join [256DRO].[sal].[WorkOrdersDev] x On 
						x.CustomerID=a.CustomerID and
						x.AgentID=isnull(y.LogAgentID,99999) 
						and	x.CreDate=case when w.UpdDate<a.UpdDate then w.UpdDate else a.UpdDate end 
						and x.CreUser=a.UpdUser
					Where z.DocID Is Null and (w.rn=1 or w.rn is null)
			Set Identity_Insert [256DRO].[sal].[DevReceivings] Off
			Insert Into [256DRO].[sal].[DevReceivingsDetail]
				(DocID,OrdID,PackID,ProductID,BatchID,SerialID,Quantity,SNTInf,AlertMsg,Note)
				Select a.DocID,x.OrdID,PackID=0,ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID),
					a.BatchID,a.ItemID,Quantity=a.QtySeg+a.QtyMan+a.QtyVal+a.QtyPsc+a.QtyDev+a.QtyCli,
					b.Anmat,'',''
					From [ERPBosch].[Sales].[DevolutionDetails] a
					Left Outer Join [ERPBosch].[Products].[ProdItems] b On a.ItemID=b.ItemID
					Left Outer Join [256DRO].[sal].[DevReceivingsDetail] z On a.DocID=z.DocID
						and [256SRV].[erp].[ufnGetProductID](a.ProductID)=z.ProductID 
						and a.BatchID=z.BatchID and a.ItemID=z.SerialID
					Left Outer Join [ERPBosch].[Sales].[Devolutions] x On a.DocID=x.DocID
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

			--AGENTES--------------------------------------------------------------------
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
			From [256DRO].[sal].[WorkOrdersDev] a
			Left Outer Join [256DRO].[snt].[Agents] b On a.AgentID=b.AgentID
			Left Outer Join [256DRO].[sal].[DevReceivings] w On a.WorkID=w.WorkID
			Left Outer Join [ERPBosch].[sales].[Devolutions] c On w.DocID=c.DocID
			Left Outer Join [ERPBosch].[sales].[Customers] d On c.LogAgentID=d.CustomerID
			Left Outer Join [256DRO].[snt].[Agents] z On d.GLN=z.Gln
			Where b.AgentID is null and z.Gln is null
			Group By d.Name,d.Address,d.CityID,d.Gln,d.Cuit,d.AgentID,
				c.LogAgentID,d.Active,d.AdmDoc,d.PostalCode,d.EMail,d.Phone,
				d.Fax,d.Note,d.UpdUser,d.UpdDate

			Update [256DRO].[sal].[WorkOrdersDev]
				Set AgentID=z.AgentIO
				From [256DRO].[sal].[WorkOrdersDev] y,
				(Select WorkID=a.WorkID,AgentIO=b.AgentID
					From [256DRO].[sal].[WorkOrdersDev] a
					Left Outer Join [256DRO].[sal].[DevReceivings] w On a.WorkID=w.WorkID
					Left Outer Join [ERPBosch].[sales].[Devolutions] c On w.DocID=c.DocID
					Left Outer Join [ERPBosch].[sales].[Customers] d On c.LogAgentID=d.CustomerID
					Left Outer Join [256DRO].[snt].[Agents] b On d.GLN=b.Gln
					Where a.AgentID=99999
				) z
				Where y.WorkID=z.WorkID

			Insert Into [256DRO].[sal].[AgentsCust]
				(CustomerID,AgentID,Active,OrdNum)
				Select a.CustomerID,a.AgentID,Active=1,OrdNum=99
				From [256DRO].[sal].[WorkOrdersDev] a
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

