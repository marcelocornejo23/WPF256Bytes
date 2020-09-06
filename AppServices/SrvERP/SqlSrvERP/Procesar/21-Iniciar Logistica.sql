Use [256DRO]
GO

Delete From [log].[DeliveryNotes]
Delete From [log].[ReEntries]
Delete From [log].[Shipments]
Delete From [log].[Packages]
Delete From [log].[CarrierDelivery]
Delete From [log].[CarrierCoverage]
Delete From [log].[DeliveryPerson]
Delete From [log].[CarrierZones]
IF @@ROWCOUNT>0
	DBCC CHECKIDENT ('[log].[CarrierZones]', RESEED, 0)
GO
Delete From [log].[Carriers]
GO
