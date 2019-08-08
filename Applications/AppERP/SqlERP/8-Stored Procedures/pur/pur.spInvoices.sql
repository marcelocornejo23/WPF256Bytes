IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddDocsInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelDocsInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActDocsInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsInvoices]
GO

Create Procedure [pur].[uspGetInvoices]
As
Begin
	Select docid,doclet,doc,docpto,docnum,docdate,
		SupplierID,Suppliername,provinceid,cityname,
		amount,stdid,detour,complaint,ticket
		From [pur].[vDocInvoices] a
End	
GO

Create Procedure [pur].[uspAddDocsInvoices]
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
				@EntityID=SupplierID
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocLet char(1),Doc char(2),DocPto int,DocNum int,SupplierID int)
			Exec [gen].[uspAddDocuments] @DocLet,@Doc,@DocPto,@DocNum,@EntityID,@DocID output
			Insert Into [pur].[Invoices]
				(DocID,InvTypeID,FacTypeID,DocLet,Doc,DocPto,DocNum,Trans,
					SupplierID,SuppPayID,PayTypeID,DocDate,ExpDate,FinDate,RegDate,RecDate,
					Amount,AmountGrav,AmountNGra,AmountIva,IvaTasas,
					AmountPIva,AmountPIBr,AmountPMun,AmountIInt,AmountOtri,AmountIFac,
					Discount1,Discount2,DiscFinc,AmountDiscf,DocIDDiscf,
					PurchaseOrder,Cai,CaiExp,Note,CreUser)
				Select @DocID,InvTypeID,FacTypeID,DocLet,Doc,DocPto,DocNum,Trans,
					SupplierID,SuppPayID,PayTypeID,DocDate,ExpDate,FinDate,
					RegDate=case when RegDate is null or RegDate<DocDate then DocDate else RegDate end,
					RecDate=case when RecDate is null or RecDate<DocDate then DocDate else RecDate end,
					Amount,AmountGrav,AmountNGra,AmountIva,IvaTasas,
					AmountPIva,AmountPIBr,AmountPMun,AmountIInt,AmountOtri,AmountIFac,
					Discount1,Discount2,DiscFinc,AmountDiscf,DocIDDiscf,
					PurchaseOrder,Cai,CaiExp,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,InvTypeID tinyint,FacTypeID int,
						DocLet char(1),Doc char(2),DocPto int,DocNum int,Trans int,
						DocDate smalldatetime,ExpDate smalldatetime,
						RegDate smalldatetime,RecDate smalldatetime,FinDate smalldatetime,
						SupplierID int,SuppPayID int,PayTypeID tinyint,Amount money,
						AmountGrav money,AmountNGra money,AmountIva money,IvaTasas int,
						AmountPIva money,AmountPIBr money,AmountPMun money,
						AmountIInt money,AmountOTri money,AmountIFac money,
						Discount1 smallmoney,Discount2 smallmoney,DiscFinc smallmoney,
						AmountDiscf money,DocIDDiscf int,PurchaseOrder int,
						Cai char(14),CaiExp smalldatetime,Note varchar(250))				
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

Create Procedure [pur].[uspUpdDocsInvoices]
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
				Set InvTypeID=x.InvTypeID,FacTypeID=x.FacTypeID,
					DocLet=x.DocLet,Doc=x.Doc,DocPto=x.DocPto,DocNum=x.DocNum,
					RegDate=case when x.RegDate is null or x.RegDate<x.DocDate then x.DocDate else x.RegDate end,
					RecDate=case when x.RecDate is null or x.RecDate<x.DocDate then x.DocDate else x.RecDate end,
					Trans=x.Trans,SupplierID=x.SupplierID,
					SuppPayID=x.SuppPayID,PayTypeID=x.PayTypeID,
					DocDate=x.DocDate,ExpDate=x.ExpDate,FinDate=x.FinDate,Amount=x.Amount,
					AmountGrav=x.AmountGrav,AmountNGra=x.AmountNGra,AmountIva=x.AmountIva,
					AmountPIva=x.AmountPIva,AmountPIBr=x.AmountPIBr,AmountPMun=x.AmountPMun,
					AmountIInt=x.AmountIInt,AmountOTri=x.AmountOTri,AmountIFac=x.AmountIFac,
					IvaTasas=x.IvaTasas,StdID=x.StdID,Closed=x.Closed,
					Discount1=x.Discount1,Discount2=x.Discount2,DiscFinc=x.DiscFinc,
					AmountDiscf=x.AmountDiscf,DocIDDiscf=x.DocIDDiscf,
					PurchaseOrder=x.PurchaseOrder,Cai=x.Cai,CaiExp=x.CaiExp,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[Invoices] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,InvTypeID tinyint,FacTypeID int,
						DocLet char(1),Doc char(2),DocPto int,DocNum int,Trans int,
						DocDate smalldatetime,ExpDate smalldatetime,
						RegDate smalldatetime,RecDate smalldatetime,FinDate smalldatetime,
						SupplierID int,SuppPayID int,PayTypeID tinyint,Amount money,
						AmountGrav money,AmountNGra money,AmountIva money,IvaTasas int,
						AmountPIva money,AmountPIBr money,AmountPMun money,
						AmountIInt money,AmountOTri money,AmountIFac money,
						Discount1 smallmoney,Discount2 smallmoney,DiscFinc smallmoney,
						AmountDiscf money,DocIDDiscf int,PurchaseOrder int,
						Cai char(14),CaiExp smalldatetime,Note varchar(250),
						StdID char(1),Closed bit)  x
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

Create Procedure [pur].[uspDelDocsInvoices] 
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
		Delete From [pur].[Invoices]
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

Create Procedure [pur].[uspGetDocsInvoices] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(1100),@Sql varchar(1200)
		Set @Source='[pur].[vDocInvoices]'
		Set @Columns='docid,doctyp,invtypeid,factypeid,doclet,doc,docpto,docnum,
			trans,docdate,expdate,regdate,recdate,findate,daysexp,daysfin,
			SupplierID,SuppPayID,paytypeid,Suppliername,
			cityname,provinceid,amount,amountgrav,amountngra,amountiva,ivatasas,
			amountpiva,amountpibr,amountpmun,amountiint,amountotri,amountifac,
			discount1,discount2,discfinc,amountdiscf,dociddiscf,docdiscf,
			purchaseorder,cai,caiexp,note,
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

Create Procedure [pur].[uspActDocsInvoices] 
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
		Update [pur].[Invoices] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[Invoices]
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
	OBJECT_ID(N'[pur].[uspRepInvoicesDet]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepInvoicesDet]
GO

Create Procedure [pur].[uspRepInvoicesDet]
(
	@SupplierID int,
	@InvTypeID tinyint,@PayTypeID tinyint,
	@SuppGroupID tinyint,@SuppTypeID tinyint,
	@ProvinceID char(2),@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocDate,a.DocLet,a.Doc,a.DocPto,a.DocNum,a.StdID,
			Amount=case when a.Doc='FC' or a.Doc='ND' then a.Amount else a.Amount*-1 end,
			a.SupplierID,SupplierName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvinceID=isnull(c.ProvinceID,''),
			ProvinceName=isnull(c.ProvinceName,''),
			InvTypeName=isnull(d.Name,''),SuppTypeName=isnull(e.Name,'')
			From [pur].[Invoices] a
			Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [pur].[InvTypes] d On a.InvTypeID=d.InvTypeID
			Left Outer Join [pur].[SupplierTypes] e On b.SuppTypeID=e.SuppTypeID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@InvTypeID=0 or @InvTypeID=a.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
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
	OBJECT_ID(N'[pur].[uspRepInvoicesSum]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepInvoicesSum]
GO

Create Procedure [pur].[uspRepInvoicesSum]
(
	@SupplierID int,
	@InvTypeID tinyint,@PayTypeID tinyint,
	@SuppGroupID tinyint,@SuppTypeID tinyint,
	@ProvinceID char(2),@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.SupplierID,SupplierName=isnull(b.Name,''),
			a.InvTypeID,InvTypeName=isnull(c.Name,''),
			b.SuppTypeID,SuppTypeName=isnull(d.Name,''),
			CityName=isnull(e.Name,''),	ProvinceID=isnull(e.ProvinceID,''),
			ProvinceName=isnull(e.ProvinceName,''),
			Amount=sum(case when a.Doc='FC' or a.Doc='ND' then a.Amount else a.Amount*-1 end)
			From [pur].[Invoices] a
			Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
			Left Outer Join [pur].[InvTypes] c On a.InvTypeID=c.InvTypeID
			Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
			Left Outer Join [gen].[vCities] e On b.CityID=e.CityID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@InvTypeID=0 or @InvTypeID=a.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID='' or @ProvinceID=e.ProvinceID)
				and (rtrim(@Doc)='' or a.Doc=@Doc)
			Group By a.SupplierID,b.Name,a.InvTypeID,c.Name,
				b.SuppTypeID,d.Name,e.Name,e.ProvinceID,e.ProvinceName
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspRepInvoicesMen]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepInvoicesMen]
GO

Create Procedure [pur].[uspRepInvoicesMen]
(
	@SupplierID int,
	@InvTypeID tinyint,@PayTypeID tinyint,
	@SuppGroupID tinyint,@SuppTypeID tinyint,
	@ProvinceID char(2),@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select SupplierID,SupplierName,
			CityName,ProvinceID,ProvinceName,
			InvTypeID,InvTypeName,SuppTypeID,SuppTypeName,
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
			Select a.SupplierID,SupplierName=isnull(b.Name,''),
				a.InvTypeID,InvTypeName=isnull(c.Name,''),
				b.SuppTypeID,SuppTypeName=isnull(d.Name,''),
				CityName=isnull(e.Name,''),	ProvinceID=isnull(e.ProvinceID,''),
				ProvinceName=isnull(e.ProvinceName,''),
				MesNum=DATEPART(MONTH,a.DocDate),
				Amount=sum(case when a.Doc='FC' or a.Doc='ND' then a.Amount else a.Amount*-1 end)
				From [pur].[Invoices] a
				Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
				Left Outer Join [pur].[InvTypes] c On a.InvTypeID=c.InvTypeID
				Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
				Left Outer Join [gen].[vCities] e On b.CityID=e.CityID
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				    and (@SupplierID=0 or @SupplierID=a.SupplierID)
					and (@InvTypeID=0 or @InvTypeID=a.InvTypeID)
					and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
					and (@ProvinceID='' or @ProvinceID=e.ProvinceID)
					and (rtrim(@Doc)='' or a.Doc=@Doc)
				Group By a.SupplierID,b.Name,a.InvTypeID,c.Name,
					b.SuppTypeID,d.Name,e.Name,e.ProvinceID,e.ProvinceName,a.DocDate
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
