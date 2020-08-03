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
					and a.cod=b.supplierid
					and a.Suc=b.DocPto and a.Nro=b.DocNum
				Left Outer Join [dbf].[proProBOS] c On a.cod=c.cod
				Where ((a.imp>isnull(a.pag,0)+isnull(a.pan,0) 
					and a.fec<'20180101') or a.fec>='20180101') 
					and a.com<>'OP'
					and b.DocID Is Null
		Insert Into [256DRO].[pur].[Invoices]
			(DocID,InvTypeID,FacTypeID,DocLet,Doc,DocPto,DocNum,Trans,
				SupplierID,SuppPayID,PayTypeID,DocDate,DueDate,FinDate,RegDate,
				Amount,AmountGrav,AmountNGra,AmountIva,IvaTasas,
				AmountPIva,AmountPIBr,AmountPMun,AmountIInt,AmountOtri,AmountIFac,
				Discount1,Discount2,DiscFinc,Cai,CaiExp,Note,CreUser)
			Select d.DocID,InvTypeID=isnull(y.InvTypeID,1),
				FacTypeID=(Select Top 1 FacTypeID From [256DRO].[pur].[FacTypes] Where InvTypeID=isnull(y.InvTypeID,1)),
				DocLet=case when c.iva=0 then 'B' else 'C' end,
				Doc=a.com,DocPto=a.suc,DocNum=a.nro,Trans=0,
				SupplierID=a.cod,SuppPayID=a.cod,PayTypeID=1,
				DocDate=a.fec,DueDate=a.fve,FinDate=a.fve,RegDate=a.fer,
				Amount=a.imp,AmountGra=0,AmountNGra=0,AmountIva=0,IvaTasas=0,
				AmountPIva=0,AmountPIBr=a.pib,AmountPMun=0,AmountIInt=0,
				AmountOtri=0,AmountIFac=0,
				Discount1=0,Discount2=0,DiscFinc=0,Cai='',CaiExp=null,
				Note='',CreUser='CLIPPER'
				From Inserted a
				Left Outer Join [256DRO].[pur].[Invoices] b On a.Com=b.Doc
					and a.cod=b.supplierid
					and a.Suc=b.DocPto and a.Nro=b.DocNum
				Left Outer Join [dbf].[proProBOS] c On a.cod=c.cod
				Left Outer Join [256DRO].[gen].[Documents] d On d.Doc=
					a.Com+case when c.iva=0 then 'B' else 'C' end+
					Right('0000'+Convert(varchar(4),a.Suc),4)+
					Right('00000000'+Convert(varchar(8),a.Nro),8)
					and substring(CONVERT(char(4),datepart(yyyy,a.Fec)),3,2)=d.YDocDate
					and a.cod=d.EntityID
				Left Outer Join [256DRO].[pur].[Suppliers] y On a.cod=y.supplierid
				Where ((a.imp>isnull(a.pag,0)+isnull(a.pan,0) 
					and a.fec<'20180101') or a.fec>='20180101') 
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
			(SupplierID,Name,TaxName,InvTypeID,Active,Enabled,AdmDoc,SuppTypeID,PayTypeID,
				Cuit,IvaID,GciaTypeID,IngBTypeID,IngBInsc,AccDeuID,AccAcrID,
				CityID,PostalCode,Email,BankID,BankAccount,CBU,CreUser,CreDate)
			Select a.SupplierID,c.Nom,c.Nom,InvTypeID=1,Active=1,Enabled=1,AmdDoc=0,
				SuppTypeID=0,PayTypeID=0,Cuit='',IvaID=0,GciaTypeID=0,
				IngBTypeID=0,IngBInsc='',AccDeuID='',AccAcrID='',
				CityID=0,PostalCode='',Email='',BankID=0,
				BankAccount='',CBU='','CLIPPER',getdate()
				From [256DRO].[pur].[Invoices] a
				Left Outer Join [256DRO].[pur].[Suppliers] b On a.SupplierID=b.SupplierID
				Left Outer Join [dbf].[proProBos] c On a.SupplierID=c.Cod
				Where b.SupplierID Is Null and c.Nom Is Not Null
				Group By a.SupplierID,c.Nom
		Set Identity_Insert [256DRO].[pur].[Suppliers] Off

		Insert Into [256DRO].[gen].[Documents]
			(Doc,YDocDate,EntityID)
			Select 'ACX'+Right('0000'+Convert(varchar(4),a.Suc),4)+
				Right('00000000'+Convert(varchar(8),a.Nro),8),
				substring(CONVERT(char(4),datepart(yyyy,a.Fec)),3,2),0
				From Inserted a
				Left Outer Join [256DRO].[pur].[AdjustmentsAcc] b On 
					a.Suc=b.DocPto and a.Nro=b.DocNum
				Where a.imp>isnull(a.pag,0)+isnull(a.pan,0) 
					and a.com='OP'
					and b.DocID Is Null
		Insert Into [256DRO].[pur].[AdjustmentsAcc]
			(DocID,InvTypeID,DocLet,Doc,DocPto,DocNum,
				SupplierID,DocDate,Amount,Note,CreUser)
			Select c.DocID,InvTypeID=99,
				DocLet='X',Doc='NC',DocPto=a.suc,DocNum=a.nro,
				SupplierID=a.cod,DocDate=a.fec,Amount=a.imp,
				Note='ORDEN DE PAGO CON SALDO PENDIENTE',CreUser='CLIPPER'
				From Inserted a
				Left Outer Join [256DRO].[pur].[AdjustmentsAcc] b On 
					a.Suc=b.DocPto and a.Nro=b.DocNum
				Left Outer Join [256DRO].[gen].[Documents] c On c.Doc=
					'ACX'+Right('0000'+Convert(varchar(4),a.Suc),4)+
					Right('00000000'+Convert(varchar(8),a.Nro),8)
				Where a.imp>isnull(a.pag,0)+isnull(a.pan,0) 
					and a.com='OP'
					and b.DocID Is Null and c.DocID Is Not Null
		Update [256DRO].[pur].[Accounts]
			Set AmountPan=z.AmountPan,AmountPay=0
			From [256DRO].[pur].[Accounts] y,
			(Select b.DocID,AmountPan=isnull(a.Pag,0)+isnull(a.Pan,0)
				From Inserted a
				Left Outer Join [256DRO].[pur].[AdjustmentsAcc] b On 
					a.Suc=b.DocPto and a.Nro=b.DocNum
				Where a.imp>isnull(a.pag,0)+isnull(a.pan,0) 
					and a.com='OP' 
					and b.DocID Is Not Null) z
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
