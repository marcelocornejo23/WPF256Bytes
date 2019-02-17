IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepCtrlNumsInv]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepCtrlNumsInv]
GO

Create Procedure [sal].[uspRepCtrlNumsInv]
(
	@DateIni char(8),@DateEnd char(8),
	@Doc char(2),@DocPto tinyint,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Declare @Contador int,@MaxNum int
		Select @Contador=MIN(DocNum)-1,@MaxNum=MAX(DocNum) 
			From [sal].[Invoices] Where DocPto=@DocPto and (@Doc='' or  Doc=@Doc)
				and DocDate>=@DateIni and DocDate<DATEADD(dd,1,@DateEnd)
		If @Contador Is Null Set @Contador=0
		If @MaxNum Is Null Set @MaxNum=99999999
		Create Table #FindNums (DocNum int null)
		While (@Contador<@MaxNum)
			Begin
				Select @Contador=@Contador+1
				Insert Into #FindNums Values (@Contador)
			End
		Select DocDate=isnull((Select Top 1 DocDate From [sal].[Invoices] 
			Where DocPto=@DocPto and (@Doc='' or  Doc=@Doc)
				and DocNum<a.DocNum Order By DocNum Desc),'19000101'),
			Doc=@Doc,DocPto=@DocPto,a.DocNum 
			From #FindNums a
			Where Not a.DocNum=any(Select DocNum From [sal].[Invoices] 
				Where DocPto=@DocPto and (@Doc='' or  Doc=@Doc)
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

--exec [sal].[uspRepCtrlNumsInv] '20181031','20181231','FC',3,'MC'