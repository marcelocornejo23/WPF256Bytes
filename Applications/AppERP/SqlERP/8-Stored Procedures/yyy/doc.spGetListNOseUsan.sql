IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetInvoices]
GO
Create Procedure [sal].[uspGetInvoices]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select docid,doclet,doc,docpto,docnum,docdate,
			CustomerID,customername,provinceid,cityname,
			amount,stdid,detour,complaint,ticket
			From [sal].[vDocInvoices] a
			Where a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetPayments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetPayments]
GO
Create Procedure [sal].[uspGetPayments]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select docid,doclet,doctyp,docpto,docnum,docdate,
			CustomerID,Customername,provinceid,cityname,
			amount,stdid,detour,complaint,ticket
			From [sal].[vDocPayments] a
			Where a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetAdjustmentsAcc]
GO
Create Procedure [sal].[uspGetAdjustmentsAcc]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select docid,doclet,doc,docpto,docnum,docdate,
			customerid,customername,provinceid,cityname,
			amount,stdid,detour,complaint,ticket
			From [sal].[vDocAdjustmentsAcc] a
			Where a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetInvoices]
GO
Create Procedure [pur].[uspGetInvoices]
As
Begin
	Select docid,doclet,doc,docpto,docnum,docdate,
		SupplierID,Suppliername,provinceid,cityname,
		amount,stdid,detour,complaint,ticket
		From [pur].[vDocInvoices] a
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetPayments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetPayments]
GO
Create Procedure [pur].[uspGetPayments]
As
Begin
	Select docid,doclet,doctyp,docpto,docnum,docdate,
		SupplierID,Suppliername,provinceid,cityname,
		amount,stdid,detour,complaint,ticket
		From [pur].[vDocPayments] a
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetAdjustmentsAcc]
GO
Create Procedure [pur].[uspGetAdjustmentsAcc]
As
Begin
	Select docid,invtypeid,doclet,doc,docpto,docnum,docdate,
		supplierid,suppliername,provinceid,cityname,
		amount,stdid,detour,complaint,ticket
		From [pur].[vDocAdjustmentsAcc] a
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetEntries]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetEntries]
GO
Create Procedure [acc].[uspGetEntries]
As
Begin
	Select entryid,entdesc,entdate,docid,closed,
		subdiaid,subdianame,stdid
		From [acc].[vEntries] a
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBankTransfers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetBankTransfers]
GO
Create Procedure [fin].[uspGetBankTransfers]
As
Begin
	Select docid,doclet,doctyp,docpto,docnum,docdate,
		bankid,bankname,note,amount,stdid,detour,complaint,ticket
		From [fin].[vDocBankTransfers]
End	
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetDeposits]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetDeposits]
GO
Create Procedure [fin].[uspGetDeposits]
As
Begin
	Select docid,doclet,doctyp,docpto,docnum,docdate,
		bankid,bankname,currencyid,note,amount,stdid,detour,complaint,ticket
		From [fin].[vDocDeposits]
End	
GO


Create Procedure [fin].[uspGetBankStatements]
As
Begin
	Select docid,doctyp,doclet,docpto,docnum,docdate,amountsrb,amountsib
		bankid,bankname,currencyid,note,stdid,detour,complaint,ticket
		From [fin].[vDocBankStatements]
End	
GO
