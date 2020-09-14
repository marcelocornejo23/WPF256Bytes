Delete From [erp].[Facturas]
--32
Insert Into [erp].[Facturas]
	(DocPto,DocNum,DocID,DocDate,Doc,SucNo,DocNo,CustomerID,LogAgentID)
	Select Distinct DocPto=Convert(int,substring(Convert(char(4),
		year(b.DocDate)),3,2)+Right('00'+Convert(varchar(2),b.SucNo),2)),
		DocNum=case when b.DocNo=0 then 100 else b.DocNo end,
		b.DocID,b.DocDate,b.Doc,b.SucNo,b.DocNo,
		b.CustomerID,b.LogAgentID
	From [MTSBosch].[Trace].[AnmatTransc] a
	Left Outer Join [ERPBosch].[Sales].[Invoices] b On a.DocID=b.DocID
	Left Outer Join [256DRO].[sal].[Invoices] c On b.Doc=c.Doc
		and b.SucNo=c.DocPto and b.DocNo=c.DocPto
	Left Outer Join [ERPBosch].[Sales].[InvoiceDetails] d On b.DocID=d.DocID
	Left Outer Join [256DBF].[dbf].[cliCTCBOS] e On b.Doc=e.COM
		and b.DocNo=e.nro and b.CustomerID=e.cod
		and year(b.DocDate)=year(e.fec)
	Where a.Doc='FV' and a.DocID=b.DocID 
		and a.State<>'A' and a.ErrMsg=''
		and b.DocID is not null
		and c.DocID is null and d.DocID is not null 
		and e.cod is null
	Union
	Select Distinct DocPto=Convert(int,substring(Convert(char(4),
		year(b.DocDate)),3,2)+Right('00'+Convert(varchar(2),b.SucNo),2)),
		DocNum=case when b.DocNo=0 then 1 else b.DocNo end,
		b.DocID,b.DocDate,b.Doc,b.SucNo,b.DocNo,
		b.CustomerID,b.LogAgentID
	From [MTSBosch].[Trace].[AnmatTransc] a
	Left Outer Join [ERPBosch].[Sales].[Invoices] b On a.DocID=b.DocID
	Left Outer Join [256DRO].[sal].[Invoices] c On b.Doc=c.Doc
		and b.SucNo=c.DocPto and b.DocNo=c.DocPto
	Left Outer Join [ERPBosch].[Sales].[InvoiceDetails] d On b.DocID=d.DocID
	Left Outer Join [256DBF].[dbf].[cliCTCBOS] e On b.Doc=e.COM
		and b.DocNo=e.nro and b.CustomerID=e.cod
		and year(b.DocDate)=year(e.fec)
	Where b.DocID in (141,311)
GO
