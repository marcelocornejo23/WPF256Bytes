Use [256SRV]
GO

ALTER Procedure [log].[uspUpdFromErpPackages]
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
			Set Identity_Insert [256DRO].[log].[Packages] On
			Insert Into [256DRO].[log].[Packages]
				(PackID,AgentID,AgentName,CarrierID,ServiceTypeID,ShipTypeID,
					Boxes,EntityID,EntityName,Address,CityID,PostalCode,
					AddressNote,Priority,DeliveryPayment,ColdType,
					Note,StdID,ReEntry,UpdDate,UpdUser)	
				Select PackID=a.SPackID,
					AgentID=isnull(x.AgentID,isnull(y.AgentID,0)),
					AgentName=case when SUBSTRING(a.packid,1,1)='4' 
						then a.EntityName else a.LogAgentName end,
					CarrierID=[256SRV].[erp].[ufnGetCarrierID](a.CarrierID),
					ServiceTypeID=isnull(c.ServiceTypeID,0),
					ShipTypeID=case when SUBSTRING(a.packid,1,1)='1' then 1
						when SUBSTRING(a.packid,1,1)='2' then 2
						when SUBSTRING(a.packid,1,1)='3' then 3
						when SUBSTRING(a.packid,1,1)='4' then 5 else 0 end,
						Boxes=case when a.Boxes=0 then 1 else a.Boxes end,
					a.EntityID,EntityName=case when SUBSTRING(a.packid,1,1)='4' 
						then a.LogAgentName else a.EntityName end,
					Address=ShipAddress,
					CityID=ShipCityID,PostalCode=isnull(ShipPostalCode,''),AddressNote='',
					Priority=ISNULL(a.Priority,3),DeliveryPayment=ConReem,
					ColdType=case when Cold=0 then 1 else 2 end,
					Note=isnull(ShipNote,''),State=' ',ReEntry=a.ReInBox,a.UpdDate,a.UpdUser
					From [ERPBosch].[Logistics].[vShipPack] a
					Left Outer Join [256DRO].[log].[ServiceTypes] c On CONVERT(int,SUBSTRING(packid,1,1))=c.ShipTypeID
						and case when Cold=0 then 1 else 2 end=c.ColdType
						and case when Cold=1 then 1 when a.Priority<3 then 1 else 0 end=c.Urgent
					Left Outer Join [256DRO].[log].[Carriers] d On [256SRV].[erp].[ufnGetCarrierID](a.CarrierID)=d.CarrierID
					Left Outer Join [256DRO].[log].[Packages] z On a.SPackID=z.PackID
					Left Outer Join [256SRV].[sal].[GLN] w On a.LogAgentID=w.ERPLogAgentID
					Left Outer Join [ERPBosch].[Sales].[Customers] m On 
						isnull(w.LogAgentID,a.LogAgentID)=m.CustomerID
					Left Outer Join [ERPBosch].[Sales].[Customers] n On m.CustomerID=n.CustomerID
					Left Outer Join [256DRO].[snt].[Agents] x On 
						x.Cuit=case when m.gln='' then n.cuit else m.cuit end
						and x.Gln=case when m.gln='' then n.gln else m.gln end
					Left Outer Join [256DRO].[snt].[Agents] y On m.cuit=y.cuit and y.gln=''
					Where a.EntityType='C'
						and d.CarrierID is not null 
						and a.SPackID not in (13544,23886,51731,88158,9808) 
						and z.PackID is null
				UNION
				Select PackID=a.SPackID,
					AgentID=isnull(x.AgentID,isnull(y.AgentID,0)),
					AgentName=case when SUBSTRING(a.packid,1,1)='4' 
						then a.EntityName else a.LogAgentName end,
					CarrierID=[256SRV].[erp].[ufnGetCarrierID](a.CarrierID),
					ServiceTypeID=isnull(c.ServiceTypeID,0),
					ShipTypeID=case when SUBSTRING(a.packid,1,1)='1' then 1
						when SUBSTRING(a.packid,1,1)='2' then 2
						when SUBSTRING(a.packid,1,1)='3' then 3
						when SUBSTRING(a.packid,1,1)='4' then 5 else 0 end,
						Boxes=case when a.Boxes=0 then 1 else a.Boxes end,
					a.EntityID,EntityName=case when SUBSTRING(a.packid,1,1)='4' 
						then a.LogAgentName else a.EntityName end,
					Address=a.ShipAddress,
					CityID=a.ShipCityID,PostalCode=isnull(a.ShipPostalCode,''),AddressNote='',
					Priority=ISNULL(a.Priority,3),DeliveryPayment=ConReem,
					ColdType=case when Cold=0 then 1 else 2 end,
					Note=isnull(ShipNote,''),State=' ',ReEntry=a.ReInBox,a.UpdDate,a.UpdUser
					From [ERPBosch].[Logistics].[vShipPack] a
					Left Outer Join [256DRO].[log].[ServiceTypes] c On CONVERT(int,SUBSTRING(packid,1,1))=c.ShipTypeID
						and case when Cold=0 then 1 else 2 end=c.ColdType
						and case when Cold=1 then 1 when a.Priority<3 then 1 else 0 end=c.Urgent
					Left Outer Join [256DRO].[log].[Carriers] d On [256SRV].[erp].[ufnGetCarrierID](a.CarrierID)=d.CarrierID
					Left Outer Join [256DRO].[log].[Packages] z On a.SPackID=z.PackID
					Left Outer Join [256SRV].[pur].[GLN] w On a.LogAgentID=w.ERPLogAgentID
					Left Outer Join [ERPBosch].[Purchasing].[Suppliers] m On 
						isnull(w.LogAgentID,a.LogAgentID)=m.SupplierID
					Left Outer Join [ERPBosch].[Purchasing].[Suppliers] n On m.SupplierID=n.SupplierID
					Left Outer Join [256DRO].[snt].[Agents] x On 
						x.Cuit=case when m.gln='' then n.cuit else m.cuit end
						and x.Gln=case when m.gln='' then n.gln else m.gln end
					Left Outer Join [256DRO].[snt].[Agents] y On m.cuit=y.cuit and y.gln=''
					Where a.EntityType='P'
						and d.CarrierID is not null 
						and a.SPackID not in (13544,23886,51731) 
						and z.PackID is null
				UNION
				Select PackID=a.SPackID,
					AgentID=0,AgentName=case when SUBSTRING(a.packid,1,1)='4' 
						then a.EntityName else a.LogAgentName end,
					CarrierID=[256SRV].[erp].[ufnGetCarrierID](a.CarrierID),
					ServiceTypeID=isnull(c.ServiceTypeID,0),
					ShipTypeID=case when SUBSTRING(a.packid,1,1)='1' then 1
						when SUBSTRING(a.packid,1,1)='2' then 2
						when SUBSTRING(a.packid,1,1)='3' then 3
						when SUBSTRING(a.packid,1,1)='4' then 5 else 0 end,
						Boxes=case when a.Boxes=0 then 1 else a.Boxes end,
					a.EntityID,EntityName=case when SUBSTRING(a.packid,1,1)='4' 
						then a.LogAgentName else a.EntityName end,
					Address=ShipAddress,
					CityID=ShipCityID,PostalCode=isnull(ShipPostalCode,''),AddressNote='',
					Priority=ISNULL(a.Priority,3),DeliveryPayment=ConReem,
					ColdType=case when Cold=0 then 1 else 2 end,
					Note=isnull(ShipNote,''),State=' ',ReEntry=a.ReInBox,a.UpdDate,a.UpdUser
					From [ERPBosch].[Logistics].[vShipPack] a
					Left Outer Join [256DRO].[log].[ServiceTypes] c On CONVERT(int,SUBSTRING(packid,1,1))=c.ShipTypeID
						and case when Cold=0 then 1 else 2 end=c.ColdType
						and case when Cold=1 then 1 when a.Priority<3 then 1 else 0 end=c.Urgent
					Left Outer Join [256DRO].[log].[Carriers] d On [256SRV].[erp].[ufnGetCarrierID](a.CarrierID)=d.CarrierID
					Left Outer Join [256DRO].[log].[Packages] z On a.SPackID=z.PackID
					Where a.EntityType Not In ('C','P')
						and d.CarrierID is not null 
						and a.SPackID not in (13544,23886,51731) 
						and z.PackID is null
			Set Identity_Insert [256DRO].[log].[Packages] Off
			Insert Into [256DRO].[log].[PackagesDetail]
				(PackID,SendID)
				Select a.SPackID,a.JobID
					From [ERPBosch].[Logistics].[ShipPackagingDet] a
					Left Outer Join [256DRO].[log].[Packages] b On a.SPackID=b.PackID
					Left Outer Join [256DRO].[log].[PackagesDetail] z On a.SPackID=z.PackID
						and a.JobID=z.SendID
					Where b.PackID is not null and z.PackID is null
						and b.ShipTypeID not in (2,3)
				Union
				Select a.SPackID,d.WorkID
					From [ERPBosch].[Logistics].[ShipPackagingDet] a
					Left Outer Join [256DRO].[log].[Packages] b On a.SPackID=b.PackID
					Left Outer Join [ERPBosch].[Purchasing].[Devolutions] c On a.JobID=c.DocID
					Left Outer Join [256DRO].[pur].[Devolutions] d On c.DocNo=d.DocID
					Left Outer Join [256DRO].[log].[PackagesDetail] z On a.SPackID=z.PackID
						and a.JobID=z.SendID
					Where b.PackID is not null and z.PackID is null
						and b.ShipTypeID=2
						and d.WorkID is not null
				Union
				Select a.SPackID,d.WorkID
					From [ERPBosch].[Logistics].[ShipPackagingDet] a
					Left Outer Join [256DRO].[log].[Packages] b On a.SPackID=b.PackID
					Left Outer Join [ERPBosch].[Products].[StockDest] c On a.JobID=c.DocID
					Left Outer Join [256DRO].[sto].[Destructions] d On c.DocNo=d.DocID
					Left Outer Join [256DRO].[log].[PackagesDetail] z On a.SPackID=z.PackID
						and a.JobID=z.SendID
					Where b.PackID is not null and z.PackID is null
						and b.ShipTypeID=3
						and d.WorkID is not null

			Update [256DRO].[log].[Packages]
				Set AgentID=z.AgentID
				From [256DRO].[log].[Packages] y,
				(Select a.PackID,c.AgentID
					From [256DRO].[log].[Packages] a
					Left Outer Join [256DRO].[log].[PackagesDetail] b On a.PackID=b.PackID
					Left Outer Join [256DRO].[sal].[DispatchNotes] c On b.SendID=c.WorkID
					Where a.ShipTypeID=1 and a.AgentID=0 
						and c.AgentID is not null
					Group By a.PackID,c.AgentID) z
				Where y.PackID=z.PackID
			Update [256DRO].[log].[Packages]
				Set AgentID=z.AgentID
				From [256DRO].[log].[Packages] y,
				(Select a.PackID,c.AgentID
					From [256DRO].[log].[Packages] a
					Left Outer Join [256DRO].[log].[PackagesDetail] b On a.PackID=b.PackID
					Left Outer Join [256DRO].[pur].[WorkOrdersDev] c On c.WorkID=b.SendID
					Where a.ShipTypeID=2 and a.AgentID=0 
						and c.AgentID is not null
					Group By a.PackID,c.AgentID) z
				Where y.PackID=z.PackID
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
