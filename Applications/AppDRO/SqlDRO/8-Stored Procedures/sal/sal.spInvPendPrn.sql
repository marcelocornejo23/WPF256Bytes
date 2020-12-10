Create Or Alter Procedure [sal].[uspRepPPrnInvHeaders]
(
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocID,a.DocTypeID,a.Concepto,
			a.DocLet,a.Doc,a.DocPto,a.DocNum,a.CbteTipo,a.StdID,
			a.DocDate,a.DueDate,a.PerSerIni,a.PerSerEnd,a.CustomerID,
			CustomerName=ISNULL(b.Name,''),IvaName=ISNULL(e.Name,''),
			b.CUIT,Address=rtrim(RTRIM(b.AddressStreet)+' '+
				b.AddressNumber+' '+case when b.AddressFloor>0 
				then Convert(char,b.AddressFloor) else '' end),
			CityName=ISNULL(c.Name,''),ProvinceName=ISNULL(d.Name,''),
			CodigoPostal=case when b.PostalCode<>'' then b.PostalCode
				else c.PostalCode end,a.DaysVal,
			PayTypeName=isnull(f.Name,''),PayMethName=isnull(g.Name,''),
			Gln=isnull((Select Top 1 n.Gln From [256DRO].[sal].[AgentsCust] m
				Left Outer Join [snt].[Agents] n On m.AgentID=n.AgentID
				Where m.CustomerID=a.CustomerID Order By m.OrdNum),''),
			NoteHeader=case 
			when substring(a.Note,1,4)='98  ' and len(rtrim(a.Note))>4 then 'ORDEN DE COMPRA '+substring(a.Note,5,len(a.Note)-4)
			when substring(a.Note,1,3)='98 ' and len(rtrim(a.Note))>3 then 'ORDEN DE COMPRA '+substring(a.Note,4,len(a.Note)-3)
			when substring(a.Note,1,2)='98' and len(rtrim(a.Note))>2 then 'ORDEN DE COMPRA '+substring(a.Note,3,len(a.Note)-2)
			when substring(a.Note,1,2)='00' and  len(rtrim(a.Note))=2 then ''
			when substring(a.Note,1,2)='00' and len(rtrim(a.Note))>2 then substring(a.Note,3,len(a.Note)-2)
			when substring(a.Note,1,2)='97' and len(rtrim(a.Note))>2 then substring(a.Note,3,len(a.Note)-2)
			else a.Note end,
			a.NoteFooter,a.Cai,a.CaiExp,a.DocTypeID,a.Amount,
			a.AmountIInt,a.AmountIva,a.AmountOTri,a.AmountPIBr,
			a.AmountPIva,a.AmountPMun,a.DiscFinc,a.DiscountG,
			z.ObsAdicionales1,z.ObsAdicionales2,z.ObsAdicionales3,
			z.ObsAdicionales4,z.ObsAdicionales5,z.ObsAdicionales6,
			a.TmpPto,a.TmpNum
			From [sal].[Invoices] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[Cities] c On b.CityID=c.CityID
			Left Outer Join [gen].[Provinces] d On c.ProvinceID=d.ProvinceID
			Left Outer Join [acc].[Iva] e On b.IvaID=e.IvaID
			Left Outer Join [acc].[PaymentTypes] f On a.PayTypeID=f.PayTypeID
			Left Outer Join [acc].[PaymentMethods] g On a.PayMethID=g.PayMethID
			Left Outer Join [dbo].[Parameters] z On z.ParameterID=1
			Where a.Printed=0
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [sal].[uspRepPPrnInvDesDetail]
(
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocID,a.Item,a.Description,a.IvaTasa,a.Quantity,
			Price=case when b.DocLet='B' then round(a.Price*a.IvaTasa/100,2)+a.Price else a.Price end
			From [sal].[InvDesDetail] a
			Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
			Where a.DocID In (Select a.DocID
				From [sal].[Invoices] a Where a.Printed=0)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [sal].[uspRepPPrnInvDesCheck]
(
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocID,a.Item,a.IvaTasa,a.BankName,a.City,a.Currency,a.CheckNum,a.CheckDate,a.Amount,
			AmountExp=case when b.DocLet='B' then round(a.AmountExp*a.IvaTasa/100,2)+a.AmountExp else a.AmountExp end
			From [sal].[vInvDesCheck] a
			Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
			Where a.DocID In (Select a.DocID
				From [sal].[Invoices] a Where a.Printed=0)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [sal].[uspRepPPrnInvTaxBook]
(
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocID,TaxName=case when b.Name='IVA DEBITO FISCAL' then 'IVA FACTURADO' else ISNULL(b.Name,'') end,
			a.AmountGrav,a.Tasa,a.AmountTax
			From [acc].[TaxBook] a
			Left Outer Join [acc].[Taxes] b On a.TaxID=b.TaxID
			Where a.DocID In (Select a.DocID
				From [sal].[Invoices] a Where a.Printed=0)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [sal].[uspRepPPrnInvDesProds]
(
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocID,a.DisID,a.Item,a.ProductID,a.ProdDesc,
			a.LaboratoryID,a.LaboratoryName,a.DrugID,a.DrugName,
			a.Batch,a.ExpDate,a.Obs,a.Note,a.AverageCost,a.DiscFinc,
			a.UnitPrice,a.Disc1,a.Disc2,a.DecPrice,a.Quantity,
			RemDate=z.DocDate,RemPto=z.DocPto,RemNum=z.DocNum
			From [sal].[InvDesProds] a
			Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
			Left Outer Join [sal].[DispatchNotes] z On a.DisID=z.DocID
			Where a.DocID In (Select a.DocID
				From [sal].[Invoices] a Where a.Printed=0)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [sal].[uspUpdPPrnInvoices]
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
			Update [sal].[Invoices]
				Set Printed=1
				From [sal].[Invoices]
				Where DocID In (Select DocID From OpenXml (@iDoc,@XmlPath,2) With (DocID int))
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

