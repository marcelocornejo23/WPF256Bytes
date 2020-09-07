Select Distinct b.DocID,
	b.DocDate,b.Doc,b.SucNo,b.DocNo,b.DocType,b.CustomerID,b.LogAgentID
From [MTSBosch].[Trace].[AnmatTransc] a
Left Outer Join [ERPBosch].[Sales].[Invoices] b On a.DocID=b.DocID
Left Outer Join [256DRO].[sal].[Invoices] c On b.Doc=c.Doc
	and b.SucNo=c.DocPto and b.DocNo=c.DocPto
Left Outer Join [ERPBosch].[Sales].[InvoiceDetails] d On b.DocID=d.DocID
Where a.Doc='FV' and a.DocID=b.DocID
	and c.DocID is null and d.DocID is not null
Order By b.DocDate

Select Distinct b.DocID,
	b.DocDate,b.Doc,b.SucNo,b.DocNo,b.DocType,b.CustomerID,b.LogAgentID,e.DocPto,e.DocNum,e.CustomerID,e.LogAgentID,e.DocDate
From [MTSBosch].[Trace].[AnmatTransc] a
Left Outer Join [ERPBosch].[Sales].[Invoices] b On a.DocID=b.DocID
Left Outer Join [256DRO].[sal].[Invoices] c On b.Doc=c.Doc
	and b.SucNo=c.DocPto and b.DocNo=c.DocPto
Left Outer Join [ERPBosch].[Sales].[InvoiceDetails] d On b.DocID=d.DocID
Left Outer Join [256DRO].[sal].[DispatchNotes] e On b.sucno=e.DocPto
	and b.DocNo=e.DocNum and year(b.DocDate)=year(e.DocDate)
Where a.Doc='FV' and a.DocID=b.DocID
	and c.DocID is null and d.DocID is not null
	and e.DocID is not null


--select * from pro.ProdSerials where serialid=100010580