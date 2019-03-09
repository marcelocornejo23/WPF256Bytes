IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCashDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetCashDocs] 
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCrudCashDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetCrudCashDocs] 
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdCrudCashDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspUpdCrudCashDocs] 
GO
Create Procedure [fin].[uspGetCashDocs] 
	(
		@DocTyp char(2),@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CashID,b.AccountID,c.Currency,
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
		Select a.CashID,b.AccountID,c.Currency,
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
		Select CashID=0,d.AccountID,c.Currency,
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
Create Procedure [fin].[uspGetCrudCashDocs] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select CashID=0,a.DocTyp,DocTypName=a.Name,Active=0
				From [gen].[AppDocs] a
				Where a.DocTyp In ('DP','IV','OP','PG','RE','TC','TB')		
		Else
			Select CashID=@EntityID,a.DocTyp,DocTypName=a.Name,
				Active=case when b.CashID is null then 0 else 1 end
				From [gen].[AppDocs] a
				Left Outer Join [fin].[CashDocs] b On a.DocTyp=b.DocTyp
					and b.CashID=@EntityID
				Where a.DocTyp In ('DP','IV','OP','PG','RE','TC','TB')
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

Create Procedure [fin].[uspUpdCrudCashDocs]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete a From [fin].[CashDocs] a
			Left Outer Join OpenXml (@iDoc,@XmlPath,2) 
				With (CashID int,DocTyp char(2),Active bit) b On a.CashID=b.CashID
				Where b.Active=0
			Insert [fin].[CashDocs]
				(CashID,DocTyp)
				Select a.CashID,a.DocTyp
					From OpenXml (@iDoc,@XmlPath,2) 
					With (CashID int,DocTyp char(2),Active bit) a
					Left Outer Join [fin].[CashDocs] b On a.CashID=b.CashID
						and a.DocTyp=b.DocTyp
					Where Active=1 and b.DocTyp is null
			Set @Flag=@@Rowcount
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