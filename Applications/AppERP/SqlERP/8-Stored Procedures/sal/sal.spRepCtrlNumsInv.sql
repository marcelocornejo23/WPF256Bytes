IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepCtrlNumsInv]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepCtrlNumsInv]
GO

Create Procedure [sal].[uspRepCtrlNumsInv]
(
	@DateIni char(8),@DateEnd char(8),
	@CbteTipo int,@DocPto tinyint,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Declare @Contador int,@MaxNum int
		Select @Contador=MIN(DocNum)-1,@MaxNum=MAX(DocNum) 
			From [sal].[Invoices] Where DocPto=@DocPto and (@CbteTipo=0 or  CbteTipo=@CbteTipo)
				and DocDate>=@DateIni and DocDate<DATEADD(dd,1,@DateEnd)
		If @Contador Is Null Set @Contador=0
		If @MaxNum Is Null Set @MaxNum=99999999
		Create Table #FindNums (DocNum int null)
		While (@Contador<@MaxNum)
			Begin
				If @Contador>0
					Insert Into #FindNums Values (@Contador)
				Select @Contador=@Contador+1
			End
		Select DocDate=isnull((Select Top 1 Convert(date,DocDate) From [sal].[Invoices] 
			Where DocPto=@DocPto and (@CbteTipo=0 or  CbteTipo=@CbteTipo)
				and DocNum<a.DocNum Order By DocNum Desc),'19000101'),
			Doc=case when @CbteTipo in (1,201,6,206,11,211,19) then 'FC'
				when @CbteTipo in (2,202,7,207,12,212,20) then 'ND'
				when @CbteTipo in (3,203,8,208,13,213,21) then 'NC' else 'XX' end,
			CbteTipo=@CbteTipo,DocPto=@DocPto,a.DocNum 
			From #FindNums a
			Where Not a.DocNum=any(Select DocNum From [sal].[Invoices] 
				Where DocPto=@DocPto and (@CbteTipo=0 or  CbteTipo=@CbteTipo)
				and DocDate>=@DateIni and DocDate<DATEADD(dd,1,@DateEnd))
			Order By a.DocNum Asc
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO