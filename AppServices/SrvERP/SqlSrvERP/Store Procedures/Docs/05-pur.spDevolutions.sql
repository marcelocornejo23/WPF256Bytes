Use [256SRV]
GO

Create Or Alter Procedure [pur].[uspUpdFromErpPurDevolutions]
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
			Insert Into [256DRO].[pur].[WorkOrdersDev]
				(SupplierID,AgentID,CarrierID,Priority,ColdType,
					PackID,ShipID,ShipDate,CreUser,CreDate)
				Select Distinct 
					SupplierID=[256SRV].[erp].[ufnGetSupplierID](a.SupplierID),
					AgentID=isnull(y.LogAgentID,99999),
					CarrierID=[256SRV].[erp].[ufnGetCarrierID](a.SCarrierID),
					Priority=3,
					ColdType=case when a.Cold=0 then 1 else 2 end,
					PackID=a.SPackID,ShipID=isnull(b.ShipID,0),ShipDate=b.UpdDate,
					a.UpdUser,a.UpdDate
					From [ERPBosch].[Purchasing].[Devolutions] a
					Left Outer Join [256DRO].[log].[Shipments] b On a.ShipID=b.ERPShipID
						and [256SRV].[erp].[ufnGetCarrierID](a.SCarrierID)=b.CarrierID
					Left Outer Join [256SRV].[pur].[vLogAgentDC] y On a.DocID=y.DocID
					Left Outer Join [256DRO].[pur].[Devolutions] z On a.DocNo=z.DocID
					Where z.DocID is null
			Set Identity_Insert [256DRO].[pur].[Devolutions] On
			Insert Into [256DRO].[pur].[Devolutions]
				(DocID,StockID,DocDate,EventTypeID,Note,CreUser,CreDate,WorkID)
				Select Distinct DocID=a.DocNo,a.StockID,a.DocDate,
					EventTypeID=[256SRV].[erp].[ufnGetEventTypeID](a.EventID),
					a.Note,a.UpdUser,a.UpdDate,x.WorkID
					From [ERPBosch].[Purchasing].[Devolutions] a
					Left Outer Join [256DRO].[log].[Shipments] b On a.ShipID=b.ERPShipID
						and [256SRV].[erp].[ufnGetCarrierID](a.SCarrierID)=b.CarrierID
					Left Outer Join [256SRV].[pur].[vLogAgentDC] y On a.DocID=y.DocID
					Left Outer Join [256DRO].[pur].[Devolutions] z On a.DocNo=z.DocID
					Left Outer Join [256DRO].[pur].[WorkOrdersDev] x On 
						x.SupplierID=[256SRV].[erp].[ufnGetSupplierID](a.SupplierID) and
						x.AgentID=isnull(y.LogAgentID,99999) and
						x.CarrierID=[256SRV].[erp].[ufnGetCarrierID](a.SCarrierID) and
						x.CreDate=a.UpdDate and x.CreUser=a.UpdUser
					Where z.DocID is null
			Set Identity_Insert [256DRO].[pur].[Devolutions] Off
			Insert Into [256DRO].[pur].[DevolutionsDetail]
				(DocID,ProductID,BatchID,WarehID,PackID,
					SerialID,PListID,Quantity,SNTInf,OrdID)
				Select DocID=b.DocNo,ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID),
					a.BatchID,WarehID=[256SRV].[erp].[ufnGetWarehID](a.SDepID),PackID=0,
					SerialID=a.ItemID,PListID=0,Quantity=a.QtyDev,
					SNTInf=isnull(case when c.Anmat is not null then c.Anmat
						else d.SNTInf end,0),
					OrdID=isnull(f.DocNo,0)
					From [ERPBosch].[Purchasing].[DevolutionDetails] a
					Left Outer Join [ERPBosch].[Purchasing].[Devolutions] b On a.DocID=b.DocID
					Left Outer Join [ERPBosch].[Products].[vStockItems] c On c.Doc='DC'
						and a.DocID=c.DocID and a.ProductID=c.ProductID 
						and a.BatchID=c.BatchID and a.ItemID=c.ItemID
					Left Outer Join [256DRO].[pro].[Products] d On a.ProductID=d.ProductID
					Left Outer Join [ERPBosch].[Purchasing].[DevOrdCancel] e On a.DocID=e.DocID
						and a.ProductID=e.ProductID and a.BatchID=e.BatchID
						and a.ItemID=e.ItemID
					Left Outer Join [ERPBosch].[Purchasing].[DevOrders] f On e.OrdID=f.DocID
					Left Outer Join [256DRO].[pur].[DevolutionsDetail] z On b.DocNo=z.DocID
						and [256SRV].[erp].[ufnGetProductID](a.ProductID)=z.ProductID 
						and a.BatchID=z.BatchID	and a.ItemID=z.SerialID
					Where z.DocID is null
					Group By b.DocNo,a.ProductID,a.BatchID,a.SDepID,a.ItemID,b.StockID,
						a.QtyDev,c.Anmat,d.SNTInf,b.UpdDate,f.DocNo
			Update [256DRO].[pur].[Devolutions]
				Set StdID=z.StdID,StdNote=z.StdNote,StdCauseID=z.StdCauseID,
					UpdDate=z.UpdDate,UpdUser=z.UpdUser
				From [256DRO].[pur].[Devolutions] y,
				(Select b.DocID,StdID=a.State,
					StdCauseID=case when a.State='A' then [256SRV].[erp].[ufnGetCauseID](a.AnnCauseID) else 0 end,
					StdNote=case when a.State='A' then a.AnnNote else '' end,
					UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
					UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end
					From [ERPBosch].[Purchasing].[Devolutions] a
					Left Outer Join [256DRO].[pur].[Devolutions] b On a.DocNo=b.DocID
					Where b.StdID<>a.State and a.State='A') z
				Where y.DocID=z.DocID

			--AGENTES----------------------------------------------------------------------------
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
			From [256DRO].[pur].[WorkOrdersDev] a
			Left Outer Join [256DRO].[snt].[Agents] b On a.AgentID=b.AgentID
			Left Outer Join [256DRO].[pur].[Devolutions] w On a.WorkID=w.WorkID
			Left Outer Join [ERPBosch].[purchasing].[Devolutions] c On w.DocID=c.DocNo
			Left Outer Join [ERPBosch].[Purchasing].[Suppliers] d On c.LogAgentID=d.SupplierID
			Left Outer Join [256DRO].[snt].[Agents] z On d.GLN=z.Gln
			Where b.AgentID is null and z.Gln is null
			Group By d.Name,d.Address,d.CityID,d.Gln,d.Cuit,d.AgentID,
				c.LogAgentID,d.Active,d.AdmDoc,d.PostalCode,d.EMail,d.Phone,
				d.Fax,d.Note,d.UpdUser,d.UpdDate

			Update [256DRO].[pur].[WorkOrdersDev]
				Set AgentID=z.AgentIO
				From [256DRO].[pur].[WorkOrdersDev] y,
				(Select WorkID=a.WorkID,AgentIO=b.AgentID
					From [256DRO].[pur].[WorkOrdersDev] a
					Left Outer Join [256DRO].[pur].[Devolutions] w On a.WorkID=w.WorkID
					Left Outer Join [ERPBosch].[purchasing].[Devolutions] c On w.DocID=c.DocNo
					Left Outer Join [ERPBosch].[Purchasing].[Suppliers] d On c.LogAgentID=d.SupplierID
					Left Outer Join [256DRO].[snt].[Agents] b On d.GLN=b.Gln
					Where a.AgentID=99999
				) z
				Where y.WorkID=z.WorkID

			Insert Into [256DRO].[pur].[AgentsSupp]
				(SupplierID,AgentID,Active,OrdNum)
				Select a.SupplierID,a.AgentID,Active=1,OrdNum=99
				From [256DRO].[pur].[WorkOrdersDev] a
				Left Outer Join [256DRO].[snt].[Agents] c On a.AgentID=c.AgentID
				Left Outer Join [256DRO].[pur].[AgentsSupp] b On a.SupplierID=b.SupplierID
					and a.AgentID=b.AgentID
				Where b.AgentID is null and c.AgentID is not null
				Group By a.SupplierID,a.AgentID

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
