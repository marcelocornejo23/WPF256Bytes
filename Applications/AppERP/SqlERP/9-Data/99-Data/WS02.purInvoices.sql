Delete From pur.Invoices
Delete From [gen].[Documents] Where EntityID<>0
Set Identity_Insert [gen].[Documents] On
Insert Into [gen].[Documents]
	(DocID,Doc,EntityID,YDocDate)
	Select DocID,case when Doc='FS' then 'FC' else Doc end+DocL+
		Right('0000'+Convert(varchar(4),SucNo),4)+
		Right('00000000'+Convert(varchar(8),DocNo),8),
		EntityID=SupplierID,substring(convert(char(4),datepart(year,DocDate)),3,2)
		From WS02.ERP256Bytes.Purchasing.Invoices
Set Identity_Insert [gen].[Documents] Off
Insert Into pur.Invoices 
	(DocID,DocTyp,Doc,InvTypeID,FacTypeID,DocLet,DocPto,DocNum,Trans,
		DocDate,ExpDate,FinDate,SupplierID,SuppPayID,PayTypeID,Amount,
		AmountGrav,AmountNGra,AmountIva,IvaTasas,AmountPIva,AmountPIBr,
		AmountPMun,AmountIInt,AmountOTri,AmountIFac,StdID,
		CreDate,RegDate)
	Select a.DocID,DocTyp='FC',
		Doc=case when a.Doc='FS' then 'FC' else a.Doc end,
		InvTypeID=1,FacTypeID=1,
		DocLet=a.DocL,DocPto=a.SucNo,DocNum=a.DocNo,a.Trans,
		a.DocDate,ExpDate=a.DocVto,a.DocVto,a.SupplierID,a.SuppPayID,PayTypeID=1,
		a.Amount,AmountGrav=a.AmountGrav+a.AmountGDif,AmountNGrav=0,
		AmountIva=a.AmountIva+a.AmountIDif,
		IvaTasas=case when a.amountiva>0 and a.amountidif>0 then 2 
			when a.amountiva>0 or a.amountidif>0 then 1 else 0 end,
		a.AmountPIva,AmountPIBr=a.AmountPib,a.AmountPMun,a.AmountIInt,
		AmountOTri=0,AmountIFac=a.AmountIva+a.AmountIDif,
		StdID='',
		CreDate=a.DocDate,RegDate=a.docreg
		From WS02.ERP256Bytes.Purchasing.Invoices a
Insert Into pur.InvDesDetail
	(DocID,Item,Description,IvaTasaID,IvaTasa,Price,Quantity)
	Select a.DocID,Item=1,Description='CONCEPTO GENERAL',
		IvaTasaID=case when b.IvaTasaID is null then c.IvaTasaID else b.ivatasaid end,
		IvaTasa=a.TasIva,
			--case when b.Tasa is null then c.tasa else b.tasa end,
		Price=a.AmountGrav,Quantity=1
		From WS02.ERP256Bytes.Purchasing.Invoices a
		Left Outer Join acc.IvaTasas b On case when a.TasIva>0 then a.TasIva 
			else ROUND(a.AmountIva*100/a.AmountGrav,2) end=b.Tasa
		Left Outer Join acc.IvaTasas c On c.Tasa=
			case when b.Tasa is not null then b.tasa
				when a.tasiva<15 then 10.5 
				when a.tasiva<19 then 18 else 21 end
		Where a.AmountIva>0
Insert Into pur.InvDesDetail
	(DocID,Item,Description,IvaTasaID,IvaTasa,Price,Quantity)
	Select a.DocID,Item=2,Description='CONCEPTO GENERAL',
		IvaTasaID=case when b.IvaTasaID is null then c.IvaTasaID else b.ivatasaid end,
		IvaTasa=a.TasDif,
			--case when b.Tasa is null then c.tasa else b.tasa end,
		Price=a.AmountGDif,Quantity=1
		From WS02.ERP256Bytes.Purchasing.Invoices a
		Left Outer Join acc.IvaTasas b On case when a.TasDif>0 then a.TasDif 
			else ROUND(a.AmountIDif*100/a.AmountGDif,2) end=b.Tasa
		Left Outer Join acc.IvaTasas c On c.Tasa=
			case when b.Tasa is not null then b.tasa
				when a.tasiva<15 then 10.5 else 27 end
		Where a.AmountIDif>0
GO

Insert Into acc.TaxBook 
	(DocID,TaxID,Tasa,AmountGrav,AmountTax)
	Select a.DocID,TaxID=7,
		Tasa=case when b.Tasa is not null Then b.Tasa 
			else c.Tasa end,a.AmountGrav,a.AmountIva
		From WS02.ERP256Bytes.Purchasing.Invoices a
		Left Outer Join acc.IvaTasas b On case when a.TasIva>0 then a.TasIva 
			else ROUND(a.AmountIva*100/a.AmountGrav,2) end=b.Tasa
		Left Outer Join acc.IvaTasas c On c.Tasa=
			case when b.Tasa is not null then b.tasa
				when a.tasiva<19 then 18 else 21 end
		Where a.AmountIva>0
Insert Into acc.TaxBook
	(DocID,TaxID,Tasa,AmountGrav,AmountTax)
	Select a.DocID,TaxID=7,
		Tasa=case when b.Tasa is not null Then b.Tasa 
			else c.Tasa end,
		a.AmountGDif,a.AmountIDif
		From WS02.ERP256Bytes.Purchasing.Invoices a
		Left Outer Join acc.IvaTasas b On case when a.TasDif>0 then a.TasDif 
			else ROUND(a.AmountIDif*100/a.AmountGDif,2) end=b.Tasa
		Left Outer Join acc.IvaTasas c On c.Tasa=
			case when b.Tasa is not null then b.tasa
				when a.tasdif<15 then 10.5 else 27 end
		Where a.AmountIDif>0
Insert Into acc.TaxBook
	(DocID,TaxID,Tasa,AmountGrav,AmountTax)
	Select a.DocID,TaxID=8,Tasa=0,AmountGrav=0,a.AmountPIva
		From WS02.ERP256Bytes.Purchasing.Invoices a
		Where a.AmountPIva>0
Insert Into acc.TaxBook
	(DocID,TaxID,Tasa,AmountGrav,AmountTax)
	Select a.DocID,TaxID=9,Tasa=0,AmountGrav=0,a.AmountIInt
		From WS02.ERP256Bytes.Purchasing.Invoices a
		Where a.AmountIInt>0
Insert Into acc.TaxBook
	(DocID,TaxID,Tasa,AmountGrav,AmountTax)
	Select a.DocID,TaxID=25,Tasa=0,AmountGrav=0,a.AmountPib
		From WS02.ERP256Bytes.Purchasing.Invoices a
		Where a.AmountPib>0
GO


Delete From acc.Entries Where SubDiaID=1
Insert Into acc.Entries 
	(EntDate,SubDiaID,EntDesc,DocID,CreUser,CreDate)
	Select EntDate=a.DocDate,SubDiaID=1,
		EntDesc=a.Doc+a.DocLet+Right('0000'+Convert(varchar(4),a.DocPto),4)+
			Right('00000000'+Convert(varchar(8),a.DocNum),8)+
			' ('+Right('00000'+Convert(varchar(5),a.SupplierID),5)+') '+
			b.Name,
		a.DocID,a.CreUser,a.CreDate
		From pur.Invoices a
		Left Outer Join pur.Suppliers b On a.SupplierID=b.SupplierID
		Where a.StdID<>'A'
Insert Into acc.EntriesDetail
	(EntryID,AccountID,Amount,IsDebit)
	Select b.EntryID,z.AccountID,a.Amount,
		IsDebit=case when a.Doc IN ('CD','CV') then 1 else 0 end
		From pur.Invoices a
		Left Outer Join acc.Entries b On a.DocID=b.DocID
		Left Outer Join pur.Suppliers c On a.SupplierID=c.SupplierID
		Left Outer Join acc.Accounts z On z.AccountID=c.AccDeuID
		Where a.StdID<>'A'
	Union
	Select b.EntryID,z.AccountID,a.Amount-a.AmountIva-a.AmountPIBr-a.AmountPIva,
		IsDebit=case when a.Doc IN ('CD','CV') then 0 else 1 end
		From pur.Invoices a
		Left Outer Join acc.Entries b On a.DocID=b.DocID
		Left Outer Join pur.Suppliers c On a.SupplierID=c.SupplierID
		Left Outer Join acc.Accounts z On z.AccountID=c.AccAcrID
		Where a.StdID<>'A'
	Union
	Select b.EntryID,z.AccountID,sum(c.AmountTax),
		IsDebit=case when a.Doc IN ('CD','CV') then 0 else 1 end
		From pur.Invoices a
		Left Outer Join acc.Entries b On a.DocID=b.DocID
		Left Outer Join acc.TaxBook c On a.DocID=c.DocID
		Left Outer Join acc.Taxes d On c.TaxID=d.TaxID
		Left Outer Join acc.Accounts z On z.AccountID=d.AccountID
		Where a.StdID<>'A' and d.AccountID<>''
		Group By b.EntryID,z.AccountID,a.Doc
GO


Insert Into pur.FacTypeSupp
	(SupplierID,FacTypeID,Active,AccAcrID,OrdNum)
	Select a.SupplierID,a.FacTypeID,0,'',99
		From pur.Invoices a
		Left Outer Join pur.FacTypeSupp b On a.SupplierID=b.SupplierID
			and a.FacTypeID=b.FacTypeID
		Where b.SupplierID is null
		Group By a.SupplierID,a.FacTypeID
GO
