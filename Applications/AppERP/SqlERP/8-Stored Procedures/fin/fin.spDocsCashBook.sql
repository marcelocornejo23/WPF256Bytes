IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdDocsCashBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspUpdDocsCashBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetDocsCashBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetDocsCashBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCashDoc]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCashDoc]
GO

Create Procedure [fin].[uspUpdDocsCashBook]
(
	@DocID int,@DocDate date,
	@XmlPath varchar(100),@XmlEntity nvarchar(max),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Delete From [fin].[CashBook] Where DocID=@DocID
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [fin].[CashBook]
				(DocID,DocDate,CashID,Amount)
				Select @DocID,@DocDate,CashID,Amount
					From OpenXml (@iDoc,@XmlPath,2) 
					With (CashID int,Amount money)
					Where CashID>0 and Amount>0
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspGetCashDoc] 
	(
		@DocTyp char(2),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
	Select CashID,Name,ShortName,Active,
		Currency,CurrencyID,CurrencyName,
		AccountID,AccountName
		From [fin].[vCash]
		Where Enabled=1
	Union
	Select CashID=0,Name='AJUSTE',ShortName='AJUSTE',Active=1,
		c.Currency,c.CurrencyID,CurrencyName=isnull(c.Name,''),
		d.AccountID,AccountName=isnull(d.Name,'')
		From [dbo].[Parameters] a
		Left Outer Join [fin].[Currencies] c On c.CurrencyID=1
		Left Outer Join [acc].[Accounts] d On d.AccountID=a.AccVarID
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

Create Procedure [fin].[uspGetDocsCashBook] 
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
			ShortName=isnull(b.ShortName,''),
			CurrencyName=isnull(c.Name,''),
			AccountName=isnull(d.Name,''),
			Amount=isnull(e.Amount,0)
			From [fin].[CashDocs] a
			Left Outer Join [fin].[vCash] b On a.CashID=b.CashID
			Left Outer Join [fin].[Currencies] c On b.CurrencyID=c.CurrencyID
			Left Outer Join [acc].[Accounts] d On b.AccountID=d.AccountID
			Left Outer Join [fin].[CashBook] e On e.DocID=@DocID and a.CashID=e.CashID 
			Where a.DocTyp=@DocTyp
		Union
		Select a.DocID,a.CashID,b.AccountID,c.Currency,
			CashName=isnull(b.Name,''),
			ShortName=isnull(b.ShortName,''),
			CurrencyName=isnull(c.Name,''),
			AccountName=isnull(d.Name,''),
			a.Amount
			From [fin].[CashBook] a
			Left Outer Join [fin].[vCash] b On a.CashID=b.CashID
			Left Outer Join [fin].[Currencies] c On b.CurrencyID=c.CurrencyID
			Left Outer Join [acc].[Accounts] d On b.AccountID=d.AccountID
			Where a.DocID=@DocID and a.CashID Not In  
				(Select CashID From [fin].[CashDocs] Where DocTyp=@DocTyp)
		Union
		Select DocID=0,CashID=0,d.AccountID,c.Currency,
			CashName='AJUSTE',ShortName='AJUSTE',
			CurrencyName=isnull(c.Name,''),
			AccountName=isnull(d.Name,''),
			Amount=case when @DocTyp='RE' then isnull(e.AmountVar,0)
				when @DocTyp='OP' then isnull(f.AmountVar,0)
				else isnull(g.AmountVar,0) end
			From [dbo].[Parameters] a
			Left Outer Join [fin].[Currencies] c On c.CurrencyID=1
			Left Outer Join [acc].[Accounts] d On d.AccountID=a.AccVarID
			Left Outer Join [sal].[Payments] e On @DocTyp='RE' and e.DocID=@DocID
			Left Outer Join [pur].[Payments] f On @DocTyp='OP' and f.DocID=@DocID
			Left Outer Join [fin].[PaymentsVarE] g On @DocTyp='PG' and g.DocID=@DocID
			Where @DocTyp In ('RE','OP','PG')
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

