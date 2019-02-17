IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddDocsAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdDocsAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelDocsAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActDocsAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetDocsAdjustmentsAcc]
GO

Create Procedure [sal].[uspGetAdjustmentsAcc]
As
Begin
	Select docid,doclet,doc,docpto,docnum,docdate,
		customerid,customername,provinceid,cityname,
		amount,stdid,detour,complaint,ticket
		From [sal].[vDocAdjustmentsAcc] a
End	
GO

Create Procedure [sal].[uspAddDocsAdjustmentsAcc]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Declare @DocID int,@DocLet char(1),@Doc char(2),@DocPto int,@DocNum int
			Select Top 1 @DocLet=DocLet,@Doc=Doc,@DocPto=DocPto
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocLet char(1),Doc char(2),DocPto int)
			Set @DocNum=(Select Top 1 DocNum From [gen].[DocNums] Where DocTyp='AV' and Active=1)
			Update [gen].[DocNums] Set DocNum=DocNum+1
				From [gen].[DocNums] Where DocTyp='AV' and Active=1
			Exec [gen].[uspAddDocuments] @DocLet,'AV',@DocPto,@DocNum,0,@DocID output
			Insert Into [sal].[AdjustmentsAcc]
				(DocID,InvTypeID,DocLet,Doc,DocPto,DocNum,DocDate,CustomerID,Amount,Note,CreUser)
				Select @DocID,InvTypeID,DocLet,Doc,DocPto,@DocNum,DocDate,CustomerID,Amount,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID tinyint,DocLet char(1),Doc char(2),DocPto int,DocNum int,
						DocDate smalldatetime,CustomerID int,
						Amount money,Note varchar(250))
			Set @RetVal=Convert(char(12),@DocID)+Convert(char(8),@DocNum)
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

Create Procedure [sal].[uspUpdDocsAdjustmentsAcc]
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
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[AdjustmentsAcc]
				Set InvTypeID=x.InvTypeID,DocLet=x.DocLet,Doc=x.Doc,
					DocPto=x.DocPto,DocNum=x.DocNum,
					customerid=x.customerid,DocDate=x.DocDate,
					Amount=x.Amount,StdID=x.StdID,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[AdjustmentsAcc] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID tinyint,DocID int,DocLet char(1),Doc char(2),
						DocPto int,DocNum int,DocDate smalldatetime,
						customerid int,Amount money,
						Note varchar(250),StdID char(1)) x
				Where a.DocID=x.DocID	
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

Create Procedure [sal].[uspDelDocsAdjustmentsAcc] 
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
		Delete From [sal].[AdjustmentsAcc]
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

Create Procedure [sal].[uspGetDocsAdjustmentsAcc] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[vDocAdjustmentsAcc]'
		Set @Columns='docid,doctyp,invtypeid,doclet,doc,docpto,docnum,docdate,customerid,
			customername,cityname,provinceid,amount,
			detourid,detour,complaintid,complaint,ticketid,ticket,
			stdid,stdcauseid,stdnote,stdwflowid,note,upduser,upddate,creuser,credate' 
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

Create Procedure [sal].[uspActDocsAdjustmentsAcc] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [sal].[AdjustmentsAcc] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[AdjustmentsAcc]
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