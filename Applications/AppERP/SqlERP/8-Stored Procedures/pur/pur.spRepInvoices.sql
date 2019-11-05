IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspRepInvoicesDet]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepInvoicesDet]
GO

Create Procedure [pur].[uspRepInvoicesDet]
(
	@SupplierID int,@InvTypeID int,
	@GroupID int,@SuppTypeID int,
	@ProvinceID int,@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocDate,a.DocLet,a.Doc,a.DocPto,a.DocNum,a.StdID,
			Amount=case when a.Doc='FC' or a.Doc='ND' then a.Amount else a.Amount*-1 end,
			a.SupplierID,SupplierName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),
			InvTypeName=isnull(d.Name,''),SuppTypeName=isnull(e.Name,'')
			From [pur].[Invoices] a
			Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [pur].[InvTypes] d On a.InvTypeID=d.InvTypeID
			Left Outer Join [pur].[SupplierTypes] e On b.SuppTypeID=e.SuppTypeID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@InvTypeID=0 or @InvTypeID=a.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.SupplierID In (Select SupplierID From [pur].[ufnGetSupplierGroups](@GroupID)))
				and (rtrim(@Doc)='' or a.Doc=@Doc)
				and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

