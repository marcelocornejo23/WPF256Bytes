IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspRepPaymentsDet]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepPaymentsDet]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspRepPaymentsSum]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepPaymentsSum]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspRepPaymentsMen]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepPaymentsMen]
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

Create Procedure [pur].[uspRepPaymentsSum]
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
		Select a.SupplierID,SupplierName=isnull(b.Name,''),
			SuppTypeName=isnull(d.Name,''),InvTypeName=isnull(e.Name,''),
			CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),Amount=sum(a.Amount)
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
			Group By a.SupplierID,b.Name,d.Name,c.Name,e.Name,
				c.ProvCode,c.ProvinceName
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [pur].[uspRepPaymentsMen]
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
		Select SupplierID,SupplierName,
			cityname,provcode,provincename,
			SuppTypeName,InvTypeName,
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
			Select a.SupplierID,SupplierName=isnull(b.Name,''),
				SuppTypeName=isnull(d.Name,''),InvTypeName=isnull(e.Name,''),
				CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
				ProvinceName=isnull(c.ProvinceName,''),
				MesNum=DATEPART(MONTH,a.DocDate),Amount=sum(a.Amount)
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
				Group By a.SupplierID,b.Name,d.Name,e.Name,
					c.Name,c.ProvCode,c.ProvinceName,a.DocDate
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
