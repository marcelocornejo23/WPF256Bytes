Select RegDate=a.RegDate,a.DocDate,a.Doc,a.DocLet,a.DocPto,a.DocNum,
	EntityID=a.SupplierID,EntityName=case when b.TaxName<>'' then b.TaxName else b.Name end,
	b.Cuit,Iva=ISNULL(c.Name,''),
	a.AmountPIva,a.AmountPIBr,a.AmountPMun,a.AmountIInt,a.AmountNGra,a.AmountOTri,
	e.AmountGrav,e.AmountTax,e.Tasa,a.Amount,a.IvaTasas
	From pur.Invoices a
	Left Outer Join pur.Suppliers b On a.SupplierID=b.SupplierID
	Left Outer Join acc.Iva c On b.IvaID=c.IvaID
	Left Outer Join acc.Taxes d On d.TaxGroupID=2 and d.TaxTypeID=1
	Left Outer Join acc.TaxBook e On a.DocID=e.DocID
		and d.TaxID=e.TaxID 
	Where a.IvaTasas>2


Select RegDate=a.RegDate,a.DocDate,a.Doc,a.DocLet,a.DocPto,a.DocNum,
	Codigo=a.SupplierID,RazonSocial=case when b.TaxName<>'' then b.TaxName else b.Name end,
	b.Cuit,Iva=ISNULL(c.Name,''),
	PercepcionIva=a.AmountPIva,PercepcionIBr=a.AmountPIBr,PercepcionMun=a.AmountPMun,
	ImpuestoInt=a.AmountIInt,NoGravado=a.AmountNGra,OtrosTributos=a.AmountOTri,
	Gravado=isnull(e.AmountGrav,0),TasaIva=isnull(e.Tasa,0),ImporteIva=isnull(e.AmountTax,0),
	GravDif=isnull(f.AmountGrav,0),TasaDif=isnull(f.Tasa,0),ImpIvaDif=isnull(f.AmountTax,0),
	a.IvaTasas,Total=a.Amount
	From pur.Invoices a
	Left Outer Join pur.Suppliers b On a.SupplierID=b.SupplierID
	Left Outer Join acc.Iva c On b.IvaID=c.IvaID
	Left Outer Join acc.Taxes d On d.TaxGroupID=2 and d.TaxTypeID=1
	Left Outer Join acc.TaxBook e On a.DocID=e.DocID
		and d.TaxID=e.TaxID 
		and e.Tasa In (Select Tasa From acc.IvaTasas Where IvaBookGral=1)
	Left Outer Join acc.TaxBook f On a.DocID=f.DocID
		and d.TaxID=f.TaxID 
		and f.Tasa not In (Select Tasa From acc.IvaTasas Where IvaBookGral=1)
	Where a.StdID<>'A' --and a.IvaTasas>1

Select RegDate=a.DocDate,a.DocDate,a.Doc,a.DocLet,a.DocPto,a.DocNum,
	Codigo=a.CustomerID,RazonSocial=case when b.TaxName<>'' then b.TaxName else b.Name end,
	b.Cuit,Iva=ISNULL(c.Name,''),
	PercepcionIva=a.AmountPIva,PercepcionIBr=a.AmountPIBr,PercepcionMun=a.AmountPMun,
	ImpuestoInt=a.AmountIInt,NoGravado=a.AmountNGra,OtrosTributos=a.AmountOTri,
	Gravado=isnull(e.AmountGrav,0),TasaIva=isnull(e.Tasa,0),ImporteIva=isnull(e.AmountTax,0),
	GravDif=isnull(f.AmountGrav,0),TasaDif=isnull(f.Tasa,0),ImpIvaDif=isnull(f.AmountTax,0),
	a.IvaTasas,Total=a.Amount
	From sal.Invoices a
	Left Outer Join sal.Customers b On a.CustomerID=b.CustomerID
	Left Outer Join acc.Iva c On b.IvaID=c.IvaID
	Left Outer Join acc.Taxes d On d.TaxGroupID=1 and d.TaxTypeID=1
	Left Outer Join acc.TaxBook e On a.DocID=e.DocID
		and d.TaxID=e.TaxID 
		and e.Tasa In (Select Tasa From acc.IvaTasas Where IvaBookGral=1)
	Left Outer Join acc.TaxBook f On a.DocID=f.DocID
		and d.TaxID=f.TaxID 
		and f.Tasa not In (Select Tasa From acc.IvaTasas Where IvaBookGral=1)
	Where a.StdID<>'A' --and a.IvaTasas>1

