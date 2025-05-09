IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspGetClientesValoresPend]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspGetClientesValoresPend] 
GO

Create Procedure [dbf].[uspGetClientesValoresPend] 
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustomerID,Amount=isnull(b.Amount,0)
			From [256DRO].[sal].[Customers] a
			Left Outer Join (Select b.CustomerID,Amount=sum(a.Amount)
				From[256DRO].[fin].[CheckTBook] a
				Left Outer Join [256DRO].[sal].[Payments] b On a.DocIDI=b.DocID
				Where a.DocIDO=0 and a.StdID<>'R'
					and b.DocID is not null
				Group By b.CustomerID) b On a.CustomerID=b.CustomerID
			Where isnull(b.Amount,0)>0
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
	OBJECT_ID(N'[dbf].[uspGetDocsInvClipper]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspGetDocsInvClipper]
GO

Create Procedure [dbf].[uspGetDocsInvClipper] 
	(
		@Condition varchar(1000),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(2000),@Sql varchar(8000)
		Set @Source='[256DRO].[sal].[vDocInvoices]'
		Set @Columns='docid,doctyp,invtypeid,factypeid,facitemid,doctypeid,doclet,doc,docpto,docnum,
			trans,docdate,duedate,daysdue,discdue,findate,daysfin,discfin,
			concepto,perserini,perserend,
			CustomerID,CustPayID,paytypeid,paymethid,daysval,customername,
			cityname,provcode,amount,amountgrav,amountngra,amountiva,ivatasas,
			amountpiva,amountpibr,amountpmun,amountiint,amountotri,amountifac,
			discountg,discfinc,spersonid,persale,perpaid,
			cbtetipo,fce,cai,caiexp,note,noteheader,notefooter,copies,
			detourid,detour,complaintid,complaint,ticketid,ticket,stddocid,stddoc,
			stdid,stdcauseid,stdnote,stdwflowid,closed,upduser,upddate,creuser,credate,
			gln,cuit,ivaname,paytypename,paymethname,address,postalcode,provincename,
			obsadicionales1,obsadicionales2,obsadicionales3,
			obsadicionales4,obsadicionales5,obsadicionales6,
			asocdocid,asocdoc,asocdoclet,asocdocpto,asocdocnum,asoccbtetipo,asoccbtefch,tmpnum'  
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
	OBJECT_ID(N'[dbf].[uspUpdInvoicesPago]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdInvoicesPago]
GO

Create Procedure [dbf].[uspUpdInvoicesPago]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
	@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [256DRO].[sal].[AccRel]
				Set RetVal=1
				From [256DRO].[sal].[AccRel] y,
				(Select DocID,DocIDD,DocIDC
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Recibo int,DocID int,DocIDD int,DocIDC int)
					Where Recibo<99000000) z
				Where y.DocID=z.DocID 
					and y.DocIDD=z.DocIDD
					and y.DocIDC=z.DocIDC
			Update [256DRO].[clp].[AccRel]
				Set RetVal=1
				From [256DRO].[clp].[AccRel] y,
				(Select DocID,DocIDD,DocIDC
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Recibo int,DocID int,DocIDD int,DocIDC int)
					Where Recibo>=99000000) z
				Where y.DocID=z.DocID 
					and y.DocIDD=z.DocIDD
					and y.DocIDC=z.DocIDC
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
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
	OBJECT_ID(N'[dbf].[uspGetInvoicesPago]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspGetInvoicesPago]
GO

Create Procedure [dbf].[uspGetInvoicesPago]
	(
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.DocIDD,a.DocIDC,a.DocD,a.DocC,a.Amount,
			b.CustomerID,CustomerName=isnull(c.Name,''),
			CustDocDID=isnull(d.CustomerID,0),
			CustDocCID=case when substring(a.DocC,1,2)='RE' 
				then b.CustomerID else isnull(e.CustomerID,0) end,
			PayNum=isnull(b.DocNum,0),PayDate=b.DocDate
		From [256DRO].[sal].[AccRel] a
		Left Outer Join [256DRO].[sal].[Payments] b On a.DocID=b.DocID
		Left Outer Join [256DRO].[sal].[Customers] c On b.CustomerID=c.CustomerID
		Left Outer Join [256DRO].[sal].[Invoices] d On a.DocIDD=d.DocID
		Left Outer Join [256DRO].[sal].[Invoices] e On a.DocIDC=e.DocID
		Where a.DocID>0 and a.RetVal=0 
			and b.CustomerID is not null
		Union
		Select a.DocID,a.DocIDD,a.DocIDC,a.DocD,a.DocC,a.Amount,
			b.CustomerID,CustomerName=isnull(c.Name,''),
			CustDocDID=isnull(d.CustomerID,0),
			CustDocCID=case when substring(a.DocC,1,2)='RE' 
				then b.CustomerID else isnull(e.CustomerID,0) end,
			PayNum=99000000+isnull(b.DocNum,0),PayDate=b.DocDate
		From [256DRO].[clp].[AccRel] a
		Left Outer Join [256DRO].[sal].[Payments] b On a.DocID=b.DocID
		Left Outer Join [256DRO].[sal].[Customers] c On b.CustomerID=c.CustomerID
		Left Outer Join [256DRO].[sal].[Invoices] d On a.DocIDD=d.DocID
		Left Outer Join [256DRO].[sal].[Invoices] e On a.DocIDC=e.DocID
		Where a.DocID>0 and a.RetVal=0 
			and b.CustomerID is not null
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



Create or Alter Procedure [dbf].[uspGetInvDesProd] 
(
	@UserLog varchar(20)
)
As
--EXEC [dbf].[uspGetInvDesProd] 'MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @DateIni char(8),@DateEnd char(8)
		Set @DateIni='20250307'
		Set @DateEnd='20250307'
		Select a.CustomerID,a.Doc,a.DocPto,a.DocNum,a.DocDate,
			DocRem=isnull(c.DocNum,0),
			b.ProductID,b.UnitPrice,b.Disc1,b.Disc2,b.AverageCost,
			b.Batch,b.ExpDate,b.Quantity,b.Note,b.Units
			From [256DRO].[sal].[Invoices] a
			Left Outer Join [256DRO].[sal].[InvDesProds] b On a.DocID=b.DocID 
			Left Outer Join [256DRO].[sal].[DispatchNotes] c On b.DisID=c.DocID 
			Where a.DocDate>=@DateIni and a.DocDate<DATEADD(dd,1,@DateEnd)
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
