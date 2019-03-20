IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetAccountsPen]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetAccountsPen]
GO

Create Procedure [sal].[uspGetAccountsPen]
(
	@CustomerID int,@InvTypeID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Doc,a.DocDate,a.Doc,a.ExpDate,
			EntityID=b.CustomerID,EntityName=isnull(c.Name,''),
			a.InvTypeID,InvTypeName=isnull(d.Name,''),
			FinDate=case when b.FinDate is null then '19000101' else b.FinDate end,
			DiscFinc=isnull(b.DiscFinc,0),
			AmountDoc=a.AmountDoc,AmountPay=a.AmountPay,AmountPan=a.AmountPan
		From [sal].[Accounts] a
		Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
		Left Outer Join [sal].[Customers] c On b.CustomerID=c.CustomerID
		Left Outer Join [sal].[InvTypes] d On a.InvTypeID=d.InvTypeID
		Where a.CustomerID=@CustomerID
			and (a.InvTypeID=@InvTypeID or @InvTypeID=0)
			and substring(a.Doc,1,2) In ('FC','ND')
			and a.AmountDoc<>a.AmountPay+a.AmountPan
			and a.DocDate>@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		Union
		Select a.DocID,a.Doc,a.DocDate,a.Doc,a.ExpDate,
			EntityID=b.CustomerID,EntityName=isnull(c.Name,''),
			a.InvTypeID,InvTypeName=isnull(d.Name,''),
			FinDate=case when b.FinDate is null then '19000101' else b.FinDate end,
			DiscFinc=isnull(b.DiscFinc,0),
			AmountDoc=a.AmountDoc*-1,AmountPay=a.AmountPay*-1,AmountPan=a.AmountPan*-1
		From [sal].[Accounts] a
		Left Outer Join [sal].[Invoices] b On a.Doc='NC' and a.DocID=b.DocID
		Left Outer Join [sal].[Customers] c On b.CustomerID=c.CustomerID
		Left Outer Join [sal].[InvTypes] d On a.InvTypeID=d.InvTypeID
		Where a.CustomerID=@CustomerID
			and (a.InvTypeID=@InvTypeID or @InvTypeID=0)
			and substring(a.Doc,1,2)='NC'
			and a.AmountDoc<>a.AmountPay+a.AmountPan
		Union
		Select a.DocID,a.Doc,a.DocDate,a.Doc,a.ExpDate,
			EntityID=b.CustomerID,EntityName=isnull(c.Name,''),
			a.InvTypeID,InvTypeName=isnull(d.Name,''),
			FinDate='19000101',	DiscFinc=0,
			AmountDoc=a.AmountDoc*-1,AmountPay=a.AmountPay*-1,AmountPan=a.AmountPan*-1
		From [sal].[Accounts] a
		Left Outer Join [sal].[Payments] b On a.DocID=b.DocID
		Left Outer Join [sal].[Customers] c On b.CustomerID=c.CustomerID
		Left Outer Join [sal].[InvTypes] d On a.InvTypeID=d.InvTypeID
		Where a.CustomerID=@CustomerID
			and (a.InvTypeID=@InvTypeID or @InvTypeID=0)
			and substring(a.Doc,1,2)='RE'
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
