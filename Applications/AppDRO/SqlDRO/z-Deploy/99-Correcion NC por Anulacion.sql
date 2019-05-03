-- FACTURAS PENDIENTES DE NOTAS DE CREDITO POR ANULACION
select * from sal.invoices where 
TmpNum In (5911,5982,6011,6013,6043,6044,6046,6050,6051,6053,6054,6055,6056,6064,6065,6066,6133,6183,6189,6193,6204,6208,6209,6223,6279,6299,6326,6344,6346,6347,6392,6427,6455,6559,6627,6658,6683,6702,6754,6755,6756,6760,6795,6806,6833,6862,6868,6885,6898,6914,6943,6955,6960,7031,7070,7073,7090,7144,7191,7211,7245,7268,7301,7330,7343,7362,7384) 
And StdID<>'C' And Amount>0

-- NOTAS DE CREDITOS CANCELANDO FACTURAS
Select b.Doc,b.DocPto,b.DocNum,b.Amount,
	DocAccount=c.Doc,c.AmountDoc,d.StdID,d.StdDocID,d.DocNum
From sal.InvDesDetail a
Left Outer Join sal.Invoices b On a.DocID=b.DocID
Left Outer Join sal.Accounts c On substring(a.Description,25,15)=c.Doc
Left Outer Join sal.Invoices d On c.DocID=d.DocID
Where substring(a.Description,1,23)='CANCELACION COMPROBANTE'
Order By c.Doc 

-- NOTAS DE CREDITOS CANCELANDO FACTURAS SIN MARCA DE CANCELADO
Select b.Doc,b.DocPto,b.DocNum,b.Amount,
	DocAccount=c.Doc,c.AmountDoc,d.StdID,d.StdDocID
From sal.InvDesDetail a
Left Outer Join sal.Invoices b On a.DocID=b.DocID
Left Outer Join sal.Accounts c On substring(a.Description,25,15)=c.Doc
Left Outer Join sal.Invoices d On c.DocID=d.DocID
Where substring(a.Description,1,23)='CANCELACION COMPROBANTE'
	and d.StdID<>'C'
Order By c.Doc 

-- FACTURAS CON NC REPETIDAS
Select DocID,DocAccount,REPETIDAS=count(docnum)
From 
(Select b.Doc,b.DocPto,b.DocNum,b.Amount,DocAccount=c.Doc,c.AmountDoc,c.DocID
From sal.InvDesDetail a
Left Outer Join sal.Invoices b On a.DocID=b.DocID
Left Outer Join sal.Accounts c On substring(a.Description,25,15)=c.Doc
Where substring(a.Description,1,23)='CANCELACION COMPROBANTE') a
Group By DocAccount,DocID
Having count(docnum)>1

-- NC REPETIDAS
Select b.DocID,b.DocDate,b.Doc,b.DocPto,b.DocNum,b.Amount,DocAccount=c.Doc,c.AmountDoc,
	b.StdID,b.StdDocID,d.StdID,d.StdDocID,d.DocID
From sal.InvDesDetail a
Left Outer Join sal.Invoices b On a.DocID=b.DocID
Left Outer Join sal.Accounts c On substring(a.Description,25,15)=c.Doc
Left Outer Join sal.Invoices d On c.DocID=d.DocID
Where substring(a.Description,1,23)='CANCELACION COMPROBANTE'
	and c.Doc In (Select DocAccount From 
	(Select b.Doc,b.DocPto,b.DocNum,b.Amount,DocAccount=c.Doc,c.AmountDoc
	From sal.InvDesDetail a
	Left Outer Join sal.Invoices b On a.DocID=b.DocID
	Left Outer Join sal.Accounts c On substring(a.Description,25,15)=c.Doc
	Where substring(a.Description,1,23)='CANCELACION COMPROBANTE') a
	Group By DocAccount
	Having count(docnum)>1)
Order By c.Doc 

-- FACTURAS QUE NO DEBEN HACERSE CREDITOS
select * from sal.invoices where 
TmpNum In (5911,5982,6011,6013,6043,6044,6046,6050,6051,6053,6054,6055,6056,6064,6065,6066,6133,6183,6189,6193,6204,6208,6209,6223,6279,6299,6326,6344,6346,6347,6392,6427,6455,6559,6627,6658,6683,6702,6754,6755,6756,6760,6795,6806,6833,6862,6868,6885,6898,6914,6943,6955,6960,7031,7070,7073,7090,7144,7191,7211,7245,7268,7301,7330,7343,7362,7384) 
And StdID<>'C' And Amount>0
and DocID in 
(Select DocID From 
	(Select b.Doc,b.DocPto,b.DocNum,b.Amount,DocAccount=c.Doc,c.AmountDoc,c.DocID
	From sal.InvDesDetail a
	Left Outer Join sal.Invoices b On a.DocID=b.DocID
	Left Outer Join sal.Accounts c On substring(a.Description,25,15)=c.Doc
	Where substring(a.Description,1,23)='CANCELACION COMPROBANTE') a
	Group By DocAccount,DocID
	Having count(docnum)>1)

Update sal.Invoices Set StdID='C',StdDocID=19637,UpdUser='MC',UpdDate=getdate() From sal.Invoices Where DocID=19246
Update sal.Invoices Set StdID='C',StdDocID=19353,UpdUser='MC',UpdDate=getdate() From sal.Invoices Where DocID=19312
Update sal.Invoices Set StdID='C',StdDocID=19434,UpdUser='MC',UpdDate=getdate() From sal.Invoices Where DocID=19350
Update sal.Invoices Set StdID='C',StdDocID=19435,UpdUser='MC',UpdDate=getdate() From sal.Invoices Where DocID=19380
Update sal.Invoices Set StdID='C',StdDocID=19680,UpdUser='MC',UpdDate=getdate() From sal.Invoices Where DocID=19557
Update sal.Invoices Set StdID='C',StdDocID=19681,UpdUser='MC',UpdDate=getdate() From sal.Invoices Where DocID=19588
Update sal.Invoices Set StdID='C',StdDocID=19782,UpdUser='MC',UpdDate=getdate() From sal.Invoices Where DocID=19768
Update sal.Invoices Set StdID='C',StdDocID=19880,UpdUser='MC',UpdDate=getdate() From sal.Invoices Where DocID=19879
GO





