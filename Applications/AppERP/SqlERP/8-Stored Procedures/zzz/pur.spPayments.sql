IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetAccountsPen]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetAccountsPen]
GO

Create Procedure [pur].[uspGetAccountsPen]
(
	@SupplierID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Doc,a.DocDate,a.Doc,a.ExpDate,
			EntityID=b.SupplierID,EntityName=isnull(c.Name,''),
			AmountDoc=a.AmountDoc,AmountPay=a.AmountPay,AmountPan=a.AmountPan
		From [pur].[Accounts] a
		Left Outer Join [pur].[Invoices] b On a.DocID=b.DocID
		Left Outer Join [pur].[Suppliers] c On b.SupplierID=c.SupplierID
		Where a.SupplierID=@SupplierID
			and substring(a.Doc,1,2) In ('FC','ND')
			and a.AmountDoc<>a.AmountPay+a.AmountPan
			and a.DocDate>@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		Union
		Select a.DocID,a.Doc,a.DocDate,a.Doc,a.ExpDate,
			EntityID=b.SupplierID,EntityName=isnull(c.Name,''),
			AmountDoc=a.AmountDoc*-1,AmountPay=a.AmountPay*-1,AmountPan=a.AmountPan*-1
		From [pur].[Accounts] a
		Left Outer Join [pur].[Invoices] b On a.Doc='NC' and a.DocID=b.DocID
		Left Outer Join [pur].[Suppliers] c On b.SupplierID=c.SupplierID
		Where a.SupplierID=@SupplierID
			and substring(a.Doc,1,2)='NC'
			and a.AmountDoc<>a.AmountPay+a.AmountPan
		Union
		Select a.DocID,a.Doc,a.DocDate,a.Doc,a.ExpDate,
			EntityID=b.SupplierID,EntityName=isnull(c.Name,''),
			AmountDoc=a.AmountDoc*-1,AmountPay=a.AmountPay*-1,AmountPan=a.AmountPan*-1
		From [pur].[Accounts] a
		Left Outer Join [pur].[Payments] b On a.DocID=b.DocID
		Left Outer Join [pur].[Suppliers] c On b.SupplierID=c.SupplierID
		Where a.SupplierID=@SupplierID
			and substring(a.Doc,1,2)='OP'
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
	OBJECT_ID(N'[pur].[uspGetPayments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetPayments]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddDocsPayments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddDocsPayments]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsPayments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsPayments]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelDocsPayments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelDocsPayments]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActDocsPayments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActDocsPayments]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsPayments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsPayments]
GO

Create Procedure [pur].[uspGetPayments]
As
Begin
	Select docid,doclet,doctyp,docpto,docnum,docdate,
		SupplierID,Suppliername,provinceid,cityname,
		amount,stdid,detour,complaint,ticket
		From [pur].[vDocPayments] a
End	
GO

Create Procedure [pur].[uspAddDocsPayments]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathChecP varchar(100),@XmlPathTranp varchar(100),
		@XmlPathChecT varchar(100),@XmlPathTaxes varchar(100),
		@XmlPathCashs varchar(100),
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
				@DocDate=DocDate,@EntityID=SupplierID
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocLet char(1),DocTyp char(2),DocPto int,DocNum int,
					DocDate date,SupplierID int)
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
			Insert Into [pur].[Payments]
				(DocID,DocPto,DocNum,SupplierID,SuppPayID,DocDate,
					Amount,AmountVar,Note,CreUser)
				Select @DocID,DocPto,DocNum,SupplierID,SuppPayID,DocDate,
					Amount,AmountVar,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,DocPto int,DocNum int,DocDate smalldatetime,
						SupplierID int,SuppPayID int,Amount money,AmountVar money,
					    Note varchar(250))				
			Set @RetVal=Convert(char(12),@DocID)+Convert(char(8),@DocNum)
			Exec sp_xml_removedocument @iDoc
			Exec [fin].[uspUpdDocsCheckPBook] @DocAccount,@DocID,@XmlPathChecP,@XmlEntity,@UserLog
			Exec [fin].[uspUpdDocsTransPBook] @DocAccount,@DocID,@DocDate,@XmlPathTranP,@XmlEntity,@UserLog
			Exec [fin].[uspUpdDocsCheckTBook] @DocAccount,@DocID,@XmlPathChecT,@XmlEntity,@UserLog
			Exec [fin].[uspUpdDocsCashBook] @DocAccount,@DocID,@DocDate,@XmlPathCashs,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsTaxes] @DocID,@XmlPathTaxes,@XmlEntity,@UserLog
			Exec [pur].[uspUpdDocsAccRel] @DocAccount,@DocID,@XmlPathAccRel,@XmlEntity,@UserLog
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

Create Procedure [pur].[uspUpdDocsPayments]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathChecP varchar(100),@XmlPathTranp varchar(100),
		@XmlPathChecT varchar(100),@XmlPathTaxes varchar(100),
		@XmlPathCashs varchar(100),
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
				@DocDate=DocDate,@EntityID=SupplierID,@DocID=DocID
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int,DocLet char(1),DocTyp char(2),DocPto int,DocNum int,
					DocDate date,SupplierID int)
			Set @DocAccount=@Doc+@DocLet+
				Right('0000'+Convert(varchar(4),@DocPto),4)+
				Right('00000000'+Convert(varchar(8),@DocNum),8)
			Update [pur].[Payments]
				Set DocPto=x.DocPto,DocNum=x.DocNum,DocDate=x.DocDate,
					SupplierID=x.SupplierID,SuppPayID=x.SuppPayID,
					Amount=x.Amount,AmountVar=x.AmountVar,
					StdID=x.StdID,Closed=x.Closed,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[Payments] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,DocPto int,DocNum int,DocDate smalldatetime,
						SupplierID int,SuppPayID int,Amount money,AmountVar money,
						Note varchar(250),StdID char(1),Closed bit)  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [fin].[uspUpdDocsCheckPBook] @DocAccount,@DocID,@XmlPathChecP,@XmlEntity,@UserLog
			Exec [fin].[uspUpdDocsTransPBook] @DocAccount,@DocID,@DocDate,@XmlPathTranP,@XmlEntity,@UserLog
			Exec [fin].[uspUpdDocsCheckTBook] @DocAccount,@DocID,@XmlPathChecT,@XmlEntity,@UserLog
			Exec [fin].[uspUpdDocsCashBook] @DocAccount,@DocID,@DocDate,@XmlPathCashs,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsTaxes] @DocID,@XmlPathTaxes,@XmlEntity,@UserLog
			Exec [pur].[uspUpdDocsAccRel] @DocAccount,@DocID,@XmlPathAccRel,@XmlEntity,@UserLog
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

Create Procedure [pur].[uspDelDocsPayments] 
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
		Delete From [pur].[Payments]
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

Create Procedure [pur].[uspGetDocsPayments] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pur].[vDocPayments]'
		Set @Columns='docid,doclet,doctyp,docpto,docnum,docdate,
			SupplierID,SuppPayID,paytypeid,Suppliername,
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

Create Procedure [pur].[uspActDocsPayments] 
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
		Update [pur].[Payments] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[Payments]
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
	OBJECT_ID(N'[pur].[uspRepPaymentsDet]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepPaymentsDet]
GO

Create Procedure [pur].[uspRepPaymentsDet]
(
	@SupplierID int,
	@SuppGroupID tinyint,@SuppTypeID tinyint,
	@ProvinceID char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocDate,a.DocLet,a.DocTyp,a.DocPto,a.DocNum,a.StdID,
			Amount=a.Amount,a.SupplierID,SupplierName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvinceID=isnull(c.ProvinceID,''),
			ProvinceName=isnull(c.ProvinceName,''),SuppTypeName=isnull(e.Name,'')
			From [pur].[Payments] a
			Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [pur].[SupplierTypes] e On b.SuppTypeID=e.SuppTypeID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID='' or @ProvinceID=c.ProvinceID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspRepPaymentsSum]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepPaymentsSum]
GO

Create Procedure [pur].[uspRepPaymentsSum]
(
	@SupplierID int,
	@SuppGroupID tinyint,@SuppTypeID tinyint,
	@ProvinceID char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.SupplierID,SupplierName=isnull(b.Name,''),
			b.SuppTypeID,SuppTypeName=isnull(d.Name,''),
			CityName=isnull(e.Name,''),	ProvinceID=isnull(e.ProvinceID,''),
			ProvinceName=isnull(e.ProvinceName,''),Amount=sum(a.Amount)
			From [pur].[Payments] a
			Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
			Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
			Left Outer Join [gen].[vCities] e On b.CityID=e.CityID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID='' or @ProvinceID=e.ProvinceID)
			Group By a.SupplierID,b.Name,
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
	OBJECT_ID(N'[pur].[uspRepPaymentsMen]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepPaymentsMen]
GO

Create Procedure [pur].[uspRepPaymentsMen]
(
	@SupplierID int,
	@SuppGroupID tinyint,@SuppTypeID tinyint,
	@ProvinceID char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select SupplierID,SupplierName,
			CityName,ProvinceID,ProvinceName,
			SuppTypeID,SuppTypeName,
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
				b.SuppTypeID,SuppTypeName=isnull(d.Name,''),
				CityName=isnull(e.Name,''),	ProvinceID=isnull(e.ProvinceID,''),
				ProvinceName=isnull(e.ProvinceName,''),
				MesNum=DATEPART(MONTH,a.DocDate),Amount=sum(a.Amount)
				From [pur].[Payments] a
				Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
				Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
				Left Outer Join [gen].[vCities] e On b.CityID=e.CityID
				Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				    and (@SupplierID=0 or @SupplierID=a.SupplierID)
					and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
					and (@ProvinceID='' or @ProvinceID=e.ProvinceID)
				Group By a.SupplierID,b.Name,b.SuppTypeID,d.Name,e.Name,e.ProvinceID,e.ProvinceName,a.DocDate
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
