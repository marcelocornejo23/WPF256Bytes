IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetInvoices]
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
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetDocsInvoices]
GO

Create Procedure [sal].[uspGetInvoices]
As
Begin
	Select docid,doclet,doc,docpto,docnum,docdate,
		CustomerID,customername,provinceid,cityname,
		amount,stdid,detour,complaint,ticket
		From [sal].[vDocInvoices] a
End	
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
				@DocPto int,@DocNum int,@EntityID int
			Select Top 1 @DocLet=DocLet,@Doc=Doc,@DocPto=DocPto,@DocNum=DocNum,
				@EntityID=CustomerID
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocLet char(1),Doc char(2),DocPto int,DocNum int,CustomerID int)
			Set @DocNum=(Select Top 1 DocNum From [gen].[DocNums] 
				Where DocTyp='FV' and Active=1 and DocLet=@DocLet and DocPto=@DocPto)
			Update [gen].[DocNums] Set DocNum=DocNum+1
				From [gen].[DocNums] 
				Where DocTyp='FV' and Active=1 and DocLet=@DocLet 
					and Doc=@Doc and DocPto=@DocPto
			Exec [gen].[uspAddDocuments] @DocLet,@Doc,@DocPto,@DocNum,0,@DocID output
			Insert Into [sal].[Invoices]
				(DocID,InvTypeID,FacTypeID,DocTypeID,DocLet,Doc,DocPto,DocNum,Trans,
					CustomerID,CustPayID,PayTypeID,DocDate,ExpDate,FinDate,
					Concepto,PerSerIni,PerSerEnd,
					Amount,AmountGrav,AmountNGra,AmountIva,IvaTasas,
					AmountPIva,AmountPIBr,AmountPMun,AmountIInt,AmountOtri,AmountIFac,
					Discount1,Discount2,DiscFinc,Cai,CaiExp,StdDocID,StdID,
					Note,NoteHeader,NoteFooter,Copies,CreUser)
				Select @DocID,InvTypeID,FacTypeID,DocTypeID,DocLet,Doc,DocPto,DocNum,Trans,
					CustomerID,CustPayID,PayTypeID,DocDate,ExpDate,FinDate,
					Concepto,PerSerIni,PerSerEnd,
					Amount,AmountGrav,AmountNGra,AmountIva,IvaTasas,
					AmountPIva,AmountPIBr,AmountPMun,AmountIInt,AmountOtri,AmountIFac,
					Discount1,Discount2,DiscFinc,Cai,CaiExp,StdDocID,
					StdId=case when StdDocID>0 then 'C' else StdID end,
					Note,NoteHeader,NoteFooter,Copies,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,InvTypeID tinyint,FacTypeID int,DocTypeID tinyint,
						DocLet char(1),Doc char(2),DocPto int,DocNum int,Trans int,
						DocDate smalldatetime,ExpDate smalldatetime,FinDate smalldatetime,
						CustomerID int,CustPayID int,PayTypeID tinyint,Amount money,
						AmountGrav money,AmountNGra money,AmountIva money,IvaTasas int,
						AmountPIva money,AmountPIBr money,AmountPMun money,
						AmountIInt money,AmountOTri money,AmountIFac money,
						Discount1 smallmoney,Discount2 smallmoney,DiscFinc smallmoney,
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
				Set InvTypeID=x.InvTypeID,FacTypeID=x.FacTypeID,DocTypeID=x.DocTypeID,
					DocLet=x.DocLet,Doc=x.Doc,DocPto=x.DocPto,DocNum=x.DocNum,
					Trans=x.Trans,CustomerID=x.CustomerID,
					CustPayID=x.CustPayID,PayTypeID=x.PayTypeID,
					DocDate=x.DocDate,ExpDate=x.ExpDate,FinDate=x.FinDate,Amount=x.Amount,
					AmountGrav=x.AmountGrav,AmountNGra=x.AmountNGra,AmountIva=x.AmountIva,
					AmountPIva=x.AmountPIva,AmountPIBr=x.AmountPIBr,AmountPMun=x.AmountPMun,
					AmountIInt=x.AmountIInt,AmountOTri=x.AmountOTri,AmountIFac=x.AmountIFac,
					IvaTasas=x.IvaTasas,Closed=x.Closed,
					StdID=case when x.StdDocID>0 then 'C' else x.StdID end,
					Discount1=x.Discount1,Discount2=x.Discount2,DiscFinc=x.DiscFinc,
					Cai=x.Cai,CaiExp=x.CaiExp,StdDocID=x.StdDocID,Copies=x.Copies,
					Note=x.Note,NoteHeader=x.NoteHeader,NoteFooter=x.NoteFooter,
					Concepto=x.Concepto,PerSerIni=x.PerSerIni,PerSerEnd=x.PerSerEnd,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[Invoices] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,InvTypeID tinyint,FacTypeID int,DocTypeID tinyint,
						DocLet char(1),Doc char(2),DocPto int,DocNum int,Trans int,
						DocDate smalldatetime,ExpDate smalldatetime,FinDate smalldatetime,
						CustomerID int,CustPayID int,PayTypeID tinyint,Amount money,
						AmountGrav money,AmountNGra money,AmountIva money,IvaTasas int,
						AmountPIva money,AmountPIBr money,AmountPMun money,
						AmountIInt money,AmountOTri money,AmountIFac money,
						Discount1 smallmoney,Discount2 smallmoney,DiscFinc smallmoney,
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

Create Procedure [sal].[uspGetDocsInvoices] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[vDocInvoices]'
		Set @Columns='docid,doctyp,invtypeid,factypeid,doctypeid,doclet,doc,docpto,docnum,
			trans,docdate,expdate,findate,daysexp,daysfin,
			concepto,perserini,perserend,
			CustomerID,CustPayID,paytypeid,customername,
			cityname,provinceid,amount,amountgrav,amountngra,amountiva,ivatasas,
			amountpiva,amountpibr,amountpmun,amountiint,amountotri,amountifac,
			discount1,discount2,discfinc,cai,caiexp,note,noteheader,notefooter,copies,
			detourid,detour,complaintid,complaint,ticketid,ticket,
			stdid,stdcauseid,stdnote,stdwflowid,closed,upduser,upddate,creuser,credate,
			cuit,ivaname,paytypename,address,postalcode,provincename,
			obsadicionales1,obsadicionales2,obsadicionales3,
			obsadicionales4,obsadicionales5,obsadicionales6' 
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

Create Procedure [sal].[uspActDocsInvoices] 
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
		Update [sal].[Invoices] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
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
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepInvoicesDet]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepInvoicesDet]
GO

Create Procedure [sal].[uspRepInvoicesDet]
(
	@CustomerID int,
	@InvTypeID tinyint,@PayTypeID tinyint,
	@CustGroupID tinyint,@CustTypeID tinyint,
	@ProvinceID char(2),@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocDate,a.DocLet,a.Doc,a.DocPto,a.DocNum,a.StdID,
			Amount=case when a.Doc='FC' or a.Doc='ND' then a.Amount else a.Amount*-1 end,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvinceID=isnull(c.ProvinceID,''),
			ProvinceName=isnull(c.ProvinceName,''),
			InvTypeName=isnull(d.Name,''),CustTypeName=isnull(e.Name,'')
			From [sal].[Invoices] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [sal].[InvTypes] d On a.InvTypeID=d.InvTypeID
			Left Outer Join [sal].[CustomerTypes] e On b.CustTypeID=e.CustTypeID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@InvTypeID=0 or @InvTypeID=a.InvTypeID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID='' or @ProvinceID=c.ProvinceID)
				and (rtrim(@Doc)='' or a.Doc=@Doc)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepInvoicesSum]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepInvoicesSum]
GO

Create Procedure [sal].[uspRepInvoicesSum]
(
	@CustomerID int,
	@InvTypeID tinyint,@PayTypeID tinyint,
	@CustGroupID tinyint,@CustTypeID tinyint,
	@ProvinceID char(2),@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.CustomerID,CustomerName=isnull(b.Name,''),
			a.InvTypeID,InvTypeName=isnull(c.Name,''),
			b.CustTypeID,CustTypeName=isnull(d.Name,''),
			CityName=isnull(e.Name,''),	ProvinceID=isnull(e.ProvinceID,''),
			ProvinceName=isnull(e.ProvinceName,''),
			Amount=sum(case when a.Doc='FC' or a.Doc='ND' then a.Amount else a.Amount*-1 end)
			From [sal].[Invoices] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Left Outer Join [sal].[InvTypes] c On a.InvTypeID=c.InvTypeID
			Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
			Left Outer Join [gen].[vCities] e On b.CityID=e.CityID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and (@InvTypeID=0 or @InvTypeID=a.InvTypeID)
				and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
				and (@ProvinceID='' or @ProvinceID=e.ProvinceID)
				and (rtrim(@Doc)='' or a.Doc=@Doc)
			Group By a.CustomerID,b.Name,a.InvTypeID,c.Name,
				b.CustTypeID,d.Name,e.Name,e.ProvinceID,e.ProvinceName
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepInvoicesMen]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepInvoicesMen]
GO

Create Procedure [sal].[uspRepInvoicesMen]
(
	@CustomerID int,
	@InvTypeID tinyint,@PayTypeID tinyint,
	@CustGroupID tinyint,@CustTypeID tinyint,
	@ProvinceID char(2),@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select CustomerID,CustomerName,
			CityName,ProvinceID,ProvinceName,
			InvTypeID,InvTypeName,CustTypeID,CustTypeName,
			ENE=case when [01] is null then 0 else [01] end,
			FEB=case when [02] is null then 0 else [02] end,
			MAR=case when [03] is null then 0 else [03] end,
			ABR=case when [04] is null then 0 else [04] end,
			MAY=case when [05] is null then 0 else [05] end,
			JUN=case when [06] is null then 0 else [06] end,
			JUL=case when [07] is null then 0 else [07] end,
			AGO=case when [08] is null then 0 else [08] end,
			SEP=case when [09] is null then 0 else [09] end,
			OCT=case when [10] is null then 0 else [10] end,
			NOV=case when [11] is null then 0 else [11] end,
			DIC=case when [12] is null then 0 else [12] end
			From (
			Select a.CustomerID,CustomerName=isnull(b.Name,''),
				a.InvTypeID,InvTypeName=isnull(c.Name,''),
				b.CustTypeID,CustTypeName=isnull(d.Name,''),
				CityName=isnull(e.Name,''),	ProvinceID=isnull(e.ProvinceID,''),
				ProvinceName=isnull(e.ProvinceName,''),
				MesNum=DATEPART(MONTH,a.DocDate),
				Amount=sum(case when a.Doc='FC' or a.Doc='ND' then a.Amount else a.Amount*-1 end)
				From [sal].[Invoices] a
				Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
				Left Outer Join [sal].[InvTypes] c On a.InvTypeID=c.InvTypeID
				Left Outer Join [sal].[CustomerTypes] d On b.CustTypeID=d.CustTypeID
				Left Outer Join [gen].[vCities] e On b.CityID=e.CityID
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				    and (@CustomerID=0 or @CustomerID=a.CustomerID)
					and (@InvTypeID=0 or @InvTypeID=a.InvTypeID)
					and (@CustTypeID=0 or @CustTypeID=b.CustTypeID)
					and (@ProvinceID='' or @ProvinceID=e.ProvinceID)
					and (rtrim(@Doc)='' or a.Doc=@Doc)
				Group By a.CustomerID,b.Name,a.InvTypeID,c.Name,
					b.CustTypeID,d.Name,e.Name,e.ProvinceID,e.ProvinceName,a.DocDate
					) v PIVOT (Sum(Amount) For MesNum
					In ([01],[02],[03],[04],[05],[06],
					[07],[08],[09],[10],[11],[12])) as PT
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
