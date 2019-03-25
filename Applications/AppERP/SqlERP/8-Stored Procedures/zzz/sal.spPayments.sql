IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetAccountsPen]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetAccountsPen]
GO

Create Procedure [sal].[uspGetAccountsPen]
(
	@CustomerID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Doc,a.DocDate,a.Doc,a.ExpDate,
			EntityID=b.CustomerID,EntityName=isnull(c.Name,''),
			FinDate=case when b.FinDate is null then '19000101' else b.FinDate end,
			DiscFinc=isnull(b.DiscFinc,0),
			AmountDoc=a.AmountDoc,AmountPay=a.AmountPay,AmountPan=a.AmountPan
		From [sal].[Accounts] a
		Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
		Left Outer Join [sal].[Customers] c On b.CustomerID=c.CustomerID
		Where a.CustomerID=@CustomerID
			and substring(a.Doc,1,2) In ('FC','ND')
			and a.AmountDoc<>a.AmountPay+a.AmountPan
			and a.ExpDate>@DateIni and a.ExpDate<dateadd(dd,1,@DateEnd)
		Union
		Select a.DocID,a.Doc,a.DocDate,a.Doc,a.ExpDate,
			EntityID=b.CustomerID,EntityName=isnull(c.Name,''),
			FinDate=case when b.FinDate is null then '19000101' else b.FinDate end,
			DiscFinc=isnull(b.DiscFinc,0),
			AmountDoc=a.AmountDoc*-1,AmountPay=a.AmountPay*-1,AmountPan=a.AmountPan*-1
		From [sal].[Accounts] a
		Left Outer Join [sal].[Invoices] b On a.Doc='NC' and a.DocID=b.DocID
		Left Outer Join [sal].[Customers] c On b.CustomerID=c.CustomerID
		Where a.CustomerID=@CustomerID
			and substring(a.Doc,1,2)='NC'
			and a.AmountDoc<>a.AmountPay+a.AmountPan
		Union
		Select a.DocID,a.Doc,a.DocDate,a.Doc,a.ExpDate,
			EntityID=b.CustomerID,EntityName=isnull(c.Name,''),
			FinDate='19000101',	DiscFinc=0,
			AmountDoc=a.AmountDoc*-1,AmountPay=a.AmountPay*-1,AmountPan=a.AmountPan*-1
		From [sal].[Accounts] a
		Left Outer Join [sal].[Payments] b On a.DocID=b.DocID
		Left Outer Join [sal].[Customers] c On b.CustomerID=c.CustomerID
		Where a.CustomerID=@CustomerID
			and substring(a.Doc,1,2)='RE'
			and a.AmountDoc<>a.AmountPay+a.AmountPan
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetPayments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetPayments]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddDocsPayments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddDocsPayments]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdDocsPayments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdDocsPayments]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelDocsPayments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelDocsPayments]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActDocsPayments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActDocsPayments]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetDocsPayments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetDocsPayments]
GO

Create Procedure [sal].[uspGetPayments]
As
Begin
	Select docid,doclet,doctyp,docpto,docnum,docdate,
		CustomerID,Customername,provinceid,cityname,
		amount,stdid,detour,complaint,ticket
		From [sal].[vDocPayments] a
End	
GO

Create Procedure [sal].[uspAddDocsPayments]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathChecT varchar(100),@XmlPathTranT varchar(100),
		@XmlPathTaxes varchar(100),@XmlPathCashs varchar(100),
		@XmlPathAccRel varchar(100),@XmlPathEntry varchar(100),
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
			Declare @DocID int,@DocLet char(1),@Doc char(2),@DocDate date,
				@DocPto int,@DocNum int,@EntityID int,@DocAccount char(15)
			Select Top 1 @DocLet=DocLet,@Doc=DocTyp,@DocPto=DocPto,@DocNum=DocNum,
				@DocDate=DocDate,@EntityID=CustomerID
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocLet char(1),DocTyp char(2),DocPto int,DocNum int,
					DocDate date,CustomerID int)
			Set @DocNum=(Select Top 1 DocNum From [gen].[DocNums] 
				Where DocTyp=@Doc and Active=1 and DocLet=@DocLet and DocPto=@DocPto)
			Update [gen].[DocNums] Set DocNum=DocNum+1
				From [gen].[DocNums] 
				Where DocTyp=@Doc and Active=1 and DocLet=@DocLet 
					and Doc=@Doc and DocPto=@DocPto
			Set @DocAccount=@Doc+@DocLet+
				Right('0000'+Convert(varchar(4),@DocPto),4)+
				Right('00000000'+Convert(varchar(8),@DocNum),8)
			Exec [gen].[uspAddDocuments] @DocLet,@Doc,@DocPto,@DocNum,@EntityID,@DocID output
			Insert Into [sal].[Payments]
				(DocID,DocPto,DocNum,CustomerID,CustPayID,DocDate,
					Amount,AmountVar,Note,PrvDate,PrvNum,CreUser)
				Select @DocID,DocPto,DocNum,CustomerID,CustPayID,DocDate,
					Amount,AmountVar,Note,PrvDate,PrvNum,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,DocPto int,DocNum int,DocDate smalldatetime,
						CustomerID int,CustPayID int,Amount money,AmountVar money,
					    Note varchar(250),PrvDate date,PrvNum int)					
			Set @RetVal=Convert(char(12),@DocID)+Convert(char(8),@DocNum)
			Exec sp_xml_removedocument @iDoc
			Exec [fin].[uspUpdDocsCheckTBook] @DocAccount,@DocID,@XmlPathChecT,@XmlEntity,@UserLog
			Exec [fin].[uspUpdDocsTransTBook] @DocAccount,@DocID,@XmlPathTranT,@XmlEntity,@UserLog
			Exec [fin].[uspUpdDocsCashBook] @DocAccount,@DocID,@DocDate,@XmlPathCashs,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsTaxes] @DocID,@XmlPathTaxes,@XmlEntity,@UserLog
			Exec [sal].[uspUpdDocsAccRel] @DocAccount,@DocID,@XmlPathAccRel,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsEntry] @Doc,@DocID,@XmlPathEntry,@XmlEntity,@UserLog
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

Create Procedure [sal].[uspUpdDocsPayments]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathChecT varchar(100),@XmlPathTranT varchar(100),
		@XmlPathTaxes varchar(100),@XmlPathCashs varchar(100),
		@XmlPathAccRel varchar(100),@XmlPathEntry varchar(100),
		@UserLog varchar(20),@DocID int output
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
			Declare @DocLet char(1),@Doc char(2),@DocDate date,
				@DocPto int,@DocNum int,@EntityID int,@DocAccount char(15)
			Select Top 1 @DocLet=DocLet,@Doc=DocTyp,@DocPto=DocPto,@DocNum=DocNum,
				@DocDate=DocDate,@EntityID=CustomerID,@DocID=DocID
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int,DocLet char(1),DocTyp char(2),DocPto int,DocNum int,
					DocDate date,CustomerID int)
			Set @DocAccount=@Doc+@DocLet+
				Right('0000'+Convert(varchar(4),@DocPto),4)+
				Right('00000000'+Convert(varchar(8),@DocNum),8)
			Update [sal].[Payments]
				Set DocPto=x.DocPto,DocNum=x.DocNum,DocDate=x.DocDate,
					CustomerID=x.CustomerID,CustPayID=x.CustPayID,
					Amount=x.Amount,AmountVar=x.AmountVar,
					PrvDate=x.PrvDate,PrvNum=x.PrvNum,
					StdID=x.StdID,Closed=x.Closed,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[Payments] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,DocPto int,DocNum int,DocDate smalldatetime,
						CustomerID int,CustPayID int,Amount money,AmountVar money,
						Note varchar(250),PrvDate date,PrvNum int,
						StdID char(1),Closed bit)  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [fin].[uspUpdDocsCheckTBook] @DocAccount,@DocID,@XmlPathChecT,@XmlEntity,@UserLog
			Exec [fin].[uspUpdDocsTransTBook] @DocAccount,@DocID,@XmlPathTranT,@XmlEntity,@UserLog
			Exec [fin].[uspUpdDocsCashBook] @DocAccount,@DocID,@DocDate,@XmlPathCashs,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsTaxes] @DocID,@XmlPathTaxes,@XmlEntity,@UserLog
			Exec [sal].[uspUpdDocsAccRel] @DocAccount,@DocID,@XmlPathAccRel,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsEntry] @Doc,@DocID,@XmlPathEntry,@XmlEntity,@UserLog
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

Create Procedure [sal].[uspDelDocsPayments] 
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
		Delete From [sal].[Payments]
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

Create Procedure [sal].[uspGetDocsPayments] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[vDocPayments]'
		Set @Columns='docid,doclet,doctyp,docpto,docnum,docdate,
			CustomerID,CustPayID,Customername,
			cityname,provinceid,amount,amountvar,note,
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

Create Procedure [sal].[uspActDocsPayments] 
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
		Update [sal].[Payments] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[Payments]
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

