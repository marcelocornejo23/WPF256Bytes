IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdDocsCashBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspUpdDocsCashBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetDocsCashBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetDocsCashBook]
GO

Create Procedure [fin].[uspUpdDocsCashBook]
(
	@DocAccount char(15),@DocID int,@DocDate date,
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
				(Doc,DocID,DocDate,CashID,Amount)
				Select @DocAccount,@DocID,@DocDate,CashID,Amount
					From OpenXml (@iDoc,@XmlPath,2) 
					With (CashID int,Amount money)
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

Create Procedure [fin].[uspGetDocsCashBook] 
(
	@DocID int
)
As
Begin
	Select a.TBankID,a.DocID,a.CashID,CashName=isnull(b.Name,''),
		ShortName=isnull(b.ShortName,''),a.Amount,
		b.AccountID,AccountName=isnull(c.Name,''),
		b.CurrencyID,Currency=isnull(d.Currency,''),
		CurrencyName=isnull(d.Name,'')
		From [fin].[CashBook] a
		Left Outer Join [fin].[Cash] b On a.CashID=b.CashID
		Left Outer Join [acc].[Accounts] c On b.AccountID=c.AccountID
		Left Outer Join [fin].[Currencies] d On b.CurrencyID=d.CurrencyID
		Where a.DocID=@DocID
End
GO

