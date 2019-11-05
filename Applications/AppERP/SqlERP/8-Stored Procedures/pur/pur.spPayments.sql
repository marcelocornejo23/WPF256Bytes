IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspRepPaymentsDet]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepPaymentsDet]
GO

Create Procedure [pur].[uspRepPaymentsDet]
(
	@SupplierID int,
	@InvTypeID int,@GroupID int,
	@SuppTypeID int,@ProvinceID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocDate,a.DocLet,a.DocTyp,a.DocPto,a.DocNum,a.StdID,
			Amount=a.Amount,a.SupplierID,SupplierName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),	ProvCode=isnull(c.ProvCode,''),
			ProvinceName=isnull(c.ProvinceName,''),
			SuppTypeName=isnull(d.Name,''),InvTypeName=isnull(e.Name,'')
			From [pur].[Payments] a
			Left Outer Join [pur].[vSuppliersBase] b On a.SupplierID=b.SupplierID
			Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
			Left Outer Join [pur].[SupplierTypes] d On b.SuppTypeID=d.SuppTypeID
			Left Outer Join [pur].[InvTypes] e On b.InvTypeID=e.InvTypeID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@SupplierID=0 or @SupplierID=a.SupplierID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID=0 or @ProvinceID=c.ProvinceID)
				and (@InvTypeID=0 or @InvTypeID=b.InvTypeID)
				and (@GroupID=0 or a.SupplierID In (Select SupplierID From [pur].[ufnGetSupplierGroups](@GroupID)))
				and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsPayments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsPayments]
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
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(3000)
		Declare @Filter varchar(200)=' and SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions]('''+@UserLog+'''))'
		Set @Source='[pur].[vDocPayments]'
		Set @Columns='docid,doclet,doctyp,docpto,docnum,docdate,
			SupplierID,SuppPayID,Suppliername,SuppPayName,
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
GO

Create Procedure [pur].[uspAddDocsPayments]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathChecP varchar(100),@XmlPathTranp varchar(100),
		@XmlPathChecT varchar(100),@XmlPathTaxes varchar(100),
		@XmlPathCashs varchar(100),
		@XmlPathAccRel varchar(100),@XmlPathEntry varchar(100),
		@XmlPathRetGanancias varchar(100),@XmlPathRetIngBrutos varchar(100),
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
					DocDate date,SupplierID int)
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
			Insert Into [pur].[Payments]
				(DocID,DocPto,DocNum,SupplierID,SuppPayID,DocDate,
					Amount,AmountVar,Note,NoteHeader,NoteFooter,CreUser)
				Select @DocID,DocPto,@DocNum,SupplierID,SuppPayID,DocDate,
					Amount,AmountVar,Note,NoteHeader,NoteFooter,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,DocPto int,DocNum int,DocDate smalldatetime,
						SupplierID int,SuppPayID int,Amount money,AmountVar money,
					    Note varchar(250),NoteHeader varchar(250),NoteFooter varchar(250))				
			Set @RetVal=Convert(char(12),@DocID)+Convert(char(8),@DocNum)
			Exec sp_xml_removedocument @iDoc
			Exec [fin].[uspUpdDocsCheckPBook] @DocID,@XmlPathChecP,@XmlEntity,@UserLog
			Exec [fin].[uspUpdDocsTransPBook] @DocID,@XmlPathTranP,@XmlEntity,@UserLog
			Exec [fin].[uspUpdDocsCheckTBook] @DocID,@XmlPathChecT,@XmlEntity,@UserLog
			Exec [fin].[uspUpdDocsCashBook] @DocID,@DocDate,@XmlPathCashs,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsTaxes] @DocID,@XmlPathTaxes,@XmlEntity,@UserLog
			Exec [pur].[uspUpdDocsAccRel] @DocAccount,@DocID,@XmlPathAccRel,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsEntry] @Doc,@DocID,@XmlPathEntry,@XmlEntity,@UserLog
			Exec [acc].[uspUpdRetPasGanancias] @DocID,@XmlPathRetGanancias,@XmlEntity,@UserLog
			Exec [acc].[uspUpdRetPasIngBrutos] @DocID,@XmlPathRetIngBrutos,@XmlEntity,@UserLog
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
		@XmlPathRetGanancias varchar(100),@XmlPathRetIngBrutos varchar(100),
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
				@DocDate=DocDate,@EntityID=SupplierID,@DocID=DocID
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int,DocLet char(1),DocTyp char(2),DocPto int,DocNum int,
					DocDate date,SupplierID int)
			Set @DocAccount=@Doc+@DocLet+
				Right('00000'+Convert(varchar(5),@DocPto),5)+
				Right('00000000'+Convert(varchar(8),@DocNum),8)
			Update [pur].[Payments]
				Set DocPto=x.DocPto,DocNum=x.DocNum,DocDate=x.DocDate,
					SupplierID=x.SupplierID,SuppPayID=x.SuppPayID,
					Amount=x.Amount,AmountVar=x.AmountVar,
					StdID=x.StdID,Closed=x.Closed,Note=x.Note,
					NoteHeader=x.NoteHeader,NoteFooter=x.NoteFooter,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[Payments] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,DocPto int,DocNum int,DocDate smalldatetime,
						SupplierID int,SuppPayID int,Amount money,AmountVar money,
						Note varchar(250),NoteHeader varchar(250),NoteFooter varchar(250),
						StdID char(1),Closed bit)  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [fin].[uspUpdDocsCheckPBook] @DocID,@XmlPathChecP,@XmlEntity,@UserLog
			Exec [fin].[uspUpdDocsTransPBook] @DocID,@XmlPathTranP,@XmlEntity,@UserLog
			Exec [fin].[uspUpdDocsCheckTBook] @DocID,@XmlPathChecT,@XmlEntity,@UserLog
			Exec [fin].[uspUpdDocsCashBook] @DocID,@DocDate,@XmlPathCashs,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsTaxes] @DocID,@XmlPathTaxes,@XmlEntity,@UserLog
			Exec [pur].[uspUpdDocsAccRel] @DocAccount,@DocID,@XmlPathAccRel,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsEntry] @DocTyp,@DocID,@XmlPathEntry,@XmlEntity,@UserLog
			Exec [acc].[uspUpdRetPasGanancias] @DocID,@XmlPathRetGanancias,@XmlEntity,@UserLog
			Exec [acc].[uspUpdRetPasIngBrutos] @DocID,@XmlPathRetIngBrutos,@XmlEntity,@UserLog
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

Create Procedure [pur].[uspActDocsPayments] 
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
		Update [pur].[Payments] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				AmountVar=0,UpdUser=@UserLog,UpdDate=getdate() 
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


