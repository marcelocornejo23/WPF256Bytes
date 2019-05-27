IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbf].[fiproCtpBos]'))
	Drop Trigger [dbf].[fiproCtpBos]
GO

Create Trigger [dbf].[fiproCtpBos] On [dbf].[proCtpBOS] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [256DRO].[gen].[Documents]
			(Doc,YDocDate,EntityID)
			Select a.Com+case when c.iva=0 then 'B' else 'C' end+
				Right('0000'+Convert(varchar(4),a.Suc),4)+
				Right('00000000'+Convert(varchar(8),a.Nro),8),
				substring(CONVERT(char(4),datepart(yyyy,a.Fec)),3,2),a.cod
				From Inserted a
				Left Outer Join [256DRO].[pur].[Invoices] b On a.Com=b.Doc
					and a.Suc=b.DocPto and a.Nro=b.DocNum
				Left Outer Join [dbf].[proProBOS] c On a.cod=c.cod
				Where ((a.imp>a.pag+a.pan and a.fec<'20180101') or a.fec>='20180101') 
					and a.com<>'OP'
					and b.DocID Is Null
		Insert Into [256DRO].[pur].[Invoices]
			(DocID,InvTypeID,FacTypeID,DocLet,Doc,DocPto,DocNum,Trans,
				SupplierID,SuppPayID,PayTypeID,DocDate,ExpDate,FinDate,RegDate,
				Amount,AmountGrav,AmountNGra,AmountIva,IvaTasas,
				AmountPIva,AmountPIBr,AmountPMun,AmountIInt,AmountOtri,AmountIFac,
				Discount1,Discount2,DiscFinc,Cai,CaiExp,Note,CreUser)
			Select d.DocID,InvTypeID=99,FacTypeID=99,
				DocLet=case when c.iva=0 then 'B' else 'C' end,
				Doc=a.com,DocPto=a.suc,DocNum=a.nro,Trans=0,
				SupplierID=a.cod,SuppPayID=a.cod,PayTypeID=1,
				DocDate=a.fec,ExpDate=a.fve,FinDate=a.fve,RegDate=a.fer,
				Amount=a.imp,AmountGra=0,AmountNGra=0,AmountIva=0,IvaTasas=0,
				AmountPIva=0,AmountPIBr=a.pib,AmountPMun=0,AmountIInt=0,
				AmountOtri=0,AmountIFac=0,
				Discount1=0,Discount2=0,DiscFinc=0,Cai='',CaiExp=null,
				Note='',CreUser='CLIPPER'
				From Inserted a
				Left Outer Join [256DRO].[pur].[Invoices] b On a.Com=b.Doc
					and a.Suc=b.DocPto and a.Nro=b.DocNum
				Left Outer Join [dbf].[proProBOS] c On a.cod=c.cod
				Left Outer Join [256DRO].[gen].[Documents] d On d.Doc=
					a.Com+case when c.iva=0 then 'B' else 'C' end+
					Right('0000'+Convert(varchar(4),a.Suc),4)+
					Right('00000000'+Convert(varchar(8),a.Nro),8)
					and substring(CONVERT(char(4),datepart(yyyy,a.Fec)),3,2)=d.YDocDate
					and a.cod=d.EntityID
				Where ((a.imp>a.pag+a.pan and a.fec<'20180101') or a.fec>='20180101') 
					and a.com<>'OP'
					and b.DocID Is Null and d.DocID Is Not Null

		Update [256DRO].[pur].[Accounts]
			Set AmountPan=z.AmountPan
			From [256DRO].[pur].[Accounts] y,
			(Select b.DocID,AmountPan=isnull(a.Pag,0)+isnull(a.Pan,0)
				From Inserted a
				Left Outer Join [256DRO].[pur].[Invoices] b On a.Com=b.Doc
					and a.Suc=b.DocPto and a.Nro=b.DocNum
					and a.fec=b.DocDate and a.cod=b.SupplierID
				Where a.com<>'OP' and b.DocID Is Not Null) z
			Where y.DocID=z.DocID

		Set Identity_Insert [256DRO].[pur].[Suppliers] On
		Insert Into [256DRO].[pur].[Suppliers]
			(SupplierID,Name,TaxName,Active,Enabled,AdmDoc,SuppTypeID,PayTypeID,
				Cuit,IvaID,GciaTypeID,IngBTypeID,IngBInsc,AccDeuID,AccAcrID,
				CityID,PostalCode,Email,CreUser,CreDate)
			Select a.CustomerID,c.Nom,c.Nom,Active=1,Enabled=1,AmdDoc=0,
				SuppTypeID=0,PayTypeID=0,Cuit='',IvaID=0,GciaTypeID=0,
				IngBTypeID=0,IngBInsc='',AccDeuID='',AccAcrID='',
				CityID=0,PostalCode='',Email='','CLIPPER',getdate()
				From [256DRO].[sal].[Invoices] a
				Left Outer Join [256DRO].[sal].[Customers] b On a.CustomerID=b.CustomerID
				Left Outer Join [dbf].[cliCliBos] c On a.CustomerID=c.Cod
				Where b.CustomerID Is Null and c.Nom Is Not Null
				Group By a.CustomerID,c.Nom
		Set Identity_Insert [256DRO].[pur].[Suppliers] Off
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
