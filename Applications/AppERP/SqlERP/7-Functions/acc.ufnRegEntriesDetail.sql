IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[acc].[ufnGetEntriesDetailFV]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [acc].[ufnGetEntriesDetailFV]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[acc].[ufnGetEntriesDetailFC]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [acc].[ufnGetEntriesDetailFC]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[acc].[ufnGetEntriesDetailRE]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [acc].[ufnGetEntriesDetailRE]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[acc].[ufnGetEntriesDetailOP]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [acc].[ufnGetEntriesDetailOP]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[acc].[ufnGetEntriesDetailPG]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [acc].[ufnGetEntriesDetailPG]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[acc].[ufnGetEntriesDetailIV]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [acc].[ufnGetEntriesDetailIV]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[acc].[ufnGetEntriesDetailDP]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [acc].[ufnGetEntriesDetailDP]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[acc].[ufnGetEntriesDetailTB]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [acc].[ufnGetEntriesDetailTB]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[acc].[ufnGetEntriesDetailTC]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [acc].[ufnGetEntriesDetailTC]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[acc].[ufnGetEntriesDetailCB]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [acc].[ufnGetEntriesDetailCB]
GO

Create or Alter Function [acc].[ufnGetEntriesDetailFV]
(
	@DateIni char(8),@DateEnd char(8)
)
Returns Table
As
Return
(
	--importe deudores
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=case when a.Doc='NC' then 0 else 1 end,
		Amount=a.Amount
	From [sal].[Invoices] a
	Left Outer Join [sal].[FacTypesEnt] b On a.FacTypeID=b.FacTypeID
		and a.FacItemID=b.FacItemID
		and a.CustomerID=b.EntityID
	Left Outer Join [sal].[FacAccounting] c On b.FacAccID=c.FacAccID
	Left Outer Join [acc].[Accounts] d On isnull(c.AccDeuID,(Select top 1 AccDeuId From dbo.Parameters))=d.AccountID
	Left Outer Join [acc].[TaxBook] e On a.DocID=e.DocID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
	Group By a.DocID,a.Doc,a.Amount,d.AccountID,d.Name

	----importe venta
	Union
	Select a.DocID,
		AccountID=c.AccountID,AccountName=c.Name,
		IsDebit=case when a.Doc='NC' then 1 else 0 end,
		Amount=a.Amount-isnull(sum(d.AmountTax),0)
	From [sal].[Invoices] a
	Left Outer Join [sal].[vCustomers] b On a.CustomerID=b.CustomerID
	Left Outer Join [acc].[Accounts] c On b.AccAcrID=c.AccountID
	Left Outer Join [acc].[TaxBook] d On a.DocID=d.DocID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.DocTypeID not in (2,3)
	Group By a.DocID,a.Doc,a.Amount,c.AccountID,c.Name

	----importe grabado nd cheques rechazados
	Union
	Select a.DocID,
		AccountID=c.AccountID,AccountName=c.Name,
		IsDebit=0,
		Amount=a.Amount-isnull(sum(d.AmountTax),0)-a.AmountNgra
	From [sal].[Invoices] a
	Left Outer Join [dbo].[Parameters] b On b.ParameterID=1
	Left Outer Join [acc].[Accounts] c On b.AccCrgID=c.AccountID
	Left Outer Join [acc].[TaxBook] d On a.DocID=d.DocID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.Doc='ND' and a.DocTypeID in (2,3)
	Group By a.DocID,a.Doc,a.Amount,a.AmountNGra,c.AccountID,c.Name
	Having a.Amount-isnull(sum(d.AmountTax),0)-a.AmountNgra>0

	----importe no grabado nd cheques rechazados
	Union
	Select a.DocID,
		AccountID=c.AccountID,AccountName=c.Name,
		IsDebit=0,
		Amount=a.AmountNgra
	From [sal].[Invoices] a
	Left Outer Join [dbo].[Parameters] b On b.ParameterID=1
	Left Outer Join [acc].[Accounts] c On case when a.DocTypeID=2 then b.AccChrID else b.AccCheID end=c.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.Doc='ND' and a.DocTypeID in (2,3)
		and a.AmountNgra>0
	Group By a.DocID,a.Doc,a.AmountNGra,c.AccountID,c.Name
	
	--impuestos
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=case when a.Doc='NC' then 1 else 0 end,
		Amount=sum(b.AmountTax)
	From [sal].[Invoices] a
	Left Outer Join [acc].[TaxBook] b On a.DocID=b.DocID
	Left Outer Join [acc].[Taxes] c On b.TaxID=c.TaxID
	Left Outer Join [acc].[Accounts] d On c.AccountID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and c.TaxID is not null
	Group By a.DocID,a.Doc,d.AccountID,d.Name
)
GO

Create Function [acc].[ufnGetEntriesDetailFC]
(
	@DateIni char(8),@DateEnd char(8)
)
Returns Table
As
Return
(
	--importe deudores
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=case when a.Doc='NC' then 1 else 0 end,
		Amount=a.Amount
	From [pur].[Invoices] a
	Left Outer Join [pur].[FacTypesEnt] b On a.FacTypeID=b.FacTypeID
		and a.FacItemID=b.FacItemID
		and a.SupplierID=b.EntityID
	Left Outer Join [pur].[FacAccounting] c On b.FacAccID=c.FacAccID
	Left Outer Join [acc].[Accounts] d On c.AccDeuID=d.AccountID
	Left Outer Join [acc].[TaxBook] e On a.DocID=e.DocID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
	Group By a.DocID,a.Doc,a.Amount,d.AccountID,d.Name

	----importe compras
	Union
	Select z.DocID,z.AccountID,z.AccountName,z.IsDebit,
		Amount=z.Amount-isnull(sum(e.AmountTax),0)
	From (Select a.DocID,a.Amount,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=case when a.Doc='NC' then 0 else 1 end
	From [pur].[Invoices] a
	Left Outer Join [pur].[FacTypesEnt] b On a.FacTypeID=b.FacTypeID
		and a.FacItemID=b.FacItemID
		and a.SupplierID=b.EntityID
	Left Outer Join [pur].[FacAccounting] c On b.FacAccID=c.FacAccID
	Left Outer Join [acc].[Accounts] d On c.AccAcrID=d.AccountID
	Group By a.DocID,a.Amount,a.Doc,a.Amount,d.AccountID,d.Name) z
	Left Outer Join [acc].[TaxBook] e On z.DocID=e.DocID
	Group By z.DocID,z.AccountID,z.AccountName,z.IsDebit,z.Amount
	
	--impuestos
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=case when a.Doc='NC' then 0 else 1 end,
		Amount=sum(b.AmountTax)
	From [pur].[Invoices] a
	Left Outer Join [acc].[TaxBook] b On a.DocID=b.DocID
	Left Outer Join [acc].[Taxes] c On b.TaxID=c.TaxID
	Left Outer Join [acc].[Accounts] d On c.AccountID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and c.TaxID is not null
	Group By a.DocID,a.Doc,d.AccountID,d.Name
)
GO

Create Function [acc].[ufnGetEntriesDetailRE]
(
	@DateIni char(8),@DateEnd char(8)
)
Returns Table
As
Return
(
	Select a.DocID,
		AccountID=b.AccDeuID,AccountName=b.AccDeuName,
		IsDebit=0,a.Amount
	From [sal].[Payments] a
	Left Outer Join [sal].[vCustomers] b On a.CustomerID=b.CustomerID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0

	--importe de ajuste
	Union
	Select a.DocID,
		AccountID=c.AccountID,AccountName=c.Name,
		IsDebit=1,Amount=a.AmountVar
	From [sal].[Payments] a
	Left Outer Join [dbo].[Parameters] b On b.ParameterID=1
	Left Outer Join [acc].[Accounts] c On b.AccVarID=c.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and a.AmountVar<>0
	
	--retenciones
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=1,Amount=sum(b.AmountTax)
	From [sal].[Payments] a
	Left Outer Join [acc].[TaxBook] b On a.DocID=b.DocID
	Left Outer Join [acc].[Taxes] c On b.TaxID=c.TaxID
	Left Outer Join [acc].[Accounts] d On c.AccountID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and c.TaxID is not null
	Group By a.DocID,d.AccountID,d.Name

	--efectivo
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=1,Amount=sum(b.Amount)
	From [sal].[Payments] a
	Left Outer Join [fin].[CashBook] b On a.DocID=b.DocID
	Left Outer Join [fin].[Cash] c On b.CashID=c.CashID
	Left Outer Join [acc].[Accounts] d On c.AccountID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and c.CashID is not null
	Group By a.DocID,d.AccountID,d.Name

	--cheques recibidos
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=1,Amount=sum(b.Amount)
	From [sal].[Payments] a
	Left Outer Join [fin].[CheckTBook] b On a.DocID=b.DocIDI
	Left Outer Join [fin].[Currencies] c On b.CurrencyID=c.CurrencyID
	Left Outer Join [acc].[Accounts] d On c.AccountID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and b.TBankID is not null
	Group By a.DocID,d.AccountID,d.Name

	-- transferencias recibidas
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=1,Amount=sum(b.Amount)
	From [sal].[Payments] a
	Left Outer Join [fin].[TransTBook] b On a.DocID=b.DocIDO
	Left Outer Join [fin].[BankAccounts] c On b.BankID=c.BankID
	Left Outer Join [acc].[Accounts] d On c.AccPTraID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and b.TBankID is not null
	Group By a.DocID,d.AccountID,d.Name
)
GO

Create Function [acc].[ufnGetEntriesDetailOP]
(
	@DateIni char(8),@DateEnd char(8)
)
Returns Table
As
Return
(
	Select a.DocID,
		AccountID=b.AccDeuID,AccountName=b.AccDeuName,
		IsDebit=1,a.Amount
	From [pur].[Payments] a
	Left Outer Join [pur].[vSuppliers] b On a.SupplierID=b.SupplierID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0

	--importe de ajuste
	Union
	Select a.DocID,
		AccountID=c.AccountID,AccountName=c.Name,
		IsDebit=0,Amount=a.AmountVar
	From [pur].[Payments] a
	Left Outer Join [dbo].[Parameters] b On b.ParameterID=1
	Left Outer Join [acc].[Accounts] c On b.AccVarID=c.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and a.AmountVar<>0

	--retenciones
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=0,Amount=sum(b.AmountTax)
	From [pur].[Payments] a
	Left Outer Join [acc].[TaxBook] b On a.DocID=b.DocID
	Left Outer Join [acc].[Taxes] c On b.TaxID=c.TaxID
	Left Outer Join [acc].[Accounts] d On c.AccountID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and c.TaxID is not null
	Group By a.DocID,d.AccountID,d.Name

	--efectivo
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=0,Amount=sum(b.Amount)
	From [pur].[Payments] a
	Left Outer Join [fin].[CashBook] b On a.DocID=b.DocID
	Left Outer Join [fin].[Cash] c On b.CashID=c.CashID
	Left Outer Join [acc].[Accounts] d On c.AccountID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and c.CashID is not null
	Group By a.DocID,d.AccountID,d.Name

	--cheques recibidos
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=0,Amount=sum(b.Amount)
	From [pur].[Payments] a
	Left Outer Join [fin].[CheckTBook] b On a.DocID=b.DocIDO
	Left Outer Join [fin].[Currencies] c On b.CurrencyID=c.CurrencyID
	Left Outer Join [acc].[Accounts] d On c.AccountID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and b.TBankID is not null
	Group By a.DocID,d.AccountID,d.Name

	-- cheques emitios
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=0,Amount=sum(b.Amount)
	From [pur].[Payments] a
	Left Outer Join [fin].[CheckPBook] b On a.DocID=b.DocID
	Left Outer Join [fin].[BankAccounts] c On b.BankID=c.BankID
	Left Outer Join [acc].[Accounts] d On c.AccPDebID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and b.TBankID is not null
	Group By a.DocID,d.AccountID,d.Name

	-- transferencias emitidas
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=0,Amount=sum(b.Amount)
	From [pur].[Payments] a
	Left Outer Join [fin].[TransPBook] b On a.DocID=b.DocID
	Left Outer Join [fin].[BankAccounts] c On b.BankID=c.BankID
	Left Outer Join [acc].[Accounts] d On c.AccPTreID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and b.TBankID is not null
	Group By a.DocID,d.AccountID,d.Name
)
GO

Create Function [acc].[ufnGetEntriesDetailPG]
(
	@DateIni char(8),@DateEnd char(8)
)
Returns Table
As
Return
(
	Select a.DocID,
		AccountID=c.AccountID,AccountName=c.Name,
		IsDebit=1,Amount=sum(b.Amount)
	From [fin].[PaymentsVarE] a
	Left Outer Join [fin].[PaymentsVarEDetail] b On a.DocID=b.DocID
	Left Outer Join [acc].[Accounts] c On b.AccountID=c.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
	Group By a.DocID,c.AccountID,c.Name

	--importe de ajuste
	Union
	Select a.DocID,
		AccountID=c.AccountID,AccountName=c.Name,
		IsDebit=0,Amount=a.AmountVar
	From [fin].[PaymentsVarE] a
	Left Outer Join [dbo].[Parameters] b On b.ParameterID=1
	Left Outer Join [acc].[Accounts] c On b.AccVarID=c.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and a.AmountVar<>0

	--efectivo
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=0,Amount=sum(b.Amount)
	From [fin].[PaymentsVarE] a
	Left Outer Join [fin].[CashBook] b On a.DocID=b.DocID
	Left Outer Join [fin].[Cash] c On b.CashID=c.CashID
	Left Outer Join [acc].[Accounts] d On c.AccountID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and c.CashID is not null
	Group By a.DocID,d.AccountID,d.Name

	-- cheques emitios
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=0,Amount=sum(b.Amount)
	From [fin].[PaymentsVarE] a
	Left Outer Join [fin].[CheckPBook] b On a.DocID=b.DocID
	Left Outer Join [fin].[BankAccounts] c On b.BankID=c.BankID
	Left Outer Join [acc].[Accounts] d On c.AccPDebID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and b.TBankID is not null
	Group By a.DocID,d.AccountID,d.Name

	-- transferencias emitidas
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=0,Amount=sum(b.Amount)
	From [fin].[PaymentsVarE] a
	Left Outer Join [fin].[TransPBook] b On a.DocID=b.DocID
	Left Outer Join [fin].[BankAccounts] c On b.BankID=c.BankID
	Left Outer Join [acc].[Accounts] d On c.AccPTreID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and b.TBankID is not null
	Group By a.DocID,d.AccountID,d.Name
)
GO

Create Function [acc].[ufnGetEntriesDetailIV]
(
	@DateIni char(8),@DateEnd char(8)
)
Returns Table
As
Return
(
	Select a.DocID,
		AccountID=c.AccountID,AccountName=c.Name,
		IsDebit=0,Amount=sum(b.Amount)
	From [fin].[PaymentsVarI] a
	Left Outer Join [fin].[PaymentsVarIDetail] b On a.DocID=b.DocID
	Left Outer Join [acc].[Accounts] c On b.AccountID=c.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
	Group By a.DocID,c.AccountID,c.Name

	--efectivo
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=1,Amount=sum(b.Amount)
	From [fin].[PaymentsVarI] a
	Left Outer Join [fin].[CashBook] b On a.DocID=b.DocID
	Left Outer Join [fin].[Cash] c On b.CashID=c.CashID
	Left Outer Join [acc].[Accounts] d On c.AccountID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and c.CashID is not null
	Group By a.DocID,d.AccountID,d.Name

	--cheques recibidos
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=1,Amount=sum(b.Amount)
	From [fin].[PaymentsVarI] a
	Left Outer Join [fin].[CheckTBook] b On a.DocID=b.DocIDI
	Left Outer Join [fin].[Currencies] c On b.CurrencyID=c.CurrencyID
	Left Outer Join [acc].[Accounts] d On c.AccountID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and b.TBankID is not null
	Group By a.DocID,d.AccountID,d.Name

	-- transferencias recibidas
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=1,Amount=sum(b.Amount)
	From [fin].[PaymentsVarI] a
	Left Outer Join [fin].[TransTBook] b On a.DocID=b.DocIDO
	Left Outer Join [fin].[BankAccounts] c On b.BankID=c.BankID
	Left Outer Join [acc].[Accounts] d On c.AccPTraID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and b.TBankID is not null
	Group By a.DocID,d.AccountID,d.Name
)
GO

Create Function [acc].[ufnGetEntriesDetailDP]
(
	@DateIni char(8),@DateEnd char(8)
)
Returns Table
As
Return
(
	Select a.DocID,
		AccountID=c.AccountID,AccountName=c.Name,
		IsDebit=1,Amount=a.Amount
	From [fin].[Deposits] a
	Left Outer Join [fin].[BankAccounts] b On a.BankID=b.BankID
	Left Outer Join [acc].[Accounts] c On b.AccPCreID=c.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0

	--efectivo
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=0,Amount=sum(b.Amount)
	From [fin].[Deposits] a
	Left Outer Join [fin].[CashBook] b On a.DocID=b.DocID
	Left Outer Join [fin].[Cash] c On b.CashID=c.CashID
	Left Outer Join [acc].[Accounts] d On c.AccountID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and c.CashID is not null
	Group By a.DocID,d.AccountID,d.Name

	--cheques recibidos
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=0,Amount=sum(b.Amount)
	From [fin].[Deposits] a
	Left Outer Join [fin].[CheckTBook] b On a.DocID=b.DocIDO
	Left Outer Join [fin].[Currencies] c On b.CurrencyID=c.CurrencyID
	Left Outer Join [acc].[Accounts] d On c.AccountID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and b.TBankID is not null
	Group By a.DocID,d.AccountID,d.Name

	-- cheques emitios
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=0,Amount=sum(b.Amount)
	From [fin].[Deposits] a
	Left Outer Join [fin].[CheckPBook] b On a.DocID=b.DocID
	Left Outer Join [fin].[BankAccounts] c On b.BankID=c.BankID
	Left Outer Join [acc].[Accounts] d On c.AccPDebID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and b.TBankID is not null
	Group By a.DocID,d.AccountID,d.Name
)
GO

Create Function [acc].[ufnGetEntriesDetailTB]
(
	@DateIni char(8),@DateEnd char(8)
)
Returns Table
As
Return
(
	Select a.DocID,
		AccountID=c.AccountID,AccountName=c.Name,
		IsDebit=1,Amount=a.Amount
	From [fin].[BankTransfers] a
	Left Outer Join [fin].[BankAccounts] b On a.BankID=b.BankID
	Left Outer Join [acc].[Accounts] c On b.AccPCreID=c.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0

	-- transferencias emitidas
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=0,Amount=sum(b.Amount)
	From [fin].[BankTransfers] a
	Left Outer Join [fin].[TransPBook] b On a.DocID=b.DocID
	Left Outer Join [fin].[BankAccounts] c On b.BankID=c.BankID
	Left Outer Join [acc].[Accounts] d On c.AccPTreID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and b.TBankID is not null
	Group By a.DocID,d.AccountID,d.Name
)
GO

Create Function [acc].[ufnGetEntriesDetailTC]
(
	@DateIni char(8),@DateEnd char(8)
)
Returns Table
As
Return
(
	Select a.DocID,
		AccountID=c.AccountID,AccountName=c.Name,
		IsDebit=1,Amount=a.Amount
	From [fin].[CashTransfers] a
	Left Outer Join [fin].[Cash] b On a.CashID=b.CashID
	Left Outer Join [acc].[Accounts] c On b.AccountID=c.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0

	--efectivo
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=0,Amount=sum(b.Amount)
	From [fin].[CashTransfers] a
	Left Outer Join [fin].[CashBook] b On a.DocID=b.DocID
	Left Outer Join [fin].[Cash] c On b.CashID=c.CashID
	Left Outer Join [acc].[Accounts] d On c.AccountID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and c.CashID is not null
	Group By a.DocID,d.AccountID,d.Name

	--cheques recibidos
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=0,Amount=sum(b.Amount)
	From [fin].[CashTransfers] a
	Left Outer Join [fin].[CheckTBook] b On a.DocID=b.DocIDO
	Left Outer Join [fin].[Currencies] c On b.CurrencyID=c.CurrencyID
	Left Outer Join [acc].[Accounts] d On c.AccountID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and b.TBankID is not null
	Group By a.DocID,d.AccountID,d.Name

	-- cheques emitios
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=0,Amount=sum(b.Amount)
	From [fin].[CashTransfers] a
	Left Outer Join [fin].[CheckPBook] b On a.DocID=b.DocID
	Left Outer Join [fin].[BankAccounts] c On b.BankID=c.BankID
	Left Outer Join [acc].[Accounts] d On c.AccPDebID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and b.TBankID is not null
	Group By a.DocID,d.AccountID,d.Name

	-- transferencias emitidas
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=0,Amount=sum(b.Amount)
	From [fin].[CashTransfers] a
	Left Outer Join [fin].[TransPBook] b On a.DocID=b.DocID
	Left Outer Join [fin].[BankAccounts] c On b.BankID=c.BankID
	Left Outer Join [acc].[Accounts] d On c.AccPTreID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
		and b.TBankID is not null
	Group By a.DocID,d.AccountID,d.Name
)
GO

Create Function [acc].[ufnGetEntriesDetailCB]
(
	@DateIni char(8),@DateEnd char(8)
)
Returns Table
As
Return
(
	-- cuenta banco debitada
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=1,Amount=sum(b.Amount)
	From [fin].[BankStatements] a
	Left Outer Join [fin].[BankBook] b On a.DocID=b.DocID
	Left Outer Join [fin].[BankAccounts] c On a.BankID=c.BankID
	Left Outer Join [acc].[Accounts] d On c.AccountID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and b.TypeID In (1,5,8,9,3,4)
		and b.IsDebit=0
	Group By a.DocID,d.AccountID,d.Name

	-- cuenta banco acreditada
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		IsDebit=0,Amount=sum(b.Amount)
	From [fin].[BankStatements] a
	Left Outer Join [fin].[BankBook] b On a.DocID=b.DocID
	Left Outer Join [fin].[BankAccounts] c On a.BankID=c.BankID
	Left Outer Join [acc].[Accounts] d On c.AccountID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and b.TypeID In (1,5,8,9,2,4,6,7)
		and b.IsDebit=1
	Group By a.DocID,d.AccountID,d.Name

	-- cheques depositados acreditados
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		b.IsDebit,Amount=sum(b.Amount)
	From [fin].[BankStatements] a
	Left Outer Join [fin].[BankBook] b On a.DocID=b.DocID
	Left Outer Join [fin].[BankAccounts] c On a.BankID=c.BankID
	Left Outer Join [acc].[Accounts] d On c.AccPCreID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and b.TypeID In (1,5,8,9) and b.IsDebit=0
	Group By a.DocID,d.AccountID,d.Name,b.IsDebit

	-- cheques depositados rechazados
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		b.IsDebit,Amount=sum(b.Amount)
	From [fin].[BankStatements] a
	Left Outer Join [fin].[BankBook] b On a.DocID=b.DocID
	Left Outer Join [fin].[BankAccounts] c On a.BankID=c.BankID
	Left Outer Join [acc].[Accounts] d On d.AccountID=
		(Select AccCheID From [dbo].[Parameters] Where ParameterID=1)
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and b.TypeID In (1,5,8,9) and b.IsDebit=1
	Group By a.DocID,d.AccountID,d.Name,b.IsDebit

	-- cheques emitidos debitados
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		b.IsDebit,Amount=sum(b.Amount)
	From [fin].[BankStatements] a
	Left Outer Join [fin].[BankBook] b On a.DocID=b.DocID
	Left Outer Join [fin].[BankAccounts] c On a.BankID=c.BankID
	Left Outer Join [acc].[Accounts] d On c.AccPDebID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and b.TypeID=2 
	Group By a.DocID,d.AccountID,d.Name,b.IsDebit

	-- transferencias recibidas
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		b.IsDebit,Amount=sum(b.Amount)
	From [fin].[BankStatements] a
	Left Outer Join [fin].[BankBook] b On a.DocID=b.DocID
	Left Outer Join [fin].[BankAccounts] c On a.BankID=c.BankID
	Left Outer Join [acc].[Accounts] d On c.AccPTraID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and b.TypeID=3
	Group By a.DocID,d.AccountID,d.Name,b.IsDebit

	-- transferencias emitidas
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		b.IsDebit,Amount=sum(b.Amount)
	From [fin].[BankStatements] a
	Left Outer Join [fin].[BankBook] b On a.DocID=b.DocID
	Left Outer Join [fin].[BankAccounts] c On a.BankID=c.BankID
	Left Outer Join [acc].[Accounts] d On c.AccPTreID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and b.TypeID=4
	Group By a.DocID,d.AccountID,d.Name,b.IsDebit

	-- gastos
	Union
	Select a.DocID,
		AccountID=d.AccountID,AccountName=d.Name,
		b.IsDebit,Amount=sum(b.Amount)
	From [fin].[BankStatements] a
	Left Outer Join [fin].[BankBook] b On a.DocID=b.DocID
	Left Outer Join [fin].[BankExpenses] c On b.TBankID=c.BExpID
	Left Outer Join [acc].[Accounts] d On c.AccountID=d.AccountID
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and b.TypeID=6
	Group By a.DocID,d.AccountID,d.Name,b.IsDebit

	-- iva 
	Union
	Select a.DocID,
		AccountID=c.AccountID,AccountName=c.Name,
		b.IsDebit,Amount=sum(b.Amount)
	From [fin].[BankStatements] a
	Left Outer Join [fin].[BankBook] b On a.DocID=b.DocID
	Left Outer Join [acc].[Accounts] c On c.AccountID=
		(Select AccIbaID From [dbo].[Parameters] Where ParameterID=1)
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and b.TypeID=7
	Group By a.DocID,c.AccountID,c.Name,b.IsDebit
)
GO
