Create Or Alter Procedure [gen].[uspGetAppDocTyp]
(
	@DocTyp char(2),@Doc char(2),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocTyp,a.Name,a.DocType,a.PrintFormName,a.PDFPrinter,
			a.MaxCopies,a.DefCopies,a.DifCopies,a.PosCopies,
			a.PrintAfterInsert,a.PrintAfterUpdate,a.PrintPreview,
			a.SendEMail,a.EmailAttachments,a.EmailSubject,a.EmailBody,
			b.Doc,b.DocLet,b.DocPto,b.DocNum,b.Cai,b.CaiExp
			From [gen].[AppDocs] a
			Left Outer Join [gen].[DocNums] b On a.DocTyp=b.DocTyp
				and b.Active=1
				and (@Doc='' or b.Doc=@Doc)
			Where a.DocTyp=@DocTyp 
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdCrudAppDocWFlow]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdCrudAppDocWFlow]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCrudAppDocWFlow]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCrudAppDocWFlow]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspAddCrudAppDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspAddCrudAppDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdCrudAppDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdCrudAppDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspDelCrudAppDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspDelCrudAppDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspActCrudAppDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspActCrudAppDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCrudAppDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCrudAppDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetAppDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetAppDocs]
GO


Create or Alter Procedure [gen].[uspGetCrudAppDocWFlow] 
	(
		@DocTyp char(2),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select StdWFlowID,DocTyp,Name,Active,OrdNum
			From [gen].[StdWFlows]
			Where DocTyp=@DocTyp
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

Create or Alter Procedure [gen].[uspUpdCrudAppDocWFlow]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@DocTyp char(2),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [gen].[StdWFlows]
				Where DocTyp=@DocTyp and StdWFlowID Not In
					(Select StdWFlowID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (StdWFlowID int)) 
			Update [gen].[StdWFlows]
				Set Name=x.Name,Active=x.Active,OrdNum=x.OrdNum,
					UpdUser=@UserLog,UpdDate=getdate()
				From [gen].[StdWFlows] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (StdWFlowID int,Name char(4),Active bit,OrdNum int) x
				Where a.DocTyp=@DocTyp and a.StdWFlowID=x.StdWFlowID
			Insert Into [gen].[StdWFlows]
				(DocTyp,Name,Active,OrdNum,UpdUser)
				Select @DocTyp,x.Name,x.Active,x.OrdNum,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (StdWFlowID int,Name char(4),Active bit,OrdNum int) x
					Left Outer Join [gen].[StdWFlows] y On 
						@DocTyp=y.DocTyp and x.StdWFlowID=y.StdWFlowID
					Where y.DocTyp Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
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

Create or Alter Procedure [gen].[uspGetAppDocs]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocTyp,a.Name,a.DocType,a.PrintFormName,a.PDFPrinter,
			a.MaxCopies,a.DefCopies,a.DifCopies,a.PosCopies,
			a.PrintAfterInsert,a.PrintAfterUpdate,a.PrintPreview,
			a.SendEMail,a.EmailAttachments,a.EmailSubject,a.EmailBody
			From [gen].[AppDocs] a
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create or Alter Procedure [gen].[uspGetAppDocs]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocTyp,a.Name,a.DocType,a.PrintFormName,a.PDFPrinter,
			a.MaxCopies,a.DefCopies,a.DifCopies,a.PosCopies,
			a.PrintAfterInsert,a.PrintAfterUpdate,a.PrintPreview,
			a.SendEMail,a.EmailAttachments,a.EmailSubject,a.EmailBody
			From [gen].[AppDocs] a
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create or Alter Procedure [gen].[uspAddCrudAppDocs]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathStdWFlows varchar(100),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [gen].[AppDocs]
				(DocTyp,Name,DocType,PrintFormName,PDFPrinter,
					MaxCopies,DefCopies,DifCopies,PosCopies,SendEMail,
					PrintAfterInsert,PrintAfterUpdate,PrintPreview,
					EmailAttachments,EmailSubject,EmailBody,CreUser)
				Select DocTyp,Name,DocType,PrintFormName,PDFPrinter,
					MaxCopies,DefCopies,DifCopies,PosCopies,SendEMail,
					PrintAfterInsert,PrintAfterUpdate,PrintPreview,
					EmailAttachments,EmailSubject,EmailBody,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocTyp char(2),Name varchar(120),DocType varchar(20),
						MaxCopies int,DefCopies int,DifCopies int,PosCopies int,
						PrintFormName varchar(20),PDFPrinter bit,SendEMail bit,
						PrintAfterInsert bit,PrintAfterUpdate bit,PrintPreview bit,
						EmailAttachments bit,EmailSubject varchar(100),EmailBody varchar(250))
			Declare @DocTyp char(2)=(Select Top 1 DocTyp 
				From OpenXml (@iDoc,@XmlPath,2) With (DocTyp char(2)))
			Exec sp_xml_removedocument @iDoc
			Exec [gen].[uspUpdCrudAppDocWFlow] @XmlPathStdWFlows,@XmlEntity,@DocTyp,@UserLog
		Commit Transaction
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

Create or Alter Procedure [gen].[uspUpdCrudAppDocs]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathStdWFlows varchar(100),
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
			Update [gen].[AppDocs]
				Set Name=x.Name,DocType=x.DocType,
					MaxCopies=x.MaxCopies,DefCopies=x.DefCopies,
					DifCopies=x.DifCopies,PosCopies=x.PosCopies,
					PrintFormName=x.PrintFormName,
					PDFPrinter=x.PDFPrinter,
					PrintAfterInsert=x.PrintAfterInsert,
					PrintAfterUpdate=x.PrintAfterUpdate,
					PrintPreview=x.PrintPreview,
					SendEMail=x.SendEMail,
					EmailAttachments=x.EmailAttachments,
					EmailSubject=x.EmailSubject,
					EmailBody=x.EmailBody,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [gen].[AppDocs] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocTyp char(2),Name varchar(120),DocType varchar(20),
						PrintFormName varchar(20),PDFPrinter bit,
						MaxCopies int,DefCopies int,DifCopies int,PosCopies int,
						PrintAfterInsert bit,PrintAfterUpdate bit,
						PrintPreview bit,SendEMail bit,EmailAttachments bit,
						EmailSubject varchar(100),EmailBody varchar(250)) x
				Where a.DocTyp=x.DocTyp	
			Set @Flag=@@Rowcount
			Declare @DocTyp char(2)=(Select Top 1 DocTyp 
				From OpenXml (@iDoc,@XmlPath,2) With (DocTyp char(2)))
			Exec sp_xml_removedocument @iDoc
			Exec [gen].[uspUpdCrudAppDocWFlow] @XmlPathStdWFlows,@XmlEntity,@DocTyp,@UserLog
		Commit Transaction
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

Create or Alter Procedure [gen].[uspGetCrudAppDocs] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[gen].[AppDocs]'
		Set @Columns='DocTyp,name,doctype,printformname,pdfprinter,
			maxcopies,defcopies,difcopies,poscopies,sendemail,
			printafterinsert,PrintAfterUpdate,printpreview,
			emailattachments,emailsubject,emailbody,
			upduser,upddate,creuser,credate' 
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


Create or Alter Procedure [gen].[uspDelCrudAppDocs] 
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
		Delete From [gen].[AppDocs]
			Where DocTyp In (Select DocTyp From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocTyp char(2)))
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
	OBJECT_ID(N'[gen].[uspUpdRegsAppDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdRegsAppDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetRegsAppDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetRegsAppDocs]
GO

Create or Alter Procedure [gen].[uspGetRegsAppDocs] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocTyp,a.Name,a.DocType,a.PrintFormName,
			a.MaxCopies,a.DefCopies,a.DifCopies,a.PosCopies,
			a.PDFPrinter,a.PrintPreView,a.SendEMail,
			a.PrintAfterInsert,a.PrintAfterUpdate,
			a.EmailAttachments,a.EmailSubject,a.EmailBody
			From [gen].[AppDocs] a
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

Create or Alter Procedure [gen].[uspUpdRegsAppDocs]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [gen].[AppDocs]	Where DocTyp Not In 
				(Select DocTyp From OpenXml (@iDoc,@XmlPath,2) 
					With (DocTyp char(2)))
			Update [gen].[AppDocs]
				Set Name=x.Name,DocType=x.DocType,PrintFormName=x.PrintFormName,
					MaxCopies=x.MaxCopies,DefCopies=x.DefCopies,
					DifCopies=x.DifCopies,PosCopies=x.PosCopies,
					PDFPrinter=x.PDFPrinter,PrintPreview=x.PrintPreview,
					PrintAfterInsert=x.PrintAfterInsert,
					PrintAfterUpdate=x.PrintAfterUpdate,
					SendEMail=x.SendEMail,
					EmailAttachments=x.EmailAttachments,
					EmailSubject=x.EmailSubject,
					EmailBody=x.EmailBody,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [gen].[AppDocs] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocTyp char(2),Name varchar(120),DocType varchar(20),
						PrintFormName varchar(20),MaxCopies int,DefCopies int,
						DifCopies int,PosCopies int,PDFPrinter bit,SendEMail bit,
						PrintPreview bit,PrintAfterInsert bit,PrintAfterUpdate bit,
						EmailAttachments bit,EmailSubject varchar(100),
						EmailBody varchar(250)) x
				Where a.DocTyp=x.DocTyp	
			Insert Into [gen].[AppDocs]
				(DocTyp,Name,DocType,PrintFormName,MaxCopies,DefCopies,DifCopies,
					PosCopies,PDFPrinter,PrintPreview,PrintAfterInsert,
					PrintAfterUpdate,SendEMail,
					EmailAttachments,EmailSubject,EmailBody,CreUser)
				Select x.DocTyp,x.Name,x.DocType,x.PrintFormName,x.MaxCopies,x.DefCopies,
					x.DifCopies,x.PosCopies,x.PDFPrinter,x.PrintPreview,
					x.PrintAfterInsert,x.PrintAfterUpdate,x.SendEMail,
					x.EmailAttachments,x.EmailSubject,x.EmailBody,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocTyp char(2),Name varchar(120),DocType varchar(20),
						PrintFormName varchar(20),MaxCopies int,DefCopies int,
						DifCopies int,PosCopies int,PDFPrinter bit,SendEMail bit,
						PrintPreview bit,PrintAfterInsert bit,PrintAfterUpdate bit,
						EmailAttachments bit,EmailSubject varchar(100),EmailBody varchar(250)) x
					Left Outer Join [gen].[AppDocs] y On x.DocTyp=y.DocTyp
					Where y.DocTyp Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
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

Create or Alter  Procedure [gen].[uspGetStdAppDocs] 
(
	@DocTyp char(2),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.StdID,Name=case when a.name<>'' then a.name else b.name end
			From [gen].[StdAppDocs] a
			Left Outer Join [gen].[StdDocs] b On a.StdID=b.StdID
			Where a.DocTyp=@DocTyp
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

