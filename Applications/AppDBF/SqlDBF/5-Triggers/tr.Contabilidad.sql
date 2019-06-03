IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbf].[ficonPlaBos]'))
	Drop Trigger [dbf].[ficonPlaBos]
GO

Create Trigger [dbf].[ficonPlaBos] On [dbf].[conPlaBOS] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [256DRO].[acc].[Accounts]
			(AccountID,Name,Entries)
			Select convert(char(6),y.cod)+'0',y.nom,1
				From Inserted y
				Left Outer Join [256DRO].[acc].[Accounts] z
					On convert(char(6),y.cod)+'0'=z.AccountID
				Where z.AccountID is null
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
