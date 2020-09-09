Use [256SRV]
GO

delete from [256DRO].gen.Documents where doc='FCC0000100129712'
go

Exec [sto].[uspUpdFromErpInventories] 'MC'

Exec [pur].[uspUpdFromErpReceivings] 'MC'

Exec [pro].[uspUpdFromErpProdSerials] 'MC'

Exec [pur].[uspUpdFromErpPurDevOrders] 'MC'

Exec [pur].[uspUpdFromErpPurDevolutions] 'MC'

Exec [sto].[uspUpdFromErpStoAdjustmentsNeg] 'MC'

Exec [sto].[uspUpdFromErpStoAdjustmentsPos] 'MC'

Exec [sto].[uspUpdFromErpStoDesOrders] 'MC'

Exec [sto].[uspUpdFromErpStoDestructions] 'MC'

Exec [sto].[uspUpdFromErpStoTransfers] 'MC'

Exec [sto].[uspUpdFromErpStoLosses] 'MC'

Exec [sal].[uspUpdFromErpDevOrders] 'MC'

Exec [sal].[uspUpdFromErpOrders] 'MC'

Exec [sal].[uspUpdFromErpDispatchNotes] 'MC'

--VERIFICAR-2

--Exec [sal].[uspUpdFromErpInvoices] 'MC'

--Exec [sal].[uspUpdFromErpDispatchInvoices] 'MC'
GO


