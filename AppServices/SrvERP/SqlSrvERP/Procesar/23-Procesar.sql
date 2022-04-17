IMPORTANTE AL TERMINAR GRABAR ORDSCHEDULINGDETAIL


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

--Delete From [256DRO].[sal].[PricesListProducts]
--Insert Into [256DRO].[sal].[PricesListProducts]
--	(PListID,ProductID,Disc1,Disc2)
--	Select PListID=a.LIS,b.ProductID,Disc1=a.DE1,Disc2=a.DE2
--		From [256DBF].[dbf].[prdAlpBos] a
--		Left Outer Join [256DRO].[pro].[Products] b On b.ProductID=[256SRV].[erp].[ufnGetProductID](a.ART)
--		Where a.LIS in (1,2,3) and b.ProductID is not null
--GO