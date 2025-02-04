IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepAccountsPen]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepAccountsPen]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepAccountsDue]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepAccountsDue]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepAccountsTol]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepAccountsTol]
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

Create Or Alter Procedure [sal].[uspRepAccountsPen]
(
	@CustomerID int,
	@InvTypeID tinyint,@SPersonID tinyint,
	@GroupID int,@CustTypeID tinyint,
	@ProvinceID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,
			DueDays=datediff(day,a.DueDate,GetDate()),
			FinDate=case when substring(a.Doc,1,2)='NC' then a.DueDate else
				case when x.FinDate is null then a.DueDate else x.FinDate end end,
			TolDate=case when substring(a.Doc,1,2)='NC' then a.DueDate else
				dateadd(dd,p.DaysTol,case when x.FinDate is null 
				then a.DueDate else x.FinDate end) end,
			AmountDoc=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc else a.AmountDoc*-1 end,
			AmountPay=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountPay+a.AmountPan 
				else (a.AmountPay+a.AmountPan)*-1 end,
			AmountDeu=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan 
				else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CustInvID=x.CustomerID,x.DiscFinc,
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			InvTypeName=isnull(e.Name,''),
			SPersonID=b.SPersonID,SPersonName=isnull(f.Name,'')
			From [sal].[Accounts] a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[Invoices] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustomerID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Left Outer Join [dbo].[Parameters] p On p.ParameterID=1
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)<>'RE' and substring(a.Doc,3,1)<>'X'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,
			DueDays=datediff(day,a.DueDate,GetDate()),
			FinDate=a.DueDate,TolDate=a.DueDate,
			AmountDoc=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc else a.AmountDoc*-1 end,
			AmountPay=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountPay+a.AmountPan 
				else (a.AmountPay+a.AmountPan)*-1 end,
			AmountDeu=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan 
				else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CustInvID=x.CustomerID,DiscFinc=0,
			CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			InvTypeName=isnull(e.Name,''),
			SPersonID=b.SPersonID,SPersonName=isnull(f.Name,'')
			From [sal].[Accounts] a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[AdjustmentsAcc] x On a.DocID=x.DocID
			Left Outer Join [sal].[Customers] z On x.CustomerID=z.CustomerID
				and x.CustomerID<>a.CustomerID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)<>'RE' and substring(a.Doc,3,1)='X'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,
			DueDays=0,FinDate=a.DueDate,TolDate=a.DueDate,
			AmountDoc=a.AmountDoc*-1,
			AmountPay=(a.AmountPay+a.AmountPan)*-1,
			AmountDeu=(a.AmountDoc-a.AmountPay-a.AmountPan)*-1,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CustInvID=x.CustomerID,DiscFinc=0,
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			InvTypeName=isnull(e.Name,''),
			SPersonID=b.SPersonID,SPersonName=isnull(f.Name,'')
			From [sal].[Accounts] a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[Payments] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustPayID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)='RE'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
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

Create Or Alter  Procedure [sal].[uspRepAccountsDue]
(
	@CustomerID int,
	@InvTypeID tinyint,@SPersonID tinyint,
	@GroupID int,@CustTypeID tinyint,
	@ProvinceID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,
			DueDays=datediff(day,a.DueDate,GetDate()),
			FinDate=case when substring(a.Doc,1,2)='NC' then a.DueDate else
				case when x.FinDate is null then a.DueDate else x.FinDate end end,
			TolDate=case when substring(a.Doc,1,2)='NC' then a.DueDate else
				dateadd(dd,p.DaysTol,case when x.FinDate is null 
				then a.DueDate else x.FinDate end) end,
			AmountDoc=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc else a.AmountDoc*-1 end,
			AmountPay=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountPay+a.AmountPan 
				else (a.AmountPay+a.AmountPan)*-1 end,
			AmountDeu=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan 
				else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CustInvID=x.CustomerID,x.DiscFinc,
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			InvTypeName=isnull(e.Name,''),
			SPersonID=b.SPersonID,SPersonName=isnull(f.Name,'')
			From [sal].[Accounts] a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[Invoices] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustomerID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Left Outer Join [dbo].[Parameters] p On p.ParameterID=1
			Where a.DueDate>=@DateIni and a.DueDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)<>'RE' and substring(a.Doc,3,1)<>'X'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,
			DueDays=datediff(day,a.DueDate,GetDate()),
			FinDate=a.DueDate,TolDate=a.DueDate,
			AmountDoc=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc else a.AmountDoc*-1 end,
			AmountPay=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountPay+a.AmountPan 
				else (a.AmountPay+a.AmountPan)*-1 end,
			AmountDeu=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan 
				else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CustInvID=x.CustomerID,DiscFinc=0,
			CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			InvTypeName=isnull(e.Name,''),
			SPersonID=b.SPersonID,SPersonName=isnull(f.Name,'')
			From [sal].[Accounts] a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[AdjustmentsAcc] x On a.DocID=x.DocID
			Left Outer Join [sal].[Customers] z On x.CustomerID=z.CustomerID
				and x.CustomerID<>a.CustomerID
			Where a.DueDate>=@DateIni and a.DueDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)<>'RE' and substring(a.Doc,3,1)='X'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,
			DueDays=0,FinDate=a.DueDate,TolDate=a.DueDate,
			AmountDoc=a.AmountDoc*-1,
			AmountPay=(a.AmountPay+a.AmountPan)*-1,
			AmountDeu=(a.AmountDoc-a.AmountPay-a.AmountPan)*-1,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CustInvID=x.CustomerID,DiscFinc=0,
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			InvTypeName=isnull(e.Name,''),
			SPersonID=b.SPersonID,SPersonName=isnull(f.Name,'')
			From [sal].[Accounts] a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[Payments] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustPayID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)='RE'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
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

Create Or Alter  Procedure [sal].[uspRepAccountsTol]
(
	@CustomerID int,
	@InvTypeID tinyint,@SPersonID tinyint,
	@GroupID int,@CustTypeID tinyint,
	@ProvinceID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
--EXEC [sal].[uspRepAccountsTol] 18,0,0,0,0,0,'19000101','20250402','MC'
Begin
	Begin Try
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,
			DueDays=datediff(day,a.DueDate,GetDate()),
			FinDate=case when substring(a.Doc,1,2)='NC' then a.DueDate else
				case when x.FinDate is null then a.DueDate else x.FinDate end end,
			TolDate=case when substring(a.Doc,1,2)='NC' then a.DueDate else
				dateadd(dd,p.DaysTol,case when x.FinDate is null 
				then a.DueDate else x.FinDate end) end,
			AmountDoc=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc else a.AmountDoc*-1 end,
			AmountPay=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountPay+a.AmountPan 
				else (a.AmountPay+a.AmountPan)*-1 end,
			AmountDeu=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan 
				else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CustInvID=x.CustomerID,x.DiscFinc,
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			InvTypeName=isnull(e.Name,''),
			SPersonID=b.SPersonID,SPersonName=isnull(f.Name,'')
			From [sal].[Accounts] a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[Invoices] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustomerID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Left Outer Join [dbo].[Parameters] p On p.ParameterID=1
			Where x.FinDate>=@DateIni and x.FinDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)<>'RE' and substring(a.Doc,3,1)<>'X'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
		Union
		Select a.Doc,Note=a.State,a.DocDate,
			DueDate=a.DueDate,DueDays=datediff(day,a.DueDate,GetDate()),
			FinDate=a.DueDate,TolDate=a.DueDate,
			AmountDoc=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc else a.AmountDoc*-1 end,
			AmountPay=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountPay+a.AmountPan 
				else (a.AmountPay+a.AmountPan)*-1 end,
			AmountDeu=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan 
				else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CustInvID=x.CustomerID,DiscFinc=0,
			CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			InvTypeName=isnull(e.Name,''),
			SPersonID=b.SPersonID,SPersonName=isnull(f.Name,'')
			From [sal].[Accounts] a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[AdjustmentsAcc] x On a.DocID=x.DocID
			Left Outer Join [sal].[Customers] z On x.CustomerID=z.CustomerID
				and x.CustomerID<>a.CustomerID
			Where a.DueDate>=@DateIni and a.DueDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)<>'RE' and substring(a.Doc,3,1)='X'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,DueDays=0,
		    FinDate=a.DueDate,TolDate=a.DueDate,
			AmountDoc=a.AmountDoc*-1,
			AmountPay=(a.AmountPay+a.AmountPan)*-1,
			AmountDeu=(a.AmountDoc-a.AmountPay-a.AmountPan)*-1,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CustInvID=x.CustomerID,DiscFinc=0,
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			InvTypeName=isnull(e.Name,''),
			SPersonID=b.SPersonID,SPersonName=isnull(f.Name,'')
			From [sal].[Accounts] a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[Payments] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustPayID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)='RE'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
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

Create Procedure [sal].[uspRepAccountsBal]
(
	@CustomerID int,
	@InvTypeID tinyint,@SPersonID tinyint,
	@GroupID int,@CustTypeID tinyint,
	@ProvinceID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select Doc='SALDO ANTERIOR',Note='',
			DocDate=dateadd(dd,-1,@DateIni),DueDate=dateadd(dd,-1,@DateIni),
			AmountDeb=sum(case when substring(a.Doc,1,2) in ('FC','ND') then a.AmountDoc else a.AmountPan end),
			AmountHab=sum(case when substring(a.Doc,1,2) in ('FC','ND') then a.AmountPan else a.AmountDoc end),
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			InvTypeName=isnull(e.Name,''),SPersonName=isnull(f.Name,'')
			From [sal].[Accounts] a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[Invoices] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustomerID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Where a.DocDate<@DateIni
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
			Group By a.CustomerID,b.Name,c.Name,
				c.ProvinceName,c.ProvCode,d.Name,e.Name,f.Name,z.Name
			Having sum(case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc else a.AmountDoc*-1 end)>0
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,
			AmountDeb=case when substring(a.Doc,1,2) in ('FC','ND') then a.AmountDoc else a.AmountPan end,
			AmountHab=case when substring(a.Doc,1,2) in ('FC','ND') then a.AmountPan else a.AmountDoc end,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			InvTypeName=isnull(e.Name,''),SPersonName=isnull(f.Name,'')
			From [sal].[Accounts] a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[Invoices] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustomerID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)<>'RE'and substring(a.Doc,3,1)<>'X'
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,
			AmountDeb=case when substring(a.Doc,1,2) in ('FC','ND') then a.AmountDoc else a.AmountPan end,
			AmountHab=case when substring(a.Doc,1,2) in ('FC','ND') then a.AmountPan else a.AmountDoc end,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			InvTypeName=isnull(e.Name,''),SPersonName=isnull(f.Name,'')
			From [sal].[Accounts] a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[AdjustmentsAcc] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustomerID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)<>'RE'and substring(a.Doc,3,1)='X'
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,
			AmountDeb=a.AmountPan,AmountHab=a.AmountDoc,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			InvTypeName=isnull(e.Name,''),SPersonName=isnull(f.Name,'')
			From [sal].[Accounts] a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[Payments] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustPayID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)='RE'
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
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

Create Function [sal].[ufnRepAccountsSum]
(
	@CustomerID int,
	@InvTypeID tinyint,@SPersonID tinyint,
	@GroupID int,@CustTypeID tinyint,
	@ProvinceID tinyint,@DateEnd char(8),
	@UserLog varchar(20)
)
Returns Table
As
Return
	(
		Select a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			InvTypeName=isnull(e.Name,''),SPersonName=isnull(f.Name,''),
			AmountSal=sum(case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end)
			From [sal].[Accounts] a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[Invoices] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustomerID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Where substring(a.Doc,1,2)<>'RE' and substring(a.Doc,3,1)<>'X'
				and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
			Group By a.CustomerID,b.Name,c.Name,b.CustTypeID,
				c.ProvinceName,c.ProvCode,d.Name,e.Name,f.Name,z.Name
		Union
		Select a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			InvTypeName=isnull(e.Name,''),SPersonName=isnull(f.Name,''),
			AmountSal=sum(case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end)
			From [sal].[Accounts] a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[AdjustmentsAcc] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustomerID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Where substring(a.Doc,1,2)<>'RE' and substring(a.Doc,3,1)='X'
				and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
			Group By a.CustomerID,b.Name,c.Name,
				c.ProvinceName,c.ProvCode,d.Name,e.Name,f.Name,z.Name
		Union
		Select a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			InvTypeName=isnull(e.Name,''),SPersonName=isnull(f.Name,''),
			AmountSal=sum((a.AmountDoc-a.AmountPay-a.AmountPan)*-1)
			From [sal].[Accounts] a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[Payments] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustPayID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Where substring(a.Doc,1,2)='RE'
				and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
			Group By a.CustomerID,b.Name,c.Name,b.CustTypeID,
				c.ProvinceName,c.ProvCode,d.Name,e.Name,f.Name,z.Name
)
GO

Create Procedure [sal].[uspRepAccountsSum]
(
	@CustomerID int,
	@InvTypeID tinyint,@SPersonID tinyint,
	@GroupID int,@CustTypeID tinyint,
	@ProvinceID tinyint,@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select CustomerID,CustomerName,CityName,ProvCode,ProvinceName,
			SubAccount,InvTypeName,SPersonName,CustTypeName,AmountSal=sum(AmountSal)
			From [sal].[ufnRepAccountsSum](@CustomerID,@InvTypeID,@SPersonID,@GroupID,@CustTypeID,@ProvinceID,@DateEnd,@UserLog)
			Group By CustomerID,CustomerName,CityName,ProvCode,ProvinceName,
				SubAccount,InvTypeName,SPersonName,CustTypeName
			Having sum(AmountSal)<>0
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS(SELECT 1 from sys.views where name='vAccRel' and type='v')
	DROP VIEW [sal].[vAccRel]
GO
Create View [sal].[vAccRel]
As
Select a.*,DocDateD=b.DocDate,DocDateC=c.DocDate
	From [sal].[AccRel] a
	Left Outer Join [sal].[Accounts] b On a.DocIDD=b.DocID
	Left Outer Join [sal].[Accounts] c On a.DocIDC=c.DocID
GO

IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[sal].[ufnRepAccountsHis]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [sal].[ufnRepAccountsHis]
GO
Create Function [sal].[ufnRepAccountsHis]
(
	@DateIni char(8),@DateEnd char(8)
)
Returns Table
As
Return
(	
	Select a.DocID,a.Doc,a.DocDate,a.DueDate,a.CustomerID,a.AmountDoc,a.AmountPan,
		AmountPay=isnull(sum(b.Amount),0),
		State=case when a.AmountDoc-a.AmountPan-isnull(sum(b.Amount),0)=0 then 'X' else ' ' end
		From [sal].[Accounts] a
		Left Outer Join [sal].[vAccRel] b On a.DocID=b.DocIDD and b.DocDateC<dateadd(dd,1,@DateEnd)
		Where substring(a.Doc,1,2) in ('FC','ND') 
			and a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		Group By a.DocID,a.Doc,a.DocDate,a.DueDate,a.CustomerID,a.AmountDoc,a.AmountPan
	Union
	Select a.DocID,a.Doc,a.DocDate,a.DueDate,a.CustomerID,a.AmountDoc,a.AmountPan,
		AmountPay=isnull(sum(b.Amount),0),
		State=case when a.AmountDoc-a.AmountPan-isnull(sum(b.Amount),0)=0 then 'X' else ' ' end
		From [sal].[Accounts] a
		Left Outer Join [sal].[vAccRel] b On a.DocID=b.DocIDC and b.DocDateD<dateadd(dd,1,@DateEnd)
		Where substring(a.Doc,1,2) in ('NC','RE') 
			and a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		Group By a.DocID,a.Doc,a.DocDate,a.DueDate,a.CustomerID,a.AmountDoc,a.AmountPan
)
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepAccountsHis]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepAccountsHis]
GO
Create Procedure [sal].[uspRepAccountsHis]
(
	@CustomerID int,
	@InvTypeID tinyint,@SPersonID tinyint,
	@GroupID int,@CustTypeID tinyint,
	@ProvinceID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,
			DueDays=datediff(day,a.DueDate,GetDate()),
			AmountDoc=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc else a.AmountDoc*-1 end,
			AmountPay=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountPay+a.AmountPan 
				else (a.AmountPay+a.AmountPan)*-1 end,
			AmountDeu=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan 
				else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CustInvID=x.CustomerID,x.DiscFinc,
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			InvTypeName=isnull(e.Name,''),SPersonName=isnull(f.Name,'')
			From [sal].[ufnRepAccountsHis](@DateIni,@DateEnd) a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[Invoices] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustomerID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)<>'RE' and substring(a.Doc,3,1)<>'X'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,
			DueDays=datediff(day,a.DueDate,GetDate()),
			AmountDoc=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc else a.AmountDoc*-1 end,
			AmountPay=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountPay+a.AmountPan 
				else (a.AmountPay+a.AmountPan)*-1 end,
			AmountDeu=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan 
				else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CustInvID=x.CustomerID,DiscFinc=0,
			CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			InvTypeName=isnull(e.Name,''),SPersonName=isnull(f.Name,'')
			From [sal].[ufnRepAccountsHis](@DateIni,@DateEnd) a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[AdjustmentsAcc] x On a.DocID=x.DocID
			Left Outer Join [sal].[Customers] z On x.CustomerID=z.CustomerID
				and x.CustomerID<>a.CustomerID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)<>'RE' and substring(a.Doc,3,1)='X'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,
			DueDays=0,
			AmountDoc=a.AmountDoc*-1,
			AmountPay=(a.AmountPay+a.AmountPan)*-1,
			AmountDeu=(a.AmountDoc-a.AmountPay-a.AmountPan)*-1,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CustInvID=x.CustomerID,DiscFinc=0,
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			InvTypeName=isnull(e.Name,''),SPersonName=isnull(f.Name,'')
			From [sal].[ufnRepAccountsHis](@DateIni,@DateEnd) a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[Payments] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustPayID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)='RE'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepAccountsSuh]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepAccountsSuh]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[sal].[ufnRepAccountsSuh]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [sal].[ufnRepAccountsSuh]
GO

Create Function [sal].[ufnRepAccountsSuh]
(
	@CustomerID int,
	@InvTypeID tinyint,@SPersonID tinyint,
	@GroupID int,@CustTypeID tinyint,
	@ProvinceID tinyint,@DateEnd char(8),
	@UserLog varchar(20)
)
Returns Table
As
Return
	(
		Select a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			InvTypeName=isnull(e.Name,''),SPersonName=isnull(f.Name,''),
			AmountSal=sum(case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end)
			From [sal].[ufnRepAccountsHis]('19010101',@DateEnd) a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[Invoices] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustomerID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Where substring(a.Doc,1,2)<>'RE' and substring(a.Doc,3,1)<>'X'
				and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
			Group By a.CustomerID,b.Name,c.Name,b.CustTypeID,
				c.ProvinceName,c.ProvCode,d.Name,e.Name,f.Name,z.Name
		Union
		Select a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			InvTypeName=isnull(e.Name,''),SPersonName=isnull(f.Name,''),
			AmountSal=sum(case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end)
			From [sal].[ufnRepAccountsHis]('19010101',@DateEnd) a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[AdjustmentsAcc] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustomerID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Where substring(a.Doc,1,2)<>'RE' and substring(a.Doc,3,1)='X'
				and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
			Group By a.CustomerID,b.Name,c.Name,
				c.ProvinceName,c.ProvCode,d.Name,e.Name,f.Name,z.Name
		Union
		Select a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SubAccount=isnull(z.Name,''),CustTypeName=isnull(d.Name,''),
			InvTypeName=isnull(e.Name,''),SPersonName=isnull(f.Name,''),
			AmountSal=sum((a.AmountDoc-a.AmountPay-a.AmountPan)*-1)
			From [sal].[ufnRepAccountsHis]('19010101',@DateEnd) a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[Payments] x On a.DocID=x.DocID
			Left Outer Join [sal].[SubAccounts] y On a.CustomerID=y.CustomerID
				and x.CustPayID=y.CustPayID
			Left Outer Join [sal].[Customers] z On y.CustPayID=z.CustomerID
			Where substring(a.Doc,1,2)='RE'
				and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
			Group By a.CustomerID,b.Name,c.Name,b.CustTypeID,
				c.ProvinceName,c.ProvCode,d.Name,e.Name,f.Name,z.Name
)
GO

Create Procedure [sal].[uspRepAccountsSuh]
(
	@CustomerID int,
	@InvTypeID tinyint,@SPersonID tinyint,
	@GroupID int,@CustTypeID tinyint,
	@ProvinceID tinyint,@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select CustomerID,CustomerName,CityName,ProvCode,ProvinceName,
			SubAccount,InvTypeName,SPersonName,CustTypeName,AmountSal=sum(AmountSal)
			From [sal].[ufnRepAccountsSuh](@CustomerID,@InvTypeID,@SPersonID,@GroupID,@CustTypeID,@ProvinceID,@DateEnd,@UserLog)
			Group By CustomerID,CustomerName,CityName,ProvCode,ProvinceName,
				SubAccount,InvTypeName,SPersonName,CustTypeName
			Having sum(AmountSal)<>0
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO





