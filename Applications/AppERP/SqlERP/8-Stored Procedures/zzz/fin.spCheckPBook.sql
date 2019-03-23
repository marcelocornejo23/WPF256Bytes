IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdDocsCheckPBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspUpdDocsCheckPBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetDocsCheckPBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetDocsCheckPBook]
GO

Create Procedure [fin].[uspUpdDocsCheckPBook]
(
	@DocAccount char(15),@DocID int,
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
			Delete From [fin].[CheckPBook] Where DocID=@DocID
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [fin].[CheckPBook]
				(BankID,CheckNum,CheckDate,Amount,Doc,DocID,CreUser)
				Select BankID,CheckNum,CheckDate,Amount,@DocAccount,@DocID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (BankID int,CheckNum char(8),CheckDate date,
						Amount money)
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

Create Procedure [fin].[uspGetDocsCheckPBook] 
(
	@DocID int
)
As
Begin
	Select a.TBankID,a.BankID,b.CityID,BankName=isnull(b.Name,''),
		CityName=isnull(c.Name,''),ProvinceID=isnull(c.ProvinceID,''),
		a.CheckNum,a.CheckDate,a.Amount,a.DocID,
		AccountID=isnull(d.AccountID,''),AccountName=isnull(e.Name,''),
		b.CurrencyID,Currency=isnull(d.Currency,''),
		CurrencyName=isnull(d.Name,'')
		From [fin].[CheckPBook] a
		Left Outer Join [fin].[BankAccounts] b On a.BankID=b.BankID
		Left Outer Join [gen].[Cities] c On b.CityID=c.CityID
		Left Outer Join [fin].[Currencies] d On b.CurrencyID=d.CurrencyID
		Left Outer Join [acc].[Accounts] e On d.AccountID=e.AccountID
		Where a.DocID=@DocID
End
GO

