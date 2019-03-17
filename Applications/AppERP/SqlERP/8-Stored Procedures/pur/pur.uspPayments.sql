IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetAccountsPen]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetAccountsPen]
GO

Create Procedure [pur].[uspGetAccountsPen]
(
	@SupplierID int,@InvTypeID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Doc,a.DocDate,a.Doc,a.ExpDate,
			EntityID=b.SupplierID,EntityName=isnull(c.Name,''),
			a.InvTypeID,InvTypeName=isnull(d.Name,''),
			AmountDoc=a.AmountDoc,AmountPay=a.AmountPay,AmountPan=a.AmountPan
		From [pur].[Accounts] a
		Left Outer Join [pur].[Invoices] b On a.DocID=b.DocID
		Left Outer Join [pur].[Suppliers] c On b.SupplierID=c.SupplierID
		Left Outer Join [pur].[InvTypes] d On a.InvTypeID=d.InvTypeID
		Where a.SupplierID=@SupplierID
			and (a.InvTypeID=@InvTypeID or @InvTypeID=0)
			and substring(a.Doc,1,2) In ('FC','ND')
			and a.AmountDoc<>a.AmountPay+a.AmountPan
			and a.DocDate>@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		Union
		Select a.DocID,a.Doc,a.DocDate,a.Doc,a.ExpDate,
			EntityID=b.SupplierID,EntityName=isnull(c.Name,''),
			a.InvTypeID,InvTypeName=isnull(d.Name,''),
			AmountDoc=a.AmountDoc*-1,AmountPay=a.AmountPay*-1,AmountPan=a.AmountPan*-1
		From [pur].[Accounts] a
		Left Outer Join [pur].[Invoices] b On a.Doc='NC' and a.DocID=b.DocID
		Left Outer Join [pur].[Suppliers] c On b.SupplierID=c.SupplierID
		Left Outer Join [pur].[InvTypes] d On a.InvTypeID=d.InvTypeID
		Where a.SupplierID=@SupplierID
			and (a.InvTypeID=@InvTypeID or @InvTypeID=0)
			and substring(a.Doc,1,2)='NC'
			and a.AmountDoc<>a.AmountPay+a.AmountPan
		Union
		Select a.DocID,a.Doc,a.DocDate,a.Doc,a.ExpDate,
			EntityID=b.SupplierID,EntityName=isnull(c.Name,''),
			a.InvTypeID,InvTypeName=isnull(d.Name,''),
			AmountDoc=a.AmountDoc*-1,AmountPay=a.AmountPay*-1,AmountPan=a.AmountPan*-1
		From [pur].[Accounts] a
		Left Outer Join [pur].[Payments] b On a.DocID=b.DocID
		Left Outer Join [pur].[Suppliers] c On b.SupplierID=c.SupplierID
		Left Outer Join [pur].[InvTypes] d On a.InvTypeID=d.InvTypeID
		Where a.SupplierID=@SupplierID
			and (a.InvTypeID=@InvTypeID or @InvTypeID=0)
			and substring(a.Doc,1,2)='OP'
			and a.AmountDoc<>a.AmountPay+a.AmountPan
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO
