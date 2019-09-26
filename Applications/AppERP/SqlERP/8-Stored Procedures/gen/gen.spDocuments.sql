IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetDocuments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetDocuments]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspAddDocuments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspAddDocuments]
GO

Create Procedure [gen].[uspGetDocuments]
(
	@Doc char(15),@CbteTipo int,
	@EntityID int,@DocID int output
)
As
Begin
	Set @DocID=(Select DocID From [gen].[Documents]
		Where Doc=@Doc and CbteTipo=@CbteTipo
			and EntityID=@EntityID)
	If @DocID is null Set @DocID=0
End
GO

Create Procedure [gen].[uspAddDocuments]
(
	@DocLet char(1),@Doc char(2),
	@DocPto int,@DocNum int,@CbteTipo int,
	@EntityID int,@DocID int output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Set @Flag=1
		Begin Transaction
			Insert Into [gen].[Documents]
				(Doc,CbteTipo,EntityID,YDocDate)
				Values (@Doc+@DocLet+Right('00000'+Convert(varchar(5),@DocPto),5)+
					Right('00000000'+Convert(varchar(8),@DocNum),8),@CbteTipo,
					@EntityID,substring(convert(char(4),datepart(year,getdate())),3,2))
			Set @DocID=(Select Scope_Identity())
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID 
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO



