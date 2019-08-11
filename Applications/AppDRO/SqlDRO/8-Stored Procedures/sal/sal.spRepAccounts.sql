IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepAccountsPen]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepAccountsPen]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepAccountsExp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepAccountsExp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepAccountsBal]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepAccountsBal]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepAccountsSum]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepAccountsSum]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[sal].[ufnRepAccountsSum]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [sal].[ufnRepAccountsSum]
GO

Create Procedure [sal].[uspRepAccountsPen]
(
	@CustomerID int,@SPersonID int,
	@CustGroupID int,@CustTypeID tinyint,
	@ProvinceID char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.Doc,Note=a.State,a.DocDate,a.ExpDate,
			ExpDays=datediff(day,a.ExpDate,GetDate()),
			AmountDoc=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc else a.AmountDoc*-1 end,
			AmountPay=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountPay+a.AmountPan 
				else (a.AmountPay+a.AmountPan)*-1 end,
			AmountDeu=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan 
				else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvinceID=isnull(c.ProvinceID,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			SPersonID=x.SPersonID,SPersonName=isnull(w.Name,'')
			From [sal].[Accounts] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[Invoices] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustomerID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Left Outer Join [sal].[SalesPersons] w On x.SPersonID=w.SPersonID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)<>'RE' and substring(a.Doc,3,1)<>'X'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@SPersonID=0 or @SPersonID=x.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID='' or @ProvinceID=c.ProvinceID)
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.ExpDate,
			ExpDays=datediff(day,a.ExpDate,GetDate()),
			AmountDoc=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc else a.AmountDoc*-1 end,
			AmountPay=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountPay+a.AmountPan 
				else (a.AmountPay+a.AmountPan)*-1 end,
			AmountDeu=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan 
				else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvinceID=isnull(c.ProvinceID,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			SPersonID=b.SPersonID,SPersonName=isnull(w.Name,'')
			From [sal].[Accounts] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[AdjustmentsAcc] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustomerID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Left Outer Join [sal].[SalesPersons] w On b.SPersonID=w.SPersonID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)<>'RE' and substring(a.Doc,3,1)='X'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID='' or @ProvinceID=c.ProvinceID)
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.ExpDate,
			ExpDays=0,
			AmountDoc=a.AmountDoc*-1,
			AmountPay=(a.AmountPay+a.AmountPan)*-1,
			AmountDeu=(a.AmountDoc-a.AmountPay-a.AmountPan)*-1,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvinceID=isnull(c.ProvinceID,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			SPersonID=b.SPersonID,SPersonName=isnull(w.Name,'')
			From [sal].[Accounts] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[Payments] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustPayID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Left Outer Join [sal].[SalesPersons] w On b.SPersonID=w.SPersonID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)='RE'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID='' or @ProvinceID=c.ProvinceID)
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [sal].[uspRepAccountsExp]
(
	@CustomerID int,@SPersonID int,
	@CustGroupID int,@CustTypeID tinyint,
	@ProvinceID char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.Doc,Note=a.State,a.DocDate,a.ExpDate,
			ExpDays=datediff(day,a.ExpDate,GetDate()),
			AmountDoc=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc else a.AmountDoc*-1 end,
			AmountPay=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountPay+a.AmountPan 
				else (a.AmountPay+a.AmountPan)*-1 end,
			AmountDeu=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan 
				else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvinceID=isnull(c.ProvinceID,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			SPersonID=x.SPersonID,SPersonName=isnull(w.Name,'')
			From [sal].[Accounts] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[Invoices] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustomerID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Left Outer Join [sal].[SalesPersons] w On x.SPersonID=w.SPersonID
			Where a.ExpDate>=@DateIni and a.ExpDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)<>'RE' and substring(a.Doc,3,1)<>'X'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@SPersonID=0 or @SPersonID=x.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID='' or @ProvinceID=c.ProvinceID)
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.ExpDate,
			ExpDays=datediff(day,a.ExpDate,GetDate()),
			AmountDoc=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc else a.AmountDoc*-1 end,
			AmountPay=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountPay+a.AmountPan 
				else (a.AmountPay+a.AmountPan)*-1 end,
			AmountDeu=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan 
				else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvinceID=isnull(c.ProvinceID,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			SPersonID=b.SPersonID,SPersonName=isnull(w.Name,'')
			From [sal].[Accounts] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[AdjustmentsAcc] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustomerID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Left Outer Join [sal].[SalesPersons] w On b.SPersonID=w.SPersonID
			Where a.ExpDate>=@DateIni and a.ExpDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)<>'RE' and substring(a.Doc,3,1)='X'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID='' or @ProvinceID=c.ProvinceID)
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.ExpDate,
			ExpDays=0,
			AmountDoc=a.AmountDoc*-1,
			AmountPay=(a.AmountPay+a.AmountPan)*-1,
			AmountDeu=(a.AmountDoc-a.AmountPay-a.AmountPan)*-1,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvinceID=isnull(c.ProvinceID,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			SPersonID=b.SPersonID,SPersonName=isnull(w.Name,'')
			From [sal].[Accounts] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[Payments] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustPayID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Left Outer Join [sal].[SalesPersons] w On b.SPersonID=w.SPersonID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)='RE'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID='' or @ProvinceID=c.ProvinceID)
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [sal].[uspRepAccountsBal]
(
	@CustomerID int,@SPersonID int,
	@CustGroupID int,@CustTypeID tinyint,
	@ProvinceID char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select Doc='SALDO ANTERIOR',Note='',
			DocDate=dateadd(dd,-1,@DateIni),ExpDate=dateadd(dd,-1,@DateIni),
			AmountDeb=sum(case when substring(a.Doc,1,2) in ('FC','ND') then a.AmountDoc else 0 end),
			AmountHab=sum(case when substring(a.Doc,1,2) in ('FC','ND') then 0 else a.AmountDoc end),
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvinceID=isnull(c.ProvinceID,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			SPersonID=x.SPersonID,SPersonName=isnull(w.Name,'')
			From [sal].[Accounts] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[Invoices] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustomerID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Left Outer Join [sal].[SalesPersons] w On x.SPersonID=w.SPersonID
			Where a.DocDate<@DateIni
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@SPersonID=0 or @SPersonID=x.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID='' or @ProvinceID=c.ProvinceID)
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
			Group By a.CustomerID,b.Name,c.Name,
				c.ProvinceName,c.ProvinceID,d.Name,z.Name,
				x.SPersonID,w.Name
			Having sum(case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc else a.AmountDoc*-1 end)>0
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.ExpDate,
			AmountDeb=case when substring(a.Doc,1,2) in ('FC','ND') then a.AmountDoc else 0 end,
			AmountHab=case when substring(a.Doc,1,2) in ('FC','ND') then 0 else a.AmountDoc end,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvinceID=isnull(c.ProvinceID,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			SPersonID=x.SPersonID,SPersonName=isnull(w.Name,'')
			From [sal].[Accounts] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[Invoices] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustomerID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Left Outer Join [sal].[SalesPersons] w On x.SPersonID=w.SPersonID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)<>'RE' and substring(a.Doc,3,1)<>'X'
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@SPersonID=0 or @SPersonID=x.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID='' or @ProvinceID=c.ProvinceID)
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.ExpDate,
			AmountDeb=case when substring(a.Doc,1,2) in ('FC','ND') then a.AmountDoc else 0 end,
			AmountHab=case when substring(a.Doc,1,2) in ('FC','ND') then 0 else a.AmountDoc end,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvinceID=isnull(c.ProvinceID,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			SPersonID=b.SPersonID,SPersonName=isnull(w.Name,'')
			From [sal].[Accounts] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[AdjustmentsAcc] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustomerID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Left Outer Join [sal].[SalesPersons] w On b.SPersonID=w.SPersonID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)<>'RE' and substring(a.Doc,3,1)='X'
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID='' or @ProvinceID=c.ProvinceID)
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.ExpDate,
			AmountDeb=0,AmountHab=a.AmountDoc,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvinceID=isnull(c.ProvinceID,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			SPersonID=b.SPersonID,SPersonName=isnull(w.Name,'')
			From [sal].[Accounts] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[Payments] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustPayID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Left Outer Join [sal].[SalesPersons] w On b.SPersonID=w.SPersonID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)='RE'
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID='' or @ProvinceID=c.ProvinceID)
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Function [sal].[ufnRepAccountsSum]
(
	@CustomerID int,@SPersonID int,
	@CustGroupID int,@CustTypeID tinyint,
	@ProvinceID char(2),@DateEnd char(8),
	@UserLog varchar(20)
)
Returns Table
As
Return
	(
		Select a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvinceID=isnull(c.ProvinceID,''),
			ProvinceName=isnull(c.ProvinceName,''),b.CustTypeID,
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			SPersonID=x.SPersonID,SPersonName=isnull(w.name,''),
			AmountSal=sum(case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end)
			From [sal].[Accounts] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[Invoices] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustomerID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Left Outer Join [sal].[SalesPersons] w On x.SPersonID=w.SPersonID
			Where substring(a.Doc,1,2)<>'RE' and substring(a.Doc,3,1)<>'X'
				and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@SPersonID=0 or @SPersonID=x.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID='' or @ProvinceID=c.ProvinceID)
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
			Group By a.CustomerID,b.Name,c.Name,b.CustTypeID,
				c.ProvinceName,c.ProvinceID,d.Name,z.Name,
				x.SPersonID,w.Name
		Union
		Select a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvinceID=isnull(c.ProvinceID,''),
			ProvinceName=isnull(c.ProvinceName,''),b.CustTypeID,
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			SPersonID=b.SPersonID,SPersonName=isnull(w.name,''),
			AmountSal=sum(case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end)
			From [sal].[Accounts] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[AdjustmentsAcc] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustomerID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Left Outer Join [sal].[SalesPersons] w On b.SPersonID=w.SPersonID
			Where substring(a.Doc,1,2)<>'RE' and substring(a.Doc,3,1)='X'
				and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID='' or @ProvinceID=c.ProvinceID)
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
			Group By a.CustomerID,b.Name,c.Name,b.CustTypeID,
				c.ProvinceName,c.ProvinceID,d.Name,z.Name,
				b.SPersonID,w.Name
		Union
		Select a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvinceID=isnull(c.ProvinceID,''),
			ProvinceName=isnull(c.ProvinceName,''),b.CustTypeID,
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			SPersonID=b.SPersonID,SPersonName=isnull(w.name,''),
			AmountSal=sum((a.AmountDoc-a.AmountPay-a.AmountPan)*-1)
			From [sal].[Accounts] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[Payments] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustPayID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Left Outer Join [sal].[SalesPersons] w On b.SPersonID=w.SPersonID
			Where substring(a.Doc,1,2)='RE'
				and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID='' or @ProvinceID=c.ProvinceID)
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
			Group By a.CustomerID,b.Name,c.Name,b.CustTypeID,
				c.ProvinceName,c.ProvinceID,d.Name,z.Name,
				b.SPersonID,w.Name
)
GO

Create Procedure [sal].[uspRepAccountsSum]
(
	@CustomerID int,@SPersonID int,
	@CustGroupID int,@CustTypeID tinyint,
	@ProvinceID char(2),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select CustomerID,CustomerName,CityName,ProvinceID,ProvinceName,
			SubAccount,CustTypeID,CustTypeName,SPersonID,SPersonName,AmountSal=sum(AmountSal)
			From [sal].[ufnRepAccountsSum](@CustomerID,@SPersonID,@CustGroupID,@CustTypeID,@ProvinceID,@DateEnd,@UserLog)
			Group By CustomerID,CustomerName,CityName,ProvinceID,ProvinceName,
				SubAccount,CustTypeID,CustTypeName,SPersonID,SPersonName
			Having sum(AmountSal)<>0
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
