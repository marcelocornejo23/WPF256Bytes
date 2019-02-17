IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetInvoicesDupl]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetInvoicesDupl]
GO

Create Procedure [sal].[uspGetInvoicesDupl]
	(
		@DateIni char(8),@DateEnd char(8),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select DocID,Doc,DocLet,DocPto,DocNum,TmpNum
		From [sal].[Invoices] Where Doc+Convert(char(8),TmpNum) In 
			(Select Doc+Convert(char(8),TmpNum) From [sal].[Invoices] 
				Where DocDate>=@DateIni and DocDate<dateadd(dd,1,@DateEnd)
					and TmpNum>0
				Group By Doc,TmpNum Having COUNT(DocID)>1)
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
