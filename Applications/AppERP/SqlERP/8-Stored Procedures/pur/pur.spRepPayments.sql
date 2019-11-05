IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspRepPaymentsDet]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepPaymentsDet]
GO

Create Procedure [pur].[uspRepPaymentsDet]
(
	@SupplierID int,
	@InvTypeID int,@GroupID int,
	@SuppTypeID int,@ProvinceID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocDate,a.DocLet,a.DocTyp,a.DocPto,a.DocNum,a.StdID,
			Amount=a.Amount,a.SupplierID,SupplierName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SuppTypeName=isnull(d.Name,''),InvTypeName=isnull(e.Name,'')
			From [pur].[Payments] a
			Left Outer Join [pur].[vSuppliersBase] b On a.SupplierID=b.SupplierID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
			Left Outer Join [pur].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@GroupID=0 or a.SupplierID In (Select SupplierID From [pur].[ufnGetSupplierGroups](@GroupID)))
				and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
