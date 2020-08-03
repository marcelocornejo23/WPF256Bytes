IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetRegsAccountControlInv]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetRegsAccountControlInv]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetRegsAccountControlPay]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetRegsAccountControlPay]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetRegsAccountControlPen]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetRegsAccountControlPen]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetRegsAccountControlChe]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetRegsAccountControlChe]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetRegsAccountControlDoc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetRegsAccountControlDoc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetRegsAccountControlVal]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetRegsAccountControlVal]
GO

Create Procedure [sal].[uspGetRegsAccountControlInv]
(
	@CustomerID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select CustomerID,CustomerName,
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
				MesNum=DATEPART(MONTH,a.DocDate),
				Amount=sum(case when a.Doc='FC' or a.Doc='ND' then a.Amount else a.Amount*-1 end)
				From [sal].[Invoices] a
				Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				    and (@CustomerID=a.CustomerID 
					or a.CustomerID in (Select CustomerID From [sal].[Customers] Where CustPayID=@CustomerID))
					and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
				Group By a.CustomerID,b.Name,a.DocDate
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

Create Procedure [sal].[uspGetRegsAccountControlPay]
(
	@CustomerID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select CustomerID,CustomerName,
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
				MesNum=DATEPART(MONTH,a.DocDate),Amount=sum(a.Amount)
				From [sal].[Payments] a
				Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				    and (@CustomerID=a.CustomerID)
					and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
				Group By a.CustomerID,b.Name,a.DocDate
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

Create Procedure [sal].[uspGetRegsAccountControlPen]
(
	@CustomerID int,@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocID,a.Doc,a.DocDate,a.Doc,a.DueDate,
			EntityID=isnull(c.CustomerID,0),EntityName=isnull(c.Name,''),
			FinDate=case when b.FinDate is null then a.DueDate else b.FinDate end,
			TolDate=dateadd(dd,d.DaysTol,case when b.FinDate is null then a.DueDate else b.FinDate end),
			DiscFinc=isnull(b.DiscFinc,0),
			AmountDoc=a.AmountDoc,AmountPay=a.AmountPay,AmountPan=a.AmountPan
		From [sal].[Accounts] a
		Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
		Left Outer Join [sal].[Customers] c On b.CustomerID=c.CustomerID
		Left Outer Join [dbo].[Parameters] d On d.ParameterID=1
		Where a.CustomerID=@CustomerID
			and substring(a.Doc,3,1)<>'X'
			and substring(a.Doc,1,2) In ('FC','ND')
			and a.AmountDoc<>a.AmountPay+a.AmountPan
		Union
		Select a.DocID,a.Doc,a.DocDate,a.Doc,a.DueDate,
			EntityID=isnull(c.CustomerID,0),EntityName=isnull(c.Name,''),
			FinDate=a.DueDate,TolDate=a.DueDate,
			DiscFinc=isnull(b.DiscFinc,0),
			AmountDoc=a.AmountDoc*-1,AmountPay=a.AmountPay*-1,AmountPan=a.AmountPan*-1
		From [sal].[Accounts] a
		Left Outer Join [sal].[Invoices] b On b.Doc='NC' and a.DocID=b.DocID
		Left Outer Join [sal].[Customers] c On b.CustomerID=c.CustomerID
		Where a.CustomerID=@CustomerID
			and substring(a.Doc,3,1)<>'X'
			and substring(a.Doc,1,2)='NC'
			and a.AmountDoc<>a.AmountPay+a.AmountPan
		Union
		Select a.DocID,a.Doc,a.DocDate,a.Doc,a.DueDate,
			EntityID=isnull(c.CustomerID,0),EntityName=isnull(c.Name,''),
			FinDate=a.DueDate,
			TolDate=dateadd(dd,d.DaysTol,a.DueDate),
			DiscFinc=0,
			AmountDoc=a.AmountDoc,AmountPay=a.AmountPay,AmountPan=a.AmountPan
		From [sal].[Accounts] a
		Left Outer Join [sal].[AdjustmentsAcc] b On a.DocID=b.DocID
		Left Outer Join [sal].[Customers] c On a.CustomerID=c.CustomerID
		Left Outer Join [dbo].[Parameters] d On d.ParameterID=1
		Where a.CustomerID=@CustomerID
			and substring(a.Doc,3,1)='X' 
			and substring(a.Doc,1,2) In ('FC','ND')
			and a.AmountDoc<>a.AmountPay+a.AmountPan
		Union
		Select a.DocID,a.Doc,a.DocDate,a.Doc,a.DueDate,
			EntityID=isnull(c.CustomerID,0),EntityName=isnull(c.Name,''),
			FinDate=a.DueDate,TolDate=a.DueDate,DiscFinc=0,
			AmountDoc=a.AmountDoc*-1,AmountPay=a.AmountPay*-1,AmountPan=a.AmountPan*-1
		From [sal].[Accounts] a
		Left Outer Join [sal].[AdjustmentsAcc] b On b.Doc='NC' and a.DocID=b.DocID
		Left Outer Join [sal].[Customers] c On a.CustomerID=c.CustomerID
		Where a.CustomerID=@CustomerID
			and substring(a.Doc,3,1)='X'
			and substring(a.Doc,1,2)='NC'
			and a.AmountDoc<>a.AmountPay+a.AmountPan
		Union
		Select a.DocID,a.Doc,a.DocDate,a.Doc,a.DueDate,
			EntityID=b.CustomerID,EntityName=isnull(c.Name,''),
			FinDate=a.DueDate,TolDate=a.DueDate,DiscFinc=0,
			AmountDoc=a.AmountDoc*-1,AmountPay=a.AmountPay*-1,AmountPan=a.AmountPan*-1
		From [sal].[Accounts] a
		Left Outer Join [sal].[Payments] b On a.DocID=b.DocID
		Left Outer Join [sal].[Customers] c On b.CustomerID=c.CustomerID
		Where a.CustomerID=@CustomerID
			and substring(a.Doc,1,2)='RE'
			and a.AmountDoc<>a.AmountPay+a.AmountPan
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [sal].[uspGetRegsAccountControlChe]
(
	@CustomerID int,@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.BankID,a.BankName,a.CityName,a.ProvCode,
			a.CheckDate,a.CheckNum,a.Amount,a.Own
			From [fin].[vCheckTBook] a
			Left Outer Join [sal].[Payments] b On a.DocIDI=b.DocID
			Where substring(a.DocI,1,2)='RE'
				and b.CustomerID=@CustomerID
				and a.DocIDO=0 and a.StdID=''
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [sal].[uspGetRegsAccountControlDoc]
(
	@CustomerID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocID,PayDate=a.DocDate,PayNum=a.DocNum,
			DocInv=b.DocD,c.DocDate,c.DueDate,c.Amount,c.CustomerID
		From [sal].[Payments] a
		Left Outer Join [sal].[AccRel] b On a.DocID=b.DocID 
			and substring(b.DocC,1,2)='RE'
			and substring(b.DocD,3,1)<>'X'
		Left Outer Join [sal].[Invoices] c On b.DocIDD=c.DocID
		Where a.CustomerID=@CustomerID
			and a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
			and a.Amount>0 and c.DocID is not null
		Union
		Select a.DocID,PayDate=a.DocDate,PayNum=a.DocNum,
			DocInv=b.DocD,c.DocDate,DueDate=c.DocDate,c.Amount,c.CustomerID
		From [sal].[Payments] a
		Left Outer Join [sal].[AccRel] b On a.DocID=b.DocID 
			and substring(b.DocC,1,2)='RE'
			and substring(b.DocD,3,1)='X'
		Left Outer Join [sal].[AdjustmentsAcc] c On b.DocIDD=c.DocID
		Where a.CustomerID=@CustomerID
			and a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
			and a.Amount>0 and c.DocID is not null
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [sal].[uspGetRegsAccountControlVal]
(
	@CustomerID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocID,DocVal='CHEQUE-'+d.CheckNum,ValDate=d.CheckDate,
			PagDate=a.DocDate,d.Amount
		From [sal].[Payments] a
		Left Outer Join [fin].[CheckTBook] d On a.DocID=d.DocIDI
		Where a.CustomerID=@CustomerID
			and a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
			and a.Amount>0 and d.DocIDI is not null
		Union
		Select a.DocID,DocVal='EFECTIVO',ValDate=d.DocDate,PagDate=a.DocDate,d.Amount
		From [sal].[Payments] a
		Left Outer Join [fin].[CashBook] d On a.DocID=d.DocID
		Where a.CustomerID=@CustomerID
			and a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
			and a.Amount>0 and d.DocID is not null
		Union
		Select a.DocID,DocVal='TRANSFER'+case when d.Note<>'' then '-'+d.Note else '' end,
			ValDate=d.BankDate,PagDate=a.DocDate,d.Amount
		From [sal].[Payments] a
		Left Outer Join [fin].[TransTBook] d On a.DocID=d.DocIDO
		Where a.CustomerID=@CustomerID
			and a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
			and a.Amount>0 and d.DocIDO is not null
		Union
		Select a.DocID,DocVal=isnull(e.ShortName,'IMPUESTO'),ValDate=a.DocDate,
			PagDate=a.DocDate,Amount=d.AmountTax
		From [sal].[Payments] a
		Left Outer Join [acc].[TaxBook] d On a.DocID=d.DocID
		Left Outer Join [acc].[Taxes] e On d.TaxID=e.TaxID
		Where a.CustomerID=@CustomerID
			and a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
			and a.Amount>0 and d.DocID is not null
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

--usaria esta version si quiero tener en cuenta la fecha del recibo provisorio
--Create Procedure [sal].[uspGetRegsAccountControlVal]
--(
--	@CustomerID int,
--	@DateIni char(8),@DateEnd char(8),
--	@UserLog varchar(20)
--)
--As
--Begin
--	Begin Try
--		Select a.DocID,DocVal='CHEQUE-'+d.CheckNum,ValDate=d.CheckDate,
--			PagDate=case when a.PrvDate<>'20010101' then a.PrvDate else a.DocDate end,d.Amount
--		From [sal].[Payments] a
--		Left Outer Join [fin].[CheckTBook] d On a.DocID=d.DocIDI
--		Where a.CustomerID=@CustomerID
--			and a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
--			and a.Amount>0 and d.DocIDI is not null
--		Union
--		Select a.DocID,DocVal='EFECTIVO',ValDate=d.DocDate,
--			PagDate=case when a.PrvDate<>'20010101' then a.PrvDate else a.DocDate end,d.Amount
--		From [sal].[Payments] a
--		Left Outer Join [fin].[CashBook] d On a.DocID=d.DocID
--		Where a.CustomerID=@CustomerID
--			and a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
--			and a.Amount>0 and d.DocID is not null
--		Union
--		Select a.DocID,DocVal='TRANSFER'+case when d.Note<>'' then '-'+d.Note else '' end,
--			ValDate=d.BankDate,
--			PagDate=case when a.PrvDate<>'20010101' then a.PrvDate else a.DocDate end,d.Amount
--		From [sal].[Payments] a
--		Left Outer Join [fin].[TransTBook] d On a.DocID=d.DocIDO
--		Where a.CustomerID=@CustomerID
--			and a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
--			and a.Amount>0 and d.DocIDO is not null
--		Union
--		Select a.DocID,DocVal=isnull(e.ShortName,'IMPUESTO'),ValDate=a.DocDate,
--			PagDate=case when a.PrvDate<>'20010101' then a.PrvDate else a.DocDate end,
--			Amount=d.AmountTax
--		From [sal].[Payments] a
--		Left Outer Join [acc].[TaxBook] d On a.DocID=d.DocID
--		Left Outer Join [acc].[Taxes] e On d.TaxID=e.TaxID
--		Where a.CustomerID=@CustomerID
--			and a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
--			and a.Amount>0 and d.DocID is not null
--	End Try
--	Begin Catch
--		Declare @ErrorID int,@RaisError bit=1
--		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
--		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
--	End Catch
--End	
--GO
