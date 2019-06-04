IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspRepAccounts]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspRepAccounts]
GO

Create Procedure [acc].[uspRepAccounts]
(
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select AccountID,Name,Entries
			From [acc].[Accounts]
			Where Active=1
			Order By AccountID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
