IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[stt].[uspRepSInvProdsSum]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [stt].[uspRepSInvProdsSum]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[stt].[uspRepSInvProdsMen]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [stt].[uspRepSInvProdsMen]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[stt].[uspRepSInvProdsWek]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [stt].[uspRepSInvProdsWek]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[stt].[uspRepSInvProdsWed]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [stt].[uspRepSInvProdsWed]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[stt].[uspRepSInvProdsDay]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [stt].[uspRepSInvProdsDay]
GO

Create or Alter Procedure [stt].[uspRepSInvProdsSum]
(
	@STypes int,@CustomerID int,
	@InvTypeID int,@SPersonID int,
	@GroupCustID int,@CustTypeID int,
	@ProvinceID int,
	@ProductID int,@LaboratoryID int,
	@DrugID int,@PTypeID int,
	@HTypeID int,@GroupProdID int,
	@DateIni date,@DateEnd date,
	@UserLog varchar(20)
)
As
--EXEC [stt].[uspRepSInvProdsSum] 3,0,0,0,0,0,0,0,312,4438,0,0,0,'20250501','20251231','MC'
Begin
	Begin Try
		Declare @CustGroups Table(CustomerID int);
		If @GroupCustID<>0
			Insert Into @CustGroups
			Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupCustID);

		Declare @CustRestr Table(CustomerID int);
		Insert Into @CustRestr
		Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog);

		Declare @ProdGroups Table(ProductID int);
		If @GroupProdID<>0
			Insert Into @ProdGroups
			Select ProductID From [pro].[ufnGetProductGroups](@GroupProdID);

		Select z.CustomerID,z.CustomerName,z.CityName,z.ProvCode,
			z.ProvinceName,z.CustTypeName,z.SPersonName,z.InvTypeName,
			z.ProductID,z.ProductName,z.PTypeName,z.LaboratoryName,
			z.DrugName,z.HTypeName,
			z.TUNIT,z.TCOST,z.TVTAS,z.TRENT,
			Amount=case 
				when @STypes=0 then z.TUNIT
				when @STypes=1 then z.TVTAS
				when @STypes=2 then z.TRENT
				when @STypes=3 then
					case when z.TCOST=0 then 0 
						else round(100*z.TRENT/z.TCOST,2) 
						end
				end
		From (
		Select a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),CustTypeName=isnull(d.Name,''),
			SPersonName=isnull(f.Name,''),InvTypeName=isnull(g.Name,''),
			z.ProductID,ProductName=isnull(y.Name,''),PTypeName=isnull(y.PTypeName,''),
			LaboratoryName=isnull(y.LaboratoryName,''),DrugName=isnull(y.DrugName,''),
			HTypeName=isnull(y.HTypeName,''),
			TUNIT=sum(z.TUnits),
			TCOST=sum(z.TAverageCost),
			TVTAS=sum(z.TPrice),
			TRENT=sum(z.TRent)
			From [sal].[Invoices] a
			Left Outer Join [stt].[vInvDesProdsDet] z On a.DocID=z.DocID
			Left Outer Join [stt].[vProdClips] y On z.ProductID=y.ProductID
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[InvTypes] g On b.InvTypeID=g.InvTypeID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and a.StdID Not In ('A','C')
				and z.DocID is not null
				and y.ProductID is not null
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@ProductID=0 or @ProductID=z.ProductID)
				and (@LaboratoryID=0 or @LaboratoryID=y.LaboratoryID)
				and (@DrugID=0 or @DrugID=y.DrugID)
				and (@PTypeID=0 or @PTypeID=y.PTypeID)
				and (@HTypeID=0 or @HTypeID=y.HTypeID)
				and (@GroupCustID=0 or EXISTS (Select 1 From @CustGroups cg Where cg.CustomerID=a.CustomerID))
				and Not Exists (Select 1 From @CustRestr cr Where cr.CustomerID=a.CustomerID)
				and (@GroupProdID=0 or EXISTS (Select 1 From @ProdGroups pg Where pg.ProductID=z.ProductID))
			Group By a.CustomerID,b.Name,c.ProvCode,c.ProvinceName,
				c.Name,d.Name,f.Name,g.Name,
				z.ProductID,y.Name,y.LaboratoryName,y.DrugName,y.PTypeName,y.HTypeName
			) z
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [stt].[uspRepSInvProdsMen]
(
	@STypes int,@CustomerID int,
	@InvTypeID int,@SPersonID int,
	@GroupCustID int,@CustTypeID int,
	@ProvinceID int,
	@ProductID int,@LaboratoryID int,
	@DrugID int,@PTypeID int,
	@HTypeID int,@GroupProdID int,
	@DateIni date,@DateEnd date,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Declare @CustGroups Table(CustomerID int);
		If @GroupCustID<>0
			Insert Into @CustGroups
			Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupCustID);

		Declare @CustRestr Table(CustomerID int);
		Insert Into @CustRestr
		Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog);

		Declare @ProdGroups Table(ProductID int);
		If @GroupProdID<>0
			Insert Into @ProdGroups
			Select ProductID From [pro].[ufnGetProductGroups](@GroupProdID);

		Select CustomerID,CustomerName,CityName,ProvCode,
			ProvinceName,CustTypeName,SPersonName,InvTypeName,
			ProductID,ProductName,PTypeName,LaboratoryName,DrugName,
			HTypeName,YeaNum,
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
				ProvinceName=isnull(c.ProvinceName,''),CustTypeName=isnull(d.Name,''),
				SPersonName=isnull(f.Name,''),InvTypeName=isnull(g.Name,''),
				ProductID=z.ProductID,ProductName=isnull(y.Name,''),
				PTypeName=isnull(y.PTypeName,''),
				LaboratoryName=isnull(y.LaboratoryName,''),
				DrugName=isnull(y.DrugName,''),
				HTypeName=isnull(y.HTypeName,''),
				YeaNum=datepart(year,a.DocDate),
				MesNum=datepart(month,a.DocDate),
				Amount=case 
					when @STypes=0 then sum(z.TUnits) 
					when @STypes=1 then sum(z.TPrice)
					when @STypes=2 then sum(z.TRent) 
					when @STypes=3 then case when sum(z.TAverageCost)=0 then 0 else	
						round(100*sum(z.TRent)/sum(z.TAverageCost),2) end
					end
				From [sal].[Invoices] a
				Left Outer Join [stt].[vInvDesProdsDet] z On a.DocID=z.DocID
				Left Outer Join [stt].[vProdClips] y On z.ProductID=y.ProductID
				Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
				Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
				Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
				Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
				Left Outer Join [sal].[InvTypes] g On b.InvTypeID=g.InvTypeID
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
					and z.DocID is not null
					and y.ProductID is not null
				    and (@CustomerID=0 or @CustomerID=a.CustomerID)
					and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
					and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
					and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
					and (@SPersonID=0 or @SPersonID=b.SPersonID)
					and (@ProductID=0 or @ProductID=z.ProductID)
					and (@LaboratoryID=0 or @LaboratoryID=y.LaboratoryID)
					and (@DrugID=0 or @DrugID=y.DrugID)
					and (@PTypeID=0 or @PTypeID=y.PTypeID)
					and (@HTypeID=0 or @HTypeID=y.HTypeID)
					and (@GroupCustID=0 or EXISTS (Select 1 From @CustGroups cg Where cg.CustomerID=a.CustomerID))
					and Not Exists (Select 1 From @CustRestr cr Where cr.CustomerID=a.CustomerID)
					and (@GroupProdID=0 or EXISTS (Select 1 From @ProdGroups pg Where pg.ProductID=z.ProductID))
				Group By a.CustomerID,b.Name,c.ProvCode,c.ProvinceName,
					c.Name,d.Name,f.Name,g.Name,a.DocDate,
					z.ProductID,y.Name,y.LaboratoryName,y.DrugName,y.PTypeName,y.HTypeName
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

Create Or Alter Procedure [stt].[uspRepSInvProdsWek]
(
	@STypes int,@CustomerID int,
	@InvTypeID int,@SPersonID int,
	@GroupCustID int,@CustTypeID int,
	@ProvinceID int,
	@ProductID int,@LaboratoryID int,
	@DrugID int,@PTypeID int,
	@HTypeID int,@GroupProdID int,
	@DateIni date,@DateEnd date,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Declare @CustGroups Table(CustomerID int);
		If @GroupCustID<>0
			Insert Into @CustGroups
			Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupCustID);

		Declare @CustRestr Table(CustomerID int);
		Insert Into @CustRestr
		Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog);

		Declare @ProdGroups Table(ProductID int);
		If @GroupProdID<>0
			Insert Into @ProdGroups
			Select ProductID From [pro].[ufnGetProductGroups](@GroupProdID);

		Select CustomerID,CustomerName,CityName,ProvCode,
			ProvinceName,CustTypeName,SPersonName,InvTypeName,
			ProductID,ProductName,PTypeName,LaboratoryName,DrugName,
			HTypeName,YeaNum,MesNum,
			S01=case when [01] is null then 0 else [01] end,
			S02=case when [02] is null then 0 else [02] end,
			S03=case when [03] is null then 0 else [03] end,
			S04=case when [04] is null then 0 else [04] end,
			S05=case when [05] is null then 0 else [05] end
			From (
			Select a.CustomerID,CustomerName=isnull(b.Name,''),
				CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
				ProvinceName=isnull(c.ProvinceName,''),CustTypeName=isnull(d.Name,''),
				SPersonName=isnull(f.Name,''),InvTypeName=isnull(g.Name,''),
				ProductID=z.ProductID,ProductName=isnull(y.Name,''),PTypeName=isnull(y.PTypeName,''),
				LaboratoryName=isnull(y.LaboratoryName,''),DrugName=isnull(y.DrugName,''),
				HTypeName=isnull(y.HTypeName,''),
				YeaNum=datepart(year,a.DocDate),
				MesNum=datepart(month,a.DocDate),
				SemNum=dbo.ufnGetWeekMonth(a.DocDate),
				Amount=case 
					when @STypes=0 then sum(z.TUnits) 
					when @STypes=1 then sum(z.TPrice)
					when @STypes=2 then sum(z.TRent) 
					when @STypes=3 then case when sum(z.TAverageCost)=0 then 0 else	
						round(100*sum(z.TRent)/sum(z.TAverageCost),2) end
					end
				From [sal].[Invoices] a
				Left Outer Join [stt].[vInvDesProdsDet] z On a.DocID=z.DocID
				Left Outer Join [stt].[vProdClips] y On z.ProductID=y.ProductID
				Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
				Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
				Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
				Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
				Left Outer Join [sal].[InvTypes] g On b.InvTypeID=g.InvTypeID
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
					and z.DocID is not null
					and y.ProductID is not null
				    and (@CustomerID=0 or @CustomerID=a.CustomerID)
					and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
					and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
					and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
					and (@SPersonID=0 or @SPersonID=b.SPersonID)
					and (@ProductID=0 or @ProductID=z.ProductID)
					and (@LaboratoryID=0 or @LaboratoryID=y.LaboratoryID)
					and (@DrugID=0 or @DrugID=y.DrugID)
					and (@PTypeID=0 or @PTypeID=y.PTypeID)
					and (@HTypeID=0 or @HTypeID=y.HTypeID)
					and (@GroupCustID=0 or EXISTS (Select 1 From @CustGroups cg Where cg.CustomerID=a.CustomerID))
					and Not Exists (Select 1 From @CustRestr cr Where cr.CustomerID=a.CustomerID)
					and (@GroupProdID=0 or EXISTS (Select 1 From @ProdGroups pg Where pg.ProductID=z.ProductID))
				Group By a.CustomerID,b.Name,c.ProvCode,c.ProvinceName,
					c.Name,d.Name,f.Name,g.Name,a.DocDate,
					z.ProductID,y.Name,y.LaboratoryName,y.DrugName,y.PTypeName,y.HTypeName
					) v PIVOT (Sum(Amount) For SemNum
					In ([01],[02],[03],[04],[05])) as PT
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [stt].[uspRepSInvProdsWed]
(
	@STypes int,@CustomerID int,
	@InvTypeID int,@SPersonID int,
	@GroupCustID int,@CustTypeID int,
	@ProvinceID int,
	@ProductID int,@LaboratoryID int,
	@DrugID int,@PTypeID int,
	@HTypeID int,@GroupProdID int,
	@DateIni date,@DateEnd date,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Declare @CustGroups Table(CustomerID int);
		If @GroupCustID<>0
			Insert Into @CustGroups
			Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupCustID);

		Declare @CustRestr Table(CustomerID int);
		Insert Into @CustRestr
		Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog);

		Declare @ProdGroups Table(ProductID int);
		If @GroupProdID<>0
			Insert Into @ProdGroups
			Select ProductID From [pro].[ufnGetProductGroups](@GroupProdID);

		Select CustomerID,CustomerName,CityName,ProvCode,
			ProvinceName,CustTypeName,SPersonName,InvTypeName,
			ProductID,ProductName,PTypeName,LaboratoryName,DrugName,
			HTypeName,YeaNum,MesNum,SemNum,
			LUN=case when [LUN] is null then 0 else [LUN] end,
			MAR=case when [MAR] is null then 0 else [MAR] end,
			MIE=case when [MIE] is null then 0 else [MIE] end,
			JUE=case when [JUE] is null then 0 else [JUE] end,
			VIE=case when [VIE] is null then 0 else [VIE] end,
			SAB=case when [SAB] is null then 0 else [SAB] end
			From (
			Select a.CustomerID,CustomerName=isnull(b.Name,''),
				CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
				ProvinceName=isnull(c.ProvinceName,''),CustTypeName=isnull(d.Name,''),
				SPersonName=isnull(f.Name,''),InvTypeName=isnull(g.Name,''),
				ProductID=z.ProductID,ProductName=isnull(y.Name,''),PTypeName=isnull(y.PTypeName,''),
				LaboratoryName=isnull(y.LaboratoryName,''),DrugName=isnull(y.DrugName,''),
				HTypeName=isnull(y.HTypeName,''),
				YeaNum=datepart(year,a.DocDate),
				MesNum=datepart(month,a.DocDate),
				SemNum=dbo.ufnGetWeekMonth(a.DocDate),
				DayNom=dbo.ufnGetSDayName(a.DocDate),
				Amount=case 
					when @STypes=0 then sum(z.TUnits) 
					when @STypes=1 then sum(z.TPrice)
					when @STypes=2 then sum(z.TRent) 
					when @STypes=3 then case when sum(z.TAverageCost)=0 then 0 else	
						round(100*sum(z.TRent)/sum(z.TAverageCost),2) end
					end
				From [sal].[Invoices] a
				Left Outer Join [stt].[vInvDesProdsDet] z On a.DocID=z.DocID
				Left Outer Join [stt].[vProdClips] y On z.ProductID=y.ProductID
				Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
				Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
				Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
				Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
				Left Outer Join [sal].[InvTypes] g On b.InvTypeID=g.InvTypeID
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
					and z.DocID is not null
					and y.ProductID is not null
				    and (@CustomerID=0 or @CustomerID=a.CustomerID)
					and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
					and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
					and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
					and (@SPersonID=0 or @SPersonID=b.SPersonID)
					and (@ProductID=0 or @ProductID=z.ProductID)
					and (@LaboratoryID=0 or @LaboratoryID=y.LaboratoryID)
					and (@DrugID=0 or @DrugID=y.DrugID)
					and (@PTypeID=0 or @PTypeID=y.PTypeID)
					and (@HTypeID=0 or @HTypeID=y.HTypeID)
					and (@GroupCustID=0 or EXISTS (Select 1 From @CustGroups cg Where cg.CustomerID=a.CustomerID))
					and Not Exists (Select 1 From @CustRestr cr Where cr.CustomerID=a.CustomerID)
					and (@GroupProdID=0 or EXISTS (Select 1 From @ProdGroups pg Where pg.ProductID=z.ProductID))
				Group By a.CustomerID,b.Name,c.ProvCode,c.ProvinceName,
					c.Name,d.Name,f.Name,g.Name,a.DocDate,
					z.ProductID,y.Name,y.LaboratoryName,y.DrugName,y.PTypeName,y.HTypeName
					) v PIVOT (Sum(Amount) For DayNom
					In ([LUN],[MAR],[MIE],[JUE],[VIE],[SAB])) as PT
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [stt].[uspRepSInvProdsDay]
(
	@STypes int,@CustomerID int,
	@InvTypeID int,@SPersonID int,
	@GroupCustID int,@CustTypeID int,
	@ProvinceID int,
	@ProductID int,@LaboratoryID int,
	@DrugID int,@PTypeID int,
	@HTypeID int,@GroupProdID int,
	@DateIni date,@DateEnd date,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Declare @CustGroups Table(CustomerID int);
		If @GroupCustID<>0
			Insert Into @CustGroups
			Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupCustID);

		Declare @CustRestr Table(CustomerID int);
		Insert Into @CustRestr
		Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog);

		Declare @ProdGroups Table(ProductID int);
		If @GroupProdID<>0
			Insert Into @ProdGroups
			Select ProductID From [pro].[ufnGetProductGroups](@GroupProdID);

		Select CustomerID,CustomerName,CityName,ProvCode,
			ProvinceName,CustTypeName,SPersonName,InvTypeName,
			ProductID,ProductName,PTypeName,LaboratoryName,DrugName,
			HTypeName,YeaNum,MesNum,
			D01=case when [01] is null then 0 else [01] end,
			D02=case when [02] is null then 0 else [02] end,
			D03=case when [03] is null then 0 else [03] end,
			D04=case when [04] is null then 0 else [04] end,
			D05=case when [05] is null then 0 else [05] end,
			D06=case when [06] is null then 0 else [06] end,
			D07=case when [07] is null then 0 else [07] end,
			D08=case when [08] is null then 0 else [08] end,	
			D09=case when [09] is null then 0 else [09] end,
			D10=case when [10] is null then 0 else [10] end,			
			D11=case when [11] is null then 0 else [11] end,
			D12=case when [12] is null then 0 else [12] end,
			D13=case when [13] is null then 0 else [13] end,
			D14=case when [14] is null then 0 else [14] end,
			D15=case when [15] is null then 0 else [15] end,
			D16=case when [16] is null then 0 else [16] end,
			D17=case when [17] is null then 0 else [17] end,
			D18=case when [18] is null then 0 else [18] end,	
			D19=case when [19] is null then 0 else [19] end,
			D20=case when [20] is null then 0 else [20] end,
			D21=case when [21] is null then 0 else [21] end,
			D22=case when [22] is null then 0 else [22] end,
			D23=case when [23] is null then 0 else [23] end,
			D24=case when [24] is null then 0 else [24] end,
			D25=case when [25] is null then 0 else [25] end,
			D26=case when [26] is null then 0 else [26] end,
			D27=case when [27] is null then 0 else [27] end,
			D28=case when [28] is null then 0 else [28] end,	
			D29=case when [29] is null then 0 else [29] end,		
			D30=case when [30] is null then 0 else [30] end,
			D31=case when [31] is null then 0 else [31] end
			From (
			Select a.CustomerID,CustomerName=isnull(b.Name,''),
				CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
				ProvinceName=isnull(c.ProvinceName,''),CustTypeName=isnull(d.Name,''),
				SPersonName=isnull(f.Name,''),InvTypeName=isnull(g.Name,''),
				ProductID=z.ProductID,ProductName=isnull(y.Name,''),PTypeName=isnull(y.PTypeName,''),
				LaboratoryName=isnull(y.LaboratoryName,''),DrugName=isnull(y.DrugName,''),
				HTypeName=isnull(y.HTypeName,''),
				YeaNum=datepart(year,a.DocDate),
				MesNum=datepart(month,a.DocDate),
				DayNum=Right('00'+Convert(varchar(2),datepart(day,a.DocDate)),2),
				Amount=case 
					when @STypes=0 then sum(z.TUnits) 
					when @STypes=1 then sum(z.TPrice)
					when @STypes=2 then sum(z.TRent) 
					when @STypes=3 then case when sum(z.TAverageCost)=0 then 0 else	
						round(100*sum(z.TRent)/sum(z.TAverageCost),2) end
					end
				From [sal].[Invoices] a
				Left Outer Join [stt].[vInvDesProdsDet] z On a.DocID=z.DocID
				Left Outer Join [stt].[vProdClips] y On z.ProductID=y.ProductID
				Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
				Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
				Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
				Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
				Left Outer Join [sal].[InvTypes] g On b.InvTypeID=g.InvTypeID
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
					and z.DocID is not null
					and y.ProductID is not null
				    and (@CustomerID=0 or @CustomerID=a.CustomerID)
					and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
					and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
					and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
					and (@SPersonID=0 or @SPersonID=b.SPersonID)
					and (@ProductID=0 or @ProductID=z.ProductID)
					and (@LaboratoryID=0 or @LaboratoryID=y.LaboratoryID)
					and (@DrugID=0 or @DrugID=y.DrugID)
					and (@PTypeID=0 or @PTypeID=y.PTypeID)
					and (@HTypeID=0 or @HTypeID=y.HTypeID)
					and (@GroupCustID=0 or EXISTS (Select 1 From @CustGroups cg Where cg.CustomerID=a.CustomerID))
					and Not Exists (Select 1 From @CustRestr cr Where cr.CustomerID=a.CustomerID)
					and (@GroupProdID=0 or EXISTS (Select 1 From @ProdGroups pg Where pg.ProductID=z.ProductID))
				Group By a.CustomerID,b.Name,c.ProvCode,c.ProvinceName,
					c.Name,d.Name,f.Name,g.Name,a.DocDate,
					z.ProductID,y.Name,y.LaboratoryName,y.DrugName,y.PTypeName,y.HTypeName
					) v PIVOT (Sum(Amount) For DayNum
					In ([01],[02],[03],[04],[05],[06],[07],[08],[09],[10],
						[11],[12],[13],[14],[15],[16],[17],[18],[19],[20],
						[21],[22],[23],[24],[25],[26],[27],[28],[29],[30],[31])) as PT
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO


