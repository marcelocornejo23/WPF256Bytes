IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspRepCtasMayor]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspRepCtasMayor]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspRepCtasSaldos]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspRepCtasSaldos]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspRepCtasBalance]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspRepCtasBalance]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspRepSubDiariosR]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspRepSubDiariosR]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspRepSubDiariosL]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspRepSubDiariosL]
GO

Create Procedure [acc].[uspRepSubDiariosR]
(
	@SubDiaID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.SubDiaID,SubDiaName=isnull(d.Name,''),
			b.AccountID,AccountName=isnull(c.Name,''),
			AmountDeb=sum(case when b.IsDebit=1 then b.Amount else 0 end),
			AmountHab=sum(case when b.IsDebit=0 then b.Amount else 0 end)
			From [acc].[Entries] a
			Left Outer Join [acc].[EntriesDetail] b On a.EntryID=b.EntryID
			Left Outer Join [acc].[Accounts] c On b.AccountID=c.AccountID
			Left Outer Join [acc].[SubDialy] d On a.SubDiaID=d.SubDiaID
			Where (a.SubDiaID=@SubDiaID Or @SubDiaID=0) and
				a.EntDate>=@DateIni and a.EntDate<dateadd(dd,1,@DateEnd)
				and b.AccountID Is Not Null
				and a.StdID<>'A'
			Group By a.SubDiaID,d.Name,b.AccountID,c.Name
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [acc].[uspRepSubDiariosL]
(
	@SubDiaID int,
	@EntryIni int,@EntryEnd int,
	@EntDesc varchar(100), @AccountID char(7),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.SubDiaID,SubDiaName=isnull(d.Name,''),
			a.EntDate,a.EntryID,a.EntDesc,
			b.AccountID,AccountName=isnull(c.Name,''),
			b.IsDebit,b.Amount
			From [acc].[Entries] a
			Left Outer Join [acc].[EntriesDetail] b On a.EntryID=b.EntryID
			Left Outer Join [acc].[Accounts] c On b.AccountID=c.AccountID
			Left Outer Join [acc].[SubDialy] d On a.SubDiaID=d.SubDiaID
			Where (a.SubDiaID=@SubDiaID Or @SubDiaID=0) and
				a.EntDate>=@DateIni and a.EntDate<dateadd(dd,1,@DateEnd)
				and a.StdID<>'A'
				and (@EntryEnd=0 or (a.EntryID>=@EntryIni and a.EntryID<=@EntryEnd))
				and (len(rtrim(@EntDesc))=0 or a.EntDesc Like @EntDesc+'%')
				and (len(rtrim(@AccountID))=0 or b.AccountID=@AccountID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [acc].[uspRepCtasMayor]
(
	@AccountIni char(7),@AccountEnd char(7),
	@DateIni char(8),@DateEnd char(8),
	@SaldoAnt bit,@UserLog varchar(20)
)
As
Begin
	Begin Try
		If @SaldoAnt=1
			Begin
				Select SubDiaID=0,SubDiaName='',EntDate=dateadd(dd,-1,@DateIni),
					EntryID=0,EntDesc='SALDO ANTERIOR',
					b.AccountID,AccountName=isnull(c.Name,''),
					Amount=sum(case when b.IsDebit=1 then b.Amount else b.Amount *-1 end)
					From [acc].[Entries] a
					Left Outer Join [acc].[EntriesDetail] b On a.EntryID=b.EntryID
					Left Outer Join [acc].[Accounts] c On b.AccountID=c.AccountID
					Where ((b.AccountID>=@AccountIni and b.AccountID<=@AccountEnd) 
						or @AccountIni='') 
						and a.EntDate<@DateIni 
						and a.StdID<>'A'
					Group By b.AccountID,c.Name
					Union
					Select a.SubDiaID,SubDiaName=isnull(d.Name,''),
						a.EntDate,a.EntryID,a.EntDesc,
						b.AccountID,AccountName=isnull(c.Name,''),
						Amount=case when b.IsDebit=1 then b.Amount else b.Amount*-1 end
						From [acc].[Entries] a
						Left Outer Join [acc].[EntriesDetail] b On a.EntryID=b.EntryID
						Left Outer Join [acc].[Accounts] c On b.AccountID=c.AccountID
						Left Outer Join [acc].[SubDialy] d On a.SubDiaID=d.SubDiaID
						Where ((b.AccountID>=@AccountIni and b.AccountID<=@AccountEnd) 
							or @AccountIni='') 
							and a.EntDate>=@DateIni 
							and a.EntDate<dateadd(dd,1,@DateEnd)
							and a.StdID<>'A'
			End
		Else
			Select a.SubDiaID,SubDiaName=isnull(d.Name,''),
				a.EntDate,a.EntryID,a.EntDesc,
				b.AccountID,AccountName=isnull(c.Name,''),
				Amount=case when b.IsDebit=1 then b.Amount else b.Amount*-1 end
				From [acc].[Entries] a
				Left Outer Join [acc].[EntriesDetail] b On a.EntryID=b.EntryID
				Left Outer Join [acc].[Accounts] c On b.AccountID=c.AccountID
				Left Outer Join [acc].[SubDialy] d On a.SubDiaID=d.SubDiaID
				Where ((b.AccountID>=@AccountIni and b.AccountID<=@AccountEnd) 
					or @AccountIni='') 
					and a.EntDate>=@DateIni 
					and a.EntDate<dateadd(dd,1,@DateEnd)
					and a.StdID<>'A'
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [acc].[uspRepCtasSaldos]
(
	@AccountIni char(7),@AccountEnd char(7),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select b.AccountID,AccountName=isnull(c.Name,''),
			AmountDeb=sum(case when b.IsDebit=1 then b.Amount else 0 end),
			AmountHab=sum(case when b.IsDebit=0 then b.Amount else 0 end)
			From [acc].[Entries] a
			Left Outer Join [acc].[EntriesDetail] b On a.EntryID=b.EntryID
			Left Outer Join [acc].[Accounts] c On b.AccountID=c.AccountID
			Where ((b.AccountID>=@AccountIni and b.AccountID<=@AccountEnd) 
				or @AccountIni='') 
				and a.EntDate>=@DateIni 
				and a.EntDate<dateadd(dd,1,@DateEnd)
				and a.StdID<>'A'
			Group By b.AccountID,c.Name
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [acc].[uspRepCtasBalance]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select y.AccountID,AccountName=y.Name,
			AmountDeb=isnull(z.AmountDeb,0),
			AmountHab=isnull(z.AmountHab,0)
			From [acc].[Accounts] y
			Left Outer Join (Select b.AccountID,
				AmountDeb=sum(case when b.IsDebit=1 then b.Amount else 0 end),
				AmountHab=sum(case when b.IsDebit=0 then b.Amount else 0 end)
				From [acc].[Entries] a
				Left Outer Join [acc].[EntriesDetail] b On a.EntryID=b.EntryID
				Where a.EntDate>=@DateIni and a.EntDate<dateadd(dd,1,@DateEnd)
					and a.StdID<>'A'
				Group By b.AccountID) z On y.AccountID=z.AccountID
			Where y.Active=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
