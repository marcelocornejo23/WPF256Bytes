IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetRegsAccountControlInv]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetRegsAccountControlInv]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetRegsAccountControlPay]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetRegsAccountControlPay]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetRegsAccountControlPen]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetRegsAccountControlPen]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetRegsAccountControlChe]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetRegsAccountControlChe]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetRegsAccountControlDoc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetRegsAccountControlDoc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetRegsAccountControlVal]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetRegsAccountControlVal]
GO

Create Procedure [pur].[uspGetRegsAccountControlInv]
(
	@SupplierID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select SupplierID,SupplierName,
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
				MesNum=DATEPART(MONTH,a.DocDate),
				Amount=sum(case when a.Doc='FC' or a.Doc='ND' then a.Amount else a.Amount*-1 end)
				From [pur].[Invoices] a
				Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				    and (@SupplierID=a.SupplierID 
					or a.SupplierID in (Select SupplierID From [pur].[Suppliers] Where SuppPayID=@SupplierID))
					and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
				Group By a.SupplierID,b.Name,a.DocDate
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

Create Procedure [pur].[uspGetRegsAccountControlPay]
(
	@SupplierID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select SupplierID,SupplierName,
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
				MesNum=DATEPART(MONTH,a.DocDate),Amount=sum(a.Amount)
				From [pur].[Payments] a
				Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				    and (@SupplierID=a.SupplierID)
					and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
				Group By a.SupplierID,b.Name,a.DocDate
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

Create Procedure [pur].[uspGetRegsAccountControlPen]
(
	@SupplierID int,@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocID,a.Doc,a.DocDate,a.Doc,a.DueDate,
			EntityID=isnull(c.SupplierID,0),EntityName=isnull(c.Name,''),
			FinDate=case when b.FinDate is null then '19000101' else b.FinDate end,
			DiscFinc=isnull(b.DiscFinc,0),
			AmountDoc=a.AmountDoc,AmountPay=a.AmountPay,AmountPan=a.AmountPan
		From [pur].[Accounts] a
		Left Outer Join [pur].[Invoices] b On a.DocID=b.DocID
		Left Outer Join [pur].[Suppliers] c On b.SupplierID=c.SupplierID
		Where a.SupplierID=@SupplierID
			and substring(a.Doc,3,1)<>'X'
			and substring(a.Doc,1,2) In ('FC','ND')
			and a.AmountDoc<>a.AmountPay+a.AmountPan
		Union
		Select a.DocID,a.Doc,a.DocDate,a.Doc,a.DueDate,
			EntityID=isnull(c.SupplierID,0),EntityName=isnull(c.Name,''),
			FinDate=case when b.FinDate is null then '19000101' else b.FinDate end,
			DiscFinc=isnull(b.DiscFinc,0),
			AmountDoc=a.AmountDoc*-1,AmountPay=a.AmountPay*-1,AmountPan=a.AmountPan*-1
		From [pur].[Accounts] a
		Left Outer Join [pur].[Invoices] b On b.Doc='NC' and a.DocID=b.DocID
		Left Outer Join [pur].[Suppliers] c On b.SupplierID=c.SupplierID
		Where a.SupplierID=@SupplierID
			and substring(a.Doc,3,1)<>'X'
			and substring(a.Doc,1,2)='NC'
			and a.AmountDoc<>a.AmountPay+a.AmountPan
		Union
		Select a.DocID,a.Doc,a.DocDate,a.Doc,a.DueDate,
			EntityID=isnull(c.SupplierID,0),EntityName=isnull(c.Name,''),
			FinDate=a.DueDate,DiscFinc=0,
			AmountDoc=a.AmountDoc,AmountPay=a.AmountPay,AmountPan=a.AmountPan
		From [pur].[Accounts] a
		Left Outer Join [pur].[AdjustmentsAcc] b On a.DocID=b.DocID
		Left Outer Join [pur].[Suppliers] c On a.SupplierID=c.SupplierID
		Where a.SupplierID=@SupplierID
			and substring(a.Doc,3,1)='X' 
			and substring(a.Doc,1,2) In ('FC','ND')
			and a.AmountDoc<>a.AmountPay+a.AmountPan
		Union
		Select a.DocID,a.Doc,a.DocDate,a.Doc,a.DueDate,
			EntityID=isnull(c.SupplierID,0),EntityName=isnull(c.Name,''),
			FinDate=a.DueDate,DiscFinc=0,
			AmountDoc=a.AmountDoc*-1,AmountPay=a.AmountPay*-1,AmountPan=a.AmountPan*-1
		From [pur].[Accounts] a
		Left Outer Join [pur].[AdjustmentsAcc] b On b.Doc='NC' and a.DocID=b.DocID
		Left Outer Join [pur].[Suppliers] c On a.SupplierID=c.SupplierID
		Where a.SupplierID=@SupplierID
			and substring(a.Doc,3,1)='X'
			and substring(a.Doc,1,2)='NC'
			and a.AmountDoc<>a.AmountPay+a.AmountPan
		Union
		Select a.DocID,a.Doc,a.DocDate,a.Doc,a.DueDate,
			EntityID=b.SupplierID,EntityName=isnull(c.Name,''),
			FinDate='19000101',	DiscFinc=0,
			AmountDoc=a.AmountDoc*-1,AmountPay=a.AmountPay*-1,AmountPan=a.AmountPan*-1
		From [pur].[Accounts] a
		Left Outer Join [pur].[Payments] b On a.DocID=b.DocID
		Left Outer Join [pur].[Suppliers] c On b.SupplierID=c.SupplierID
		Where a.SupplierID=@SupplierID
			and substring(a.Doc,1,2)='OP'
			and a.AmountDoc<>a.AmountPay+a.AmountPan
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [pur].[uspGetRegsAccountControlChe]
(
	@SupplierID int,@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.BankID,a.BankName,a.CityName,a.ProvCode,
			a.CheckDate,a.CheckNum,a.Amount,Own=1
			From [fin].[vCheckPBook] a
			Left Outer Join [pur].[Payments] b On a.DocID=b.DocID
			Where substring(a.Doc,1,2)='OP'
				and b.SupplierID=@SupplierID
				and a.DocIDB=0 and a.StdID=''
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [pur].[uspGetRegsAccountControlDoc]
(
	@SupplierID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocID,PayDate=a.DocDate,PayNum=a.DocNum,
			DocInv=b.DocD,c.DocDate,c.DueDate,c.Amount,c.SupplierID
		From [pur].[Payments] a
		Left Outer Join [pur].[AccRel] b On a.DocID=b.DocID 
			and substring(b.DocC,1,2)='OP'
			and substring(b.DocD,3,1)<>'X'
		Left Outer Join [pur].[Invoices] c On b.DocIDD=c.DocID
		Where a.SupplierID=@SupplierID
			and a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
			and a.Amount>0 and c.DocID is not null
		Union
		Select a.DocID,PayDate=a.DocDate,PayNum=a.DocNum,
			DocInv=b.DocD,c.DocDate,DueDate=c.DocDate,c.Amount,c.SupplierID
		From [pur].[Payments] a
		Left Outer Join [pur].[AccRel] b On a.DocID=b.DocID 
			and substring(b.DocC,1,2)='OP'
			and substring(b.DocD,3,1)='X'
		Left Outer Join [pur].[AdjustmentsAcc] c On b.DocIDD=c.DocID
		Where a.SupplierID=@SupplierID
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

Create Procedure [pur].[uspGetRegsAccountControlVal]
(
	@SupplierID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocID,DocVal='CHEQUE-'+d.CheckNum,ValDate=d.CheckDate,
			PagDate=a.DocDate,d.Amount
		From [pur].[Payments] a
		Left Outer Join [fin].[CheckPBook] d On a.DocID=d.DocID
		Where a.SupplierID=@SupplierID
			and a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
			and a.Amount>0 and d.DocID is not null
		Union
		Select a.DocID,DocVal='CHEQUE-'+d.CheckNum,ValDate=d.CheckDate,
			PagDate=a.DocDate,d.Amount
		From [pur].[Payments] a
		Left Outer Join [fin].[CheckTBook] d On a.DocID=d.DocIDO
		Where a.SupplierID=@SupplierID
			and a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
			and a.Amount>0 and d.DocIDO is not null
		Union
		Select a.DocID,DocVal='EFECTIVO',ValDate=d.DocDate,
			PagDate=a.DocDate,d.Amount
		From [pur].[Payments] a
		Left Outer Join [fin].[CashBook] d On a.DocID=d.DocID
		Where a.SupplierID=@SupplierID
			and a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
			and a.Amount>0 and d.DocID is not null
		Union
		Select a.DocID,DocVal='TRANSFERENCIA',
			ValDate=d.BankDate,PagDate=a.DocDate,d.Amount
		From [pur].[Payments] a
		Left Outer Join [fin].[TransPBook] d On a.DocID=d.DocID
		Where a.SupplierID=@SupplierID
			and a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
			and a.Amount>0 and d.DocID is not null
		Union
		Select a.DocID,DocVal=isnull(e.ShortName,'IMPUESTO'),
			ValDate=a.DocDate,PagDate=a.DocDate,Amount=d.AmountTax
		From [pur].[Payments] a
		Left Outer Join [acc].[TaxBook] d On a.DocID=d.DocID
		Left Outer Join [acc].[Taxes] e On d.TaxID=e.TaxID
		Where a.SupplierID=@SupplierID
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

