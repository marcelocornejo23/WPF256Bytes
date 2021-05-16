Use [256SRV]
GO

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

Exec [sal].[uspUpdFromErpOrders] 'MC'

Exec [sal].[uspUpdFromErpWorkOrders] 'MC'

Exec [sal].[uspUpdFromErpDispatchNotes] 'MC'

Exec [sal].[uspUpdFromErpInvoices] 'MC'

Exec [sal].[uspUpdFromErpDispatchInvoices] 'MC'

Exec [sal].[uspUpdFromErpDevOrders] 'MC'

Exec [sal].[uspUpdFromErpDevReceivings] 'MC'

Exec [sal].[uspUpdFromErpDevolutions] 'MC'
GO



