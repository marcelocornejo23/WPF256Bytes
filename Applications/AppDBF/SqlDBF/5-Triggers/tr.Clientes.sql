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
				Where a.imp>a.pag+a.pan and a.fec<'20180101' and a.com<>'RE'
					and b.DocID Is Null
		Insert Into [256DRO].[sal].[Invoices]
			(DocID,InvTypeID,FacTypeID,DocTypeID,DocLet,Doc,DocPto,DocNum,Trans,
				CustomerID,CustPayID,PayTypeID,DocDate,ExpDate,FinDate,
				Amount,AmountGrav,AmountNGra,AmountIva,IvaTasas,
				AmountPIva,AmountPIBr,AmountPMun,AmountIInt,AmountOtri,AmountIFac,
				Discount1,Discount2,DiscFinc,Cai,CaiExp,Note,Copies,CreUser)
			Select c.DocID,InvTypeID=99,FacTypeID=99,DocTypeID=99,DocLet='C',
				Doc=a.com,DocPto=a.suc,DocNum=a.nro,Trans=0,CustomerID=a.cod,
				CustPayID=a.cod,PayTypeID=1,DocDate=a.fec,ExpDate=a.fve,
				FinDate=a.fve,Amount=a.imp,AmountGra=0,AmountNGra=0,
				AmountIva=0,IvaTasas=0,AmountPIva=0,AmountPIBr=a.pib,
				AmountPMun=0,AmountIInt=0,AmountOtri=0,AmountIFac=0,
				Discount1=0,Discount2=0,DiscFinc=a.pfi,Cai='',CaiExp=null,
				CreUser='CLIPPER'
				From Inserted a
				Left Outer Join [256DRO].[sal].[Invoices] b On a.Com=b.Doc
					and a.Suc=b.DocPto and a.Nro=b.DocNum
				Left Outer Join [256DRO].[gen].[Documents] c On c.Doc=
					a.Com+'C'+Right('0000'+Convert(varchar(4),a.Suc),4)+
					Right('00000000'+Convert(varchar(8),a.Nro),8)
				Where a.imp>a.pag+a.pan and a.fec<'20180101' and a.com<>'RE'
					and c.DocID Is Not Null

				Select z.DocID,x.InvTypeID,x.FacTypeID,x.DocTypeID,x.DocLet,x.Doc,x.DocPto,x.DocNum,x.Trans,
					x.CustomerID,x.CustPayID,x.PayTypeID,x.DocDate,x.ExpDate,x.FinDate,
					x.Concepto,x.Amount,x.AmountPIBr,x.DiscFinc,x.Cai,x.CaiExp,
					x.Note,x.NoteHeader,x.NoteFooter,x.CreUser,CreDate=getdate(),
					IvaTasas=0,AmountGrav=0,AmountIFac=0,AmountIInt=0,
					AmountIva=0,AmountNGra=0,AmountOTri=0,AmountPIva=0,AmountPMun=0,
				    x.TmpPto,x.TmpNum,
					Printed=case when x.DocPto=2 then 1 else 0 end


		Update [256DRO].[sal].[Accounts]
			Set AmountPan=z.AmountPan
			From [256DRO].[sal].[Accounts] y,
			(Select b.DocID,AmountPan=b.Pag+b.Pan
				From Inserted a
				Left Outer Join [256DRO].[sal].[Invoices] b On a.Com=b.Doc
					and a.Suc=b.DocPto and a.Nro=b.DocNum
				Where a.com<>'RE' and b.DocID Is Not Null) z
			Where y.DocID=z.DocID

		Set Identity_Insert [256DRO].[sal].[Customers] On
		Insert Into [256DRO].[sal].[Customers]
			(CustomerID,Name,CreUser,CreDate)
			Select a.CustomerID,c.Nom,'CLIPPER',getdate()
				From [256DRO].[sal].[Invoices] a
				Left Outer Join [256DRO].[sal].[Customers] b On a.CustomerID=b.CustomerID
				Left Outer Join [dbf].[cliCliBos] c On a.CustomerID=c.Cod
				Where b.CustomerID Is Null and c.Nom Is Not Null
				Group By a.CustomerID,c.Nom
		Set Identity_Insert [256DRO].[sal].[Customers] Off

		Set Identity_Insert [256DRO].[sal].[SalesPersons] On
		Insert Into [256DRO].[sal].[SalesPersons]
			(SPersonID,Name,CreUser,CreDate)
			Select a.SPersonID,c.Nom,'CLIPPER',getdate()
				From [256DRO].[sal].[Invoices] a
				Left Outer Join [256DRO].[sal].[SalesPersons] b On a.SPersonID=b.SPersonID
				Left Outer Join [dbf].[venVenBos] c On a.SPersonID=c.Cod
				Where b.SPersonID Is Null and c.Nom Is Not Null
				Group By a.SPersonID,c.Nom
		Set Identity_Insert [256DRO].[sal].[SalesPersons] Off
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

