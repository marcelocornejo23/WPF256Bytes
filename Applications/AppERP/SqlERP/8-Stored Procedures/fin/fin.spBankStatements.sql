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
	Select docid,doctyp,docdate,amountsrb,amountsib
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
			Declare @DocID int,@DocTyp char(2),@DocI char(15)
			Select Top 1 @DocTyp=DocTyp 
				From OpenXml (@iDoc,@XmlPath,2) With (DocTyp char(2))
			Insert Into [fin].[BankStatements]
				(DocDate,AmountSRB,AmountSIB,BankID,Note,CreUser)
				Select DocDate,AmountSRB,AmountSIB,BankID,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,DocDate smalldatetime,
						AmountSRB money,AmountSIB money,BankID int,Note varchar(250))
			Set @DocID=(Select Scope_Identity())						
			Set @RetVal=Convert(char(12),@DocID)
			Set @DocI=@DocTyp+'X'+Right('000000000000'+Convert(varchar(12),@DocID),12)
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
			Declare @DocID int,@DocTyp char(2),@DocI char(15)
			Select Top 1 @DocID=DocID,@DocTyp=DocTyp
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int,DocTyp char(2))
			Update [fin].[BankStatements]
				Set DocDate=x.DocDate,BankID=x.BankID,
					AmountSRB=x.AmountSRB,AmountSIB=x.AmountSIB,
					StdID=x.StdID,Closed=x.Closed,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[BankStatements] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,DocDate smalldatetime,
						AmountSRB money,AmountSIB money,BankID int,Note varchar(250),
						StdID char(1),Closed bit)  x
				Where a.DocID=x.DocID	

			Set @DocI=@DocTyp+'X'+Right('000000000000'+Convert(varchar(12),@DocID),12)
			Delete a From [fin].[TransTBook] a
			Left Outer Join OpenXml (@idoc,@XmlPathTranT,2)
				With (TBankID int,BankID int,TTypeID int,BankDate date,Amount money) b
				On a.TBankID=b.TBankID
				Where b.TBankID Is Null
			Update [fin].[TransTBook]
				Set BankDate=z.BankDate,Amount=z.Amount,Note=z.Note
				From [fin].[TransTBook] y,
				OpenXml (@iDoc,@XmlPathTranT,2)
					With (TBankID int,BankID int,TTypeID int,BankDate date,
						Amount money,Note varchar(250)) z
				Where y.TBankID=z.TBankID
			Insert Into [fin].[TransTBook]
				(DocIDI,DocI,BankID,TTypeID,BankDate,Amount,Note)
				Select @DocID,@DocI,BankID,TTypeID,BankDate,Amount,Note
					From OpenXml (@iDoc,@XmlPathTranT,2)
					With (TBankID int,BankID int,TTypeID int,BankDate date,
						Amount money,Note varchar(250)) 
					Where TBankID=0

			Delete a From [fin].[BankBook] a
			Left Outer Join OpenXml (@iDoc,@XmlPathBankB,2) 
				With (DocID int,TypeID int,TBankID int,IsDebit bit,BankDate date) b 
					On a.DocID=b.DocID and a.TypeID=b.TypeID and 
						a.TBankID=b.TBankID and a.IsDebit=b.IsDebit and
						a.BankDate=b.BankDate
				Where b.DocID Is Null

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
		Set @Columns='docid,doctyp,docdate,amountsrb,amountsib,
			bankid,bankname,currencyid,
			note,detourid,detour,complaintid,complaint,ticketid,ticket,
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

