IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepAccountsPen]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepAccountsPen]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepAccountsBal]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepAccountsBal]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepAccountsSum]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepAccountsSum]
GO

Create Procedure [sal].[uspRepAccountsPen]
(
	@CustomerID int,
	@CustGroupID int,@CustTypeID tinyint,
	@ProvinceID char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.Doc,Note='',a.DocDate,a.ExpDate,
			ExpDays=datediff(day,a.ExpDate,a.DocDate),
			a.AmountDoc,AmountPay=a.AmountPan+a.AmountPay,
			AmountDeu=a.AmountDoc-a.AmountPan-a.AmountPay,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvinceID=isnull(c.ProvinceID,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,'')
			From [sal].[Accounts] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[Invoices] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustomerID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID='' or @ProvinceID=c.ProvinceID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

