IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbf].[ficliCtcBos]'))
	Drop Trigger [dbf].[ficliCtcBos]
GO

Create Trigger [dbf].[ficliCtcBos] On [dbf].[cliCtcBOS] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [256DRO].[gen].[Documents]
			(Doc,YDocDate,EntityID)
			Select a.Com+'C'+Right('0000'+Convert(varchar(4),a.Suc),4)+
				Right('00000000'+Convert(varchar(8),a.Nro),8),
				substring(CONVERT(char(4),datepart(yyyy,a.Fec)),3,2),0
				From Inserted a
				Left Outer Join [256DRO].[sal].[Invoices] b On a.Com=b.Doc
					and a.Suc=b.DocPto and a.Nro=b.DocNum
				Where a.imp>isnull(a.pag,0)+isnull(a.pan,0) and a.fec<'20180101' and a.com<>'RE'
					and b.DocID Is Null
		Insert Into [256DRO].[sal].[Invoices]
			(DocID,InvTypeID,FacTypeID,DocTypeID,DocLet,Doc,DocPto,DocNum,Trans,
				CustomerID,CustPayID,PayTypeID,Concepto,DocDate,ExpDate,FinDate,
				Amount,AmountGrav,AmountNGra,AmountIva,IvaTasas,
				AmountPIva,AmountPIBr,AmountPMun,AmountIInt,AmountOtri,AmountIFac,
				Discount1,Discount2,DiscFinc,Cai,CaiExp,Note,Printed,Copies,CreUser)
			Select c.DocID,InvTypeID=99,
				FacTypeID=case when a.mot='R' then 2 when a.mot='L' then 3 
					else 1 end,
				DocTypeID=case when a.mot='A' then 1 when a.mot='H' then 2
					when a.mot='F' then 3 else 99 end,
				DocLet='C',Doc=a.com,DocPto=a.suc,DocNum=a.nro,Trans=0,
				CustomerID=a.cod,CustPayID=a.cod,PayTypeID=1,Concepto=1,
				DocDate=a.fec,ExpDate=a.fve,
				FinDate=a.fve,Amount=a.imp,AmountGra=0,AmountNGra=0,
				AmountIva=0,IvaTasas=0,AmountPIva=0,AmountPIBr=a.pib,
				AmountPMun=0,AmountIInt=0,AmountOtri=0,AmountIFac=0,
				Discount1=0,Discount2=0,DiscFinc=a.pfi,Cai='',CaiExp=null,
				Note='',Printed=0,Copies=0,CreUser='CLIPPER'
				From Inserted a
				Left Outer Join [256DRO].[sal].[Invoices] b On a.Com=b.Doc
					and a.Suc=b.DocPto and a.Nro=b.DocNum
				Left Outer Join [256DRO].[gen].[Documents] c On c.Doc=
					a.Com+'C'+Right('0000'+Convert(varchar(4),a.Suc),4)+
					Right('00000000'+Convert(varchar(8),a.Nro),8)
				Where a.imp>isnull(a.pag,0)+isnull(a.pan,0) 
					and a.fec<'20180101' and a.com<>'RE'
					and b.DocID Is Null and c.DocID Is Not Null

		Update [256DRO].[sal].[Accounts]
			Set AmountPan=z.AmountPan,AmountPay=0
			From [256DRO].[sal].[Accounts] y,
			(Select b.DocID,AmountPan=isnull(a.Pag,0)+isnull(a.Pan,0)
				From Inserted a
				Left Outer Join [256DRO].[sal].[Invoices] b On a.Com=b.Doc
					and a.Suc=b.DocPto and a.Nro=b.DocNum
				Where a.com<>'RE' and b.DocID Is Not Null) z
			Where y.DocID=z.DocID

		Update [256DRO].[sal].[Customers]
			Set SPersonID=z.SPersonID
			From [256DRO].[sal].[Customers] y,
			(Select CustomerID=cod,SPersonID=isnull(ven,0)
				From Inserted) z
			Where y.CustomerID=z.CustomerID 
				and y.SPersonID=0
				and z.SPersonID>0

		Set Identity_Insert [256DRO].[sal].[Customers] On
		Insert Into [256DRO].[sal].[Customers]
			(CustomerID,Name,TaxName,Active,Enabled,AdmDoc,CustTypeID,PayTypeID,
				Cuit,IvaID,GciaTypeID,IngBTypeID,IngBInsc,AccDeuID,AccAcrID,
				CityID,PostalCode,Email,SPersonID,CreUser,CreDate)
			Select a.CustomerID,c.Nom,c.Nom,Active=1,Enabled=1,AmdDoc=0,
				CustTypeID=0,PayTypeID=0,Cuit='',IvaID=0,GciaTypeID=0,
				IngBTypeID=0,IngBInsc='',AccDeuID='',AccAcrID='',
				CityID=0,PostalCode='',Email='',SPersonID=isnull(c.ven,0),
				'CLIPPER',getdate()
				From [256DRO].[sal].[Invoices] a
				Left Outer Join [256DRO].[sal].[Customers] b On a.CustomerID=b.CustomerID
				Left Outer Join [dbf].[cliCliBos] c On a.CustomerID=c.Cod
				Where b.CustomerID Is Null and c.Nom Is Not Null
				Group By a.CustomerID,c.Nom,c.ven
		Set Identity_Insert [256DRO].[sal].[Customers] Off

		Update [256DRO].[sal].[Customers]
			Set SPersonID=z.SPersonID
			From [256DRO].[sal].[Customers] y,
			(Select CustomerID=cod,SPersonID=isnull(ven,0)
				From dbf.cliCliBOS) z
			Where y.CustomerID=z.CustomerID 
				and y.SPersonID=0
				and z.SPersonID>0

		Set Identity_Insert [256DRO].[sal].[SalesPersons] On
		Insert Into [256DRO].[sal].[SalesPersons]
			(SPersonID,Name,Active,CreUser,CreDate)
			Select a.SPersonID,c.Nom,Active=1,'CLIPPER',getdate()
				From [256DRO].[sal].[Invoices] a
				Left Outer Join [256DRO].[sal].[SalesPersons] b On a.SPersonID=b.SPersonID
				Left Outer Join [dbf].[venVenBos] c On a.SPersonID=c.Cod
				Where b.SPersonID Is Null and c.Nom Is Not Null
				Group By a.SPersonID,c.Nom
		Set Identity_Insert [256DRO].[sal].[SalesPersons] Off

		Insert Into [256DRO].[gen].[Documents]
			(Doc,YDocDate,EntityID)
			Select 'AVX'+Right('0000'+Convert(varchar(4),a.Suc),4)+
				Right('00000000'+Convert(varchar(8),a.Nro),8),
				substring(CONVERT(char(4),datepart(yyyy,a.Fec)),3,2),0
				From Inserted a
				Left Outer Join [256DRO].[sal].[AdjustmentsAcc] b On 
					a.Suc=b.DocPto and a.Nro=b.DocNum
				Where a.imp>isnull(a.pag,0)+isnull(a.pan,0) 
					and a.com='RE'
					and b.DocID Is Null
		Insert Into [256DRO].[sal].[AdjustmentsAcc]
			(DocID,InvTypeID,DocLet,Doc,DocPto,DocNum,
				CustomerID,DocDate,Amount,Note,CreUser)
			Select c.DocID,InvTypeID=99,
				DocLet='X',Doc='NC',DocPto=a.suc,DocNum=a.nro,
				CustomerID=a.cod,DocDate=a.fec,Amount=a.imp,
				Note='RECIBO CON SALDO PENDIENTE',CreUser='CLIPPER'
				From Inserted a
				Left Outer Join [256DRO].[sal].[AdjustmentsAcc] b On 
					a.Suc=b.DocPto and a.Nro=b.DocNum
				Left Outer Join [256DRO].[gen].[Documents] c On c.Doc=
					'AVX'+Right('0000'+Convert(varchar(4),a.Suc),4)+
					Right('00000000'+Convert(varchar(8),a.Nro),8)
				Where a.imp>isnull(a.pag,0)+isnull(a.pan,0) 
					and a.com='RE'
					and b.DocID Is Null and c.DocID Is Not Null
		Update [256DRO].[sal].[Accounts]
			Set AmountPan=z.AmountPan,AmountPay=0
			From [256DRO].[sal].[Accounts] y,
			(Select b.DocID,AmountPan=isnull(a.Pag,0)+isnull(a.Pan,0)
				From Inserted a
				Left Outer Join [256DRO].[sal].[AdjustmentsAcc] b On 
					a.Suc=b.DocPto and a.Nro=b.DocNum
				Where a.imp>isnull(a.pag,0)+isnull(a.pan,0) 
					and a.com='RE' 
					and b.DocID Is Not Null) z
			Where y.DocID=z.DocID

		Update [256DRO].[sal].[Invoices] 
			Set SPersonID=z.SPersonID,PerSale=z.PerSale,PerPaid=z.PerPaid
			From [256DRO].[sal].[Invoices] y,
			(Select b.DocID,
				SPersonID=case when isnull(a.ven,0)>0 then a.ven else c.SPersonID end,
				PerSale=isnull(a.pco,0),PerPaid=isnull(a.pcc,0)
				From Inserted a
				Left Outer Join [256DRO].[sal].[Invoices] b On a.Com=b.Doc
					and a.Suc=b.DocPto and a.Nro=b.DocNum
				Left Outer Join [256DRO].[sal].[Customers] c On 
					b.CustomerID=c.CustomerID
				Where a.com<>'RE' and b.DocID Is Not Null) z
			Where y.DocID=z.DocID

		Update [256DRO].[sal].[Invoices] 
			Set SPersonID=z.SPersonID
			From [256DRO].[sal].[Invoices] y,
			(Select a.DocID,b.SPersonID
				From [256DRO].[sal].[Invoices] a
				Left Outer Join [256DRO].[sal].[Customers] b On 
					a.CustomerID=b.CustomerID
				Where a.SPersonID=0) z
			Where y.DocID=z.DocID

	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

