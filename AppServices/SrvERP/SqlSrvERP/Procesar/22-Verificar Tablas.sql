Select b.name,a.AgentID,a.AgentName,a.EntityName,count(a.packid)
From log.Packages a
Left Outer Join snt.Agents b on a.AgentID=b.AgentID
where a.ShipTypeID=1
group by b.name,a.AgentID,a.AgentName,a.EntityName
order by a.EntityName
GO


Select * From log.Carriers
Select * From log.CarrierZones
Select * From log.DeliveryPerson
Select * From log.CarrierCoverage
Select * From log.CarrierDelivery
Select * From log.DeliveryNotes
Select * From log.Packages
Select * From log.PackagesBoxes
Select * From log.PackagesDetail
Select * From log.Shipments
Select * From log.ShipmentsBoxes
Select * From log.ShipmentsReEnt
Select * From log.ReEntries
Select * From log.ReEntriesReEnt
Select * From log.ReEntriesBoxes
GO
