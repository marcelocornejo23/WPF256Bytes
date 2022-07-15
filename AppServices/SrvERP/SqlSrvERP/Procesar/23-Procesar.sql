Update [256DRO].[log].[Carriers] Set ShipTxtHeader=1,ShipTxtSeparator=';' 
	Where CarrierID=29
GO

Exec [256SRV].[log].[uspUpdFromErpCarriers] 'MC'
Exec [256SRV].[log].[uspUpdFromErpCarrierZones] 'MC'
Exec [256SRV].[log].[uspUpdFromErpDeliveryPerson] 'MC'
Exec [256SRV].[log].[uspUpdFromErpCarrierCoverage] 'MC'
Exec [256SRV].[log].[uspUpdFromErpCarrierDelivery] 'MC'
Exec [256SRV].[log].[uspUpdFromErpPackages] 'MC'
Exec [256SRV].[log].[uspUpdFromErpShipments] 'MC'
Exec [256SRV].[log].[uspUpdFromErpReEntries] 'MC'
Exec [256SRV].[log].[uspUpdFromErpDeliveryNotes] 'MC'
GO

Update [256DRO].[log].[Packages]
	Set StdID='X'
	From [256DRO].[log].[Packages] y,
	(Select a.PackID,StdID=b.State
		From [256DRO].[log].[Packages] a
		Left Outer Join [ERPBosch].[Logistics].[ShipPackaging] b On a.PackID=b.SPackID
		Where a.StdID<>b.State and b.state<>'C') z
	Where y.PackID=z.PackID
GO

Declare @ScheduleID int=1
Delete [pla].[OrdSchedulingDetail] Where ScheduleID=@ScheduleID
Insert Into [pla].[OrdSchedulingDetail]
	(ScheduleID,OrdPrioID,Cold,CarrierZoneID,OrdNum,Active,UpdUser)
		Select @ScheduleID,e.OrdPrioID,Cold=0,CarrierZoneID=isnull(b.CarrierZoneID,0),
			OrdNum=isnull(z.OrdNum,99999),Active=isnull(z.Active,0),'MC'
		From [log].[Carriers] a
		Left Outer Join [log].[CarrierZones] b On a.CarrierID=b.CarrierID
		Left Outer Join [log].[CarrierZones] c On a.DCarrierZoneID=c.CarrierZoneID
		Left Outer Join [log].[Carriers] d On c.CarrierID=d.CarrierID
		Left Outer Join [pla].[OrdPriorities] e On e.OrdPrioID is not null
		Left Outer Join [pla].[OrdSchedulingDetail] z On z.Cold=0
			and e.OrdPrioID=z.OrdPrioID
			and b.CarrierZoneID=z.CarrierZoneID
			and z.ScheduleID=@ScheduleID
		Where a.Active=1
		Union
		Select @ScheduleID,e.OrdPrioID,Cold=1,CarrierZoneID=isnull(b.CarrierZoneID,0),
			OrdNum=isnull(z.OrdNum,99999),Active=isnull(z.Active,0),'MC'
		From [log].[Carriers] a
		Left Outer Join [log].[CarrierZones] b On a.CarrierID=b.CarrierID
		Left Outer Join [log].[CarrierZones] c On a.DCarrierZoneID=c.CarrierZoneID
		Left Outer Join [log].[Carriers] d On c.CarrierID=d.CarrierID
		Left Outer Join [pla].[OrdPriorities] e On e.OrdPrioID is not null
		Left Outer Join [pla].[OrdSchedulingDetail] z On z.Cold=1
			and z.ScheduleID=@ScheduleID
			and e.OrdPrioID=z.OrdPrioID
			and b.CarrierZoneID=z.CarrierZoneID
		Where a.Active=1
GO
Select * From [pla].[OrdSchedulingDetail]
GO

--Delete From [256DRO].[sal].[PricesListProducts]
--Insert Into [256DRO].[sal].[PricesListProducts]
--	(PListID,ProductID,Disc1,Disc2)
--	Select PListID=a.LIS,b.ProductID,Disc1=a.DE1,Disc2=a.DE2
--		From [256DBF].[dbf].[prdAlpBos] a
--		Left Outer Join [256DRO].[pro].[Products] b On b.ProductID=[256SRV].[erp].[ufnGetProductID](a.ART)
--		Where a.LIS in (1,2,3) and b.ProductID is not null
--GO

Select carrierid,name,ShipFileEmail,ShipFileEsp,ShipFilePdf,ShipFileTxt,ShipFileXls 
From [256DRO].[log].[Carriers] Where ShipFileEmail<>''
GO

Update [256DRO].[log].[Carriers] Set ShipFileEmail='marcelo.cornejo@256bytes.com.ar' Where CarrierID=29
Update [256DRO].[log].[Carriers] Set ShipFileEmail='marcelo.cornejo@256bytes.com.ar' Where CarrierID=36
GO
Update [256DRO].[log].[Carriers] Set ShipFileEmail='logistica@drogueriabosch.com.ar;EChibotta@correoargentino.com.ar;MMoresco@correoargentino.com.ar' Where CarrierID=29
Update [256DRO].[log].[Carriers] Set ShipFileEmail='gerenciacomercial@servijursrl.com.ar;carolina.garetto@drogueriabosch.com.ar;julian.rodriguez@drogueriabosch.com.ar' Where CarrierID=36
GO

