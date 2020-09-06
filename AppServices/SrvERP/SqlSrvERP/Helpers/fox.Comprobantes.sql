--FOX INGRESOS
Select distinct
	FECHA=convert(date,a.DocDate),INGRESO=a.DocNo,
	ID=b.ProductID,PROUCTO=c.Name,PRESENTACION=c.Detail,
	LOTE=d.Batch,VTO=d.ExpDate,CANTIDAD=b.QtyIng,
	BARCODE=case when e.gtin is null then c.BarCode else substring(e.gtin,2,13) end,
	GTIN=case when e.gtin is null then c.gtin else e.gtin end,
	c.LaboratoryID,LABORATORIO=isnull(f.Name,''),c.drugid,DROGA=isnull(g.Name,'')
From [ERPBosch].[Purchasing].[Receivings] a
Left Outer Join [ERPBosch].[Purchasing].[ReceivingDetails] b On a.DocID=b.DocID
Left Outer Join [ERPBosch].[Products].[Products] c On b.ProductID=c.ProductID
Left Outer Join [ERPBosch].[Products].[Batchs] d On b.BatchID=d.BatchID
Left Outer Join [MTSBosch].[Trace].[AnmatTransc] e On e.Doc='IC'
	and a.DocID=e.DocID and b.ProductID=e.ProductID and b.BatchID=e.BatchID
Left Outer Join [ERPBosch].[AlfaBeta].[Laboratories] f On c.LaboratoryID=f.LaboratoryID
Left Outer Join [ERPBosch].[AlfaBeta].[Drugs] g On c.DrugID=g.DrugID
Where a.State<>'A'

--FOX REMITOS 53256
Select distinct
	FECHA=convert(date,a.DocDate),PTORTO=a.SucNo,REMITO=a.DocNo,
	FACTURA=isnull(k.Doc,''),
	ID=b.ProductID,PROUCTO=c.Name,PRESENTACION=c.Detail,
	LOTE=d.Batch,VTO=d.ExpDate,CANTIDAD=sum(b.Quantity),
	BARCODE=case when e.gtin is null then c.BarCode else substring(e.gtin,2,13) end,
	GTIN=case when e.gtin is null then c.gtin else e.gtin end,
	c.laboratoryid,LABORATORIO=isnull(f.Name,''),c.drugid,DROGA=isnull(g.Name,'')
From [ERPBosch].[Sales].[Remits] a
Left Outer Join [ERPBosch].[Sales].[RemitDetails] b On a.DocID=b.DocID
Left Outer Join [ERPBosch].[Products].[Products] c On b.ProductID=c.ProductID
Left Outer Join [ERPBosch].[Products].[Batchs] d On b.BatchID=d.BatchID
Left Outer Join [MTSBosch].[Trace].[AnmatTransc] e On e.Doc='RV'
	and a.DocID=e.DocID and b.ItemID=e.ItemID
Left Outer Join [ERPBosch].[AlfaBeta].[Laboratories] f On c.LaboratoryID=f.LaboratoryID
Left Outer Join [ERPBosch].[AlfaBeta].[Drugs] g On c.DrugID=g.DrugID
Left Outer Join [256DRO].[sal].[DispatchNotes] h On a.SucNo=h.DocPto and a.DocNo=h.DocNum
Left Outer Join [256DRO].[sal].[InvDesProds] i On h.DocID=i.DisID
Left Outer Join [256DRO].[sal].[Invoices] j On i.DocID=j.DocID and j.Doc='FC'
Left Outer Join [256DRO].[sal].[Accounts] k On j.DocID=k.DocID
Where a.State<>'A' and b.ProductID is not null
Group By a.DocDate,a.SucNo,a.DocNo,b.ProductID,c.Name,c.Detail,
	d.Batch,d.ExpDate,c.BarCode,c.GTIN,e.gtin,
	c.laboratoryid,c.drugid,f.Name,g.Name,k.Doc

--FACTURAS CLIPPER
Select FECHA=convert(date,a.DocDate),PTOVTA=a.DocPto,FACTURA=a.DocNum,
	PTORTO=isnull(c.DocPto,0),REMITO=isnull(c.DocNum,0),
	ID=b.ProductID,b.ProdDesc,
	b.LaboratoryID,b.LaboratoryName,b.DrugID,b.DrugName,
	LOTE=b.Batch,VTO=b.ExpDate,CANTIDAD=b.Quantity,UNIDADES=b.Units
From [256DRO].[sal].[Invoices] a
Left Outer Join [256DRO].[sal].[InvDesProds] b On a.DocID=b.DocID
Left Outer Join [256DRO].[sal].[DispatchNotes] c On b.DisID=c.DocID
Where a.Doc='FC' and b.DocID is not null




