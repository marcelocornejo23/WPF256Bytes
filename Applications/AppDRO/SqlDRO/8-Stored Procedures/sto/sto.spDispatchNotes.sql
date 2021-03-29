Create Or Alter Procedure [sto].[uspAddDispatchNotes]
(
	@Doc char(2),@Remitos int,@RemPto int,
	@DocDate smalldatetime,
	@UserLog varchar(20),@RemNum int Output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @RemCop int,@Cai char(14),@CaiExp date,@DocNum int
		Set @RemNum=0
		If @Remitos>0 and @RemPto>0
			Begin
				Select @RemNum=DocNum,@DocNum=DocNum,@Cai=Cai,@CaiExp=CaiExp 
					From [gen].[DocNums] Where DocTyp='RX' and DocPto=@RemPto
				Update [gen].[DocNums] Set DocNum=DocNum+@Remitos,
					UpdUser=@UserLog,UpdDate=getdate()
					Where DocTyp='RX' and DocPto=@RemPto
				Select Top 1 @RemCop=MaxCopies 
					From [gen].[AppDocs] Where DocTyp='RX'
				While @Remitos>0
					Begin
						Set @Remitos=@Remitos-1
						Insert Into [sto].[DispatchNotes]
							(Doc,DocDate,Cai,CaiExp,DocPto,DocNum,Copies,CreUser)
							Values (@Doc,@DocDate,@Cai,@CaiExp,@RemPto,@DocNum,@RemCop,@UserLog)
						Set @DocNum=@DocNum+1
					End
			End
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
