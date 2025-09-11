Create Or Alter Procedure [stt].[uspRepPProdsInvSum]
(
	@ProductID int,@LaboratoryID int,
	@DrugID int,@PTypeID int,
	@HTypeID int,@GroupProdID int,
	@DateIni date,@DateEnd date,
	@UserLog varchar(20)
)
As
--EXEC [stt].[uspRepPProdsInvSum] 0,0,0,0,0,0,'20250501','20251231','MC'
--4254 productos
Begin
	Begin Try
		Declare @ProdGroups Table(ProductID int);
		If @GroupProdID<>0
			Insert Into @ProdGroups
			Select ProductID From [pro].[ufnGetProductGroups](@GroupProdID);

		Select y.ProductID,ProductName=isnull(y.Name,''),
			LaboratoryName=isnull(y.LaboratoryName,''),DrugName=isnull(y.DrugName,''),
			PTypeName=isnull(y.PTypeName,''),HTypeName=isnull(y.HTypeName,''),
			TUnits=isnull(sum(z.QtyIng),0)
			From [pro].[vProducts] y
			Left Outer Join [pur].[Receivings] a On a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and a.StdID Not In ('A')
			Left Outer Join [pur].[ReceivingsDetail] z On a.DocID=z.DocID
				and y.ProductID=z.ProductID
			Where y.Active=1
				and y.ProductID in (Select ProductID From [sto].[Transactions] Where Doc='IC' Group By ProductID)
				and (@ProductID=0 or @ProductID=y.ProductID)
				and (@LaboratoryID=0 or @LaboratoryID=y.LaboratoryID)
				and (@DrugID=0 or @DrugID=y.DrugID)
				and (@PTypeID=0 or @PTypeID=y.PTypeID)
				and (@HTypeID=0 or @HTypeID=y.HTypeID)
				and (@GroupProdID=0 or EXISTS (Select 1 From @ProdGroups pg Where pg.ProductID=z.ProductID))
			Group By y.ProductID,y.Name,y.LaboratoryName,y.DrugName,y.PTypeName,y.HTypeName
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [stt].[uspRepPProdsInvMen]
(
	@ProductID int,@LaboratoryID int,
	@DrugID int,@PTypeID int,
	@HTypeID int,@GroupProdID int,
	@DateIni date,@DateEnd date,
	@UserLog varchar(20)
)
As
--EXEC [stt].[uspRepPProdsInvMen] 0,0,0,0,0,0,'20250501','20251231','MC'
--4254 productos
Begin
	Begin Try
		Declare @ProdGroups Table(ProductID int);
		If @GroupProdID<>0
			Insert Into @ProdGroups
			Select ProductID From [pro].[ufnGetProductGroups](@GroupProdID);

		Select ProductID,ProductName,PTypeName,HTypeName,LaboratoryName,DrugName,
			YeaNum,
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
			Select ProductID=y.ProductID,ProductName=isnull(y.ProdDesc,''),
				PTypeName=isnull(y.PTypeName,''),HTypeName=isnull(y.HTypeName,''),
				LaboratoryName=isnull(y.LaboratoryName,''),
				DrugName=isnull(y.DrugName,''),
				YeaNum=datepart(year,a.DocDate),
				MesNum=datepart(month,a.DocDate),
				TUnits=sum(z.QtyIng)
				From [pro].[vProducts] y
				Left Outer Join [pur].[Receivings] a On a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
					and a.StdID Not In ('A')
				Left Outer Join [pur].[ReceivingsDetail] z On a.DocID=z.DocID
					and y.ProductID=z.ProductID
				Where y.Active=1
					and y.ProductID in (Select ProductID From [sto].[Transactions] Where Doc='IC' Group By ProductID)
					and (@ProductID=0 or @ProductID=y.ProductID)
					and (@LaboratoryID=0 or @LaboratoryID=y.LaboratoryID)
					and (@DrugID=0 or @DrugID=y.DrugID)
					and (@PTypeID=0 or @PTypeID=y.PTypeID)
					and (@HTypeID=0 or @HTypeID=y.HTypeID)
					and (@GroupProdID=0 or EXISTS (Select 1 From @ProdGroups pg Where pg.ProductID=z.ProductID))
				Group By a.DocDate,
					y.ProductID,y.ProdDesc,y.LaboratoryName,y.DrugName,y.PTypeName,y.HTypeName
					) v PIVOT (Sum(TUnits) For MesNum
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

Create Or Alter Procedure [stt].[uspRepPProdsInvWek]
(
	@ProductID int,@LaboratoryID int,
	@DrugID int,@PTypeID int,
	@HTypeID int,@GroupProdID int,
	@DateIni date,@DateEnd date,
	@UserLog varchar(20)
)
As
--EXEC [stt].[uspRepPProdsInvWek] 0,0,0,0,0,0,'20250501','20250531','MC'
--4254
Begin
	Begin Try
		Declare @ProdGroups Table(ProductID int);
		If @GroupProdID<>0
			Insert Into @ProdGroups
			Select ProductID From [pro].[ufnGetProductGroups](@GroupProdID);

		Select ProductID,ProductName,PTypeName,HTypeName,LaboratoryName,DrugName,
			YeaNum,MesNum,
			S01=case when [01] is null then 0 else [01] end,
			S02=case when [02] is null then 0 else [02] end,
			S03=case when [03] is null then 0 else [03] end,
			S04=case when [04] is null then 0 else [04] end,
			S05=case when [05] is null then 0 else [05] end
			From (
			Select ProductID=y.ProductID,ProductName=isnull(y.ProdDesc,''),
				PTypeName=isnull(y.PTypeName,''),HTypeName=isnull(y.HTypeName,''),
				LaboratoryName=isnull(y.LaboratoryName,''),
				DrugName=isnull(y.DrugName,''),
				YeaNum=datepart(year,a.DocDate),
				MesNum=datepart(month,a.DocDate),
				SemNum=dbo.ufnGetWeekMonth(a.DocDate),
				TUnits=sum(z.QtyIng)
				From [pro].[vProducts] y
				Left Outer Join [pur].[Receivings] a On a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
					and a.StdID Not In ('A')
				Left Outer Join [pur].[ReceivingsDetail] z On a.DocID=z.DocID
					and y.ProductID=z.ProductID
				Where y.Active=1
					and y.ProductID in (Select ProductID From [sto].[Transactions] Where Doc='IC' Group By ProductID)
					and (@ProductID=0 or @ProductID=y.ProductID)
					and (@LaboratoryID=0 or @LaboratoryID=y.LaboratoryID)
					and (@DrugID=0 or @DrugID=y.DrugID)
					and (@PTypeID=0 or @PTypeID=y.PTypeID)
					and (@HTypeID=0 or @HTypeID=y.HTypeID)
					and (@GroupProdID=0 or EXISTS (Select 1 From @ProdGroups pg Where pg.ProductID=z.ProductID))
				Group By a.DocDate,
					y.ProductID,y.ProdDesc,y.LaboratoryName,y.DrugName,y.PTypeName,y.HTypeName
					) v PIVOT (Sum(TUnits) For SemNum
					In ([01],[02],[03],[04],[05])) as PT
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [stt].[uspRepPProdsInvWed]
(
	@ProductID int,@LaboratoryID int,
	@DrugID int,@PTypeID int,
	@HTypeID int,@GroupProdID int,
	@DateIni date,@DateEnd date,
	@UserLog varchar(20)
)
As
--EXEC [stt].[uspRepPProdsInvWek] 0,0,0,0,0,0,'20250505','20250510','MC'
--4254
Begin
	Begin Try
		Declare @ProdGroups Table(ProductID int);
		If @GroupProdID<>0
			Insert Into @ProdGroups
			Select ProductID From [pro].[ufnGetProductGroups](@GroupProdID);

		Select ProductID,ProductName,PTypeName,HTypeName,LaboratoryName,DrugName,
			YeaNum,MesNum,SemNum,
			LUN=case when [LUN] is null then 0 else [LUN] end,
			MAR=case when [MAR] is null then 0 else [MAR] end,
			MIE=case when [MIE] is null then 0 else [MIE] end,
			JUE=case when [JUE] is null then 0 else [JUE] end,
			VIE=case when [VIE] is null then 0 else [VIE] end,
			SAB=case when [SAB] is null then 0 else [SAB] end
			From (
			Select ProductID=y.ProductID,ProductName=isnull(y.ProdDesc,''),
				PTypeName=isnull(y.PTypeName,''),HTypeName=isnull(y.HTypeName,''),
				LaboratoryName=isnull(y.LaboratoryName,''),
				DrugName=isnull(y.DrugName,''),
				YeaNum=datepart(year,a.DocDate),
				MesNum=datepart(month,a.DocDate),
				SemNum=dbo.ufnGetWeekMonth(a.DocDate),
				DayNom=dbo.ufnGetSDayName(a.DocDate),
				TUnits=sum(z.QtyIng)
				From [pro].[vProducts] y
				Left Outer Join [pur].[Receivings] a On a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
					and a.StdID Not In ('A')
				Left Outer Join [pur].[ReceivingsDetail] z On a.DocID=z.DocID
					and y.ProductID=z.ProductID
				Where y.Active=1
					and y.ProductID in (Select ProductID From [sto].[Transactions] Where Doc='IC' Group By ProductID)
					and (@ProductID=0 or @ProductID=y.ProductID)
					and (@LaboratoryID=0 or @LaboratoryID=y.LaboratoryID)
					and (@DrugID=0 or @DrugID=y.DrugID)
					and (@PTypeID=0 or @PTypeID=y.PTypeID)
					and (@HTypeID=0 or @HTypeID=y.HTypeID)
					and (@GroupProdID=0 or EXISTS (Select 1 From @ProdGroups pg Where pg.ProductID=z.ProductID))
				Group By a.DocDate,
					y.ProductID,y.ProdDesc,y.LaboratoryName,y.DrugName,y.PTypeName,y.HTypeName
					) v PIVOT (Sum(TUnits) For DayNom
					In ([LUN],[MAR],[MIE],[JUE],[VIE],[SAB])) as PT
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [stt].[uspRepPProdsInvDay]
(
	@ProductID int,@LaboratoryID int,
	@DrugID int,@PTypeID int,
	@HTypeID int,@GroupProdID int,
	@DateIni date,@DateEnd date,
	@UserLog varchar(20)
)
As
--EXEC [stt].[uspRepPProdsInvWek] 0,0,0,0,0,0,'20250501','20250531','MC'
--4254
Begin
	Begin Try
		Declare @ProdGroups Table(ProductID int);
		If @GroupProdID<>0
			Insert Into @ProdGroups
			Select ProductID From [pro].[ufnGetProductGroups](@GroupProdID);

		Select ProductID,ProductName,PTypeName,HTypeName,LaboratoryName,DrugName,
			YeaNum,MesNum,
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
			Select ProductID=y.ProductID,ProductName=isnull(y.ProdDesc,''),
				PTypeName=isnull(y.PTypeName,''),HTypeName=isnull(y.HTypeName,''),
				LaboratoryName=isnull(y.LaboratoryName,''),
				DrugName=isnull(y.DrugName,''),
				YeaNum=datepart(year,a.DocDate),
				MesNum=datepart(month,a.DocDate),
				SemNum=dbo.ufnGetWeekMonth(a.DocDate),
				DayNom=dbo.ufnGetSDayName(a.DocDate),
				DayNum=Right('00'+Convert(varchar(2),datepart(day,a.DocDate)),2),
				TUnits=sum(z.QtyIng)
				From [pro].[vProducts] y
				Left Outer Join [pur].[Receivings] a On a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
					and a.StdID Not In ('A')
				Left Outer Join [pur].[ReceivingsDetail] z On a.DocID=z.DocID
					and y.ProductID=z.ProductID
				Where y.Active=1
					and y.ProductID in (Select ProductID From [sto].[Transactions] Where Doc='IC' Group By ProductID)
					and (@ProductID=0 or @ProductID=y.ProductID)
					and (@LaboratoryID=0 or @LaboratoryID=y.LaboratoryID)
					and (@DrugID=0 or @DrugID=y.DrugID)
					and (@PTypeID=0 or @PTypeID=y.PTypeID)
					and (@HTypeID=0 or @HTypeID=y.HTypeID)
					and (@GroupProdID=0 or EXISTS (Select 1 From @ProdGroups pg Where pg.ProductID=z.ProductID))
				Group By a.DocDate,
					y.ProductID,y.ProdDesc,y.LaboratoryName,y.DrugName,y.PTypeName,y.HTypeName
					) v PIVOT (Sum(TUnits) For DayNum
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

