IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepInvoicesDet]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepInvoicesDet]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepInvoicesSum]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepInvoicesSum]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepInvoicesMen]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepInvoicesMen]
GO

Create Procedure [sal].[uspRepInvoicesDet]
(
	@CustomerID int,
	@InvTypeID int,@SPersonID int,
	@GroupID int,@CustTypeID int,
	@ProvinceID int,@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocDate,a.DocLet,a.Doc,a.DocPto,a.DocNum,a.StdID,
			Amount=case when a.Doc='FC' or a.Doc='ND' then a.Amount else a.Amount*-1 end,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),CustTypeName=isnull(e.Name,''),
			SPersonName=isnull(f.Name,''),InvTypeName=isnull(d.Name,'')
			From [sal].[Invoices] a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[InvTypes] d On a.InvTypeID=d.InvTypeID
			Left Outer Join [sal].[CustomerTypes] e On b.CustTypeID=e.CustTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[InvTypes] g On a.InvTypeID=g.InvTypeID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@InvTypeID=0 or @InvTypeID=a.InvTypeID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
				and (rtrim(@Doc)='' or a.Doc=@Doc)
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Procedure [sal].[uspRepInvoicesSum]
(
	@CustomerID int,
	@InvTypeID int,@SPersonID int,
	@GroupID int,@CustTypeID int,
	@ProvinceID int,@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),CustTypeName=isnull(e.Name,''),
			SPersonName=isnull(f.Name,''),InvTypeName=isnull(d.Name,''),
			Amount=sum(case when a.Doc='FC' or a.Doc='ND' then a.Amount else a.Amount*-1 end)
			From [sal].[Invoices] a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[InvTypes] d On a.InvTypeID=d.InvTypeID
			Left Outer Join [sal].[CustomerTypes] e On b.CustTypeID=e.CustTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[InvTypes] g On a.InvTypeID=g.InvTypeID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@InvTypeID=0 or @InvTypeID=a.InvTypeID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
				and (rtrim(@Doc)='' or a.Doc=@Doc)
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
			Group By a.CustomerID,b.Name,c.ProvCode,c.ProvinceName,
				c.Name,d.Name,e.Name,f.Name
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [sal].[uspRepInvoicesMen]
(
	@CustomerID int,
	@InvTypeID int,@SPersonID int,
	@GroupID int,@CustTypeID int,
	@ProvinceID int,@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select CustomerID,CustomerName,
			CityName,ProvCode,
			ProvinceName,CustTypeName,
			SPersonName,InvTypeName,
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
				CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
				ProvinceName=isnull(c.ProvinceName,''),CustTypeName=isnull(e.Name,''),
				SPersonName=isnull(f.Name,''),InvTypeName=isnull(d.Name,''),
				MesNum=DATEPART(MONTH,a.DocDate),
				Amount=sum(case when a.Doc='FC' or a.Doc='ND' then a.Amount else a.Amount*-1 end)
				From [sal].[Invoices] a
				Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
				Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
				Left Outer Join [sal].[InvTypes] d On a.InvTypeID=d.InvTypeID
				Left Outer Join [sal].[CustomerTypes] e On b.CustTypeID=e.CustTypeID
				Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
				Left Outer Join [sal].[InvTypes] g On a.InvTypeID=g.InvTypeID
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				    and (@CustomerID=0 or @CustomerID=a.CustomerID)
					and (@InvTypeID=0 or @InvTypeID=a.InvTypeID)
					and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
					and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
					and (@SPersonID=0 or @SPersonID=b.SPersonID)
					and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
					and (rtrim(@Doc)='' or a.Doc=@Doc)
					and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
				Group By a.CustomerID,b.Name,c.Name,f.Name,d.Name,e.Name,
					c.ProvCode,c.ProvinceName,a.DocDate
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
