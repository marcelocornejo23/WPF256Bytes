IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspRepInvoicesDet]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepInvoicesDet]
GO

Create Procedure [pur].[uspRepInvoicesDet]
(
	@SupplierID int,
	@InvTypeID tinyint,@PayTypeID tinyint,
	@SuppGrouID tinyint,@SuppTypeID tinyint,
	@ProvinceID char(2),@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocDate,a.DocLet,a.Doc,a.DocPto,a.DocNum,a.StdID,a.Amount,
			a.SupplierID,SupplierName=isnull(b.Name,''),
			InvTypeName=isnull(c.Name,''),PayTypeName=isnull(d.Name,''),
			CityName=isnull(f.Name,''),	ProvinceID=isnull(f.ProvinceID,''),
			ProvinceName=isnull(f.ProvinceName,'')
			From [pur].[Invoices] a
			Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
			Left Outer Join [pur].[InvTypes] c On a.InvTypeID=c.InvTypeID
			Left Outer Join [acc].[PaymentTypes] d On a.PayTypeID=d.PayTypeID
			Left Outer Join [pur].[SupplierTypes] e On b.SuppTypeID=e.SuppTypeID
			Left Outer Join [gen].[vCities] f On b.CityID=f.CityID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@InvTypeID=0 or @InvTypeID=a.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID='' or @ProvinceID=f.ProvinceID)
				and (rtrim(@Doc)='' or a.Doc=@Doc)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepInvoicesDet]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepInvoicesDet]
GO

Create Procedure [sal].[uspRepInvoicesDet]
(
	@CustomerID int,
	@InvTypeID tinyint,@PayTypeID tinyint,
	@SuppGrouID tinyint,@CustTypeID tinyint,
	@ProvinceID char(2),@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocDate,a.DocLet,a.Doc,a.DocPto,a.DocNum,a.StdID,a.Amount,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			InvTypeName=isnull(c.Name,''),PayTypeName=isnull(d.Name,''),
			CityName=isnull(f.Name,''),	ProvinceID=isnull(f.ProvinceID,''),
			ProvinceName=isnull(f.ProvinceName,'')
			From [sal].[Invoices] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Left Outer Join [sal].[InvTypes] c On a.InvTypeID=c.InvTypeID
			Left Outer Join [acc].[PaymentTypes] d On a.PayTypeID=d.PayTypeID
			Left Outer Join [sal].[CustomerTypes] e On b.CustTypeID=e.CustTypeID
			Left Outer Join [gen].[vCities] f On b.CityID=f.CityID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@InvTypeID=0 or @InvTypeID=a.InvTypeID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID='' or @ProvinceID=f.ProvinceID)
				and (rtrim(@Doc)='' or a.Doc=@Doc)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetDocsInvDesCheck]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetDocsInvDesCheck]
GO

Create Procedure [sal].[uspGetDocsInvDesCheck]
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Item,a.TBankID,a.AmountExp,a.IvaTasa,a.IvaTasaID,
			a.BankName,a.City,a.Currency,a.CheckNum,a.CheckDate,
			a.Amount,IvaTasaName=isnull(b.Name,'')
		From [sal].[vInvDesCheck] a
		Left Outer Join [acc].[IvaTasas] b On a.IvaTasaID=b.IvaTasaID
		Where a.DocID=@DocID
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

