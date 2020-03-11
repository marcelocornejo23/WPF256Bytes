IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepCtrlLimCre]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepCtrlLimCred]
GO

Create Procedure [sal].[uspRepCtrlLimCred]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select *
			From [sal].[vLimCredDocs] a
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO