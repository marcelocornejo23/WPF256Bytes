IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBankStatements]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetBankStatements]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspAddDocsBankStatements]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspAddDocsBankStatements]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdDocsBankStatements]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspUpdDocsBankStatements]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspDelDocsBankStatements]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspDelDocsBankStatements]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspActDocsBankStatements]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspActDocsBankStatements]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetDocsBankStatements]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetDocsBankStatements]
GO

Create Procedure [fin].[uspGetBankStatements]
As
Begin
	Select docid,doctyp,doclet,docpto,docnum,docdate,amountsrb,amountsib
		bankid,bankname,currencyid,note,stdid,detour,complaint,ticket
		From [fin].[vDocBankStatements]
End	
GO

Create Procedure [fin].[uspAddDocsBankStatements]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathBankB varchar(100),@XmlPathTranT varchar(100),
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
				@DocPto int,@DocNum int,@EntityID int=0,@DocI char(15)
			Select Top 1 @DocLet=DocLet,@DocTyp=DocTyp,@DocPto=DocPto,
				@DocNum=DocNum,@DocDate=DocDate
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocLet char(1),DocTyp char(2),DocPto int,DocNum int,DocDate date)
			Set @DocNum=(Select Top 1 DocNum From [gen].[DocNums] 
				Where DocTyp=@DocTyp and Active=1 and DocLet=@DocLet and DocPto=@DocPto)
			Update [gen].[DocNums] Set DocNum=DocNum+1
				From [gen].[DocNums] 
				Where DocTyp=@DocTyp and Active=1 
					and DocLet=@DocLet and DocPto=@DocPto
			Set @DocI=@DocTyp+@DocLet+
				Right('0000'+Convert(varchar(4),@DocPto),4)+
				Right('00000000'+Convert(varchar(8),@DocNum),8)
			Exec [gen].[uspAddDocuments] @DocLet,@DocTyp,@DocPto,@DocNum,@EntityID,@DocID output
			Set @RetVal=Convert(char(12),@DocID)+Convert(char(8),@DocNum)
			
			Insert Into [fin].[BankStatements]
				(DocID,DocPto,DocNum,DocDate,AmountSRB,AmountSIB,BankID,Note,CreUser)
				Select @DocID,DocPto,DocNum,DocDate,AmountSRB,AmountSIB,BankID,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,DocPto int,DocNum int,DocDate smalldatetime,
						AmountSRB money,AmountSIB money,BankID int,Note varchar(250))

			Insert Into [fin].[TransTBook]
				(DocIDI,DocI,BankID,TTypeID,BankDate,Amount,Note)
				Select @DocID,@DocI,BankID,TTypeID,BankDate,Amount,Note
					From OpenXml (@iDoc,@XmlPathTranT,2)
					With (BankID int,TTypeID int,BankDate date,
						Amount money,Note varchar(250))
			Insert Into [fin].[BankBook]
				(DocID,TypeID,TBankID,IsDebit,BankDate,BankID,Amount)
				Select @DocID,TypeID,TBankID,IsDebit,BankDate,BankID,Amount
					From OpenXml (@iDoc,@XmlPathBankB,2) 
					With (TypeID int,TBankID int,IsDebit bit,BankDate date,
						BankID int,Amount money)
					Where TypeID<>3
			Exec sp_xml_removedocument @iDoc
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

Create Procedure [fin].[uspUpdDocsBankStatements]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathBankB varchar(100),@XmlPathTranT varchar(100),
		@XmlPathEntry varchar(100),@UserLog varchar(20)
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
				@DocPto int,@DocNum int,@EntityID int=0,@DocI char(15)
			Select Top 1 @DocID=DocID,@DocLet=DocLet,@DocTyp=DocTyp,
				@DocPto=DocPto,@DocNum=DocNum,@DocDate=DocDate,@DocID=DocID
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int,DocLet char(1),DocTyp char(2),DocPto int,DocNum int,DocDate date)
			Set @DocI=@DocTyp+@DocLet+
				Right('0000'+Convert(varchar(4),@DocPto),4)+
				Right('00000000'+Convert(varchar(8),@DocNum),8)

			Update [fin].[BankStatements]
				Set DocPto=x.DocPto,DocNum=x.DocNum,DocDate=x.DocDate,
					BankID=x.BankID,AmountSRB=x.AmountSRB,AmountSIB=x.AmountSIB,
					StdID=x.StdID,Closed=x.Closed,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[BankStatements] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,DocLet char(1),DocTyp char(2),DocPto int,
						DocNum int,DocDate smalldatetime,
						AmountSRB money,AmountSIB money,BankID int,Note varchar(250),
						StdID char(1),Closed bit)  x
				Where a.DocID=x.DocID	

			-- debe hacerse aqui antes del insert de transtbook
			Delete From [fin].[BankBook]
				Where (DocID=@DocID and TypeID<>3) Or
					(DocID=@DocID and TypeID=3 and TBankID In (
					Select y.TBankID
						From [fin].[TransTBook] y
						Left Outer Join OpenXml (@idoc,@XmlPathTranT,2) 
							With (TBankID int) z On y.TBankID=z.TBankID
						Where y.DocIDI=@DocID and y.DocIDO=0 and z.TBankID Is Null))

			Insert Into [fin].[BankBook]
				(DocID,TypeID,TBankID,IsDebit,BankDate,BankID,Amount)
				Select y.DocID,y.TypeID,y.TBankID,y.IsDebit,y.BankDate,y.BankID,y.Amount
					From OpenXml (@iDoc,@XmlPathBankB,2) 
					With (DocID int,TypeID int,TBankID int,IsDebit bit,
						BankDate date,BankID int,Amount money) y
					Left Outer Join [fin].[BankBook] z On y.DocID=z.DocID and
						y.TypeID=z.TypeID and y.TBankID=z.TBankID and
						y.IsDebit=z.IsDebit and y.BankDate=z.BankDate
					Where z.DocID is null and y.TypeID<>3

			Update [fin].[TransTBook]
				Set BankDate=z.BankDate,Amount=z.Amount,Note=z.Note
				From [fin].[TransTBook] y,
				OpenXml (@iDoc,@XmlPathTranT,2)
					With (TBankID int,BankID int,TTypeID int,BankDate date,
						Amount money,Note varchar(250)) z
				Where y.TBankID=z.TBankID
			-- este insert debe hacerse despues del delete bankbook
			-- si se hiciese antes, delete bankbook borraria las nuevas
			-- transacciones debido a que inicialment tbankid=0
			Insert Into [fin].[TransTBook]
				(DocIDI,DocI,BankID,TTypeID,BankDate,Amount,Note)
				Select @DocID,@DocI,BankID,TTypeID,BankDate,Amount,Note
					From OpenXml (@iDoc,@XmlPathTranT,2)
					With (TBankID int,BankID int,TTypeID int,BankDate date,
						Amount money,Note varchar(250)) 
					Where TBankID=0

			Set @Flag=@@Rowcount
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

Create Procedure [fin].[uspDelDocsBankStatements] 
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
		Delete From [fin].[BankStatements]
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

Create Procedure [fin].[uspGetDocsBankStatements] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[fin].[vDocBankStatements]'
		Set @Columns='docid,doctyp,doclet,docpto,docnum,docdate,amountsrb,amountsib,
			bankid,bankname,currencyid,note,
			detourid,detour,complaintid,complaint,ticketid,ticket,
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

Create Procedure [fin].[uspActDocsBankStatements] 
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
		Update [fin].[BankStatements] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [fin].[BankStatements]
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
