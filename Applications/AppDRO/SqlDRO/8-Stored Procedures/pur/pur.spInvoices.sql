Create or Alter Procedure [pur].[uspGetDocsInvoices] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(1100),@Sql varchar(3000)
		Declare @Filter varchar(200)=' and SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions]('''+@UserLog+'''))'
		Set @Source='[pur].[vDocInvoices]'
		Set @Columns='docid,doctyp,invtypeid,factypeid,facitemid,doclet,doc,docpto,docnum,
			trans,docdate,duedate,findate,regdate,recdate,daysdue,discdue,daysfin,discfin,
			SupplierID,SuppPayID,Suppliername,paytypeid,paymethid,daysval,
			cityname,provcode,amount,amountgrav,amountngra,amountiva,ivatasas,
			amountpiva,amountpibr,amountpmun,amountiint,amountotri,amountifac,
			discountg,discfinc,amountdiscf,dociddiscf,docdiscf,
			purchaseorder,cai,caiexp,note,gciatypeid,
			detourid,detour,complaintid,complaint,ticketid,ticket,cbtetipo,fce,
			stdid,stdcauseid,stdnote,stdwflowid,closed,upduser,upddate,creuser,credate,
			stockid,agentid,templateid,
			agentname,agentaddress,agentcityname,agentprovcode,agentpostalcode,agentcuit,agentgln' 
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

Create or Alter Procedure [pur].[uspAddDocsInvoices]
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
				@DocPto int,@DocNum int,@CbteTipo int,@EntityID int
			Select Top 1 @DocLet=DocLet,@Doc=Doc,@DocPto=DocPto,@DocNum=DocNum,
				@CbteTipo=CbteTipo,@EntityID=SupplierID
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocLet char(1),Doc char(2),DocPto int,DocNum int,CbteTipo int,SupplierID int)
			Exec [gen].[uspAddDocuments] @Doc,@DocLet,@DocPto,@DocNum,@CbteTipo,@EntityID,@DocID output
			Insert Into [pur].[Invoices]
				(DocID,InvTypeID,FacTypeID,FacItemID,DocLet,Doc,DocPto,DocNum,CbteTipo,Trans,
					SupplierID,SuppPayID,DocDate,DueDate,FinDate,RegDate,RecDate,
					PayTypeID,PayMethID,DaysVal,DiscDue,DiscFin,
					Amount,AmountGrav,AmountNGra,AmountIva,IvaTasas,GciaTypeID,
					AmountPIva,AmountPIBr,AmountPMun,AmountIInt,AmountOtri,AmountIFac,
					DiscountG,DiscFinc,AmountDiscf,DocIDDiscf,
					PurchaseOrder,Cai,CaiExp,Note,CreUser,
					StockID,AgentID,TemplateID)
				Select @DocID,InvTypeID,FacTypeID,FacItemID,DocLet,Doc,DocPto,DocNum,CbteTipo int,Trans,
					SupplierID,SuppPayID,DocDate,DueDate,FinDate,
					RegDate=case when RegDate is null or RegDate<DocDate then DocDate else RegDate end,
					RecDate=case when RecDate is null or RecDate<DocDate then DocDate else RecDate end,
					PayTypeID,PayMethID,DaysVal,DiscDue,DiscFin,
					Amount,AmountGrav,AmountNGra,AmountIva,IvaTasas,GciaTypeID,
					AmountPIva,AmountPIBr,AmountPMun,AmountIInt,AmountOtri,AmountIFac,
					DiscountG,DiscFinc,AmountDiscf,DocIDDiscf,
					PurchaseOrder,Cai,CaiExp,Note,@UserLog,
					isnull(StockID,0),isnull(AgentID,0),isnull(TemplateID,0)
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,InvTypeID tinyint,FacTypeID int,FacItemID int,
						DocLet char(1),Doc char(2),DocPto int,DocNum int,CbteTipo int,Trans int,
						DocDate smalldatetime,DueDate smalldatetime,FinDate smalldatetime,
						RegDate smalldatetime,RecDate smalldatetime,
						PayTypeID tinyint,PayMethID tinyint,DaysVal int,
						DiscDue smallmoney,DiscFin smallmoney,GciaTypeID int,
						SupplierID int,SuppPayID int,Amount money,
						AmountGrav money,AmountNGra money,AmountIva money,IvaTasas int,
						AmountPIva money,AmountPIBr money,AmountPMun money,
						AmountIInt money,AmountOTri money,AmountIFac money,
						DiscountG smallmoney,DiscFinc smallmoney,
						AmountDiscf money,DocIDDiscf int,PurchaseOrder int,
						Cai char(14),CaiExp smalldatetime,Note varchar(250),
						StockID int,AgentID int,TemplateID int)				
			Set @RetVal=Convert(char(12),@DocID)+Convert(char(8),@DocNum)
			Exec sp_xml_removedocument @iDoc
			Exec [acc].[uspUpdDocsEntry] 'FC',@DocID,@XmlPathEntry,@XmlEntity,@UserLog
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

Create or Alter Procedure [pur].[uspUpdDocsInvoices]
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
			Update [pur].[Invoices]
				Set InvTypeID=x.InvTypeID,FacTypeID=x.FacTypeID,FacItemID=x.FacItemID,
					DocLet=x.DocLet,Doc=x.Doc,DocPto=x.DocPto,DocNum=x.DocNum,CbteTipo=x.CbteTipo,
					RegDate=case when x.RegDate is null or x.RegDate<x.DocDate then x.DocDate else x.RegDate end,
					RecDate=case when x.RecDate is null or x.RecDate<x.DocDate then x.DocDate else x.RecDate end,
					Trans=x.Trans,SupplierID=x.SupplierID,SuppPayID=x.SuppPayID,
					PayTypeID=x.PayTypeID,PayMethID=x.PayMethID,DaysVal=x.DaysVal,
					DiscDue=x.DiscDue,DiscFin=x.DiscFin,GciaTypeID=x.GciaTypeID,
					DocDate=x.DocDate,DueDate=x.DueDate,FinDate=x.FinDate,Amount=x.Amount,
					AmountGrav=x.AmountGrav,AmountNGra=x.AmountNGra,AmountIva=x.AmountIva,
					AmountPIva=x.AmountPIva,AmountPIBr=x.AmountPIBr,AmountPMun=x.AmountPMun,
					AmountIInt=x.AmountIInt,AmountOTri=x.AmountOTri,AmountIFac=x.AmountIFac,
					IvaTasas=x.IvaTasas,StdID=x.StdID,Closed=x.Closed,
					DiscountG=x.DiscountG,DiscFinc=x.DiscFinc,
					AmountDiscf=x.AmountDiscf,DocIDDiscf=x.DocIDDiscf,
					PurchaseOrder=x.PurchaseOrder,Cai=x.Cai,CaiExp=x.CaiExp,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE(),
					StockID=isnull(x.StockID,0),
					AgentID=isnull(x.AgentID,0),TemplateID=isnull(x.TemplateID,0)
				From [pur].[Invoices] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,InvTypeID tinyint,FacTypeID int,FacItemID int,
						DocLet char(1),Doc char(2),DocPto int,DocNum int,CbteTipo int,Trans int,
						DocDate smalldatetime,DueDate smalldatetime,FinDate smalldatetime,
						RegDate smalldatetime,RecDate smalldatetime,
						PayTypeID tinyint,PayMethID tinyint,DaysVal int,
						DiscDue smallmoney,DiscFin smallmoney,GciaTypeID int,
						SupplierID int,SuppPayID int,Amount money,
						AmountGrav money,AmountNGra money,AmountIva money,IvaTasas int,
						AmountPIva money,AmountPIBr money,AmountPMun money,
						AmountIInt money,AmountOTri money,AmountIFac money,
						DiscountG smallmoney,DiscFinc smallmoney,
						AmountDiscf money,DocIDDiscf int,PurchaseOrder int,
						Cai char(14),CaiExp smalldatetime,Note varchar(250),
						StdID char(1),Closed bit,
						StockID int,AgentID int,TemplateID int)  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [acc].[uspUpdDocsEntry] 'FC',@DocID,@XmlPathEntry,@XmlEntity,@UserLog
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

Create Or Alter Procedure [pur].[uspGetDocsInvoicesDetail]
(
	@DocID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.IngID,a.DisID,a.ProductID,a.BatchID,a.UnitPrice,
			a.Disc1,a.Disc2,a.DecPrice,a.PriceUnit,a.Item,a.OrdID,a.DesTyp,a.DesID,
			a.Quantity,a.Note,ProductName=isnull(b.ProductName,''),
			Detail=isnull(b.detail,''),BarCode=isnull(b.BarCode,''),
			a.BatchID,Batch=isnull(c.Batch,''),c.VtoDate,
			b.CTempID,b.CTempName,b.CTempNote,
			b.Troquel,b.Certificate,
			b.HTypeID,b.CTypeID,b.Units,
			b.LaboratoryName,b.DrugName,
			DisDocPto=isnull(r.DocPto,0),DisDocNum=isnull(r.DocNum,0),
			DisDocDate=r.DocDate
			From [pur].[InvoicesDetail] a
			Left Outer Join [pro].[vProductsInf] b On a.ProductID=b.ProductID
			Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
			Left Outer Join [sal].[DispatchNotes] r On a.DisID=r.DocID
			Where a.DocID=@DocID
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
