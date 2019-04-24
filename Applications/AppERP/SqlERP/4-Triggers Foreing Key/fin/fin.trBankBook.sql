IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[fin].[ufnGetDocIDB]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [fin].[ufnGetDocIDB]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[fin].[ufnGetBankDate]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [fin].[ufnGetBankDate]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[fin].[ufnGetCheckStd]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [fin].[ufnGetCheckStd]
GO

Create Function [fin].[ufnGetDocIDB]
(
	@TBankID int,@TypeID tinyint,@DocID int
)
Returns Int
As
Begin
	Declare @RetVal Int
	Set @RetVal=(Select Top 1 DocID From [fin].[BankBook]	
		Where TBankID=@TBankID and TypeID=@TypeID	
			and DocID<>@DocID
		Order By BankDate Desc)
	If @RetVal Is Null Set @RetVal=0
	Return @RetVal
End
GO

Create Function [fin].[ufnGetBankDate]
(
	@TBankID int,@TypeID tinyint,@DocID int
)
Returns Date
As
Begin
	Declare @RetVal Date
	Set @RetVal=(Select Top 1 BankDate From [fin].[BankBook]	
		Where TBankID=@TBankID and TypeID=@TypeID	
			and DocID<>@DocID
		Order By BankDate Desc)
	Return @RetVal
End
GO

Create Function [fin].[ufnGetCheckStd]
(
	@TBankID int,@TypeID tinyint,@DocID int
)
Returns Char(1)
As
Begin
	Declare @RetVal Char(1)
	Set @RetVal=(Select Top 1 case when @TypeID=1 and IsDebit=0 then ' '
		when @TypeID=1 and IsDebit=1 then 'R'
		when @TypeID=2 and IsDebit=0 then 'R'
		when @TypeID=2 and IsDebit=1 then ' ' end
		From [fin].[BankBook] Where TBankID=@TBankID and TypeID=@TypeID
			and DocID<>@DocID Order By BankDate Desc)
	If @RetVal Is Null Set @RetVal=' '
	Return @RetVal
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[fin].[fiBankBook]'))
	Drop Trigger [fin].[fiBankBook]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[fin].[fdBankBook]'))
	Drop Trigger [fin].[fdBankBook]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[fin].[fuBankBook]'))
	Drop Trigger [fin].[fuBankBook]
GO

Create Trigger [fin].[fiBankBook] On [fin].[BankBook] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [fin].[CheckTBook]
			Set BankDate=i.BankDate,DocIDB=i.DocID,
				StdID=case when i.IsDebit=1 then 'R' else ' ' end
			From [fin].[CheckTBook] x, Inserted i
			Where i.TypeID=1 and x.TBankID=i.TBankID
		Update [fin].[CheckPBook]
			Set BankDate=i.BankDate,DocIDB=i.DocID,
				StdID=case when i.IsDebit=0 then 'R' else ' ' end
			From [fin].[CheckPBook] x, Inserted i
			Where i.TypeID=2 and x.TBankID=i.TBankID
		Update [fin].[TransPBook]
			Set BankDate=i.BankDate,DocIDB=i.DocID
			From [fin].[TransPBook] x, Inserted i
			Where i.TypeID=4 and x.TBankID=i.TBankID
		Update [fin].[CashBook]
			Set BankDate=i.BankDate,DocIDB=i.DocID
			From [fin].[CashBook] x, Inserted i
			Where i.TypeID=5 and x.TBankID=i.TBankID
		Update [fin].[CheckFBook]
			Set BankDate=i.BankDate,DocIDB=i.DocID
			From [fin].[CheckFBook] x, Inserted i
			Where i.TypeID=8 and x.TBankID=i.TBankID
		Update [fin].[TransTBook]
			Set BankDate=i.BankDate
			From [fin].[TransTBook] x, Inserted i
			Where i.TypeID=3 and x.TBankID=i.TBankID
		Update [fin].[TransFBook]
			Set BankDate=i.BankDate,DocIDB=i.DocID
			From [fin].[TransFBook] x, Inserted i
			Where i.TypeID=9 and x.TBankID=i.TBankID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [fin].[fuBankBook] On [fin].[BankBook] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(BankDate)
			Begin
				Update [fin].[CheckTBook]
					Set BankDate=i.BankDate,DocIDB=i.DocID,
						StdID=case when i.IsDebit=1 then 'R' else ' ' end
					From [fin].[CheckTBook] x, Inserted i
					Where i.TypeID=1 and x.TBankID=i.TBankID
				Update [fin].[CheckPBook]
					Set BankDate=i.BankDate,DocIDB=i.DocID,
						StdID=case when i.IsDebit=0 then 'R' else ' ' end
					From [fin].[CheckPBook] x, Inserted i
					Where i.TypeID=2 and x.TBankID=i.TBankID
				Update [fin].[TransPBook]
					Set BankDate=i.BankDate,DocIDB=i.DocID
					From [fin].[TransPBook] x, Inserted i
					Where i.TypeID=4 and x.TBankID=i.TBankID
				Update [fin].[CashBook]
					Set BankDate=i.BankDate,DocIDB=i.DocID
					From [fin].[CashBook] x, Inserted i
					Where i.TypeID=5 and x.TBankID=i.TBankID
				Update [fin].[CheckFBook]
					Set BankDate=i.BankDate,DocIDB=i.DocID
					From [fin].[CheckFBook] x, Inserted i
					Where i.TypeID=8 and x.TBankID=i.TBankID
				Update [fin].[TransTBook]
					Set BankDate=i.BankDate
					From [fin].[TransTBook] x, Inserted i
					Where i.TypeID=9 and x.TBankID=i.TBankID
				Update [fin].[TransFBook]
					Set BankDate=i.BankDate,DocIDB=i.DocID
					From [fin].[TransFBook] x, Inserted i
					Where i.TypeID=9 and x.TBankID=i.TBankID
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [fin].[fdBankBook] On [fin].[BankBook] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [fin].[CheckTBook]
			Set BankDate=[fin].[ufnGetBankDate](x.TBankID,d.TypeID,d.DocID),
				DocIDB=[fin].[ufnGetDocIDB](x.TBankID,d.TypeID,d.DocID),
				StdID=[fin].[ufnGetCheckStd](x.TBankID,d.TypeID,d.DocID)
			From [fin].[CheckTBook] x, Deleted d
			Where d.TypeID=1 and x.TBankID=d.TBankID
		Update [fin].[CheckPBook]
			Set BankDate=[fin].[ufnGetBankDate](x.TBankID,d.TypeID,d.DocID),
				DocIDB=[fin].[ufnGetDocIDB](x.TBankID,d.TypeID,d.DocID),
				StdID=[fin].[ufnGetCheckStd](x.TBankID,d.TypeID,d.DocID)
			From [fin].[CheckPBook] x, Deleted d
			Where d.TypeID=2 and x.TBankID=d.TBankID
		Delete [fin].[TransTBook] Where TBankID In 
			(Select TBankID From Deleted Where TypeID=3 and DocIDO=0)
		Update [fin].[TransPBook]
			Set BankDate=[fin].[ufnGetBankDate](x.TBankID,d.TypeID,d.DocID),
				DocIDB=[fin].[ufnGetDocIDB](x.TBankID,d.TypeID,d.DocID)
			From [fin].[TransPBook] x, Deleted d
			Where d.TypeID=4 and x.TBankID=d.TBankID
		Update [fin].[CashBook]
			Set BankDate=[fin].[ufnGetBankDate](x.TBankID,d.TypeID,d.DocID),
				DocIDB=[fin].[ufnGetDocIDB](x.TBankID,d.TypeID,d.DocID)
			From [fin].[CashBook] x, Deleted d
			Where d.TypeID=5 and x.TBankID=d.TBankID
		Update [fin].[CheckFBook]
			Set BankDate=[fin].[ufnGetBankDate](x.TBankID,d.TypeID,d.DocID),
				DocIDB=[fin].[ufnGetDocIDB](x.TBankID,d.TypeID,d.DocID)
			From [fin].[CheckFBook] x, Deleted d
			Where d.TypeID=8 and x.TBankID=d.TBankID
		Update [fin].[TransFBook]
			Set BankDate=[fin].[ufnGetBankDate](x.TBankID,d.TypeID,d.DocID),
				DocIDB=[fin].[ufnGetDocIDB](x.TBankID,d.TypeID,d.DocID)
			From [fin].[TransFBook] x, Deleted d
			Where d.TypeID=9 and x.TBankID=d.TBankID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO