IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdDocsTransPBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspUpdDocsTransPBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetDocsTransPBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetDocsTransPBook]
GO

Create Procedure [fin].[uspUpdDocsTransPBook]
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete y From [fin].[TransPBook] y,
				(Select a.TBankID From [fin].[TransPBook] a
					Left Outer Join OpenXml (@iDoc,@XmlPath,2) 
					With (TBankID int) b On a.TBankID=b.TBankID
					Where a.DocID=@DocID and b.TBankID Is Null) z
				Where y.TBankID=z.TBankID

			Update [fin].[TransPBook]
				Set BankID=z.BankID,TTypeID=z.TTypeID,
					DocDate=z.DocDate,Amount=z.Amount
				From [fin].[TransPBook] y,
				OpenXml (@iDoc,@XmlPath,2) 
					With (BankID int,TTypeID int,Amount money,TBankID int,DocDate date) z
				Where y.TBankID=z.TBankID

			Insert Into [fin].[TransPBook]
				(BankID,TTypeID,Amount,Doc,DocID,DocDate)
				Select BankID,TTypeID,Amount,@DocAccount,@DocID,DocDate
					From OpenXml (@iDoc,@XmlPath,2) 
					With (BankID int,TTypeID int,Amount money,TBankID int,DocDate date)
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

Create Procedure [fin].[uspGetDocsTransPBook] 
(
	@DocID int,@UserLog varchar(20)
)	
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.TBankID,a.BankID,BankName=isnull(b.Name,''),
			a.TTypeID,TTypeName=isnull(c.Name,''),a.DocDate,a.Amount,a.DocID,
			AccountID=isnull(b.AccPDebID,''),AccountName=isnull(e.Name,''),
			b.CurrencyID,Currency=isnull(d.Currency,''),
			CurrencyName=isnull(d.Name,''),
			IsLocked=case when a.DocIDB=0 then 0 else 1 end,
			MsgLocked=case when a.DocIDB=0 then '' else 'CBX'+
				Right('00000000'+Convert(varchar(8),a.DocIDB),8)+' '+
				Convert(nvarchar(MAX), a.BankDate, 3) end
			From [fin].[TransPBook] a
			Left Outer Join [fin].[BankAccounts] b On a.BankID=b.BankID
			Left Outer Join [fin].[TransfTypes] c On a.TTypeID=c.TTypeID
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


