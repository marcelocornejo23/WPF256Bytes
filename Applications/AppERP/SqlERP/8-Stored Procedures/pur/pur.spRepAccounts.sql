IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspRepAccountsPen]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepAccountsPen]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspRepAccountsExp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepAccountsExp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspRepAccountsBal]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepAccountsBal]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspRepAccountsSum]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepAccountsSum]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pur].[ufnRepAccountsSum]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [pur].[ufnRepAccountsSum]
GO

Create Procedure [pur].[uspRepAccountsPen]
(
	@SupplierID int,@InvTypeID tinyint,
	@GroupID int,@SuppTypeID tinyint,
	@ProvinceID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,
			ExpDays=datediff(day,a.DueDate,GetDate()),
			AmountDoc=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc else a.AmountDoc*-1 end,
			AmountPay=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountPay+a.AmountPan 
				else (a.AmountPay+a.AmountPan)*-1 end,
			AmountDeu=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan 
				else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end,
			a.SupplierID,SupplierName=isnull(b.Name,''),
			SuppInvID=x.SupplierID,
			CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),SubAccount=isnull(z.Name,''),
			SuppTypeName=isnull(d.Name,''),InvTypeName=isnull(e.Name,'')
			From [pur].[Accounts] a
			Left Outer Join [pur].[vSuppliersBase] b On a.SupplierID=b.SupplierID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
			Left Outer Join [pur].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [pur].[Invoices] x On a.DocID=x.DocID
			Left Outer Join [pur].[SubAccounts] y On a.SupplierID=y.SupplierID
				and x.SupplierID=y.SuppPayID
			Left Outer Join [pur].[Suppliers] z On y.SuppPayID=z.SupplierID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)<>'OP' and substring(a.Doc,3,1)<>'X'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.SupplierID In (Select SupplierID From [pur].[ufnGetSupplierGroups](@GroupID)))
				and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,
			ExpDays=datediff(day,a.DueDate,GetDate()),
			AmountDoc=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc else a.AmountDoc*-1 end,
			AmountPay=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountPay+a.AmountPan 
				else (a.AmountPay+a.AmountPan)*-1 end,
			AmountDeu=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan 
				else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end,
			a.SupplierID,SupplierName=isnull(b.Name,''),
			SuppInvID=x.SupplierID,
			CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),SubAccount=isnull(z.Name,''),
			SuppTypeName=isnull(d.Name,''),InvTypeName=isnull(e.Name,'')
			From [pur].[Accounts] a
			Left Outer Join [pur].[vSuppliersBase] b On a.SupplierID=b.SupplierID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
			Left Outer Join [pur].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [pur].[AdjustmentsAcc] x On a.DocID=x.DocID
			Left Outer Join [pur].[SubAccounts] y On a.SupplierID=y.SupplierID
				and x.SupplierID=y.SuppPayID
			Left Outer Join [pur].[Suppliers] z On y.SuppPayID=z.SupplierID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)<>'OP' and substring(a.Doc,3,1)='X'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.SupplierID In (Select SupplierID From [pur].[ufnGetSupplierGroups](@GroupID)))
				and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,
			ExpDays=0,
			AmountDoc=a.AmountDoc*-1,
			AmountPay=(a.AmountPay+a.AmountPan)*-1,
			AmountDeu=(a.AmountDoc-a.AmountPay-a.AmountPan)*-1,
			a.SupplierID,SupplierName=isnull(b.Name,''),
			SuppInvID=x.SupplierID,
			CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),SubAccount=isnull(z.Name,''),
			SuppTypeName=isnull(d.Name,''),InvTypeName=isnull(e.Name,'')
			From [pur].[Accounts] a
			Left Outer Join [pur].[vSuppliersBase] b On a.SupplierID=b.SupplierID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
			Left Outer Join [pur].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [pur].[Payments] x On a.DocID=x.DocID
			Left Outer Join [pur].[SubAccounts] y On a.SupplierID=y.SupplierID
				and x.SuppPayID=y.SuppPayID
			Left Outer Join [pur].[Suppliers] z On y.SuppPayID=z.SupplierID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)='OP'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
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

Create Procedure [pur].[uspRepAccountsExp]
(
	@SupplierID int,@InvTypeID tinyint,
	@GroupID int,@SuppTypeID tinyint,
	@ProvinceID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,
			ExpDays=datediff(day,a.DueDate,GetDate()),
			AmountDoc=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc else a.AmountDoc*-1 end,
			AmountPay=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountPay+a.AmountPan 
				else (a.AmountPay+a.AmountPan)*-1 end,
			AmountDeu=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan 
				else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end,
			a.SupplierID,SupplierName=isnull(b.Name,''),
			SuppInvID=x.SupplierID,
			CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),SubAccount=isnull(z.Name,''),
			SuppTypeName=isnull(d.Name,''),InvTypeName=isnull(e.Name,'')
			From [pur].[Accounts] a
			Left Outer Join [pur].[vSuppliersBase] b On a.SupplierID=b.SupplierID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
			Left Outer Join [pur].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [pur].[Invoices] x On a.DocID=x.DocID
			Left Outer Join [pur].[SubAccounts] y On a.SupplierID=y.SupplierID
				and x.SupplierID=y.SuppPayID
			Left Outer Join [pur].[Suppliers] z On y.SuppPayID=z.SupplierID
			Where a.DueDate>=@DateIni and a.DueDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)<>'OP' and substring(a.Doc,3,1)<>'X'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.SupplierID In (Select SupplierID From [pur].[ufnGetSupplierGroups](@GroupID)))
				and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,
			ExpDays=datediff(day,a.DueDate,GetDate()),
			AmountDoc=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc else a.AmountDoc*-1 end,
			AmountPay=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountPay+a.AmountPan 
				else (a.AmountPay+a.AmountPan)*-1 end,
			AmountDeu=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan 
				else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end,
			a.SupplierID,SupplierName=isnull(b.Name,''),
			SuppInvID=x.SupplierID,
			CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),SubAccount=isnull(z.Name,''),
			SuppTypeName=isnull(d.Name,''),InvTypeName=isnull(e.Name,'')
			From [pur].[Accounts] a
			Left Outer Join [pur].[vSuppliersBase] b On a.SupplierID=b.SupplierID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
			Left Outer Join [pur].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [pur].[AdjustmentsAcc] x On a.DocID=x.DocID
			Left Outer Join [pur].[SubAccounts] y On a.SupplierID=y.SupplierID
				and x.SupplierID=y.SuppPayID
			Left Outer Join [pur].[Suppliers] z On y.SuppPayID=z.SupplierID
			Where a.DueDate>=@DateIni and a.DueDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)<>'OP' and substring(a.Doc,3,1)='X'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.SupplierID In (Select SupplierID From [pur].[ufnGetSupplierGroups](@GroupID)))
				and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,
			ExpDays=0,
			AmountDoc=a.AmountDoc*-1,
			AmountPay=(a.AmountPay+a.AmountPan)*-1,
			AmountDeu=(a.AmountDoc-a.AmountPay-a.AmountPan)*-1,
			a.SupplierID,SupplierName=isnull(b.Name,''),
			SuppInvID=x.SupplierID,
			CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),SubAccount=isnull(z.Name,''),
			SuppTypeName=isnull(d.Name,''),InvTypeName=isnull(e.Name,'')
			From [pur].[Accounts] a
			Left Outer Join [pur].[vSuppliersBase] b On a.SupplierID=b.SupplierID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
			Left Outer Join [pur].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [pur].[Payments] x On a.DocID=x.DocID
			Left Outer Join [pur].[SubAccounts] y On a.SupplierID=y.SupplierID
				and x.SuppPayID=y.SuppPayID
			Left Outer Join [pur].[Suppliers] z On y.SuppPayID=z.SupplierID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)='OP'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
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

Create Procedure [pur].[uspRepAccountsBal]
(
	@SupplierID int,@InvTypeID tinyint,
	@GroupID int,@SuppTypeID tinyint,
	@ProvinceID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select Doc='SALDO ANTERIOR',Note='',
			DocDate=dateadd(dd,-1,@DateIni),DueDate=dateadd(dd,-1,@DateIni),
			AmountHab=sum(case when substring(a.Doc,1,2) in ('FC','ND') then a.AmountDoc else a.AmountPan end),
			AmountDeb=sum(case when substring(a.Doc,1,2) in ('FC','ND') then a.AmountPan else a.AmountDoc end),
			a.SupplierID,SupplierName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),SubAccount=isnull(z.Name,''),
			SuppTypeName=isnull(d.Name,''),InvTypeName=isnull(e.Name,'')
			From [pur].[Accounts] a
			Left Outer Join [pur].[vSuppliersBase] b On a.SupplierID=b.SupplierID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
			Left Outer Join [pur].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [pur].[Invoices] x On a.DocID=x.DocID
			Left Outer Join [pur].[SubAccounts] y On a.SupplierID=y.SupplierID
				and x.SupplierID=y.SuppPayID
			Left Outer Join [pur].[Suppliers] z On y.SuppPayID=z.SupplierID
			Where a.DocDate<@DateIni
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.SupplierID In (Select SupplierID From [pur].[ufnGetSupplierGroups](@GroupID)))
				and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
			Group By a.SupplierID,b.Name,c.Name,
				c.ProvinceName,c.ProvCode,d.Name,e.Name,z.Name
			Having sum(case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc else a.AmountDoc*-1 end)>0
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,
			AmountHab=case when substring(a.Doc,1,2) in ('FC','ND') then a.AmountDoc else a.AmountPan end,
			AmountDeb=case when substring(a.Doc,1,2) in ('FC','ND') then a.AmountPan else a.AmountDoc end,
			a.SupplierID,SupplierName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),SubAccount=isnull(z.Name,''),
			SuppTypeName=isnull(d.Name,''),InvTypeName=isnull(e.Name,'')
			From [pur].[Accounts] a
			Left Outer Join [pur].[vSuppliersBase] b On a.SupplierID=b.SupplierID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
			Left Outer Join [pur].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [pur].[Invoices] x On a.DocID=x.DocID
			Left Outer Join [pur].[SubAccounts] y On a.SupplierID=y.SupplierID
				and x.SupplierID=y.SuppPayID
			Left Outer Join [pur].[Suppliers] z On y.SuppPayID=z.SupplierID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)<>'OP' and substring(a.Doc,3,1)<>'X'
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.SupplierID In (Select SupplierID From [pur].[ufnGetSupplierGroups](@GroupID)))
				and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,
			AmountHab=case when substring(a.Doc,1,2) in ('FC','ND') then a.AmountDoc else a.AmountPan end,
			AmountDeb=case when substring(a.Doc,1,2) in ('FC','ND') then a.AmountPan else a.AmountDoc end,
			a.SupplierID,SupplierName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),SubAccount=isnull(z.Name,''),
			SuppTypeName=isnull(d.Name,''),InvTypeName=isnull(e.Name,'')
			From [pur].[Accounts] a
			Left Outer Join [pur].[vSuppliersBase] b On a.SupplierID=b.SupplierID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
			Left Outer Join [pur].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [pur].[AdjustmentsAcc] x On a.DocID=x.DocID
			Left Outer Join [pur].[SubAccounts] y On a.SupplierID=y.SupplierID
				and x.SupplierID=y.SuppPayID
			Left Outer Join [pur].[Suppliers] z On y.SuppPayID=z.SupplierID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)<>'OP' and substring(a.Doc,3,1)='X'
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.SupplierID In (Select SupplierID From [pur].[ufnGetSupplierGroups](@GroupID)))
				and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,
			AmountHab=a.AmountPan,AmountDeb=a.AmountDoc,
			a.SupplierID,SupplierName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),SubAccount=isnull(z.Name,''),
			SuppTypeName=isnull(d.Name,''),InvTypeName=isnull(e.Name,'')
			From [pur].[Accounts] a
			Left Outer Join [pur].[vSuppliersBase] b On a.SupplierID=b.SupplierID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
			Left Outer Join [pur].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [pur].[Payments] x On a.DocID=x.DocID
			Left Outer Join [pur].[SubAccounts] y On a.SupplierID=y.SupplierID
				and x.SuppPayID=y.SuppPayID
			Left Outer Join [pur].[Suppliers] z On y.SuppPayID=z.SupplierID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)='OP'
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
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

Create Function [pur].[ufnRepAccountsSum]
(
	@SupplierID int,@InvTypeID tinyint,
	@GroupID int,@SuppTypeID tinyint,
	@ProvinceID tinyint,@DateEnd char(8),
	@UserLog varchar(20)
)
Returns Table
As
Return
	(
		Select a.SupplierID,SupplierName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),SubAccount=isnull(z.Name,''),
			SuppTypeName=isnull(d.Name,''),InvTypeName=isnull(e.Name,''),
			AmountSal=sum(case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end)
			From [pur].[Accounts] a
			Left Outer Join [pur].[vSuppliersBase] b On a.SupplierID=b.SupplierID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
			Left Outer Join [pur].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [pur].[Invoices] x On a.DocID=x.DocID
			Left Outer Join [pur].[SubAccounts] y On a.SupplierID=y.SupplierID
				and x.SupplierID=y.SuppPayID
			Left Outer Join [pur].[Suppliers] z On y.SuppPayID=z.SupplierID
			Where substring(a.Doc,1,2)<>'OP' and substring(a.Doc,3,1)<>'X'
				and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.SupplierID In (Select SupplierID From [pur].[ufnGetSupplierGroups](@GroupID)))
				and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
			Group By a.SupplierID,b.Name,c.Name,
				c.ProvinceName,c.ProvCode,d.Name,e.Name,z.Name
		Union
		Select a.SupplierID,SupplierName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),SubAccount=isnull(z.Name,''),
			SuppTypeName=isnull(d.Name,''),InvTypeName=isnull(e.Name,''),
			AmountSal=sum(case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end)
			From [pur].[Accounts] a
			Left Outer Join [pur].[vSuppliersBase] b On a.SupplierID=b.SupplierID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
			Left Outer Join [pur].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [pur].[AdjustmentsAcc] x On a.DocID=x.DocID
			Left Outer Join [pur].[SubAccounts] y On a.SupplierID=y.SupplierID
				and x.SupplierID=y.SuppPayID
			Left Outer Join [pur].[Suppliers] z On y.SuppPayID=z.SupplierID
			Where substring(a.Doc,1,2)<>'OP' and substring(a.Doc,3,1)='X'
				and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.SupplierID In (Select SupplierID From [pur].[ufnGetSupplierGroups](@GroupID)))
				and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
			Group By a.SupplierID,b.Name,c.Name,
				c.ProvinceName,c.ProvCode,d.Name,e.Name,z.Name
		Union
		Select a.SupplierID,SupplierName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),SubAccount=isnull(z.Name,''),
			SuppTypeName=isnull(d.Name,''),InvTypeName=isnull(e.Name,''),
			AmountSal=sum((a.AmountDoc-a.AmountPay-a.AmountPan)*-1)
			From [pur].[Accounts] a
			Left Outer Join [pur].[vSuppliersBase] b On a.SupplierID=b.SupplierID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
			Left Outer Join [pur].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [pur].[Payments] x On a.DocID=x.DocID
			Left Outer Join [pur].[SubAccounts] y On a.SupplierID=y.SupplierID
				and x.SuppPayID=y.SuppPayID
			Left Outer Join [pur].[Suppliers] z On y.SuppPayID=z.SupplierID
			Where substring(a.Doc,1,2)='OP'
				and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.SupplierID In (Select SupplierID From [pur].[ufnGetSupplierGroups](@GroupID)))
				and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
			Group By a.SupplierID,b.Name,c.Name,
				c.ProvinceName,c.ProvCode,d.Name,e.Name,z.Name
)
GO

Create Procedure [pur].[uspRepAccountsSum]
(
	@SupplierID int,@InvTypeID tinyint,
	@GroupID int,@SuppTypeID tinyint,
	@ProvinceID tinyint,@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select SupplierID,SupplierName,CityName,ProvCode,ProvinceName,
			SubAccount,SuppTypeName,InvTypeName,
			AmountSal=sum(AmountSal)
			From [pur].[ufnRepAccountsSum](@SupplierID,@InvTypeID,@GroupID,@SuppTypeID,@ProvinceID,@DateEnd,@UserLog)
			Group By SupplierID,SupplierName,CityName,ProvCode,ProvinceName,
				SubAccount,SuppTypeName,InvTypeName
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
	DROP VIEW [pur].[vAccRel]
GO
Create View [pur].[vAccRel]
As
Select a.*,DocDateD=b.DocDate,DocDateC=c.DocDate
	From [pur].[AccRel] a
	Left Outer Join [pur].[Accounts] b On a.DocIDD=b.DocID
	Left Outer Join [pur].[Accounts] c On a.DocIDC=c.DocID
GO

IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pur].[ufnRepAccountsHis]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [pur].[ufnRepAccountsHis]
GO
Create Function [pur].[ufnRepAccountsHis]
(
	@DateIni char(8),@DateEnd char(8)
)
Returns Table
As
Return
(	
	Select a.DocID,a.Doc,a.DocDate,a.DueDate,a.SupplierID,a.AmountDoc,a.AmountPan,
		AmountPay=isnull(sum(b.Amount),0),
		State=case when a.AmountDoc-a.AmountPan-isnull(sum(b.Amount),0)=0 then 'X' else ' ' end
		From [pur].[Accounts] a
		Left Outer Join [pur].[vAccRel] b On a.DocID=b.DocIDD and b.DocDateC<dateadd(dd,1,@DateEnd)
		Where substring(a.Doc,1,2) in ('FC','ND') 
			and a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		Group By a.DocID,a.Doc,a.DocDate,a.DueDate,a.SupplierID,a.AmountDoc,a.AmountPan
	Union
	Select a.DocID,a.Doc,a.DocDate,a.DueDate,a.SupplierID,a.AmountDoc,a.AmountPan,
		AmountPay=isnull(sum(b.Amount),0),
		State=case when a.AmountDoc-a.AmountPan-isnull(sum(b.Amount),0)=0 then 'X' else ' ' end
		From [pur].[Accounts] a
		Left Outer Join [pur].[vAccRel] b On a.DocID=b.DocIDC and b.DocDateD<dateadd(dd,1,@DateEnd)
		Where substring(a.Doc,1,2) in ('NC','OP') 
			and a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		Group By a.DocID,a.Doc,a.DocDate,a.DueDate,a.SupplierID,a.AmountDoc,a.AmountPan
)
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspRepAccountsHis]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepAccountsHis]
GO
Create Procedure [pur].[uspRepAccountsHis]
(
	@SupplierID int,@InvTypeID tinyint,
	@GroupID int,@SuppTypeID tinyint,
	@ProvinceID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,
			ExpDays=datediff(day,a.DueDate,GetDate()),
			AmountDoc=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc else a.AmountDoc*-1 end,
			AmountPay=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountPay+a.AmountPan 
				else (a.AmountPay+a.AmountPan)*-1 end,
			AmountDeu=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan 
				else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end,
			a.SupplierID,SupplierName=isnull(b.Name,''),
			SuppInvID=x.SupplierID,
			CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),SubAccount=isnull(z.Name,''),
			SuppTypeName=isnull(d.Name,''),InvTypeName=isnull(e.Name,'')
			From [pur].[ufnRepAccountsHis](@DateIni,@DateEnd) a
			Left Outer Join [pur].[vSuppliersBase] b On a.SupplierID=b.SupplierID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
			Left Outer Join [pur].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [pur].[Invoices] x On a.DocID=x.DocID
			Left Outer Join [pur].[SubAccounts] y On a.SupplierID=y.SupplierID
				and x.SupplierID=y.SuppPayID
			Left Outer Join [pur].[Suppliers] z On y.SuppPayID=z.SupplierID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)<>'OP' and substring(a.Doc,3,1)<>'X'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.SupplierID In (Select SupplierID From [pur].[ufnGetSupplierGroups](@GroupID)))
				and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,
			ExpDays=datediff(day,a.DueDate,GetDate()),
			AmountDoc=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc else a.AmountDoc*-1 end,
			AmountPay=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountPay+a.AmountPan 
				else (a.AmountPay+a.AmountPan)*-1 end,
			AmountDeu=case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan 
				else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end,
			a.SupplierID,SupplierName=isnull(b.Name,''),
			SuppInvID=x.SupplierID,
			CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),SubAccount=isnull(z.Name,''),
			SuppTypeName=isnull(d.Name,''),InvTypeName=isnull(e.Name,'')
			From [pur].[ufnRepAccountsHis](@DateIni,@DateEnd) a
			Left Outer Join [pur].[vSuppliersBase] b On a.SupplierID=b.SupplierID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
			Left Outer Join [pur].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [pur].[AdjustmentsAcc] x On a.DocID=x.DocID
			Left Outer Join [pur].[SubAccounts] y On a.SupplierID=y.SupplierID
				and x.SupplierID=y.SuppPayID
			Left Outer Join [pur].[Suppliers] z On y.SuppPayID=z.SupplierID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)<>'OP' and substring(a.Doc,3,1)='X'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.SupplierID In (Select SupplierID From [pur].[ufnGetSupplierGroups](@GroupID)))
				and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
		Union
		Select a.Doc,Note=a.State,a.DocDate,a.DueDate,
			ExpDays=0,
			AmountDoc=a.AmountDoc*-1,
			AmountPay=(a.AmountPay+a.AmountPan)*-1,
			AmountDeu=(a.AmountDoc-a.AmountPay-a.AmountPan)*-1,
			a.SupplierID,SupplierName=isnull(b.Name,''),
			SuppInvID=x.SupplierID,
			CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),SubAccount=isnull(z.Name,''),
			SuppTypeName=isnull(d.Name,''),InvTypeName=isnull(e.Name,'')
			From [pur].[ufnRepAccountsHis](@DateIni,@DateEnd) a
			Left Outer Join [pur].[vSuppliersBase] b On a.SupplierID=b.SupplierID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
			Left Outer Join [pur].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [pur].[Payments] x On a.DocID=x.DocID
			Left Outer Join [pur].[SubAccounts] y On a.SupplierID=y.SupplierID
				and x.SuppPayID=y.SuppPayID
			Left Outer Join [pur].[Suppliers] z On y.SuppPayID=z.SupplierID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and substring(a.Doc,1,2)='OP'
				and a.AmountDoc<>a.AmountPay+a.AmountPan
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspRepAccountsSuh]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepAccountsSuh]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pur].[ufnRepAccountsSuh]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [pur].[ufnRepAccountsSuh]
GO

Create Function [pur].[ufnRepAccountsSuh]
(
	@SupplierID int,@InvTypeID tinyint,
	@GroupID int,@SuppTypeID tinyint,
	@ProvinceID tinyint,@DateEnd char(8),
	@UserLog varchar(20)
)
Returns Table
As
Return
	(
		Select a.SupplierID,SupplierName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),SubAccount=isnull(z.Name,''),
			SuppTypeName=isnull(d.Name,''),InvTypeName=isnull(e.Name,''),
			AmountSal=sum(case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end)
			From [pur].[ufnRepAccountsHis]('19010101',@DateEnd) a
			Left Outer Join [pur].[vSuppliersBase] b On a.SupplierID=b.SupplierID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
			Left Outer Join [pur].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [pur].[Invoices] x On a.DocID=x.DocID
			Left Outer Join [pur].[SubAccounts] y On a.SupplierID=y.SupplierID
				and x.SupplierID=y.SuppPayID
			Left Outer Join [pur].[Suppliers] z On y.SuppPayID=z.SupplierID
			Where substring(a.Doc,1,2)<>'OP' and substring(a.Doc,3,1)<>'X'
				and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.SupplierID In (Select SupplierID From [pur].[ufnGetSupplierGroups](@GroupID)))
				and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
			Group By a.SupplierID,b.Name,c.Name,
				c.ProvinceName,c.ProvCode,d.Name,e.Name,z.Name
		Union
		Select a.SupplierID,SupplierName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),SubAccount=isnull(z.Name,''),
			SuppTypeName=isnull(d.Name,''),InvTypeName=isnull(e.Name,''),
			AmountSal=sum(case when substring(a.Doc,1,2) in ('FC','ND') 
				then a.AmountDoc-a.AmountPay-a.AmountPan else (a.AmountDoc-a.AmountPay-a.AmountPan)*-1 end)
			From [pur].[ufnRepAccountsHis]('19010101',@DateEnd) a
			Left Outer Join [pur].[vSuppliersBase] b On a.SupplierID=b.SupplierID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
			Left Outer Join [pur].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [pur].[AdjustmentsAcc] x On a.DocID=x.DocID
			Left Outer Join [pur].[SubAccounts] y On a.SupplierID=y.SupplierID
				and x.SupplierID=y.SuppPayID
			Left Outer Join [pur].[Suppliers] z On y.SuppPayID=z.SupplierID
			Where substring(a.Doc,1,2)<>'OP' and substring(a.Doc,3,1)='X'
				and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.SupplierID In (Select SupplierID From [pur].[ufnGetSupplierGroups](@GroupID)))
				and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
			Group By a.SupplierID,b.Name,c.Name,
				c.ProvinceName,c.ProvCode,d.Name,e.Name,z.Name
		Union
		Select a.SupplierID,SupplierName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),SubAccount=isnull(z.Name,''),
			SuppTypeName=isnull(d.Name,''),InvTypeName=isnull(e.Name,''),
			AmountSal=sum((a.AmountDoc-a.AmountPay-a.AmountPan)*-1)
			From [pur].[ufnRepAccountsHis]('19010101',@DateEnd) a
			Left Outer Join [pur].[vSuppliersBase] b On a.SupplierID=b.SupplierID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
			Left Outer Join [pur].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Left Outer Join [pur].[Payments] x On a.DocID=x.DocID
			Left Outer Join [pur].[SubAccounts] y On a.SupplierID=y.SupplierID
				and x.SuppPayID=y.SuppPayID
			Left Outer Join [pur].[Suppliers] z On y.SuppPayID=z.SupplierID
			Where substring(a.Doc,1,2)='OP'
				and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.SupplierID In (Select SupplierID From [pur].[ufnGetSupplierGroups](@GroupID)))
				and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
			Group By a.SupplierID,b.Name,c.Name,
				c.ProvinceName,c.ProvCode,d.Name,e.Name,z.Name
)
GO

Create Procedure [pur].[uspRepAccountsSuh]
(
	@SupplierID int,@InvTypeID tinyint,
	@GroupID int,@SuppTypeID tinyint,
	@ProvinceID tinyint,@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select SupplierID,SupplierName,CityName,ProvCode,ProvinceName,
			SubAccount,SuppTypeName,InvTypeName,
			AmountSal=sum(AmountSal)
			From [pur].[ufnRepAccountsSuh](@SupplierID,@InvTypeID,@GroupID,@SuppTypeID,@ProvinceID,@DateEnd,@UserLog)
			Group By SupplierID,SupplierName,CityName,ProvCode,ProvinceName,
				SubAccount,SuppTypeName,InvTypeName
			Having sum(AmountSal)<>0
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
