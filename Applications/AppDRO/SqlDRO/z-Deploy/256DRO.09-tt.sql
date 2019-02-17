ALTER TABLE [dbo].[PermissionGroups] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [dbo].[Permissions] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [dbo].[Users] SET (SYSTEM_VERSIONING = OFF)
GO

DELETE FROM [his].[dboPermissionGroups] 
DELETE FROM [his].[dboPermissions] 
DELETE FROM [his].[dboUsers] 
GO

ALTER TABLE [dbo].[PermissionGroups] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.dboPermissionGroups))
ALTER TABLE [dbo].[Permissions] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.dboPermissions))
ALTER TABLE [dbo].[Users] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.dboUsers))
GO

ALTER TABLE [acc].[Entries] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [acc].[EntriesDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [acc].[ParIngBrutos] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [acc].[PercepcionesIBCust] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [acc].[RetencionesIBSupp] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [acc].[TaxBook] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [acc].[TaxesBank] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [acc].[TaxesCust] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [acc].[TaxesSupp] SET (SYSTEM_VERSIONING = OFF)
GO

ALTER TABLE [fin].[BankBook] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [fin].[BankStatements] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [fin].[BankTransfers] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [fin].[CashBook] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [fin].[CheckPBook] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [fin].[ChecksBook] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [fin].[CheckTBook] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [fin].[Deposits] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [fin].[PaymentsVarE] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [fin].[PaymentsVarEDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [fin].[PaymentsVarI] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [fin].[PaymentsVarIDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [fin].[TransfBook] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [fin].[TransPBook] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [fin].[TransTBook] SET (SYSTEM_VERSIONING = OFF)
GO

ALTER TABLE [gen].[Cities] SET (SYSTEM_VERSIONING = OFF)
GO

ALTER TABLE [pur].[Accounts] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[AccRel] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[AdjustmentsAcc] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[AdmDocSupp] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[FacTypes] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[FacTypeSupp] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[Invoices] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[InvDesDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[Payments] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[Suppliers] SET (SYSTEM_VERSIONING = OFF)
GO

ALTER TABLE [qms].[Complaints] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [qms].[Detours] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [qms].[Tickets] SET (SYSTEM_VERSIONING = OFF)
GO

ALTER TABLE [sal].[Accounts] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[AccRel] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[AdjustmentsAcc] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[AdmDocCust] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[FacTypes] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[FacTypeCust] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[Invoices] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[InvDesDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[Payments] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[Customers] SET (SYSTEM_VERSIONING = OFF)
GO

DELETE FROM [his].[accEntries] 
DELETE FROM [his].[accEntriesDetail] 
DELETE FROM [his].[accParIngBrutos] 
DELETE FROM [his].[accPercepcionesIBCust] 
DELETE FROM [his].[accRetencionesIBSupp] 
DELETE FROM [his].[accTaxBook] 
DELETE FROM [his].[accTaxesBank] 
DELETE FROM [his].[accTaxesCust] 
DELETE FROM [his].[accTaxesSupp] 
GO

DELETE FROM [his].[finBankBook] 
DELETE FROM [his].[finBankStatements] 
DELETE FROM [his].[finBankTransfers] 
DELETE FROM [his].[finCashBook] 
DELETE FROM [his].[finCheckPBook] 
DELETE FROM [his].[finChecksBook] 
DELETE FROM [his].[finCheckTBook] 
DELETE FROM [his].[finDeposits] 
DELETE FROM [his].[finPaymentsVarE] 
DELETE FROM [his].[finPaymentsVarEDetail] 
DELETE FROM [his].[finPaymentsVarI] 
DELETE FROM [his].[finPaymentsVarIDetail] 
DELETE FROM [his].[finTransfBook] 
DELETE FROM [his].[finTransPBook] 
DELETE FROM [his].[finTransTBook] 
GO

DELETE FROM [his].[genCities] 
GO

DELETE FROM [his].[purAccounts] 
DELETE FROM [his].[purAccRel] 
DELETE FROM [his].[purAdjustmentsAcc] 
DELETE FROM [his].[purAdmDocSupp] 
DELETE FROM [his].[purFacTypes] 
DELETE FROM [his].[purFacTypeSupp] 
DELETE FROM [his].[purInvoices] 
DELETE FROM [his].[purInvDesDetail] 
DELETE FROM [his].[purPayments] 
DELETE FROM [his].[purSuppliers] 
GO

DELETE FROM [his].[qmsComplaints] 
DELETE FROM [his].[qmsDetours] 
DELETE FROM [his].[qmsTickets] 
GO

DELETE FROM [his].[salAccounts] 
DELETE FROM [his].[salAccRel] 
DELETE FROM [his].[salAdjustmentsAcc] 
DELETE FROM [his].[salAdmDocCust] 
DELETE FROM [his].[salFacTypes] 
DELETE FROM [his].[salFacTypeCust] 
DELETE FROM [his].[salInvoices] 
DELETE FROM [his].[salInvDesDetail] 
DELETE FROM [his].[salPayments] 
DELETE FROM [his].[salCustomers] 
GO

ALTER TABLE [acc].[Entries] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accEntries))
ALTER TABLE [acc].[EntriesDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accEntriesDetail))
ALTER TABLE [acc].[ParIngBrutos] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accParIngBrutos))
ALTER TABLE [acc].[PercepcionesIBCust] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accPercepcionesIBCust))
ALTER TABLE [acc].[RetencionesIBSupp] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accRetencionesIBSupp))
ALTER TABLE [acc].[TaxBook] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accTaxBook))
ALTER TABLE [acc].[TaxesBank] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accTaxesBank))
ALTER TABLE [acc].[TaxesCust] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accTaxesCust))
ALTER TABLE [acc].[TaxesSupp] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accTaxesSupp))
GO

ALTER TABLE [fin].[BankBook] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finBankBook))
ALTER TABLE [fin].[BankStatements] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finBankStatements))
ALTER TABLE [fin].[BankTransfers] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finBankTransfers))
ALTER TABLE [fin].[CashBook] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finCashBook))
ALTER TABLE [fin].[CheckPBook] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finCheckPBook))
ALTER TABLE [fin].[ChecksBook] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finChecksBook))
ALTER TABLE [fin].[CheckTBook] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finCheckTBook))
ALTER TABLE [fin].[Deposits] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finDeposits))
ALTER TABLE [fin].[PaymentsVarE] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finPaymentsVarE))
ALTER TABLE [fin].[PaymentsVarEDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finPaymentsVarEDetail))
ALTER TABLE [fin].[PaymentsVarI] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finPaymentsVarI))
ALTER TABLE [fin].[PaymentsVarIDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finPaymentsVarIDetail))
ALTER TABLE [fin].[TransfBook] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finTransfBook))
ALTER TABLE [fin].[TransPBook] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finTransPBook))
ALTER TABLE [fin].[TransTBook] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finTransTBook))
GO

ALTER TABLE [gen].[Cities] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.genCities))
GO

ALTER TABLE [pur].[Accounts] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purAccounts))
ALTER TABLE [pur].[AccRel] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purAccRel))
ALTER TABLE [pur].[AdjustmentsAcc] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purAdjustmentsAcc))
ALTER TABLE [pur].[AdmDocSupp] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purAdmDocSupp))
ALTER TABLE [pur].[FacTypes] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purFacTypes))
ALTER TABLE [pur].[FacTypeSupp] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purFacTypeSupp))
ALTER TABLE [pur].[Invoices] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purInvoices))
ALTER TABLE [pur].[InvDesDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purInvDesDetail))
ALTER TABLE [pur].[Payments] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purPayments))
ALTER TABLE [pur].[Suppliers] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purSuppliers))
GO

ALTER TABLE [qms].[Complaints] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.qmsComplaints))
ALTER TABLE [qms].[Detours] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.qmsDetours))
ALTER TABLE [qms].[Tickets] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.qmsTickets))
GO

ALTER TABLE [sal].[Accounts] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salAccounts))
ALTER TABLE [sal].[AccRel] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salAccRel))
ALTER TABLE [sal].[AdjustmentsAcc] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salAdjustmentsAcc))
ALTER TABLE [sal].[AdmDocCust] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salAdmDocCust))
ALTER TABLE [sal].[FacTypes] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salFacTypes))
ALTER TABLE [sal].[FacTypeCust] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salFacTypeCust))
ALTER TABLE [sal].[Invoices] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salInvoices))
ALTER TABLE [sal].[InvDesDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salInvDesDetail))
ALTER TABLE [sal].[Payments] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salPayments))
ALTER TABLE [sal].[Customers] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salCustomers))
GO

ALTER TABLE [log].[Carriers] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [log].[DeliveryNotes] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [log].[DeliveryNotesDocs] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [log].[DestinationsExc] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [log].[DestinationsLis] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [log].[Schedules] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [log].[SchedulesDetail] SET (SYSTEM_VERSIONING = OFF)
GO

ALTER TABLE [pro].[Batchs] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pro].[ProdPacks] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pro].[ProdPackSerials] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pro].[ProdSerials] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pro].[Products] SET (SYSTEM_VERSIONING = OFF)
GO

ALTER TABLE [pur].[Devolutions] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[DevolutionsDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[DevOrders] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[DevOrdersCancel] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[DevOrdersDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[DispatchNotes] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[DispatchNotesDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[InvoicesDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[LaboratoriesSupp] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[LogAgentSupp] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[Orders] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[OrdersCancel] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[OrdersDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[PriceList] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[PriceListCols] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[PriceListColumns] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[PricesList] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[PricesListProducts] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[QuoteRequests] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[QuoteRequestsDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[Receivings] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [pur].[ReceivingsDetail] SET (SYSTEM_VERSIONING = OFF)
GO

ALTER TABLE [sal].[BudGets] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[BudGetsDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[BusinessAgentCust] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[Devolutions] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[DevolutionsDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[DevOrders] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[DevOrdersCancel] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[DevOrdersDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[DevReceivings] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[DevReceivingsDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[DevRejected] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[DevRejectedDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[DispatchNotes] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[DispatchNotesDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[InvoicesDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[LogAgentCust] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[Orders] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[OrdersDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[PriceList] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[SegOrders] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[SegordersDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[Tenders] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sal].[TendersDetail] SET (SYSTEM_VERSIONING = OFF)
GO

ALTER TABLE [snt].[TransacInf] SET (SYSTEM_VERSIONING = OFF)
GO

ALTER TABLE [sto].[AdjustmentsNeg] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sto].[AdjustmentsNegCancel] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sto].[AdjustmentsNegDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sto].[AdjustmentsPos] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sto].[AdjustmentsPosDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sto].[DesOrders] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sto].[DesOrdersDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sto].[Destructions] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sto].[DestructionsDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sto].[Inventories] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sto].[InventoriesDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sto].[Losses] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sto].[LossesDetail] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sto].[Movements] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sto].[ProdExpBatchs] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sto].[ProductBatchs] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sto].[ProductStock] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sto].[SerOrders] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sto].[Transfers] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [sto].[TransfersDetail] SET (SYSTEM_VERSIONING = OFF)
GO


DELETE FROM [his].[logCarriers]
DELETE FROM [his].[logDeliveryNotes]
DELETE FROM [his].[logDeliveryNotesDocs]
DELETE FROM [his].[logDestinationsExc]
DELETE FROM [his].[logDestinationsLis]
DELETE FROM [his].[logSchedules]
DELETE FROM [his].[logSchedulesDetail]
GO

DELETE FROM [his].[proBatchs]
DELETE FROM [his].[proProdPacks]
DELETE FROM [his].[proProdPackSerials]
DELETE FROM [his].[proProdSerials]
DELETE FROM [his].[proProducts]
GO

DELETE FROM [his].[purDevolutions]
DELETE FROM [his].[purDevolutionsDetail]
DELETE FROM [his].[purDevOrders]
DELETE FROM [his].[purDevOrdersCancel]
DELETE FROM [his].[purDevOrdersDetail]
DELETE FROM [his].[purDispatchNotes]
DELETE FROM [his].[purDispatchNotesDetail]
DELETE FROM [his].[purInvoicesDetail]
DELETE FROM [his].[purLaboratoriesSupp]
DELETE FROM [his].[purLogAgentSupp]
DELETE FROM [his].[purOrders]
DELETE FROM [his].[purOrdersCancel]
DELETE FROM [his].[purOrdersDetail]
DELETE FROM [his].[purPriceList]
DELETE FROM [his].[purPriceListCols]
DELETE FROM [his].[purPriceListColumns]
DELETE FROM [his].[purPriceList]
DELETE FROM [his].[purPricesListProducts]
DELETE FROM [his].[purQuoteRequests]
DELETE FROM [his].[purQuoteRequestsDetail]
DELETE FROM [his].[purReceivings]
DELETE FROM [his].[purReceivingsDetail]
GO

DELETE FROM [his].[salBudGets]
DELETE FROM [his].[salBudGetsDetail]
DELETE FROM [his].[salBusinessAgentCust]
DELETE FROM [his].[salDevolutions]
DELETE FROM [his].[salDevolutionsDetail]
DELETE FROM [his].[salDevOrders]
DELETE FROM [his].[salDevOrdersCancel]
DELETE FROM [his].[salDevOrdersDetail]
DELETE FROM [his].[salDevReceivings]
DELETE FROM [his].[salDevReceivingsDetail]
DELETE FROM [his].[salDevRejected]
DELETE FROM [his].[salDevRejectedDetail]
DELETE FROM [his].[salDispatchNotes]
DELETE FROM [his].[salDispatchNotesDetail]
DELETE FROM [his].[salInvoicesDetail]
DELETE FROM [his].[salLogAgentCust]
DELETE FROM [his].[salOrders]
DELETE FROM [his].[salOrdersDetail]
DELETE FROM [his].[salPriceList]
DELETE FROM [his].[salSegOrders]
DELETE FROM [his].[salSegordersDetail]
DELETE FROM [his].[salTenders]
DELETE FROM [his].[salTendersDetail]
GO

DELETE FROM [his].[sntTransacInf]
GO

DELETE FROM [his].[stoAdjustmentsNeg]
DELETE FROM [his].[stoAdjustmentsNegCancel]
DELETE FROM [his].[stoAdjustmentsNegDetail]
DELETE FROM [his].[stoAdjustmentsPos]
DELETE FROM [his].[stoAdjustmentsPosDetail]
DELETE FROM [his].[stoDesOrders]
DELETE FROM [his].[stoDesOrdersDetail]
DELETE FROM [his].[stoDestructions]
DELETE FROM [his].[stoDestructionsDetail]
DELETE FROM [his].[stoInventories]
DELETE FROM [his].[stoInventoriesDetail]
DELETE FROM [his].[stoLosses]
DELETE FROM [his].[stoLossesDetail]
DELETE FROM [his].[stoMovements]
DELETE FROM [his].[stoProdExpBatchs]
DELETE FROM [his].[stoProductBatchs]
DELETE FROM [his].[stoProductStock]
DELETE FROM [his].[stoSerOrders]
DELETE FROM [his].[stoTransfers]
DELETE FROM [his].[stoTransfersDetail]
GO

ALTER TABLE [log].[Carriers] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.logCarriers))
ALTER TABLE [log].[DeliveryNotes] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.logDeliveryNotes))
ALTER TABLE [log].[DeliveryNotesDocs] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.logDeliveryNotesDocs))
ALTER TABLE [log].[DestinationsExc] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.logDestinationsExc))
ALTER TABLE [log].[DestinationsLis] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.logDestinationsLis))
ALTER TABLE [log].[Schedules] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.logSchedules))
ALTER TABLE [log].[SchedulesDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.logSchedulesDetail))
GO

ALTER TABLE [pro].[Batchs] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.proBatchs))
ALTER TABLE [pro].[ProdPacks] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.proProdPacks))
ALTER TABLE [pro].[ProdPackSerials] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.proProdPackSerials))
ALTER TABLE [pro].[ProdSerials] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.proProdSerials))
ALTER TABLE [pro].[Products] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.proProducts))
GO

ALTER TABLE [pur].[Devolutions] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purDevolutions))
ALTER TABLE [pur].[DevolutionsDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purDevolutionsDetail))
ALTER TABLE [pur].[DevOrders] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purDevOrders))
ALTER TABLE [pur].[DevOrdersCancel] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purDevOrdersCancel))
ALTER TABLE [pur].[DevOrdersDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purDevOrdersDetail))
ALTER TABLE [pur].[DispatchNotes] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purDispatchNotes))
ALTER TABLE [pur].[DispatchNotesDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purDispatchNotesDetail))
ALTER TABLE [pur].[InvoicesDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purInvoicesDetail))
ALTER TABLE [pur].[LaboratoriesSupp] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purLaboratoriesSupp))
ALTER TABLE [pur].[LogAgentSupp] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purLogAgentSupp))
ALTER TABLE [pur].[Orders] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purOrders))
ALTER TABLE [pur].[OrdersCancel] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purOrdersCancel))
ALTER TABLE [pur].[OrdersDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purOrdersDetail))
ALTER TABLE [pur].[PriceList] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purPriceList))
ALTER TABLE [pur].[PriceListCols] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purPriceListCols))
ALTER TABLE [pur].[PriceListColumns] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purPriceListColumns))
ALTER TABLE [pur].[PricesList] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purPricesList))
ALTER TABLE [pur].[PricesListProducts] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purPricesListProducts))
ALTER TABLE [pur].[QuoteRequests] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purQuoteRequests))
ALTER TABLE [pur].[QuoteRequestsDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purQuoteRequestsDetail))
ALTER TABLE [pur].[Receivings] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purReceivings))
ALTER TABLE [pur].[ReceivingsDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purReceivingsDetail))
GO

ALTER TABLE [sal].[BudGets] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salBudGets))
ALTER TABLE [sal].[BudGetsDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salBudGetsDetail))
ALTER TABLE [sal].[BusinessAgentCust] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salBusinessAgentCust))
ALTER TABLE [sal].[Devolutions] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevolutions))
ALTER TABLE [sal].[DevolutionsDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevolutionsDetail))
ALTER TABLE [sal].[DevOrders] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevOrders))
ALTER TABLE [sal].[DevOrdersCancel] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevOrdersCancel))
ALTER TABLE [sal].[DevOrdersDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevOrdersDetail))
ALTER TABLE [sal].[DevReceivings] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevReceivings))
ALTER TABLE [sal].[DevReceivingsDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevReceivingsDetail))
ALTER TABLE [sal].[DevRejected] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevRejected))
ALTER TABLE [sal].[DevRejectedDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevRejectedDetail))
ALTER TABLE [sal].[DispatchNotes] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDispatchNotes))
ALTER TABLE [sal].[DispatchNotesDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDispatchNotesDetail))
ALTER TABLE [sal].[InvoicesDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salInvoicesDetail))
ALTER TABLE [sal].[LogAgentCust] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salLogAgentCust))
ALTER TABLE [sal].[Orders] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salOrders))
ALTER TABLE [sal].[OrdersDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salOrdersDetail))
ALTER TABLE [sal].[PriceList] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salPriceList))
ALTER TABLE [sal].[SegOrders] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salSegOrders))
ALTER TABLE [sal].[SegordersDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salSegOrdersDetail))
ALTER TABLE [sal].[Tenders] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salTenders))
ALTER TABLE [sal].[TendersDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salTendersDetail))
GO

ALTER TABLE [snt].[TransacInf] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.sntTransacInf))
GO

ALTER TABLE [sto].[AdjustmentsNeg] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoAdjustmentsNeg))
ALTER TABLE [sto].[AdjustmentsNegCancel] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoAdjustmentsNegCancel))
ALTER TABLE [sto].[AdjustmentsNegDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoAdjustmentsNegDetail))
ALTER TABLE [sto].[AdjustmentsPos] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoAdjustmentsPos))
ALTER TABLE [sto].[AdjustmentsPosDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoAdjustmentsPosDetail))
ALTER TABLE [sto].[DesOrders] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoDesOrders))
ALTER TABLE [sto].[DesOrdersDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoDesOrdersDetail))
ALTER TABLE [sto].[Destructions] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoDestructions))
ALTER TABLE [sto].[DestructionsDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoDestructionsDetail))
ALTER TABLE [sto].[Inventories] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoInventories))
ALTER TABLE [sto].[InventoriesDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoInventoriesDetail))
ALTER TABLE [sto].[Losses] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoLosses))
ALTER TABLE [sto].[LossesDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoLossesDetail))
ALTER TABLE [sto].[Movements] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoMovements))
ALTER TABLE [sto].[ProdExpBatchs] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoProdExpBatchs))
ALTER TABLE [sto].[ProductBatchs] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoProductBatchs))
ALTER TABLE [sto].[ProductStock] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoProductStock))
ALTER TABLE [sto].[SerOrders] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoSerOrders))
ALTER TABLE [sto].[Transfers] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoTransfers))
ALTER TABLE [sto].[TransfersDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoTransfersDetail))
GO
