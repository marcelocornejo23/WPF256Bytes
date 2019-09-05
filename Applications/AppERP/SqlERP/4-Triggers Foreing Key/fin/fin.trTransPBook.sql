IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[fin].[fiTransPBook]'))
	Drop Trigger [fin].[fiTransPBook]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[fin].[fdTransPBook]'))
	Drop Trigger [fin].[fdTransPBook]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[fin].[fuTransPBook]'))
	Drop Trigger [fin].[fuTransPBook]
GO

Create Trigger [fin].[fiTransPBook] On [fin].[TransPBook] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [fin].[TransFBook]
			(TBankID,BankID,TTypeID,Amount,Doc,DocID,DocDate)
			Select TBankID,BankID,TTypeID,Amount,Doc,DocID,DocDate
				From Inserted Where TTypeID=7
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [fin].[fdTransPBook] On [fin].[TransPBook] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [fin].[TransFBook]
			Where TBankID In 
				(Select TBankID	From Inserted Where TTypeID=7)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [fin].[fuTransPBook] On [fin].[TransPBook] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [fin].[TransFBook]
			Set BankID=z.BankID,DocDate=z.DocDate,Amount=z.Amount
			From [fin].[TransFBook] y,
			(Select TBankID,BankID,DocDate,Amount
				From Inserted Where TTypeID=7) z
			Where y.TBankID=z.TBankID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
