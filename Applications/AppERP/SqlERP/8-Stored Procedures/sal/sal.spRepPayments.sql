IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepPaymentsDet]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepPaymentsDet]
GO

Create Procedure [sal].[uspRepPaymentsDet]
(
	@CustomerID int,
	@InvTypeID int,@SPersonID int,
	@GroupID int,@CustTypeID int,
	@ProvinceID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocDate,a.DocLet,a.DocTyp,a.DocPto,a.DocNum,a.StdID,a.Amount,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),CustTypeName=isnull(d.Name,''),
			SPersonName=isnull(f.Name,''),InvTypeName=isnull(g.Name,'')
			From [sal].[Payments] a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[InvTypes] g On b.InvTypeID=g.InvTypeID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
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

