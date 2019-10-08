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
ALTER TABLE [pur].[FacTypesEnt] SET (SYSTEM_VERSIONING = OFF)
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
ALTER TABLE [sal].[FacTypesEnt] SET (SYSTEM_VERSIONING = OFF)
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
DELETE FROM [his].[purFacTypesEnt] 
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
DELETE FROM [his].[salFacTypesEnt] 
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
ALTER TABLE [pur].[FacTypesEnt] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purFacTypesEnt))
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
ALTER TABLE [sal].[FacTypesEnt] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salFacTypesEnt))
ALTER TABLE [sal].[Invoices] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salInvoices))
ALTER TABLE [sal].[InvDesDetail] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salInvDesDetail))
ALTER TABLE [sal].[Payments] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salPayments))
ALTER TABLE [sal].[Customers] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salCustomers))
GO

