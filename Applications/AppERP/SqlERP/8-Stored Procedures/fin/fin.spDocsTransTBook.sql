IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdDocsTransTBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspUpdDocsTransTBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetDocsTransTBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetDocsTransTBook]
GO

Create Procedure [fin].[uspUpdDocsTransTBook]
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [fin].[TransTBook]
				Set DocO='',DocIDO=0,DocDate=null
				From [fin].[TransTBook]
				Where DocIDO=@DocID and TBankID not in 
				(Select TBankID From OpenXml 
					(@iDoc,@XmlPath,2) With (TBankID int))
			Update [fin].[TransTBook]
				Set DocO=@DocAccount,DocIDO=@DocID,
					DocDate=@DocDate
				From [fin].[TransTBook] y,
				OpenXml (@iDoc,@XmlPath,2) With (TBankID int) z
				Where y.TBankID=z.TBankID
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

Create Procedure [fin].[uspGetDocsTransTBook] 
(
	@DocID int,@UserLog varchar(20)
)	
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.TBankID,a.BankID,BankName=isnull(b.Name,''),
			a.TTypeID,TTypeName=isnull(c.Name,''),a.Amount,a.BankDate,
			AccountID=isnull(d.AccountID,''),AccountName=isnull(e.Name,''),
			b.CurrencyID,Currency=isnull(d.Currency,''),
			CurrencyName=isnull(d.Name,''),a.Note
			From [fin].[TransTBook] a
			Left Outer Join [fin].[BankAccounts] b On a.BankID=b.BankID
			Left Outer Join [fin].[TransfTypes] c On a.TTypeID=c.TTypeID
			Left Outer Join [fin].[Currencies] d On b.CurrencyID=d.CurrencyID
			Left Outer Join [acc].[Accounts] e On b.AccPTraID=e.AccountID
			Where a.DocIDO=@DocID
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


