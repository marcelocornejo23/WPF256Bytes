--2 REMITOS NO GRABADOS 2-13697 17/02/16 Y 2-37541 06/04/17
Select a.*
From [MTSBosch].[Trace].[AnmatTransc] a
Left Outer Join [ERPBosch].[Sales].[Remits] b On a.DocID=b.DocID
Where a.Doc='RV' and a.State<>'A' and a.ErrMsg=''
	and b.docid is null

--10 SERIES NO GRABADAS FACTURA 138137 30/03/12
Select a.*
From [MTSBosch].[Trace].[AnmatTransc] a
Left Outer Join [ERPBosch].[Sales].[Invoices] b On a.DocID=b.DocID
Where a.Doc='FV' and a.State<>'A' and a.ErrMsg=''
	and b.docid is null

--0 PEDIDOS FACTURADOS SIN REMITO O FACTURA
Select a.DocID,a.CreDate,a.DocType,b.*
From [ERPBosch].[Sales].[Orders] a
Left Outer Join [ERPBosch].[Sales].[OrderDetails] b On a.DocID=b.DocID
Left Outer Join [ERPBosch].[Sales].[RemitDetails] c On a.DocID=c.OrdID 
Left Outer Join [ERPBosch].[Sales].[InvoiceDetails] d On a.DocID=d.OrdID 
Where a.State='X' 
	and case when a.DocType>2 and c.DocID is null then 1 
		when a.DocType<3 and d.DocID is null then 1 else 0 end=1

--2 PEDIDOS SIN CANCELAR INVOICES DOCID 141 Y 311
Select Distinct a.DocID,a.CreDate,a.DocType,g.DocID,y.DocID,
	b.ProductID,b.QtyOrd,b.QtyInv,
	Doc=case when a.DocType<3 then 'FC' else 'RV' end,
	DocPto=case when a.DocType<3 then f.SucNo else e.SucNo end,
	DocNum=case when a.DocType<3 then f.DocNo else e.DocNo end
From [ERPBosch].[Sales].[Orders] a
Left Outer Join [ERPBosch].[Sales].[OrderDetails] b On a.DocID=b.DocID
Left Outer Join [ERPBosch].[Sales].[RemitDetails] c On a.DocID=c.OrdID 
Left Outer Join [ERPBosch].[Sales].[InvoiceDetails] d On a.DocID=d.OrdID 
Left Outer Join [ERPBosch].[Sales].[Remits] e On c.DocID=e.DocID
Left Outer Join [ERPBosch].[Sales].[Invoices] f On d.DocID=f.DocID
Left Outer Join [MTSBosch].[Trace].[AnmatTransc] g On g.Doc='FV'
	and f.DocID=g.DocID 
	--and g.State<>'A' and g.ErrMsg=''
Left Outer Join [256DRO].[sal].[Invoices] y On f.SucNo=y.DocPto
	and f.DocNo=y.DocNum 
Left Outer Join [256DRO].[sal].[Orders] z On a.DocID=z.DocID
Where a.State='X' and z.StdID<>'X'

--334 FACTURAS INFORMADAS AL SNT
Select Distinct b.DocID,b.Doc,b.SucNo,b.DocNo
From [MTSBosch].[Trace].[AnmatTransc] a
Left Outer Join [ERPBosch].[Sales].[Invoices] b On a.DocID=b.DocID
Where a.Doc='FV' and a.State<>'A' and a.ErrMsg=''
	and b.DocID is not null

--303 VINCULADAS CON FACTURAS
Select Distinct b.DocID,
	b.DocDate,b.Doc,b.SucNo,b.DocNo,b.DocType,b.CustomerID,b.LogAgentID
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
	and c.DocID is null 
	and d.DocID is not null 
	and e.cod is not null
Order By b.DocDate

Create Table [erp].[Facturas]
(
	DocTyp char(2) default('RV'),
	DocPto int not null,
	DocNum int not null,
	DocID int not null,
	DocDate datetime not null,
	Doc char(2) not null,
	SucNo int not null,
	DocNo int not null,
	CustomerID int not null,
	LogAgentID int not null,
	Constraint [PK_erp.Facturas] Primary Key Clustered 
	(DocPto ASC, DocNum ASC)
)
GO

Delete From [erp].[Facturas]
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

--32 registros
Select * From [erp].[Facturas]
GO

