--334 FACTURAS INFORMADAS AL SNT
Select Distinct b.DocID,
	b.DocDate,b.Doc,b.SucNo,b.DocNo,b.DocType,b.CustomerID,b.LogAgentID
From [MTSBosch].[Trace].[AnmatTransc] a
Left Outer Join [ERPBosch].[Sales].[Invoices] b On a.DocID=b.DocID
Left Outer Join [256DRO].[sal].[Invoices] c On b.Doc=c.Doc
	and b.SucNo=c.DocPto and b.DocNo=c.DocPto
Left Outer Join [ERPBosch].[Sales].[InvoiceDetails] d On b.DocID=d.DocID
Where a.Doc='FV' and a.DocID=b.DocID and a.State<>'A' and a.ErrMsg=''
	and c.DocID is null and d.DocID is not null 
Order By b.DocDate

-- 303 FACTURAS REALES ANTERIORES AL 20151003
Select Distinct b.DocID,
	b.DocDate,b.Doc,b.SucNo,b.DocNo,b.DocType,b.CustomerID,b.LogAgentID,e.nro,e.fec,e.cod
From [MTSBosch].[Trace].[AnmatTransc] a
Left Outer Join [ERPBosch].[Sales].[Invoices] b On a.DocID=b.DocID
Left Outer Join [256DRO].[sal].[Invoices] c On b.Doc=c.Doc
	and b.SucNo=c.DocPto and b.DocNo=c.DocPto
Left Outer Join [ERPBosch].[Sales].[InvoiceDetails] d On b.DocID=d.DocID
Left Outer Join [256DBF].[dbf].[cliCtcBOS] e On e.COM='FC'
	and b.docno=e.nro and b.CustomerID=e.cod
	and year(b.DocDate)=year(e.fec) 
Where a.Doc='FV' and a.DocID=b.DocID and a.State<>'A' and a.ErrMsg=''
	and c.DocID is null and d.DocID is not null 
	and e.nro is not null and e.nro>0
Order By b.DocDate

-- 30 CARGADAS COMO FACTURAS SIENDO APARENTEMENTE REMITOS
Select Distinct b.DocID,
	b.DocDate,b.Doc,b.SucNo,b.DocNo,b.DocType,b.CustomerID,b.LogAgentID
From [MTSBosch].[Trace].[AnmatTransc] a
Left Outer Join [ERPBosch].[Sales].[Invoices] b On a.DocID=b.DocID
Left Outer Join [256DRO].[sal].[Invoices] c On b.Doc=c.Doc
	and b.SucNo=c.DocPto and b.DocNo=c.DocPto
Left Outer Join [ERPBosch].[Sales].[InvoiceDetails] d On b.DocID=d.DocID
Left Outer Join [256DBF].[dbf].[cliCtcBOS] e On e.COM='FC'
	and b.docno=e.nro and b.CustomerID=e.cod
	and year(b.DocDate)=year(e.fec) 
Left Outer Join [256DRO].[sal].[DispatchNotes] f On b.sucno=f.DocPto
	and b.DocNo=f.DocNum and year(b.DocDate)=year(f.DocDate)
Where a.Doc='FV' and a.DocID=b.DocID and a.State<>'A' and a.ErrMsg=''
	and c.DocID is null and d.DocID is not null 
	and e.nro is null and f.DocID is null
Order By b.DocDate

-- 1 CARGADAS COMO FACTURAS SIENDO APARENTEMENTE REMITOS PERO QUE YA SE ENCUENTRAN REGISTRADOS
Select Distinct b.DocID,
	b.DocDate,b.Doc,b.SucNo,b.DocNo,b.DocType,b.CustomerID,b.LogAgentID,f.DocNum,f.docpto,f.customerid,f.LogAgentID,f.DocDate,f.docid
From [MTSBosch].[Trace].[AnmatTransc] a
Left Outer Join [ERPBosch].[Sales].[Invoices] b On a.DocID=b.DocID
Left Outer Join [256DRO].[sal].[Invoices] c On b.Doc=c.Doc
	and b.SucNo=c.DocPto and b.DocNo=c.DocPto
Left Outer Join [ERPBosch].[Sales].[InvoiceDetails] d On b.DocID=d.DocID
Left Outer Join [256DBF].[dbf].[cliCtcBOS] e On e.COM='FC'
	and b.docno=e.nro and b.CustomerID=e.cod
	and year(b.DocDate)=year(e.fec) 
Left Outer Join [256DRO].[sal].[DispatchNotes] f On b.sucno=f.DocPto
	and b.DocNo=f.DocNum and year(b.DocDate)=year(f.DocDate)
Left Outer Join [256DRO].[sal].[DispatchNotesDetail] g On f.DocID=g.DocID
	and d.ItemID=g.SerialID
Where a.Doc='FV' and a.DocID=b.DocID and a.State<>'A' and a.ErrMsg=''
	and c.DocID is null and d.DocID is not null 
	and e.nro is null and f.DocID is not null
	and g.docid is null
Order By b.DocDate
