IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdDocsCheckPBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspUpdDocsCheckPBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetDocsCheckPBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetDocsCheckPBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCheckPBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetCheckPBook]
GO

Create Procedure [fin].[uspUpdDocsCheckPBook]
(
	@DocID int,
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
			Delete y From [fin].[CheckPBook] y,
				(Select a.TBankID From [fin].[CheckPBook] a
					Left Outer Join OpenXml (@iDoc,@XmlPath,2) 
					With (TBankID int) b On a.TBankID=b.TBankID
					Where a.DocID=@DocID and b.TBankID Is Null) z
				Where y.TBankID=z.TBankID

			Update [fin].[CheckPBook]
				Set BankID=z.BankID,CheckNum=z.CheckNum,
					CheckDate=z.CheckDate,DepoDate=z.CheckDate,
					Amount=z.Amount
				From [fin].[CheckPBook] y,
				OpenXml (@iDoc,@XmlPath,2) 
					With (BankID int,CityID int,CurrencyID int,
						CheckNum char(8),CheckDate date,
						Amount money,TBankID int) z
				Where y.TBankID=z.TBankID

			Insert Into [fin].[CheckPBook]
				(BankID,CheckNum,CheckDate,DepoDate,Amount,DocID,CreUser)
				Select BankID,CheckNum,CheckDate,CheckDate,Amount,@DocID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (BankID int,CheckNum char(8),CheckDate date,
						Amount money,TBankID int)
					Where TBankID=0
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
	@DocID int,@UserLog varchar(20)
)	
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.TBankID,a.BankID,b.CityID,BankName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			a.CheckNum,a.CheckDate,a.Amount,a.DocID,
			AccountID=isnull(b.AccPDebID,''),AccountName=isnull(e.Name,''),
			b.CurrencyID,Currency=isnull(d.Currency,''),
			CurrencyName=isnull(d.Name,''),
			IsLocked=case when a.DocIDB=0 then 0 else 1 end,
			MsgLocked=case when a.DocIDB=0 then '' else 'CBX'+
				Right('00000000'+Convert(varchar(8),a.DocIDB),8)+' '+
				Convert(nvarchar(MAX), a.BankDate, 3) end
			From [fin].[CheckPBook] a
			Left Outer Join [fin].[BankAccounts] b On a.BankID=b.BankID
			Left Outer Join [gen].[Cities] c On b.CityID=c.CityID
			Left Outer Join [fin].[Currencies] d On b.CurrencyID=d.CurrencyID
			Left Outer Join [acc].[Accounts] e On b.AccPDebID=e.AccountID
			Where a.DocID=@DocID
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

Create Procedure [fin].[uspGetCheckPBook] 
(
	@BankID int,@CheckNum char(8),
	@UserLog varchar(20)
)	
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.TBankID,a.BankID,b.CityID,BankName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			a.CheckNum,a.CheckDate,a.Amount,a.DocID,
			AccountID=isnull(b.AccPDebID,''),AccountName=isnull(e.Name,''),
			b.CurrencyID,Currency=isnull(d.Currency,''),
			CurrencyName=isnull(d.Name,''),MsgInvalid=isnull(z.Doc,'')
			From [fin].[CheckPBook] a
			Left Outer Join [fin].[BankAccounts] b On a.BankID=b.BankID
			Left Outer Join [gen].[Cities] c On b.CityID=c.CityID
			Left Outer Join [fin].[Currencies] d On b.CurrencyID=d.CurrencyID
			Left Outer Join [acc].[Accounts] e On b.AccPDebID=e.AccountID
			Left Outer Join [gen].[Documents] z On a.DocID=z.DocID
			Where a.BankID=@BankID and a.CheckNum=@CheckNum
				and a.StdID=''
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

