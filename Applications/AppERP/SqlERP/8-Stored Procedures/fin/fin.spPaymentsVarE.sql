IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetPaymentsVarE]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetPaymentsVarE]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspAddDocsPaymentsVarE]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspAddDocsPaymentsVarE]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdDocsPaymentsVarE]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspUpdDocsPaymentsVarE]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspDelDocsPaymentsVarE]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspDelDocsPaymentsVarE]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspActDocsPaymentsVarE]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspActDocsPaymentsVarE]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetDocsPaymentsVarE]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetDocsPaymentsVarE]
GO

Create Procedure [fin].[uspGetPaymentsVarE]
As
Begin
	Select docid,doclet,doctyp,docpto,docnum,docdate,
		note,amount,stdid,detour,complaint,ticket
		From [fin].[vDocPaymentsVarE]
End	
GO

Create Procedure [fin].[uspAddDocsPaymentsVarE]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathChecP varchar(100),@XmlPathTranP varchar(100),
		@XmlPathCashs varchar(100),@XmlPathExpen varchar(100),
		@XmlPathEntry varchar(100),
		@UserLog varchar(20),@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @DocID int,@DocLet char(1),@DocTyp char(2),@DocDate date,
				@DocPto int,@DocNum int,@EntityID int=0,@DocAccount char(15)
			Select Top 1 @DocLet=DocLet,@DocTyp=DocTyp,@DocPto=DocPto,
				@DocNum=DocNum,@DocDate=DocDate
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocLet char(1),DocTyp char(2),DocPto int,DocNum int,
					DocDate date)
			Set @DocNum=(Select Top 1 DocNum From [gen].[DocNums] 
				Where DocTyp=@DocTyp and Active=1 and DocLet=@DocLet and DocPto=@DocPto)
			Update [gen].[DocNums] Set DocNum=DocNum+1
				From [gen].[DocNums] 
				Where DocTyp=@DocTyp and Active=1 
					and DocLet=@DocLet and DocPto=@DocPto
			Set @DocAccount=@DocTyp+@DocLet+
				Right('0000'+Convert(varchar(4),@DocPto),4)+
				Right('00000000'+Convert(varchar(8),@DocNum),8)
			Exec [gen].[uspAddDocuments] @DocLet,@DocTyp,@DocPto,@DocNum,@EntityID,@DocID output
			Insert Into [fin].[PaymentsVarE]
				(DocID,DocPto,DocNum,DocDate,Description,Amount,AmountVar,Note,CreUser)
				Select @DocID,DocPto,@DocNum,DocDate,Description,Amount,AmountVar,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,DocPto int,DocNum int,DocDate smalldatetime,
						Description varchar(250),Amount money,AmountVar money,Note varchar(250))					
			Set @RetVal=Convert(char(12),@DocID)+Convert(char(8),@DocNum)
			Insert Into [fin].[PaymentsVarEDetail]
				(DocID,Item,AccountID,Amount)
				Select @DocID,Item,AccountID,Amount
					From OpenXml (@iDoc,@XmlPathExpen,2) 
					With (Item int,AccountID char(7),Amount money)
			Exec sp_xml_removedocument @iDoc
			Exec [fin].[uspUpdDocsCheckPBook] @DocAccount,@DocID,@XmlPathChecP,@XmlEntity,@UserLog
			Exec [fin].[uspUpdDocsTransPBook] @DocAccount,@DocID,@XmlPathTranP,@XmlEntity,@UserLog
			Exec [fin].[uspUpdDocsCashBook] @DocAccount,@DocID,@DocDate,@XmlPathCashs,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsEntry] @DocTyp,@DocID,@XmlPathEntry,@XmlEntity,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspUpdDocsPaymentsVarE]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathChecP varchar(100),@XmlPathTranP varchar(100),
		@XmlPathCashs varchar(100),@XmlPathExpen varchar(100),
		@XmlPathEntry varchar(100),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @DocID int,@DocLet char(1),@DocTyp char(2),@DocDate date,
				@DocPto int,@DocNum int,@EntityID int=0,@DocAccount char(15)
			Select Top 1 @DocID=DocID,@DocLet=DocLet,@DocTyp=DocTyp,
				@DocPto=DocPto,@DocNum=DocNum,@DocDate=DocDate,@DocID=DocID
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int,DocLet char(1),DocTyp char(2),DocPto int,DocNum int,
					DocDate date)
			Set @DocAccount=@DocTyp+@DocLet+
				Right('0000'+Convert(varchar(4),@DocPto),4)+
				Right('00000000'+Convert(varchar(8),@DocNum),8)
			Update [fin].[PaymentsVarE]
				Set DocPto=x.DocPto,DocNum=x.DocNum,DocDate=x.DocDate,
					Description=x.Description,
					Amount=x.Amount,AmountVar=x.AmountVar,
					StdID=x.StdID,Closed=x.Closed,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[PaymentsVarE] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,DocPto int,DocNum int,DocDate smalldatetime,
						Description varchar(250),Amount money,AmountVar money,Note varchar(250),
						StdID char(1),Closed bit)  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Delete From [fin].[PaymentsVarEDetail] Where DocID=@DocID
			Insert Into [fin].[PaymentsVarEDetail]
				(DocID,Item,AccountID,Amount)
				Select @DocID,Item,AccountID,Amount
					From OpenXml (@iDoc,@XmlPathExpen,2) 
					With (Item int,AccountID char(7),Amount money)
			Exec sp_xml_removedocument @iDoc
			Exec [fin].[uspUpdDocsCheckPBook] @DocAccount,@DocID,@XmlPathChecP,@XmlEntity,@UserLog
			Exec [fin].[uspUpdDocsTransPBook] @DocAccount,@DocID,@XmlPathTranP,@XmlEntity,@UserLog
			Exec [fin].[uspUpdDocsCashBook] @DocAccount,@DocID,@DocDate,@XmlPathCashs,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsEntry] @DocTyp,@DocID,@XmlPathEntry,@XmlEntity,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspDelDocsPaymentsVarE] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [fin].[PaymentsVarE]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspGetDocsPaymentsVarE] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[fin].[vDocPaymentsVarE]'
		Set @Columns='docid,doclet,doctyp,docpto,docnum,docdate,description,
			amount,amountvar,note,detourid,detour,complaintid,complaint,ticketid,ticket,
			stdid,stdcauseid,stdnote,stdwflowid,closed,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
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

Create Procedure [fin].[uspActDocsPaymentsVarE] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [fin].[PaymentsVarE] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [fin].[PaymentsVarE]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetExpensesVarE]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetExpensesVarE]
GO
Create Procedure [fin].[uspGetExpensesVarE] 
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Item,a.AccountID,a.Amount,AccountName=isnull(b.Name,'')
			From [fin].[PaymentsVarEDetail] a
			Left Outer Join [acc].[Accounts] b On a.AccountID=b.AccountID
			Where DocID=@DocID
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
