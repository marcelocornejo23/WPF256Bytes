Delete From sal.Invoices
Delete From [gen].[Documents] Where SUBSTRING(Doc,2,2)='XX'
Set Identity_Insert [gen].[Documents] On
Insert Into [gen].[Documents]
	(DocID,Doc,EntityID,YDocDate)
	Select DocID,Doc+DocL+Right('0000'+Convert(varchar(4),SucNo),4)+
		Right('00000000'+Convert(varchar(8),DocNo),8),
		EntityID=0,substring(convert(char(4),datepart(year,DocDate)),3,2)
		From WS02.ERP256Bytes.Sales.Invoices
Set Identity_Insert [gen].[Documents] Off
Update WS02.ERP256Bytes.Sales.Invoices Set TasIva=18
From WS02.ERP256Bytes.Sales.Invoices where tasiva=19
Insert Into sal.Invoices 
	(DocID,DocTyp,Doc,InvTypeID,FacTypeID,DocLet,DocPto,DocNum,Trans,
		DocDate,ExpDate,FinDate,CustomerID,CustPayID,PayTypeID,Amount,
		AmountGrav,AmountNGra,AmountIva,IvaTasas,AmountPIva,AmountPIBr,
		AmountPMun,AmountIInt,AmountOTri,AmountIFac,StdID,DocTypeID,
		CreDate)
	Select a.DocID,DocTyp='FV',a.Doc,InvTypeID=1,FacTypeID=1,
		DocLet=a.DocL,DocPto=a.SucNo,DocNum=a.DocNo,a.Trans,
		a.DocDate,ExpDate=a.DocVto,a.DocVto,a.CustomerID,a.CustPayID,a.PayTypeID,
		a.Amount,AmountGrav=a.AmountGrav+a.AmountGDif,AmountNGrav=0,
		AmountIva=a.AmountIva+a.AmountIDif,
		IvaTasas=case when a.amountiva>0 and a.amountidif>0 then 2 
			when a.amountiva>0 or a.amountidif>0 then 1 else 0 end,
		a.AmountPIva,AmountPIBr=a.AmountPib,a.AmountPMun,a.AmountIInt,
		AmountOTri=0,AmountIFac=a.AmountIva+a.AmountIDif,
		StdID=case when a.Amount=0 then 'A' else a.State end,
		DocTypeID=1,CreDate=a.DocDate
		From WS02.ERP256Bytes.Sales.Invoices a
		--Where a.Amount<>a.AmountGrav+a.AmountGDif+a.AmountIva+a.AmountIDif+a.amountpib+a.amountpiva+a.amountiint
		--a.Amount-(a.AmountGrav+a.AmountGDif+a.AmountIva+a.AmountIDif+a.amountpib+a.amountpiva+a.amountiint),
Insert Into sal.InvDesDetail
	(DocID,Item,Description,IvaTasaID,IvaTasa,Price,Quantity)
	Select a.DocID,Item=1,Description='CONCEPTO GENERAL',
		b.IvaTasaID,IvaTasa=b.Tasa,Price=a.AmountGrav,Quantity=1
		From WS02.ERP256Bytes.Sales.Invoices a
		Left Outer Join acc.IvaTasas b On case when a.TasIva>0 then a.TasIva else ROUND(a.AmountIva*100/a.AmountGrav,2) end=b.Tasa
		Where a.AmountIva>0
Insert Into sal.InvDesDetail
	(DocID,Item,Description,IvaTasaID,IvaTasa,Price,Quantity)
	Select a.DocID,Item=2,Description='CONCEPTO GENERAL',
		b.IvaTasaID,IvaTasa=b.Tasa,Price=a.AmountGDif,Quantity=1
		From WS02.ERP256Bytes.Sales.Invoices a
		Left Outer Join acc.IvaTasas b On case when a.TasDif>0 then a.TasDif else ROUND(a.AmountIDif*100/a.AmountGDif,2) end=b.Tasa
		Where a.AmountIDif>0
Insert Into acc.TaxBook
	(DocID,TaxID,Tasa,AmountGrav,AmountTax)
	Select a.DocID,TaxID=1,b.Tasa,a.AmountGrav,a.AmountIva
		From WS02.ERP256Bytes.Sales.Invoices a
		Left Outer Join acc.IvaTasas b On case when a.TasIva>0 then a.TasIva else ROUND(a.AmountIva*100/a.AmountGrav,2) end=b.Tasa
		Where a.AmountIva>0
Insert Into acc.TaxBook
	(DocID,TaxID,Tasa,AmountGrav,AmountTax)
	Select a.DocID,TaxID=1,b.Tasa,a.AmountGDif,a.AmountIDif
		From WS02.ERP256Bytes.Sales.Invoices a
		Left Outer Join acc.IvaTasas b On case when a.TasDif>0 then a.TasDif else ROUND(a.AmountIDif*100/a.AmountGDif,2) end=b.Tasa
		Where a.AmountIDif>0
GO



--Select * From acc.Entries
--Select * From acc.EntriesDetail

Delete From acc.Entries Where SubDiaID=3
Insert Into acc.Entries 
	(EntDate,SubDiaID,EntDesc,DocID,CreUser,CreDate)
	Select EntDate=a.DocDate,SubDiaID=3,
		EntDesc=a.Doc+a.DocLet+Right('0000'+Convert(varchar(4),a.DocPto),4)+
			Right('00000000'+Convert(varchar(8),a.DocNum),8)+
			' ('+Right('00000'+Convert(varchar(5),a.CustomerID),5)+') '+
			b.Name,
		a.DocID,a.CreUser,a.CreDate
		From sal.Invoices a
		Left Outer Join sal.Customers b On a.CustomerID=b.CustomerID
		Where a.StdID<>'A'
Insert Into acc.EntriesDetail
	(EntryID,AccountID,Amount,IsDebit)
	Select b.EntryID,z.AccountID,a.Amount,
		IsDebit=case when a.Doc IN ('CD','CV') then 0 else 1 end
		From sal.Invoices a
		Left Outer Join acc.Entries b On a.DocID=b.DocID
		Left Outer Join acc.Accounts z On z.AccountID=
			(Select Top 1 AccDeuID From dbo.Parameters)
		Where a.StdID<>'A'
	Union
	Select b.EntryID,z.AccountID,a.Amount-a.AmountIva-a.AmountPIBr-a.AmountPIva,
		IsDebit=case when a.Doc IN ('CD','CV') then 1 else 0 end
		From sal.Invoices a
		Left Outer Join acc.Entries b On a.DocID=b.DocID
		Left Outer Join sal.FacTypes c On a.FacTypeID=c.FacTypeID
		Left Outer Join acc.Accounts z On z.AccountID=c.AccAcrID
		Where a.StdID<>'A'
	Union
	Select b.EntryID,z.AccountID,sum(c.AmountTax),
		IsDebit=case when a.Doc IN ('CD','CV') then 1 else 0 end
		From sal.Invoices a
		Left Outer Join acc.Entries b On a.DocID=b.DocID
		Left Outer Join acc.TaxBook c On a.DocID=c.DocID
		Left Outer Join acc.Taxes d On c.TaxID=d.TaxID
		Left Outer Join acc.Accounts z On z.AccountID=d.AccountID
		Where a.StdID<>'A'
		Group By b.EntryID,z.AccountID,a.Doc
GO



Insert Into sal.FacTypeCust
	(CustomerID,FacTypeID,Active,AccAcrID,OrdNum)
	Select a.CustomerID,a.FacTypeID,0,'',99
		From sal.Invoices a
		Left Outer Join sal.FacTypeCust b On a.CustomerID=b.CustomerID
			and a.FacTypeID=b.FacTypeID
		Where b.CustomerID is null
		Group By a.CustomerID,a.FacTypeID
GO
