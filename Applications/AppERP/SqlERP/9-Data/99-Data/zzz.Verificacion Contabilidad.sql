-- verificacion de partida doble
Select Debe=SUM(case when a.IsDebit=1 then amount else 0 end),
	Haber=SUM(case when a.IsDebit=1 then 0 else amount end)
	From acc.EntriesDetail a

-- asientos con diferencia en partida doble
Select b.DocID,b.EntryID,b.SubDiaID,b.EntDate,b.EntDesc,
	Debe=SUM(case when a.IsDebit=1 then amount else 0 end),
	Haber=SUM(case when a.IsDebit=1 then 0 else amount end),
	Diferencia=SUM(case when a.IsDebit=1 then amount else 0 end)-
		SUM(case when a.IsDebit=1 then 0 else amount end)
	From acc.EntriesDetail a 
	Left Outer Join acc.Entries b On a.EntryID=b.EntryID
	Group By b.DocID,b.EntryID,b.SubDiaID,b.EntDate,b.EntDesc
	Having SUM(case when a.IsDebit=1 then amount else 0 end)<>
		SUM(case when a.IsDebit=1 then 0 else amount end)
GO

-- verificacion subdiario de compras
Select a.DocID,Facturas=a.Amount,Asientos=SUM(z.Amount)
	From pur.Invoices a
	Left Outer Join (Select a.DocID,Amount=SUM(b.Amount)
		From acc.Entries a
		Left Outer Join acc.EntriesDetail b On a.EntryID=b.EntryID and b.IsDebit=1
		Group By a.DocID) z
			On a.DocID=z.DocID
	Where a.StdID<>'A'
	Group By a.DocID,a.Amount
	Having a.Amount<>SUM(z.Amount)
Select a.DocID,b.EntDesc,b.EntryID,a.Amount
	From pur.Invoices a
	Left Outer Join acc.Entries b On a.DocID=b.DocID
	Left Outer Join acc.EntriesDetail c On b.EntryID=c.EntryID and c.IsDebit=1
	Where a.StdID<>'A'
	Group By a.DocID,b.EntDesc,b.EntryID,a.Amount
	Having a.Amount<>SUM(c.Amount)

-- verificacion subdiario de ventas
Select a.DocID,Facturas=a.Amount,Asientos=SUM(z.Amount)
	From sal.Invoices a
	Left Outer Join (Select a.DocID,Amount=SUM(b.Amount)
		From acc.Entries a
		Left Outer Join acc.EntriesDetail b On a.EntryID=b.EntryID and b.IsDebit=1
		Group By a.DocID) z
			On a.DocID=z.DocID
	Where a.StdID<>'A'
	Group By a.DocID,a.Amount
	Having a.Amount<>SUM(z.Amount)
Select a.DocID,b.EntDesc,b.EntryID,a.Amount
	From sal.Invoices a
	Left Outer Join acc.Entries b On a.DocID=b.DocID
	Left Outer Join acc.EntriesDetail c On b.EntryID=c.EntryID and c.IsDebit=1
	Where a.StdID<>'A'
	Group By a.DocID,b.EntDesc,b.EntryID,a.Amount
	Having a.Amount<>SUM(c.Amount)

-- verificacion de impuestos de ventas
Select a.Doc,a.DocLet,a.DocPto,a.DocNum,
	a.AmountIva,AmountTax=SUM(c.AmountTax)
	From sal.Invoices a
	Left Outer Join acc.Taxes b On b.TaxGroupID=1 and b.TaxTypeID=1
	Left Outer Join acc.TaxBook c On b.TaxID=c.TaxID and a.DocID=c.DocID
	Where a.AmountIva<>0
	Group By a.Doc,a.DocLet,a.DocPto,a.DocNum,a.AmountIva
	Having a.AmountIva<>SUM(c.AmountTax)
Select AmountFac=sum(a.AmountIva),z.AmountTax
	From sal.Invoices a
	Left Outer Join (Select AmountTax=SUM(a.AmountTax)
						From acc.TaxBook a
						Left Outer Join acc.Taxes b On a.TaxID=b.TaxID
						Where b.TaxGroupID=1) z On z.AmountTax>0
	Group By z.AmountTax
	Having sum(a.AmountIva)<>z.AmountTax
Select a.DocID,AmounIva=isnull(c.AmountIva,0),AmountTax=SUM(a.AmountTax)
	From acc.TaxBook a
	Left Outer Join acc.Taxes b On a.TaxID=b.TaxID
	Left Outer Join sal.Invoices c On a.DocID=c.DocID 
	Where b.TaxGroupID=1
	Group By a.DocID,c.AmountIva
	Having isnull(c.AmountIva,0)<>SUM(a.AmountTax)


-- verificacion de impuestos de compras
Select a.Doc,a.DocLet,a.DocPto,a.DocNum,
	a.AmountIva,AmountTax=SUM(c.AmountTax),a.DocID 
	From pur.Invoices a
	Left Outer Join acc.Taxes b On b.TaxGroupID=2 and b.TaxTypeID=1
	Left Outer Join acc.TaxBook c On b.TaxID=c.TaxID and a.DocID=c.DocID
	Where a.AmountIva<>0
	Group By a.Doc,a.DocLet,a.DocPto,a.DocNum,a.AmountIva,a.DocID 
	Having a.AmountIva<>SUM(c.AmountTax)

Select a.Doc,a.DocLet,a.DocPto,a.DocNum,
	a.AmountPIva,AmountTax=SUM(c.AmountTax),a.DocID 
	From pur.Invoices a
	Left Outer Join acc.Taxes b On b.TaxGroupID=2 and b.TaxTypeID=2
	Left Outer Join acc.TaxBook c On b.TaxID=c.TaxID and a.DocID=c.DocID
	Where a.AmountPIva<>0
	Group By a.Doc,a.DocLet,a.DocPto,a.DocNum,a.AmountPIva,a.DocID
	Having a.AmountPIva<>SUM(c.AmountTax)

Select a.Doc,a.DocLet,a.DocPto,a.DocNum,
	a.AmountPMun,AmountTax=SUM(c.AmountTax),a.DocID 
	From pur.Invoices a
	Left Outer Join acc.Taxes b On b.TaxGroupID=2 and b.TaxTypeID=3
	Left Outer Join acc.TaxBook c On b.TaxID=c.TaxID and a.DocID=c.DocID
	Where a.AmountPMun<>0
	Group By a.Doc,a.DocLet,a.DocPto,a.DocNum,a.AmountPMun,a.DocID
	Having a.AmountPMun<>SUM(c.AmountTax)

Select a.Doc,a.DocLet,a.DocPto,a.DocNum,
	a.AmountIInt,AmountTax=SUM(c.AmountTax),a.DocID 
	From pur.Invoices a
	Left Outer Join acc.Taxes b On b.TaxGroupID=2 and b.TaxTypeID=10
	Left Outer Join acc.TaxBook c On b.TaxID=c.TaxID and a.DocID=c.DocID
	Where a.AmountIInt<>0
	Group By a.Doc,a.DocLet,a.DocPto,a.DocNum,a.AmountIInt,a.DocID
	Having a.AmountIInt<>SUM(c.AmountTax)

Select a.DocID,AmountFac=isnull(c.AmountIva,0)+isnull(c.AmountPIva,0)+
	isnull(c.AmountPibr,0)+isnull(c.AmountPMun,0)+
	isnull(c.AmountIInt,0)+isnull(c.AmountOTri,0),
	AmountTax=SUM(a.AmountTax)
	From acc.TaxBook a
	Left Outer Join acc.Taxes b On a.TaxID=b.TaxID
	Left Outer Join pur.Invoices c On a.DocID=c.DocID 
	Where b.TaxGroupID=2
	Group By a.DocID,c.AmountIva,c.AmountPIva,c.AmountPIBr,
		c.AmountIInt,c.AmountPMun,c.AmountOTri
	Having isnull(c.AmountIva,0)+isnull(c.AmountPIva,0)+
		isnull(c.AmountPibr,0)+isnull(c.AmountPMun,0)+
		isnull(c.AmountIInt,0)+isnull(c.AmountOTri,0)<>SUM(a.AmountTax)
GO




