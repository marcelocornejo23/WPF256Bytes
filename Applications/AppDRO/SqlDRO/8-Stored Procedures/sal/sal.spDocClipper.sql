IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetInvoicesDupl]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetInvoicesDupl]
GO
Create Or Alter Procedure [sal].[uspGetInvoicesDupl]
	(
		@DateIni char(8),@DateEnd char(8),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select DocID,Doc,DocLet,DocPto,DocNum,TmpNum
		From [sal].[Invoices] Where Doc+Convert(char(8),TmpNum) In 
			(Select Doc+Convert(char(8),TmpNum) From [sal].[Invoices] 
				Where DocDate>=@DateIni and DocDate<dateadd(dd,1,@DateEnd)
					and TmpNum>0
				Group By Doc,TmpNum Having COUNT(DocID)>1)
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
	OBJECT_ID(N'[sal].[uspGetInvoicesPago]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetInvoicesPago]
GO
Create Or Alter Procedure [sal].[uspGetInvoicesPago]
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
		From [sal].[AccRel] a
		Left Outer Join [sal].[Payments] b On a.DocID=b.DocID
		Left Outer Join [sal].[Customers] c On b.CustomerID=c.CustomerID
		Left Outer Join [sal].[Invoices] d On a.DocIDD=d.DocID
		Left Outer Join [sal].[Invoices] e On a.DocIDC=e.DocID
		Where a.DocID>0 and a.RetVal=0 
			and b.CustomerID is not null
		Union
		Select a.DocID,a.DocIDD,a.DocIDC,a.DocD,a.DocC,a.Amount,
			b.CustomerID,CustomerName=isnull(c.Name,''),
			CustDocDID=isnull(d.CustomerID,0),
			CustDocCID=case when substring(a.DocC,1,2)='RE' 
				then b.CustomerID else isnull(e.CustomerID,0) end,
			PayNum=99000000+isnull(b.DocNum,0),PayDate=b.DocDate
		From [clp].[AccRel] a
		Left Outer Join [sal].[Payments] b On a.DocID=b.DocID
		Left Outer Join [sal].[Customers] c On b.CustomerID=c.CustomerID
		Left Outer Join [sal].[Invoices] d On a.DocIDD=d.DocID
		Left Outer Join [sal].[Invoices] e On a.DocIDC=e.DocID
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


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdInvoicesPago]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdInvoicesPago]
GO
Create Or Alter Procedure [sal].[uspUpdInvoicesPago]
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
			Update [sal].[AccRel]
				Set RetVal=1
				From [sal].[AccRel] y,
				(Select DocID,DocIDD,DocIDC
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Recibo int,DocID int,DocIDD int,DocIDC int)
					Where Recibo<99000000) z
				Where y.DocID=z.DocID 
					and y.DocIDD=z.DocIDD
					and y.DocIDC=z.DocIDC
			Update [clp].[AccRel]
				Set RetVal=1
				From [clp].[AccRel] y,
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

