IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspRepInvoicesDet]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepInvoicesDet]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspRepInvoicesSum]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepInvoicesSum]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspRepInvoicesMen]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepInvoicesMen]
GO

Create Procedure [pur].[uspRepInvoicesDet]
(
	@SupplierID int,
	@InvTypeID tinyint,@PayTypeID tinyint,
	@GroupID tinyint,@SuppTypeID tinyint,
	@ProvinceID tinyint,@Doc char(2),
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

Create Procedure [pur].[uspRepInvoicesSum]
(
	@SupplierID int,
	@InvTypeID tinyint,@PayTypeID tinyint,
	@GroupID tinyint,@SuppTypeID tinyint,
	@ProvinceID tinyint,@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.SupplierID,SupplierName=isnull(b.Name,''),
			a.InvTypeID,InvTypeName=isnull(c.Name,''),
			b.SuppTypeID,SuppTypeName=isnull(d.Name,''),
			CityName=isnull(e.Name,''),	ProvCode=isnull(e.ProvCode,''),
			ProvinceName=isnull(e.ProvinceName,''),
			Amount=sum(case when a.Doc='FC' or a.Doc='ND' then a.Amount else a.Amount*-1 end)
			From [pur].[Invoices] a
			Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
			Left Outer Join [pur].[InvTypes] c On a.InvTypeID=c.InvTypeID
			Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
			Left Outer Join [gen].[vCities] e On b.CityID=e.CityID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@InvTypeID=0 or @InvTypeID=a.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID=0 or @ProvinceID=e.ProvinceID)
				and (@GroupID=0 or a.SupplierID In (Select SupplierID From [pur].[ufnGetSupplierGroups](@GroupID)))
				and (rtrim(@Doc)='' or a.Doc=@Doc)
				and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
			Group By a.SupplierID,b.Name,a.InvTypeID,c.Name,
				b.SuppTypeID,d.Name,e.Name,e.ProvCode,e.ProvinceName
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [pur].[uspRepInvoicesMen]
(
	@SupplierID int,
	@InvTypeID tinyint,@PayTypeID tinyint,
	@GroupID tinyint,@SuppTypeID tinyint,
	@ProvinceID tinyint,@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select SupplierID,SupplierName,
			CityName,ProvCode,ProvinceName,
			InvTypeID,InvTypeName,SuppTypeID,SuppTypeName,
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
				a.InvTypeID,InvTypeName=isnull(c.Name,''),
				b.SuppTypeID,SuppTypeName=isnull(d.Name,''),
				CityName=isnull(e.Name,''),ProvCode=isnull(e.ProvCode,''),
				ProvinceName=isnull(e.ProvinceName,''),
				MesNum=DATEPART(MONTH,a.DocDate),
				Amount=sum(case when a.Doc='FC' or a.Doc='ND' then a.Amount else a.Amount*-1 end)
				From [pur].[Invoices] a
				Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
				Left Outer Join [pur].[InvTypes] c On a.InvTypeID=c.InvTypeID
				Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
				Left Outer Join [gen].[vCities] e On b.CityID=e.CityID
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				    and (@SupplierID=0 or @SupplierID=a.SupplierID)
					and (@InvTypeID=0 or @InvTypeID=a.InvTypeID)
					and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
					and (@ProvinceID=0 or @ProvinceID=e.ProvinceID)
					and (@GroupID=0 or a.SupplierID In (Select SupplierID From [pur].[ufnGetSupplierGroups](@GroupID)))
					and (rtrim(@Doc)='' or a.Doc=@Doc)
					and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
				Group By a.SupplierID,b.Name,a.InvTypeID,c.Name,
					b.SuppTypeID,d.Name,e.Name,e.ProvCode,e.ProvinceName,a.DocDate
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
