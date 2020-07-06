IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepInvoicesDet]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepInvoicesDet]
GO

Create Procedure [sal].[uspRepInvoicesDet]
(
	@CustomerID int,
	@InvTypeID int,@SPersonID int,
	@GroupID int,@CustTypeID int,
	@ProvinceID int,@Doc char(2),
	@StdID char(1),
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
				and (@StdID='' or @StdID=a.StdID)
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
