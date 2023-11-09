Create Or Alter Procedure [sal].[uspGetAsocDocInvoice] 
(
	@CbteTipo int,@DocPto int,@DocNum int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.DocLet,a.Doc,a.CbteTipo,a.DocPto,a.DocNum,
			a.DocDate,a.CustomerID,CustomerName=isnull(b.Name,''),
			FCE=case when a.CbteTipo>200 then 1 else 0 end
			From [sal].[Invoices] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Where a.CbteTipo=@CbteTipo and a.DocPto=@DocPto and a.DocNum=@DocNum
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
	OBJECT_ID(N'[sal].[uspGetDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetDocsInvoices]
GO

Create Procedure [sal].[uspGetDocsInvoices] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(1900),@Sql varchar(2000)
		Declare @Filter varchar(200)=' and CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions]('''+@UserLog+'''))'
		Set @Source='[sal].[vDocInvoices]'
		Set @Columns='docid,doctyp,invtypeid,factypeid,facitemid,
			doctypeid,doclet,doc,docpto,docnum,daystol,
			trans,docdate,duedate,daysdue,discdue,findate,daysfin,discfin,
			spersonid,persale,perpaid,concepto,perserini,perserend,
			CustomerID,CustPayID,customername,paytypeid,paymethid,daysval,
			cityname,provcode,amount,amountgrav,amountngra,amountiva,ivatasas,
			amountpiva,amountpibr,amountpmun,amountiint,amountotri,amountifac,
			discountg,discfinc,spersonid,persale,perpaid,
			cbtetipo,fce,cai,caiexp,note,noteheader,notefooter,copies,
			detourid,detour,complaintid,complaint,ticketid,ticket,stddocid,stddoc,
			stdid,stdcauseid,stdnote,stdwflowid,closed,upduser,upddate,creuser,credate,
			cuit,ivaname,paytypename,paymethname,address,postalcode,provincename,
			obsadicionales1,obsadicionales2,obsadicionales3,
			obsadicionales4,obsadicionales5,obsadicionales6,
			asocdocid,asocdoc,asocdoclet,asocdocpto,asocdocnum,asoccbtetipo,
			asoccbtefch,asocfce,tmpnum' 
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
	OBJECT_ID(N'[sal].[uspAddDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddDocsInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdDocsInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelDocsInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActDocsInvoices]
GO

Create Procedure [sal].[uspAddDocsInvoices]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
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
			Declare @DocID int,@DocLet char(1),@Doc char(2),
				@DocPto int,@DocNum int=0,@CbteTipo int,@EntityID int=0
			Select Top 1 @DocLet=DocLet,@Doc=Doc,@DocPto=DocPto,@DocNum=DocNum,
				@CbteTipo=CbteTipo
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocLet char(1),Doc char(2),DocPto int,DocNum int,CbteTipo int)
			If @DocNum=0
				Begin
					Set @DocNum=(Select Top 1 DocNum From [gen].[DocNums] 
						Where DocTyp='FV' and Active=1 and DocLet=@DocLet and DocPto=@DocPto)
				End
			Update [gen].[DocNums] Set DocNum=DocNum+1
				From [gen].[DocNums] 
				Where DocTyp='FV' and Active=1 and DocLet=@DocLet 
					and Doc=@Doc and DocPto=@DocPto
			If @@ROWCOUNT=0
				Begin
					Insert Into [gen].[DocNums] 
						(DocTyp,DocLet,Doc,DocPto,DocNum,Active,UpdUser,UpdDate)
						Values ('FV',@DocLet,@Doc,@DocPto,@DocNum+1,1,@UserLog,GETDATE())
				End
			Exec [gen].[uspAddDocuments] @Doc,@DocLet,@DocPto,@DocNum,@CbteTipo,@EntityID,@DocID output
			Insert Into [sal].[Invoices]
				(DocID,InvTypeID,FacTypeID,FacItemID,DocTypeID,DocLet,Doc,DocPto,DocNum,CbteTipo,Trans,
					CustomerID,CustPayID,DocDate,DueDate,FinDate,DiscDue,DiscFin,
					PayTypeID,PayMethID,DaysVal,SPersonID,PerSale,PerPaid,DaysTol,
					Concepto,PerSerIni,PerSerEnd,
					Amount,AmountGrav,AmountNGra,AmountIva,IvaTasas,
					AmountPIva,AmountPIBr,AmountPMun,AmountIInt,AmountOtri,AmountIFac,
					DiscountG,DiscFinc,Cai,CaiExp,StdDocID,StdID,AsocDocID,
					Note,NoteHeader,NoteFooter,Copies,CreUser)
				Select @DocID,InvTypeID,FacTypeID,FacItemID,DocTypeID,DocLet,Doc,DocPto,DocNum,CbteTipo,Trans,
					CustomerID,CustPayID,DocDate,DueDate,FinDate,DiscDue,DiscFin,
					PayTypeID,PayMethID,DaysVal,SPersonID,PerSale,PerPaid,DaysTol,
					Concepto,PerSerIni,PerSerEnd,
					Amount,AmountGrav,AmountNGra,AmountIva,IvaTasas,
					AmountPIva,AmountPIBr,AmountPMun,AmountIInt,AmountOtri,AmountIFac,
					DiscountG,DiscFinc,Cai,CaiExp,StdDocID,
					StdId=case when StdDocID>0 then 'C' else StdID end,AsocDocID,
					Note,NoteHeader,NoteFooter,Copies,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,InvTypeID tinyint,FacTypeID int,FacItemID int,DocTypeID tinyint,
						DocLet char(1),Doc char(2),DocPto int,DocNum int,CbteTipo int,Trans int,
						DocDate smalldatetime,DueDate smalldatetime,FinDate smalldatetime,
						PayTypeID tinyint,PayMethID tinyint,DaysVal int,
						DiscDue smallmoney,DiscFin smallmoney,DaysTol int,
						SPersonID int,PerSale smallmoney,PerPaid smallmoney,
						CustomerID int,CustPayID int,Amount money,
						AmountGrav money,AmountNGra money,AmountIva money,IvaTasas int,
						AmountPIva money,AmountPIBr money,AmountPMun money,
						AmountIInt money,AmountOTri money,AmountIFac money,
						DiscountG smallmoney,DiscFinc smallmoney,AsocDocID int,
						Cai char(14),CaiExp smalldatetime,Note varchar(250),StdID char(1),
						NoteHeader varchar(250),NoteFooter varchar(250),StdDocID int,
						Copies tinyint,Concepto int,PerSerIni date,PerSerEnd date)				
			Set @RetVal=Convert(char(12),@DocID)+Convert(char(8),@DocNum)
			Exec sp_xml_removedocument @iDoc
			Exec [acc].[uspUpdDocsEntry] 'FV',@DocID,@XmlPathEntry,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsTaxes] @DocID,@XmlPathTaxes,@XmlEntity,@UserLog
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

Create Procedure [sal].[uspUpdDocsInvoices]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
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
			Set @DocID=(Select DocID From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int))
			Update [sal].[Invoices]
				Set InvTypeID=x.InvTypeID,FacTypeID=x.FacTypeID,
					FacItemID=x.FacItemID,DocTypeID=x.DocTypeID,DaysTol=x.DaysTol,
					DocLet=x.DocLet,Doc=x.Doc,DocPto=x.DocPto,DocNum=x.DocNum,
					Trans=x.Trans,CustomerID=x.CustomerID,CustPayID=x.CustPayID,
					PayTypeID=x.PayTypeID,PayMethID=x.PayMethID,DaysVal=x.DaysVal,
					DiscDue=x.DiscDue,DiscFin=x.DiscFin,CbteTipo=x.CbteTipo,
					SPersonID=x.SPersonID,PerSale=x.PerSale,PerPaid=x.PerPaid,
					DocDate=x.DocDate,DueDate=x.DueDate,FinDate=x.FinDate,Amount=x.Amount,
					AmountGrav=x.AmountGrav,AmountNGra=x.AmountNGra,AmountIva=x.AmountIva,
					AmountPIva=x.AmountPIva,AmountPIBr=x.AmountPIBr,AmountPMun=x.AmountPMun,
					AmountIInt=x.AmountIInt,AmountOTri=x.AmountOTri,AmountIFac=x.AmountIFac,
					IvaTasas=x.IvaTasas,Closed=x.Closed,AsocDocID=x.AsocDocID,
					StdID=case when x.StdDocID>0 then 'C' else x.StdID end,
					DiscountG=x.DiscountG,DiscFinc=x.DiscFinc,
					Cai=x.Cai,CaiExp=x.CaiExp,StdDocID=x.StdDocID,Copies=x.Copies,
					Note=x.Note,NoteHeader=x.NoteHeader,NoteFooter=x.NoteFooter,
					Concepto=x.Concepto,PerSerIni=x.PerSerIni,PerSerEnd=x.PerSerEnd,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[Invoices] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,InvTypeID tinyint,FacTypeID int,FacItemID int,DocTypeID tinyint,
						DocLet char(1),Doc char(2),DocPto int,DocNum int,CbteTipo int,Trans int,
						DocDate smalldatetime,DueDate smalldatetime,FinDate smalldatetime,
						PayTypeID tinyint,PayMethID tinyint,DaysVal int,
						DiscDue smallmoney,DiscFin smallmoney,DaysTol int,
						SPersonID int,PerSale smallmoney,PerPaid smallmoney,
						CustomerID int,CustPayID int,Amount money,
						AmountGrav money,AmountNGra money,AmountIva money,IvaTasas int,
						AmountPIva money,AmountPIBr money,AmountPMun money,
						AmountIInt money,AmountOTri money,AmountIFac money,
						DiscountG smallmoney,DiscFinc smallmoney,AsocDocID int,
						Cai char(14),CaiExp smalldatetime,Note varchar(250),
						NoteHeader varchar(250),NoteFooter varchar(250),
						Copies tinyint,StdID char(1),StdDocID int,Closed bit,
						Concepto int,PerSerIni date,PerSerEnd date)  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [acc].[uspUpdDocsEntry] 'FV',@DocID,@XmlPathEntry,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsTaxes] @DocID,@XmlPathTaxes,@XmlEntity,@UserLog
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

Create Procedure [sal].[uspDelDocsInvoices] 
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
		Delete From [sal].[Invoices]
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

Create Or Alter Procedure [sal].[uspActDocsInvoices] 
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@StdID char(1),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [sal].[Invoices] 
			Set StdID=@StdID,UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[Invoices]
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

