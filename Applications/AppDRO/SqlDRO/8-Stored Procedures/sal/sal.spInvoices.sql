IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetDocsInvoices]
GO

Create Or Alter Procedure [sal].[uspGetDocsInvoices] 
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(2000),@Sql varchar(3000)
		Declare @Filter varchar(200)=' and CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions]('''+@UserLog+'''))'
		Set @Source='[sal].[vDocInvoices]'
		Set @Columns='docid,doctyp,invtypeid,factypeid,facitemid,
			doctypeid,doclet,doc,docpto,docnum,daystol,
			trans,docdate,duedate,daysdue,discdue,findate,daysfin,discfin,
			spersonid,persale,perpaid,concepto,perserini,perserend,
			CustomerID,CustPayID,customername,paytypeid,paymethid,daysval,
			cityname,provcode,amount,amountgrav,amountngra,amountiva,ivatasas,
			amountpiva,amountpibr,amountpmun,amountiint,amountotri,amountifac,
			discountg,discfinc,
			cbtetipo,fce,cai,caiexp,note,noteheader,notefooter,copies,
			detourid,detour,complaintid,complaint,ticketid,ticket,stddocid,stddoc,
			stdid,stdcauseid,stdnote,stdwflowid,closed,upduser,upddate,creuser,credate,
			gln,cuit,ivaname,paytypename,paymethname,address,postalcode,provincename,
			obsadicionales1,obsadicionales2,obsadicionales3,
			obsadicionales4,obsadicionales5,obsadicionales6,
			asocdocid,asocdoc,asocdoclet,asocdocpto,asocdocnum,asoccbtetipo,asoccbtefch,asocfce,
			stockid,workid,eventtypeid,agentid,templateid,tmppto,tmpnum,amountcost,
			agentname,agentaddress,agentcityname,agentprovcode,agentpostalcode,agentcuit,agentgln,
			purchaseorder,carrierid,carriername,packid,shipid,shipdate' 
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
GO

Create Or Alter Procedure [sal].[uspAddDocsInvoices]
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
				(DocID,InvTypeID,FacTypeID,FacItemID,DocTypeID,DocLet,Doc,DocPto,DocNum,Trans,
					CustomerID,CustPayID,DocDate,DueDate,FinDate,DiscDue,DiscFin,
					PayTypeID,PayMethID,DaysVal,SPersonID,PerSale,PerPaid,DaysTol,
					Concepto,PerSerIni,PerSerEnd,CbteTipo,
					Amount,AmountGrav,AmountNGra,AmountIva,IvaTasas,
					AmountPIva,AmountPIBr,AmountPMun,AmountIInt,AmountOtri,AmountIFac,
					DiscountG,DiscFinc,Cai,CaiExp,StdDocID,StdID,AsocDocID,
					Note,NoteHeader,NoteFooter,Copies,CreUser,
					WorkID,StockID,EventTypeID,AgentID,TemplateID,Printed,TmpPto,TmpNum)
				Select @DocID,InvTypeID,FacTypeID,FacItemID,DocTypeID,DocLet,Doc,DocPto,DocNum,Trans,
					CustomerID,CustPayID,DocDate,DueDate,FinDate,DiscDue,DiscFin,
					PayTypeID,PayMethID,DaysVal,SPersonID,PerSale,PerPaid,DaysTol,
					Concepto,PerSerIni,PerSerEnd,CbteTipo,
					Amount,AmountGrav,AmountNGra,AmountIva,IvaTasas,
					AmountPIva,AmountPIBr,AmountPMun,AmountIInt,AmountOtri,AmountIFac,
					DiscountG,DiscFinc,Cai,CaiExp,StdDocID,
					StdId=case when StdDocID>0 then 'C' else StdID end,AsocDocID,
					Note,NoteHeader,NoteFooter,Copies,@UserLog,
					isnull(WorkID,0),isnull(StockID,0),isnull(EventTypeID,0),
					isnull(AgentID,0),isnull(TemplateID,0),
					Printed=case when StdDocID>0 then 0 else 1 end,
					TmpPto=case when TmpNum>0 then 9 else 0 end,TmpNum
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,InvTypeID tinyint,FacTypeID int,FacItemID int,DocTypeID tinyint,
						DocLet char(1),Doc char(2),DocPto int,DocNum int,Trans int,
						DocDate smalldatetime,DueDate smalldatetime,FinDate smalldatetime,
						PayTypeID tinyint,PayMethID tinyint,DaysVal int,CbteTipo int,
						DiscDue smallmoney,DiscFin smallmoney,AsocDocID int,
						SPersonID int,PerSale smallmoney,PerPaid smallmoney,
						CustomerID int,CustPayID int,Amount money,DaysTol int,
						AmountGrav money,AmountNGra money,AmountIva money,IvaTasas int,
						AmountPIva money,AmountPIBr money,AmountPMun money,
						AmountIInt money,AmountOTri money,AmountIFac money,
						DiscountG smallmoney,DiscFinc smallmoney,
						Cai char(14),CaiExp smalldatetime,Note varchar(250),StdID char(1),
						NoteHeader varchar(250),NoteFooter varchar(250),StdDocID int,
						Copies tinyint,Concepto int,PerSerIni date,PerSerEnd date,
						WorkID int,StockID int,EventTypeID int,AgentID int,TemplateID int,
						TmpNum int)				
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

Create Or Alter Procedure [sal].[uspUpdDocsInvoices]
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
				Set InvTypeID=x.InvTypeID,FacTypeID=x.FacTypeID,FacItemID=x.FacItemID,
					DocTypeID=x.DocTypeID,DocLet=x.DocLet,Doc=x.Doc,DocPto=x.DocPto,DocNum=x.DocNum,
					Trans=x.Trans,CustomerID=x.CustomerID,CustPayID=x.CustPayID,
					PayTypeID=x.PayTypeID,PayMethID=x.PayMethID,DaysVal=x.DaysVal,DaysTol=x.DaysTol,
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
					UpdUser=@UserLog,UpdDate=GETDATE(),
					WorkID=isnull(x.WorkID,0),StockID=isnull(x.StockID,0),
					EventTypeID=isnull(x.EventTypeID,0),
					AgentID=isnull(x.AgentID,0),TemplateID=isnull(x.TemplateID,0),
					TmpPto=case when x.TmpNum>0 then 9 else 0 end,TmpNum=x.TmpNum
				From [sal].[Invoices] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,InvTypeID tinyint,FacTypeID int,FacItemID int,DocTypeID tinyint,
						DocLet char(1),Doc char(2),DocPto int,DocNum int,Trans int,
						DocDate smalldatetime,DueDate smalldatetime,FinDate smalldatetime,
						PayTypeID tinyint,PayMethID tinyint,DaysVal int,DaysTol int,
						DiscDue smallmoney,DiscFin smallmoney,CbteTipo int,
						SPersonID int,PerSale smallmoney,PerPaid smallmoney,
						CustomerID int,CustPayID int,Amount money,
						AmountGrav money,AmountNGra money,AmountIva money,IvaTasas int,
						AmountPIva money,AmountPIBr money,AmountPMun money,
						AmountIInt money,AmountOTri money,AmountIFac money,
						DiscountG smallmoney,DiscFinc smallmoney,AsocDocID int,
						Cai char(14),CaiExp smalldatetime,Note varchar(250),
						NoteHeader varchar(250),NoteFooter varchar(250),
						Copies tinyint,StdID char(1),StdDocID int,Closed bit,
						Concepto int,PerSerIni date,PerSerEnd date,
						WorkID int,StockID int,EventTypeID int,AgentID int,TemplateID int,
						TmpNum int)  x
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

Create Or Alter Procedure [sal].[uspGetDocsInvoicesDetail]
(
	@DocID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.DisID,a.OrdID,a.DesTyp,a.DesID,a.Item,
			a.PackID,LabelPack='',
			a.ProductID,ProductName=isnull(b.ProductName,''),
			Detail=isnull(b.detail,''),BarCode=isnull(b.BarCode,''),
			a.BatchID,Batch=isnull(c.Batch,''),c.VtoDate,
			a.SerialID,TraceCode='',LabelCode='',
			SerieLength=0,UnitItem=0,
			a.WarehID,a.SNTInf,
			b.CTempID,b.CTempName,b.CTempNote,
			b.Troquel,b.Certificate,
			b.HTypeID,b.CTypeID,b.Units,
			b.LaboratoryName,b.DrugName,
			a.UnitPrice,a.Disc1,a.Disc2,a.DecPrice,a.PriceUnit,
			a.AverageCost,a.UnitPCost,a.Quantity,a.Note,
			TransNum=isnull(s.TransNum,0),
			DisDocPto=isnull(r.DocPto,0),DisDocNum=isnull(r.DocNum,0),
			DisDocDate=r.DocDate
			From [sal].[InvoicesDetail] a
			Left Outer Join [pro].[vProductsInf] b On a.ProductID=b.ProductID
			Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
			Left Outer Join [sal].[DispatchNotes] r On a.DisID=r.DocID
			Left Outer Join [sto].[Transactions] s On s.DocTyp='FV'
				and a.ProductID=s.ProductID and a.BatchID=s.BatchID
				and a.SerialID=s.SerialID
			Where a.DocID=@DocID and a.PackID=0 and a.SerialID=0
		Union
		Select a.DocID,a.DisID,a.OrdID,a.DesTyp,a.DesID,a.Item,
			a.PackID,LabelPack='',
			a.ProductID,b.ProductName,b.Detail,b.BarCode,
			a.BatchID,Batch=b.BatchName,b.VtoDate,
			a.SerialID,b.TraceCode,b.LabelCode,
			b.SerieLength,b.UnitItem,
			a.WarehID,a.SNTInf,
			c.CTempID,c.CTempName,c.CTempNote,
			b.Troquel,c.Certificate,
			c.HTypeID,c.CTypeID,c.Units,
			b.LaboratoryName,b.DrugName,
			a.UnitPrice,a.Disc1,a.Disc2,a.DecPrice,a.PriceUnit,
			a.AverageCost,a.UnitPCost,a.Quantity,a.Note,
			TransNum=isnull(s.TransNum,0),
			DisDocPto=isnull(r.DocPto,0),DisDocNum=isnull(r.DocNum,0),
			DisDocDate=r.DocDate
			From [sal].[InvoicesDetail] a
			Left Outer Join [pro].[vProdSerials] b On a.SerialID=b.SerialID
			Left Outer Join [pro].[vProductsInf] c On a.ProductID=c.ProductID
			Left Outer Join [sal].[DispatchNotes] r On a.DisID=r.DocID
			Left Outer Join [sto].[Transactions] s On s.DocTyp='FV'
				and a.ProductID=s.ProductID and a.BatchID=s.BatchID
				and a.SerialID=s.SerialID
			Where a.DocID=@DocID and a.SerialID<>0
		Union
		Select a.DocID,a.DisID,a.OrdID,a.DesTyp,a.DesID,a.Item,
			a.PackID,LabelPack=b.LabelCode,
			a.ProductID,b.ProductName,b.Detail,b.BarCode,
			a.BatchID,Batch=b.BatchName,b.VtoDate,
			a.SerialID,TraceCode='',LabelCode='',
			SerieLength=0,UnitItem=0,
			a.WarehID,SNTInf=isnull(s.SNTInf,0),
			c.CTempID,c.CTempName,c.CTempNote,
			c.Troquel,c.Certificate,
			c.HTypeID,c.CTypeID,c.Units,
			c.LaboratoryName,c.DrugName,
			a.UnitPrice,a.Disc1,a.Disc2,a.DecPrice,a.PriceUnit,
			a.AverageCost,a.UnitPCost,a.Quantity,a.Note,
			TransNum=isnull(s.TransNum,0),
			DisDocPto=isnull(r.DocPto,0),DisDocNum=isnull(r.DocNum,0),
			DisDocDate=r.DocDate
			From [sal].[InvoicesDetail] a
			Left Outer Join [pro].[vProdPacks] b On a.PackID=b.PackID
			Left Outer Join [pro].[vProductsInf] c On a.ProductID=c.ProductID
			Left Outer Join [sal].[DispatchNotes] r On a.DisID=r.DocID
			Left Outer Join (Select x.PackID,y.SNTInf,y.TransNum,row_number()
				Over (Partition by x.PackID,y.SNTInf,y.TransNum 
					Order By y.TransNum) as rn
				From [pro].[ProdPackSerials] x
				Left Outer Join [sto].[Transactions] y On y.DocTyp='FV'
					and y.DocID=y.DocID
					and x.SerialID=y.SerialID
					Group By x.PackID,y.SNTInf,y.TransNum) s On a.PackID=s.PackID
						and s.rn=1
			Where a.DocID=@DocID and a.PackID<>0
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

Create Or Alter Procedure [sal].[uspGetDocsInvoicesDPacks]
(
	@DocID int,@PackID int,
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.DisID,a.OrdID,a.DesTyp,a.DesID,a.Item,
			a.PackID,LabelPack='',
			a.ProductID,b.ProductName,b.Detail,b.BarCode,
			a.BatchID,Batch=b.BatchName,b.VtoDate,
			a.SerialID,b.TraceCode,b.LabelCode,
			b.SerieLength,b.UnitItem,
			a.WarehID,SNTInf=isnull(s.SNTInf,0),
			c.CTempID,c.CTempName,c.CTempNote,
			b.Troquel,c.Certificate,
			c.HTypeID,c.CTypeID,c.Units,
			b.LaboratoryName,b.DrugName,
			a.UnitPrice,a.Disc1,a.Disc2,a.DecPrice,a.PriceUnit,
			a.AverageCost,a.UnitPCost,a.Quantity,a.Note,
			TransNum=isnull(s.TransNum,0),
			DisDocPto=isnull(r.DocPto,0),DisDocNum=isnull(r.DocNum,0),
			DisDocDate=r.DocDate
			From [sal].[InvoicesDetail] a
			Left Outer Join [pro].[ProdPackSerials] p On a.PackID=p.PackID
			Left Outer Join [pro].[vProdSerials] b On p.SerialID=b.SerialID
			Left Outer Join [pro].[vProductsInf] c On a.ProductID=c.ProductID
			Left Outer Join [sal].[DispatchNotes] r On a.DisID=r.DocID
			Left Outer Join [sto].[Transactions] s On s.DocTyp='FV'
				and a.DocID=s.DocID
				and a.ProductID=s.ProductID and a.BatchID=s.BatchID
				and b.SerialID=s.SerialID
			Where a.DocID=@DocID and a.PackID=@PackID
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






