IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetDocsCashs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetDocsCashs] 
GO
Create Procedure [fin].[uspGetDocsCashs] 
	(
		@DocTyp char(2),@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select DocID=isnull(e.DocID,0),a.CashID,b.AccountID,c.Currency,
			CashName=isnull(b.Name,''),
			ShortName=case when b.ShortName='' then b. Name else b.ShortName end,
			CurrencyName=isnull(c.Name,''),
			AccountName=isnull(d.Name,''),
			Amount=isnull(e.Amount,0)
			From [fin].[CashDocs] a
			Left Outer Join [fin].[Cash] b On a.CashID=b.CashID
			Left Outer Join [fin].[Currencies] c On b.CurrencyID=c.CurrencyID
			Left Outer Join [acc].[Accounts] d On b.AccountID=d.AccountID
			Left Outer Join [fin].[CashBook] e On e.DocID=@DocID and a.CashID=e.CashID 
			Where a.DocTyp=@DocTyp
		Union
		Select a.DocID,a.CashID,b.AccountID,c.Currency,
			CashName=isnull(b.Name,''),
			ShortName=case when b.ShortName='' then b. Name else b.ShortName end,
			CurrencyName=isnull(c.Name,''),
			AccountName=isnull(d.Name,''),
			a.Amount
			From [fin].[CashBook] a
			Left Outer Join [fin].[Cash] b On a.CashID=b.CashID
			Left Outer Join [fin].[Currencies] c On b.CurrencyID=c.CurrencyID
			Left Outer Join [acc].[Accounts] d On b.AccountID=d.AccountID
			Where a.DocID=@DocID and a.CashID Not In 
				(Select CashID From [fin].[CashDocs] Where DocTyp=@DocTyp)
		Union
		Select DocID=0,CashID=0,d.AccountID,c.Currency,
			CashName='AJUSTES',ShortName='AJUSTES',
			CurrencyName=isnull(c.Name,''),
			AccountName=isnull(d.Name,''),
			Amount=case when @DocTyp='RE' then isnull(e.AmountVar,0)
				else isnull(f.AmountVar,0) end
			From [dbo].[Parameters] a
			Left Outer Join [fin].[Currencies] c On c.CurrencyID=1
			Left Outer Join [acc].[Accounts] d On d.AccountID=a.AccVarID
			Left Outer Join [sal].[Payments] e On @DocTyp='RE' and e.DocID=@DocID
			Left Outer Join [pur].[Payments] f On @DocTyp='OP' and f.DocID=@DocID
			Where @DocTyp In ('RE','OP')
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO
