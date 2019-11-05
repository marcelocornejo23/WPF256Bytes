IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepPaymentsDet]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepPaymentsDet]
GO

Create Procedure [sal].[uspRepPaymentsDet]
(
	@CustomerID int,
	@InvTypeID int,@SPersonID int,
	@GroupID int,@CustTypeID int,
	@ProvinceID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocDate,a.DocLet,a.DocTyp,a.DocPto,a.DocNum,a.StdID,a.Amount,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),CustTypeName=isnull(d.Name,''),
			SPersonName=isnull(f.Name,''),InvTypeName=isnull(g.Name,'')
			From [sal].[Payments] a
			Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[SalesPersons] f On b.SPersonID=f.SPersonID
			Left Outer Join [sal].[InvTypes] g On b.InvTypeID=g.InvTypeID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@SPersonID=0 or @SPersonID=b.SPersonID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetDocsPayments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetDocsPayments]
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
		Declare @Filter varchar(200)=' and CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions]('''+@UserLog+'''))'
		Set @Source='[sal].[vDocPayments]'
		Set @Columns='docid,doclet,doctyp,docpto,docnum,docdate,prvnum,prvdate,
			CustomerID,CustPayID,Customername,CustPayName,
			cityname,provcode,provincename,cuit,ivaname,address,postalcode,
			amount,amountvar,note,noteheader,notefooter,
			detourid,detour,complaintid,complaint,ticketid,ticket,
			stdid,stdcauseid,stdnote,stdwflowid,closed,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition+@Filter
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
GO


Create Procedure [sal].[uspAddDocsPayments]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathChecT varchar(100),@XmlPathTranT varchar(100),
		@XmlPathTaxes varchar(100),@XmlPathCashs varchar(100),
		@XmlPathAccRel varchar(100),@XmlPathEntry varchar(100),
		@XmlPathRetenciones varchar(100),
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
				@DocPto int,@DocNum int,@CbteTipo int=0,@EntityID int=0,
				@DocAccount char(16)
			Select Top 1 @DocLet=DocLet,@Doc=DocTyp,@DocPto=DocPto,
				@DocNum=DocNum,@DocDate=DocDate
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocLet char(1),DocTyp char(2),DocPto int,DocNum int,
					DocDate date,CustomerID int)
			Set @DocNum=(Select Top 1 DocNum From [gen].[DocNums] 
				Where DocTyp=@Doc and Active=1 and DocLet=@DocLet and DocPto=@DocPto)
			Update [gen].[DocNums] Set DocNum=DocNum+1
				From [gen].[DocNums] 
				Where DocTyp=@Doc and Active=1 
					and DocLet=@DocLet and DocPto=@DocPto
			Set @DocAccount=@Doc+@DocLet+
				Right('00000'+Convert(varchar(5),@DocPto),5)+
				Right('00000000'+Convert(varchar(8),@DocNum),8)
			Exec [gen].[uspAddDocuments] @Doc,@DocLet,@DocPto,@DocNum,@CbteTipo,@EntityID,@DocID output
			Insert Into [sal].[Payments]
				(DocID,DocPto,DocNum,CustomerID,CustPayID,DocDate,
					Amount,AmountVar,Note,NoteHeader,NoteFooter,PrvDate,PrvNum,CreUser)
				Select @DocID,DocPto,@DocNum,CustomerID,CustPayID,DocDate,
					Amount,AmountVar,Note,NoteHeader,NoteFooter,PrvDate,PrvNum,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,DocPto int,DocNum int,DocDate smalldatetime,
						CustomerID int,CustPayID int,Amount money,AmountVar money,
					    Note varchar(250),NoteHeader varchar(250),NoteFooter varchar(250),
						PrvDate date,PrvNum int)					
			Set @RetVal=Convert(char(12),@DocID)+Convert(char(8),@DocNum)
			Exec sp_xml_removedocument @iDoc
			Exec [fin].[uspUpdDocsCheckTBook] @DocID,@XmlPathChecT,@XmlEntity,@UserLog
			Exec [fin].[uspUpdDocsTransTBook] @DocID,@DocDate,@XmlPathTranT,@XmlEntity,@UserLog
			Exec [fin].[uspUpdDocsCashBook] @DocID,@DocDate,@XmlPathCashs,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsTaxes] @DocID,@XmlPathTaxes,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsRetencionesAct] @DocID,@XmlPathRetenciones,@XmlEntity,@UserLog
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
		@XmlPathRetenciones varchar(100),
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
				@DocPto int,@DocNum int,@EntityID int,@DocAccount char(16)
			Select Top 1 @DocID=DocID,@DocLet=DocLet,@DocTyp=DocTyp,
				@DocPto=DocPto,@DocNum=DocNum,
				@DocDate=DocDate,@EntityID=CustomerID,@DocID=DocID
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int,DocLet char(1),DocTyp char(2),DocPto int,DocNum int,
					DocDate date,CustomerID int)
			Set @DocAccount=@DocTyp+@DocLet+
				Right('00000'+Convert(varchar(5),@DocPto),5)+
				Right('00000000'+Convert(varchar(8),@DocNum),8)
			Update [sal].[Payments]
				Set DocPto=x.DocPto,DocNum=x.DocNum,DocDate=x.DocDate,
					CustomerID=x.CustomerID,CustPayID=x.CustPayID,
					Amount=x.Amount,AmountVar=x.AmountVar,
					PrvDate=x.PrvDate,PrvNum=x.PrvNum,
					StdID=x.StdID,Closed=x.Closed,Note=x.Note,
					NoteHeader=x.NoteHeader,NoteFooter=x.NoteFooter,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[Payments] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,DocPto int,DocNum int,DocDate smalldatetime,
						CustomerID int,CustPayID int,Amount money,AmountVar money,
						Note varchar(250),NoteHeader varchar(250),NoteFooter varchar(250),
						PrvDate date,PrvNum int,StdID char(1),Closed bit)  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [fin].[uspUpdDocsCheckTBook] @DocID,@XmlPathChecT,@XmlEntity,@UserLog
			Exec [fin].[uspUpdDocsTransTBook] @DocID,@DocDate,@XmlPathTranT,@XmlEntity,@UserLog
			Exec [fin].[uspUpdDocsCashBook] @DocID,@DocDate,@XmlPathCashs,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsTaxes] @DocID,@XmlPathTaxes,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsRetencionesAct] @DocID,@XmlPathRetenciones,@XmlEntity,@UserLog
			Exec [sal].[uspUpdDocsAccRel] @DocAccount,@DocID,@XmlPathAccRel,@XmlEntity,@UserLog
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

Create Procedure [sal].[uspActDocsPayments] 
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
		Update [sal].[Payments] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				AmountVar=0,UpdUser=@UserLog,UpdDate=getdate() 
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
