IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepPaymentsDet]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepPaymentsDet]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepPaymentsSum]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepPaymentsSum]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepPaymentsMen]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepPaymentsMen]
GO

Create Procedure [sal].[uspRepPaymentsDet]
(
	@CustomerID int,@SPersonID int,@GroupID tinyint,
	@CustTypeID tinyint,@ProvinceID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocDate,a.DocLet,a.DocTyp,a.DocPto,a.DocNum,a.StdID,a.Amount,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			b.SPersonID,SPersonName=isnull(w.Name,''),
			CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),CustTypeName=isnull(d.Name,'')
			From [sal].[Payments] a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[SalesPersons] w On b.SPersonID=w.SPersonID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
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

Create Procedure [sal].[uspRepPaymentsSum]
(
	@CustomerID int,@SPersonID int,@GroupID tinyint,
	@CustTypeID tinyint,@ProvinceID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.CustomerID,CustomerName=isnull(b.Name,''),
			b.SPersonID,SPersonName=isnull(w.Name,''),
			b.CustTypeID,CustTypeName=isnull(d.Name,''),
			CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),Amount=sum(a.Amount)
			From [sal].[Payments] a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[SalesPersons] w On b.SPersonID=w.SPersonID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
			Group By a.CustomerID,b.Name,
				b.SPersonID,w.Name,b.CustTypeID,d.Name,
				c.Name,c.ProvCode,c.ProvinceName
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [sal].[uspRepPaymentsMen]
(
	@CustomerID int,@SPersonID int,@GroupID tinyint,
	@CustTypeID tinyint,@ProvinceID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select CustomerID,CustomerName,SPersonID,SPersonName,
			CityName,ProvCode,ProvinceName,
			CustTypeID,CustTypeName,
			ENE=case when [01] is null then 0 else [01] end,
			FEB=case when [02] is null then 0 else [02] end,
			MAR=case when [03] is null then 0 else [03] end,
			ABR=case when [04] is null then 0 else [04] end,
			MAY=case when [05] is null then 0 else [05] end,
			JUN=case when [06] is null then 0 else [06] end,
			JUL=case when [07] is null then 0 else [07] end,
			AGO=case when [08] is null then 0 else [08] end,
			SEP=case when [09] is null then 0 else [09] end,
			OCT=case when [10] is null then 0 else [10] end,
			NOV=case when [11] is null then 0 else [11] end,
			DIC=case when [12] is null then 0 else [12] end
			From (
			Select a.CustomerID,CustomerName=isnull(b.Name,''),
				b.SPersonID,SPersonName=isnull(w.Name,''),
				b.CustTypeID,CustTypeName=isnull(d.Name,''),
				CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
				ProvinceName=isnull(c.ProvinceName,''),
				MesNum=DATEPART(MONTH,a.DocDate),Amount=sum(a.Amount)
				From [sal].[Payments] a
				Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
				Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
				Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
				Left Outer Join [sal].[SalesPersons] w On b.SPersonID=w.SPersonID
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				    and (@CustomerID=0 or @CustomerID=a.CustomerID)
					and (@SPersonID=0 or @SPersonID=b.SPersonID)
					and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
					and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
					and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
					and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
				Group By a.CustomerID,b.Name,b.SPersonID,w.Name,
					b.CustTypeID,d.Name,c.Name,c.ProvCode,c.ProvinceName,a.DocDate
					) v PIVOT (Sum(Amount) For MesNum
					In ([01],[02],[03],[04],[05],[06],
					[07],[08],[09],[10],[11],[12])) as PT
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
