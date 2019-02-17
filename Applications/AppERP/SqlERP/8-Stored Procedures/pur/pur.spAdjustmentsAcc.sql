IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddDocsAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelDocsAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActDocsAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsAdjustmentsAcc]
GO

Create Procedure [pur].[uspGetAdjustmentsAcc]
As
Begin
	Select docid,invtypeid,doclet,doc,docpto,docnum,docdate,
		supplierid,suppliername,provinceid,cityname,
		amount,stdid,detour,complaint,ticket
		From [pur].[vDocAdjustmentsAcc] a
End	
GO

Create Procedure [pur].[uspAddDocsAdjustmentsAcc]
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
			Set @DocNum=(Select Top 1 DocNum From [gen].[DocNums] Where DocTyp='AC' and Active=1)
			Update [gen].[DocNums] Set DocNum=DocNum+1
				From [gen].[DocNums] Where DocTyp='AC' and Active=1
			Exec [gen].[uspAddDocuments] @DocLet,'AC',@DocPto,@DocNum,0,@DocID output
			Insert Into [pur].[AdjustmentsAcc]
				(DocID,InvTypeID,DocLet,Doc,DocPto,DocNum,DocDate,SupplierID,Amount,Note,CreUser)
				Select @DocID,InvTypeID,DocLet,Doc,DocPto,@DocNum,DocDate,SupplierID,Amount,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocLet char(1),InvTypeID tinyint,Doc char(2),DocPto int,DocNum int,
						DocDate smalldatetime,SupplierID int,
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

Create Procedure [pur].[uspUpdDocsAdjustmentsAcc]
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
			Update [pur].[AdjustmentsAcc]
				Set InvTypeID=x.InvTypeID,DocLet=x.DocLet,Doc=x.Doc,
					DocPto=x.DocPto,DocNum=x.DocNum,
					SupplierID=x.SupplierID,DocDate=x.DocDate,
					Amount=x.Amount,StdID=x.StdID,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[AdjustmentsAcc] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,InvTypeID tinyint,DocLet char(1),Doc char(2),
						DocPto int,DocNum int,DocDate smalldatetime,
						SupplierID int,Amount money,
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

Create Procedure [pur].[uspDelDocsAdjustmentsAcc] 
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
		Delete From [pur].[AdjustmentsAcc]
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

Create Procedure [pur].[uspGetDocsAdjustmentsAcc] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pur].[vDocAdjustmentsAcc]'
		Set @Columns='docid,invtypeid,doclet,doc,docpto,docnum,docdate,supplierid,
			suppliername,cityname,provinceid,amount,
			stdid,stdcauseid,stdnote,stdwflowid,note,
			detourid,detour,complaintid,complaint,ticketid,ticket,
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

Create Procedure [pur].[uspActDocsAdjustmentsAcc] 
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
		Update [pur].[AdjustmentsAcc] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[AdjustmentsAcc]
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
