IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[acc].[ufnGetEntriesHeaderFV]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [acc].[ufnGetEntriesHeaderFV]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[acc].[ufnGetEntriesHeaderFC]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [acc].[ufnGetEntriesHeaderFC]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[acc].[ufnGetEntriesHeaderRE]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [acc].[ufnGetEntriesHeaderRE]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[acc].[ufnGetEntriesHeaderOP]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [acc].[ufnGetEntriesHeaderOP]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[acc].[ufnGetEntriesHeaderPG]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [acc].[ufnGetEntriesHeaderPG]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[acc].[ufnGetEntriesHeaderIV]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [acc].[ufnGetEntriesHeaderIV]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[acc].[ufnGetEntriesHeaderDP]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [acc].[ufnGetEntriesHeaderDP]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[acc].[ufnGetEntriesHeaderTB]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [acc].[ufnGetEntriesHeaderTB]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[acc].[ufnGetEntriesHeaderTC]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [acc].[ufnGetEntriesHeaderTC]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[acc].[ufnGetEntriesHeaderCB]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [acc].[ufnGetEntriesHeaderCB]
GO

Create Function [acc].[ufnGetEntriesHeaderFV]
(
	@DateIni char(8),@DateEnd char(8)
)
Returns Table
As
Return
(
	Select a.DocID,a.DocTyp,EntDate=a.DocDate,a.Amount,
		SubDiaID=3,SubDiaName=c.Name,
		EntDesc=a.Doc+a.DocLet+
			Right('00000'+Convert(varchar(5),a.DocPto),5)+
			Right('00000000'+Convert(varchar(8),a.DocNum),8)+
		' ('+Right('00000'+Convert(varchar(5),a.CustomerID),5)+
		') '+isnull(b.Name,'')
	From [sal].[Invoices] a
	Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
	Left Outer Join [acc].[SubDialy] c On c.SubDiaID=3
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
)
GO

Create Function [acc].[ufnGetEntriesHeaderFC]
(
	@DateIni char(8),@DateEnd char(8)
)
Returns Table
As
Return
(
	Select a.DocID,a.DocTyp,EntDate=a.DocDate,a.Amount,
		SubDiaID=1,SubDiaName=c.Name,
		EntDesc=a.Doc+a.DocLet+
			Right('00000'+Convert(varchar(5),a.DocPto),5)+
			Right('00000000'+Convert(varchar(8),a.DocNum),8)+
		' ('+Right('00000'+Convert(varchar(5),a.SupplierID),5)+
		') '+isnull(b.Name,'')
	From [pur].[Invoices] a
	Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
	Left Outer Join [acc].[SubDialy] c On c.SubDiaID=1
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
)
GO

Create Function [acc].[ufnGetEntriesHeaderRE]
(
	@DateIni char(8),@DateEnd char(8)
)
Returns Table
As
Return
(
	Select a.DocID,a.DocTyp,EntDate=a.DocDate,a.Amount,
		SubDiaID=2,SubDiaName=c.Name,
		EntDesc=a.DocTyp+a.DocLet+
			Right('00000'+Convert(varchar(5),a.DocPto),5)+
			Right('00000000'+Convert(varchar(8),a.DocNum),8)+
		' ('+Right('00000'+Convert(varchar(5),a.CustomerID),5)+
		') '+isnull(b.Name,'')
	From [sal].[Payments] a
	Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
	Left Outer Join [acc].[SubDialy] c On c.SubDiaID=2
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
)
GO

Create Function [acc].[ufnGetEntriesHeaderOP]
(
	@DateIni char(8),@DateEnd char(8)
)
Returns Table
As
Return
(
	Select a.DocID,a.DocTyp,EntDate=a.DocDate,a.Amount,
		SubDiaID=2,SubDiaName=c.Name,
		EntDesc=a.DocTyp+a.DocLet+
			Right('00000'+Convert(varchar(5),a.DocPto),5)+
			Right('00000000'+Convert(varchar(8),a.DocNum),8)+
		' ('+Right('00000'+Convert(varchar(5),a.SupplierID),5)+
		') '+isnull(b.Name,'')
	From [pur].[Payments] a
	Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
	Left Outer Join [acc].[SubDialy] c On c.SubDiaID=2
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
)
GO

Create Function [acc].[ufnGetEntriesHeaderPG]
(
	@DateIni char(8),@DateEnd char(8)
)
Returns Table
As
Return
(
	Select a.DocID,a.DocTyp,EntDate=a.DocDate,a.Amount,
		SubDiaID=2,SubDiaName=b.Name,
		EntDesc=a.DocTyp+a.DocLet+
			Right('00000'+Convert(varchar(5),a.DocPto),5)+
			Right('00000000'+Convert(varchar(8),a.DocNum),8)+
			' '+substring(a.Description,1,84)
	From [fin].[PaymentsVarE] a
	Left Outer Join [acc].[SubDialy] b On b.SubDiaID=2
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
)
GO

Create Function [acc].[ufnGetEntriesHeaderIV]
(
	@DateIni char(8),@DateEnd char(8)
)
Returns Table
As
Return
(
	Select a.DocID,a.DocTyp,EntDate=a.DocDate,a.Amount,
		SubDiaID=2,SubDiaName=b.Name,
		EntDesc=a.DocTyp+a.DocLet+
			Right('00000'+Convert(varchar(5),a.DocPto),5)+
			Right('00000000'+Convert(varchar(8),a.DocNum),8)+
			' '+substring(a.Description,1,84)
	From [fin].[PaymentsVarI] a
	Left Outer Join [acc].[SubDialy] b On b.SubDiaID=2
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
		and a.Amount>0
)
GO

Create Function [acc].[ufnGetEntriesHeaderDP]
(
	@DateIni char(8),@DateEnd char(8)
)
Returns Table
As
Return
(
	Select a.DocID,a.DocTyp,EntDate=a.DocDate,a.Amount,
		SubDiaID=2,SubDiaName=c.Name,
		EntDesc=a.DocTyp+a.DocLet+
			Right('00000'+Convert(varchar(5),a.DocPto),5)+
			Right('00000000'+Convert(varchar(8),a.DocNum),8)+
		' ('+Right('00000'+Convert(varchar(5),a.BankID),5)+
		') '+isnull(b.Name,'')
	From [fin].[Deposits] a
	Left Outer Join [fin].[BankAccounts] b On a.BankID=b.BankID
	Left Outer Join [acc].[SubDialy] c On c.SubDiaID=2
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
)
GO

Create Function [acc].[ufnGetEntriesHeaderTB]
(
	@DateIni char(8),@DateEnd char(8)
)
Returns Table
As
Return
(
	Select a.DocID,a.DocTyp,EntDate=a.DocDate,a.Amount,
		SubDiaID=2,SubDiaName=c.Name,
		EntDesc=a.DocTyp+a.DocLet+
			Right('00000'+Convert(varchar(5),a.DocPto),5)+
			Right('00000000'+Convert(varchar(8),a.DocNum),8)+
		' ('+Right('00000'+Convert(varchar(5),a.BankID),5)+
		') '+isnull(b.Name,'')
	From [fin].[BankTransfers] a
	Left Outer Join [fin].[BankAccounts] b On a.BankID=b.BankID
	Left Outer Join [acc].[SubDialy] c On c.SubDiaID=2
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
)
GO

Create Function [acc].[ufnGetEntriesHeaderTC]
(
	@DateIni char(8),@DateEnd char(8)
)
Returns Table
As
Return
(
	Select a.DocID,a.DocTyp,EntDate=a.DocDate,a.Amount,
		SubDiaID=2,SubDiaName=c.Name,
		EntDesc=a.DocTyp+a.DocLet+
			Right('00000'+Convert(varchar(5),a.DocPto),5)+
			Right('00000000'+Convert(varchar(8),a.DocNum),8)+
		' ('+Right('00000'+Convert(varchar(5),a.CashID),5)+
		') '+isnull(b.Name,'')
	From [fin].[CashTransfers] a
	Left Outer Join [fin].[Cash] b On a.CashID=b.CashID
	Left Outer Join [acc].[SubDialy] c On c.SubDiaID=2
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
)
GO

Create Function [acc].[ufnGetEntriesHeaderCB]
(
	@DateIni char(8),@DateEnd char(8)
)
Returns Table
As
Return
(
	Select a.DocID,a.DocTyp,EntDate=a.DocDate,Amount=a.AmountSRB,
		SubDiaID=2,SubDiaName=c.Name,
		EntDesc=a.DocTyp+a.DocLet+
			Right('00000'+Convert(varchar(5),a.DocPto),5)+
			Right('00000000'+Convert(varchar(8),a.DocNum),8)+
		' ('+Right('00000'+Convert(varchar(5),a.BankID),5)+
		') '+isnull(b.Name,'')
	From [fin].[BankStatements] a
	Left Outer Join [fin].[BankAccounts] b On a.BankID=b.BankID
	Left Outer Join [acc].[SubDialy] c On c.SubDiaID=2
	Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		and a.StdID<>'A'
)
GO
