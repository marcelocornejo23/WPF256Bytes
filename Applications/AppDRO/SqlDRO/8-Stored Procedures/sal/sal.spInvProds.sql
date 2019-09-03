IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetDocsInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetDocsInvClipper]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetDocsInvClipper]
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
		Declare @Source varchar(100),@Columns varchar(2000),@Sql varchar(8000)
		Declare @Filter varchar(200)=' and CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions]('''+@UserLog+'''))'
		Set @Source='[sal].[vDocInvoices]'
		Set @Columns='docid,doctyp,invtypeid,factypeid,doctypeid,doclet,doc,docpto,docnum,
			trans,docdate,expdate,findate,daysexp,daysfin,
			concepto,perserini,perserend,
			CustomerID,CustPayID,paytypeid,customername,
			cityname,provcode,amount,amountgrav,amountngra,amountiva,ivatasas,
			amountpiva,amountpibr,amountpmun,amountiint,amountotri,amountifac,
			discount1,discount2,discfinc,cbtetipo,cai,caiexp,note,noteheader,notefooter,copies,
			detourid,detour,complaintid,complaint,ticketid,ticket,stddocid,stddoc,
			stdid,stdcauseid,stdnote,stdwflowid,closed,upduser,upddate,creuser,credate,
			gln,cuit,ivaname,paytypename,address,postalcode,provincename,
			obsadicionales1,obsadicionales2,obsadicionales3,
			obsadicionales4,obsadicionales5,obsadicionales6,tmpnum'  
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

Create Procedure [sal].[uspGetDocsInvClipper] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(2000),@Sql varchar(8000)
		Set @Source='[sal].[vDocInvoices]'
		Set @Columns='docid,doctyp,invtypeid,factypeid,doctypeid,doclet,doc,docpto,docnum,
			trans,docdate,expdate,findate,daysexp,daysfin,
			concepto,perserini,perserend,
			CustomerID,CustPayID,paytypeid,customername,
			cityname,provcode,amount,amountgrav,amountngra,amountiva,ivatasas,
			amountpiva,amountpibr,amountpmun,amountiint,amountotri,amountifac,
			discount1,discount2,discfinc,cbtetipo,cai,caiexp,note,noteheader,notefooter,copies,
			detourid,detour,complaintid,complaint,ticketid,ticket,stddocid,stddoc,
			stdid,stdcauseid,stdnote,stdwflowid,closed,upduser,upddate,creuser,credate,
			gln,cuit,ivaname,paytypename,address,postalcode,provincename,
			obsadicionales1,obsadicionales2,obsadicionales3,
			obsadicionales4,obsadicionales5,obsadicionales6,tmpnum'  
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddDocsInvDesProds]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddDocsInvDesProds]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdDocsInvDesProds]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdDocsInvDesProds]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetDocsInvDesProds]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetDocsInvDesProds]
GO

Create Procedure [sal].[uspGetDocsInvDesProds]
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.DisID,a.Item,a.ProductID,a.ProdDesc,
			a.LaboratoryID,a.LaboratoryName,a.DrugID,a.DrugName,
			a.Batch,a.ExpDate,a.Obs,a.Note,a.AverageCost,a.DiscFinc,
			a.UnitPrice,a.Disc1,a.Disc2,a.DecPrice,a.Quantity,
			a.IvaTasaID,a.IvaTasa,IvaTasaName=isnull(b.Name,''),
			RemDate=c.DocDate,RemPto=c.DocPto,RemNum=c.DocNum
			From [sal].[InvDesProds] a
			Left Outer Join [acc].[IvaTasas] b On a.IvaTasaID=b.IvaTasaID
			Left Outer Join [sal].[DispatchNotes] c On a.DisID=c.DocID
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

Create Procedure [sal].[uspAddDocsInvDesProds]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@XmlPathDetail varchar(100),@UserLog varchar(20),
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
			Exec [sal].[uspAddDocsInvoices] @XmlPath,@XmlEntity,
				@XmlPathEntry,@XmlPathTaxes,@UserLog,@RetVal output
			Declare @DocID int=convert(int,substring(@RetVal,1,12))
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sal].[InvDesProds]
				(DocID,DisID,Item,ProductID,ProdDesc,LaboratoryID,
					LaboratoryName,DrugID,DrugName,Batch,ExpDate,
					Obs,Note,IvaTasaID,IvaTasa,UnitPrice,Disc1,Disc2,
					DecPrice,DiscFinc,Quantity,AverageCost)
				Select @DocID,x.DisID,x.Item,x.ProductID,x.ProdDesc,x.LaboratoryID,
					x.LaboratoryName,x.DrugID,x.DrugName,x.Batch,x.ExpDate,
					x.Obs,x.Note,x.IvaTasaID,x.IvaTasa,x.UnitPrice,x.Disc1,x.Disc2,
					x.DecPrice,x.DiscFinc,x.Quantity,x.AverageCost
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (DisID int,Item int,ProductID int,ProdDesc varchar(100),
						LaboratoryID int,LaboratoryName varchar(50),
						DrugID int,DrugName varchar(50),Batch varchar(20),
						ExpDate varchar(6),Obs char(1),Note varchar(5),
						IvaTasaID int,IvaTasa smallmoney,
						UnitPrice money,Disc1 money,Disc2 money,Quantity int,
						DecPrice int,DiscFinc bit,AverageCost money) x
			Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspUpdDocsInvDesProds]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@XmlPathDetail varchar(100),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max),@DocID int	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Exec [sal].[uspUpdDocsInvoices] @XmlPath,@XmlEntity,
				@XmlPathEntry,@XmlPathTaxes,@UserLog,@DocID output
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[InvDesProds] 
				Where DocID=@DocID
			Insert Into [sal].[InvDesProds]
				(DocID,DisID,Item,ProductID,ProdDesc,LaboratoryID,
					LaboratoryName,DrugID,DrugName,Batch,ExpDate,
					Obs,Note,IvaTasaID,IvaTasa,UnitPrice,Disc1,Disc2,
					DecPrice,DiscFinc,Quantity,AverageCost)
				Select @DocID,x.DisID,x.Item,x.ProductID,x.ProdDesc,x.LaboratoryID,
					x.LaboratoryName,x.DrugID,x.DrugName,x.Batch,x.ExpDate,
					x.Obs,x.Note,x.IvaTasaID,x.IvaTasa,x.UnitPrice,x.Disc1,x.Disc2,
					x.DecPrice,x.DiscFinc,x.Quantity,x.AverageCost
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (DisID int,Item int,ProductID int,ProdDesc varchar(100),
						LaboratoryID int,LaboratoryName varchar(50),
						DrugID int,DrugName varchar(50),Batch varchar(20),
						ExpDate varchar(6),Obs char(1),Note varchar(5),
						IvaTasaID int,IvaTasa smallmoney,
						UnitPrice money,Disc1 money,Disc2 money,Quantity int,
						DecPrice int,DiscFinc bit,AverageCost money) x
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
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


