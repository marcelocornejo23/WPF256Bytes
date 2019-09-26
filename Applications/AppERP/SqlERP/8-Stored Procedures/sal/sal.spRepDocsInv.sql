IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepDocsInvTaxBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepDocsInvTaxBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepDocsInvDesDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepDocsInvDesDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepDocsInvDesCheck]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepDocsInvDesCheck]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepDocsInvHeaders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepDocsInvHeaders]
GO

Create Procedure [sal].[uspRepDocsInvHeaders]
(
	@CustomerID int,
	@InvTypeID tinyint,@GroupID tinyint,
	@CustTypeID tinyint,@PayTypeID tinyint,
	@ProvinceID tinyint,@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocID,a.DocTypeID,a.Concepto,
			a.DocLet,a.Doc,a.DocPto,a.DocNum,a.CbteTipo,a.StdID,
			a.DocDate,a.ExpDate,a.PerSerIni,a.PerSerEnd,a.CustomerID,
			CustomerName=ISNULL(b.Name,''),IvaName=ISNULL(e.Name,''),
			b.CUIT,Address=rtrim(RTRIM(b.AddressStreet)+' '+
				b.AddressNumber+' '+case when b.AddressFloor>0 
				then Convert(char,b.AddressFloor) else '' end),
			CityName=ISNULL(c.Name,''),ProvinceName=ISNULL(d.Name,''),
			CodigoPostal=case when b.PostalCode<>'' then b.PostalCode
				else c.PostalCode end,a.DaysVal,
			PayTypeName=isnull(f.Name,''),PayMethName=isnull(g.Name,''),
			a.NoteHeader,a.NoteFooter,a.Cai,a.CaiExp,a.DocTypeID,a.Amount,
			a.AmountIInt,a.AmountIva,a.AmountOTri,a.AmountPIBr,
			a.AmountPIva,a.AmountPMun,a.DiscFinc,a.DiscountG,
			z.ObsAdicionales1,z.ObsAdicionales2,z.ObsAdicionales3,
			z.ObsAdicionales4,z.ObsAdicionales5,z.ObsAdicionales6
			From [sal].[Invoices] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[Cities] c On b.CityID=c.CityID
			Left Outer Join [gen].[Provinces] d On c.ProvinceID=d.ProvinceID
			Left Outer Join [acc].[Iva] e On b.IvaID=e.IvaID
			Left Outer Join [acc].[PaymentTypes] f On a.PayTypeID=f.PayTypeID
			Left Outer Join [acc].[PaymentMethods] g On a.PayMethID=g.PayMethID
			Left Outer Join [dbo].[Parameters] z On z.ParameterID=1
			Where a.DocDate>=@DateIni and a.DocDate<DATEADD(dd,1,@DateEnd)
				and (@Doc='' Or a.Doc=@Doc)
				and (@CustomerID=0 Or a.CustomerID=@CustomerID)
				and (@InvTypeID=0 Or a.InvTypeID=@InvTypeID)
				and (@CustTypeID=0 Or b.CustTypeID=@CustTypeID)
				and (@PayTypeID=0 Or a.PayTypeID=@PayTypeID)
				and (@ProvinceID=0 Or c.ProvinceID=@ProvinceID)
				and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [sal].[uspRepDocsInvDesDetail]
(
	@CustomerID int,
	@InvTypeID tinyint,@GroupID tinyint,
	@CustTypeID tinyint,@PayTypeID tinyint,
	@ProvinceID tinyint,@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocID,a.Item,a.Description,a.IvaTasa,a.Quantity,
			Price=case when b.DocLet='B' then round(a.Price*a.IvaTasa/100,2)+a.Price else a.Price end
			From [sal].[InvDesDetail] a
			Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
			Where a.DocID In (Select a.DocID
				From [sal].[Invoices] a
				Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
				Left Outer Join [gen].[Cities] c On b.CityID=c.CityID
				Left Outer Join [gen].[Provinces] d On c.ProvinceID=d.ProvinceID
				Where a.DocDate>=@DateIni and a.DocDate<DATEADD(dd,1,@DateEnd)
					and (@Doc='' Or a.Doc=@Doc)
					and (@CustomerID=0 Or a.CustomerID=@CustomerID)
					and (@InvTypeID=0 Or a.InvTypeID=@InvTypeID)
					and (@CustTypeID=0 Or b.CustTypeID=@CustTypeID)
					and (@PayTypeID=0 Or a.PayTypeID=@PayTypeID)
					and (@ProvinceID=0 Or c.ProvinceID=@ProvinceID)
					and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
					and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog)))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [sal].[uspRepDocsInvDesCheck]
(
	@CustomerID int,
	@InvTypeID tinyint,@GroupID tinyint,
	@CustTypeID tinyint,@PayTypeID tinyint,
	@ProvinceID tinyint,@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocID,a.Item,a.IvaTasa,a.BankName,a.City,a.Currency,a.CheckNum,a.CheckDate,a.Amount,
			AmountExp=case when b.DocLet='B' then round(a.AmountExp*a.IvaTasa/100,2)+a.AmountExp else a.AmountExp end
			From [sal].[vInvDesCheck] a
			Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
			Where a.DocID In (Select a.DocID
				From [sal].[Invoices] a
				Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
				Left Outer Join [gen].[Cities] c On b.CityID=c.CityID
				Left Outer Join [gen].[Provinces] d On c.ProvinceID=d.ProvinceID
				Where a.DocDate>=@DateIni and a.DocDate<DATEADD(dd,1,@DateEnd)
					and (@Doc='' Or a.Doc=@Doc)
					and (@CustomerID=0 Or a.CustomerID=@CustomerID)
					and (@InvTypeID=0 Or a.InvTypeID=@InvTypeID)
					and (@CustTypeID=0 Or b.CustTypeID=@CustTypeID)
					and (@PayTypeID=0 Or a.PayTypeID=@PayTypeID)
					and (@ProvinceID=0 Or c.ProvinceID=@ProvinceID)
					and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
					and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog)))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [sal].[uspRepDocsInvTaxBook]
(
	@CustomerID int,
	@InvTypeID tinyint,@GroupID tinyint,
	@CustTypeID tinyint,@PayTypeID tinyint,
	@ProvinceID tinyint,@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocID,TaxName=case when b.Name='IVA DEBITO FISCAL' then 'IVA FACTURADO' else ISNULL(b.Name,'') end,
			a.AmountGrav,a.Tasa,a.AmountTax
			From [acc].[TaxBook] a
			Left Outer Join [acc].[Taxes] b On a.TaxID=b.TaxID
			Where a.DocID In (Select a.DocID
				From [sal].[Invoices] a
				Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
				Left Outer Join [gen].[Cities] c On b.CityID=c.CityID
				Left Outer Join [gen].[Provinces] d On c.ProvinceID=d.ProvinceID
				Where a.DocDate>=@DateIni and a.DocDate<DATEADD(dd,1,@DateEnd)
					and (@Doc='' Or a.Doc=@Doc)
					and (@CustomerID=0 Or a.CustomerID=@CustomerID)
					and (@InvTypeID=0 Or a.InvTypeID=@InvTypeID)
					and (@CustTypeID=0 Or b.CustTypeID=@CustTypeID)
					and (@PayTypeID=0 Or a.PayTypeID=@PayTypeID)
					and (@ProvinceID=0 Or c.ProvinceID=@ProvinceID)
					and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
					and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog)))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

