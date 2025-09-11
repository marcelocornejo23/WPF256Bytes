Create or Alter Procedure [stt].[uspRepSInvoicesSum]
(
	@STypes int,@CustomerID int,
	@InvTypeID int,@SPersonID int,
	@GroupID int,@CustTypeID int,
	@ProvinceID int,
	@DateIni date,@DateEnd date,
	@UserLog varchar(20)
)
As
--EXEC [stt].[uspRepSInvoicesSum] 0,1316,0,0,0,0,0,'20250526','20250526','MC'
Begin
	Begin Try
		Declare @CustGroups Table(CustomerID int);
		If @GroupID<>0
			Insert Into @CustGroups
			Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID);

		Declare @CustRestr Table(CustomerID int);
		Insert Into @CustRestr
		Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog);

		Select CustomerID,CustomerName,CityName,ProvCode,
			ProvinceName,CustTypeName,SPersonName,InvTypeName,
			Amount=SUM(Amount)
			From (
			Select a.CustomerID,CustomerName=isnull(b.Name,''),
				CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
				ProvinceName=isnull(c.ProvinceName,''),CustTypeName=isnull(d.Name,''),
				SPersonName=isnull(f.Name,''),InvTypeName=isnull(g.Name,''),
				Amount=case when @STypes=0 then 
					sum(case when a.Doc='FC' or a.Doc='ND' then a.Amount else a.Amount*-1 end)
					when @STypes=1 then sum(z.TRent) end
				From [sal].[Invoices] a
				Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
				Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
				Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
				Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
				Left Outer Join [sal].[InvTypes] g On b.InvTypeID=g.InvTypeID
				Left Outer Join [stt].[vInvDesProdsSum] z On a.DocID=z.DocID
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
					and (@CustomerID=0 or @CustomerID=a.CustomerID)
					and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
					and (@ProvinceID=0 or @ProvinceID=b.ProvinceID)
					and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
					and (@SPersonID=0 or @SPersonID=b.SPersonID)
					and (@GroupID=0 or EXISTS (Select 1 From @CustGroups cg Where cg.CustomerID=a.CustomerID))
					and Not Exists (Select 1 From @CustRestr cr Where cr.CustomerID=a.CustomerID)
				Group By a.CustomerID,b.Name,c.ProvCode,c.ProvinceName,
					c.Name,d.Name,f.Name,g.Name,z.DocID) z
			Group By CustomerID,CustomerName,CityName,ProvCode,
				ProvinceName,CustTypeName,SPersonName,InvTypeName
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create or Alter Procedure [stt].[uspRepSInvoicesMen]
(
	@STypes int,@CustomerID int,
	@InvTypeID int,@SPersonID int,
	@GroupID int,@CustTypeID int,
	@ProvinceID int,
	@DateIni date,@DateEnd date,
	@UserLog varchar(20)
)
As
--EXEC [stt].[uspRepSInvoicesMen] 1,1316,0,0,0,0,0,'20250101','20250531','MC'
Begin
	Begin Try
		Declare @CustGroups Table(CustomerID int);
		If @GroupID<>0
			Insert Into @CustGroups
			Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID);

		Declare @CustRestr Table(CustomerID int);
		Insert Into @CustRestr
		Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog);

		Select CustomerID,CustomerName,CityName,ProvCode,
			ProvinceName,CustTypeName,SPersonName,InvTypeName,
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
			Select a.CustomerID,CustomerName=isnull(b.Name,''),
				CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
				ProvinceName=isnull(c.ProvinceName,''),CustTypeName=isnull(d.Name,''),
				SPersonName=isnull(f.Name,''),InvTypeName=isnull(g.Name,''),
				YeaNum=datepart(year,a.DocDate),
				MesNum=datepart(month,a.DocDate),
				Amount=case when @STypes=0 then 
					sum(case when a.Doc='FC' or a.Doc='ND' then a.Amount else a.Amount*-1 end)
					when @STypes=1 then sum(z.TRent) end
				From [sal].[Invoices] a
				Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
				Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
				Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
				Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
				Left Outer Join [sal].[InvTypes] g On b.InvTypeID=g.InvTypeID
				Left Outer Join [stt].[vInvDesProdsSum] z On a.DocID=z.DocID
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				    and (@CustomerID=0 or @CustomerID=a.CustomerID)
					and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
					and (@ProvinceID=0 or @ProvinceID=b.ProvinceID)
					and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
					and (@SPersonID=0 or @SPersonID=b.SPersonID)
					and (@GroupID=0 or EXISTS (Select 1 From @CustGroups cg Where cg.CustomerID=a.CustomerID))
					and Not Exists (Select 1 From @CustRestr cr Where cr.CustomerID=a.CustomerID)
				Group By a.CustomerID,b.Name,c.ProvCode,c.ProvinceName,
					c.Name,d.Name,f.Name,g.Name,a.DocDate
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

Create or Alter Procedure [stt].[uspRepSInvoicesWek]
(
	@STypes int,@CustomerID int,
	@InvTypeID int,@SPersonID int,
	@GroupID int,@CustTypeID int,
	@ProvinceID int,
	@DateIni date,@DateEnd date,
	@UserLog varchar(20)
)
As
--EXEC [stt].[uspRepSInvoicesWek] 1,1316,0,0,0,0,0,'20250526','20250526','MC'
Begin
	Begin Try
		Declare @CustGroups Table(CustomerID int);
		If @GroupID<>0
			Insert Into @CustGroups
			Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID);

		Declare @CustRestr Table(CustomerID int);
		Insert Into @CustRestr
		Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog);

		Select CustomerID,CustomerName,CityName,ProvCode,
			ProvinceName,CustTypeName,SPersonName,InvTypeName,
			YeaNum,MesNum,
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
				YeaNum=datepart(year,a.DocDate),
				MesNum=datepart(month,a.DocDate),
				SemNum=dbo.ufnGetWeekMonth(a.DocDate),
				Amount=case when @STypes=0 then 
					sum(case when a.Doc='FC' or a.Doc='ND' then a.Amount else a.Amount*-1 end)
					when @STypes=1 then sum(z.TRent) end
				From [sal].[Invoices] a
				Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
				Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
				Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
				Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
				Left Outer Join [sal].[InvTypes] g On b.InvTypeID=g.InvTypeID
				Left Outer Join [stt].[vInvDesProdsSum] z On a.DocID=z.DocID
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				    and (@CustomerID=0 or @CustomerID=a.CustomerID)
					and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
					and (@ProvinceID=0 or @ProvinceID=b.ProvinceID)
					and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
					and (@SPersonID=0 or @SPersonID=b.SPersonID)
					and (@GroupID=0 or EXISTS (Select 1 From @CustGroups cg Where cg.CustomerID=a.CustomerID))
					and Not Exists (Select 1 From @CustRestr cr Where cr.CustomerID=a.CustomerID)
				Group By a.CustomerID,b.Name,c.ProvCode,c.ProvinceName,
					c.Name,d.Name,f.Name,g.Name,a.DocDate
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

Create or Alter Procedure [stt].[uspRepSInvoicesWed]
(
	@STypes int,@CustomerID int,
	@InvTypeID int,@SPersonID int,
	@GroupID int,@CustTypeID int,
	@ProvinceID int,
	@DateIni date,@DateEnd date,
	@UserLog varchar(20)
)
As
--EXEC [stt].[uspRepSInvoicesWed] 1,1316,0,0,0,0,0,'20250526','20250526','MC'
Begin
	Begin Try
		Declare @CustGroups Table(CustomerID int);
		If @GroupID<>0
			Insert Into @CustGroups
			Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID);

		Declare @CustRestr Table(CustomerID int);
		Insert Into @CustRestr
		Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog);

		Select CustomerID,CustomerName,CityName,ProvCode,
			ProvinceName,CustTypeName,SPersonName,InvTypeName,
			YeaNum,MesNum,SemNum,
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
				YeaNum=datepart(year,a.DocDate),
				MesNum=datepart(month,a.DocDate),
				SemNum=dbo.ufnGetWeekMonth(a.DocDate),
				DayNom=dbo.ufnGetSDayName(a.DocDate),
				Amount=case when @STypes=0 then 
					sum(case when a.Doc='FC' or a.Doc='ND' then a.Amount else a.Amount*-1 end)
					when @STypes=1 then sum(z.TRent) end
				From [sal].[Invoices] a
				Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
				Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
				Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
				Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
				Left Outer Join [sal].[InvTypes] g On b.InvTypeID=g.InvTypeID
				Left Outer Join [stt].[vInvDesProdsSum] z On a.DocID=z.DocID
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				    and (@CustomerID=0 or @CustomerID=a.CustomerID)
					and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
					and (@ProvinceID=0 or @ProvinceID=b.ProvinceID)
					and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
					and (@SPersonID=0 or @SPersonID=b.SPersonID)
					and (@GroupID=0 or EXISTS (Select 1 From @CustGroups cg Where cg.CustomerID=a.CustomerID))
					and Not Exists (Select 1 From @CustRestr cr Where cr.CustomerID=a.CustomerID)
				Group By a.CustomerID,b.Name,c.ProvCode,c.ProvinceName,
					c.Name,d.Name,f.Name,g.Name,a.DocDate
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

Create or Alter Procedure [stt].[uspRepSInvoicesDay]
(
	@STypes int,@CustomerID int,
	@InvTypeID int,@SPersonID int,
	@GroupID int,@CustTypeID int,
	@ProvinceID int,
	@DateIni date,@DateEnd date,
	@UserLog varchar(20)
)
As
--EXEC [stt].[uspRepSInvoicesSum] 1,1316,0,0,0,0,0,'20250526','20250526','MC'
Begin
	Begin Try
		Declare @CustGroups Table(CustomerID int);
		If @GroupID<>0
			Insert Into @CustGroups
			Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID);

		Declare @CustRestr Table(CustomerID int);
		Insert Into @CustRestr
		Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog);

		Select CustomerID,CustomerName,CityName,ProvCode,
			ProvinceName,CustTypeName,SPersonName,InvTypeName,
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
			Select a.CustomerID,CustomerName=isnull(b.Name,''),
				CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
				ProvinceName=isnull(c.ProvinceName,''),CustTypeName=isnull(d.Name,''),
				SPersonName=isnull(f.Name,''),InvTypeName=isnull(g.Name,''),
				YeaNum=datepart(year,a.DocDate),
				MesNum=datepart(month,a.DocDate),
				DayNum=Right('00'+Convert(varchar(2),datepart(day,a.DocDate)),2),
				Amount=case when @STypes=0 then 
					sum(case when a.Doc='FC' or a.Doc='ND' then a.Amount else a.Amount*-1 end)
					when @STypes=1 then sum(z.TRent) end
				From [sal].[Invoices] a
				Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
				Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
				Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
				Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
				Left Outer Join [sal].[InvTypes] g On b.InvTypeID=g.InvTypeID
				Left Outer Join [stt].[vInvDesProdsSum] z On a.DocID=z.DocID
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				    and (@CustomerID=0 or @CustomerID=a.CustomerID)
					and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
					and (@ProvinceID=0 or @ProvinceID=b.ProvinceID)
					and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
					and (@SPersonID=0 or @SPersonID=b.SPersonID)
					and (@GroupID=0 or EXISTS (Select 1 From @CustGroups cg Where cg.CustomerID=a.CustomerID))
					and Not Exists (Select 1 From @CustRestr cr Where cr.CustomerID=a.CustomerID)
				Group By a.CustomerID,b.Name,c.ProvCode,c.ProvinceName,
					c.Name,d.Name,f.Name,g.Name,a.DocDate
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

