IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetIncomesCond]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetIncomesCond]
GO

Create Or Alter Procedure [pur].[uspGetIncomesCond]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ConditionID,a.Name,a.Active
			From [pur].[IncomesCond] a
			Where a.Enabled=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO