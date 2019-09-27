IF EXISTS(SELECT 1 from sys.views where name='vIvaCompras' and type='v')
	DROP VIEW [acc].[vIvaCompras]
IF EXISTS(SELECT 1 from sys.views where name='vIvaVentas' and type='v')
	DROP VIEW [acc].[vIvaVentas]
GO

Create View [acc].[vIvaCompras]
As
Select Periodo=str(year(a.RegDate),4)+Right('00'+Convert(varchar(2),month(a.RegDate)),2),
	FechaReg=a.RegDate,FechaDoc=a.DocDate,
	Comprobante=a.Doc+a.DocLet+
		Right('00000'+Convert(varchar(5),a.DocPto),5)+
		Right('00000000'+Convert(varchar(8),a.DocNum),8),
	Codigo=a.SupplierID,RazonSocial=case when b.TaxName<>'' then b.TaxName else b.Name end,
	b.Cuit,Iva=ISNULL(c.Name,''),
	PercepcionIva=case when a.Doc='NC' then a.AmountPIva*-1 else a.AmountPIva end,
	PercepcionIBr=case when a.Doc='NC' then a.AmountPIbr*-1 else a.AmountPIBr end,
	PercepcionMun=case when a.Doc='NC' then a.AmountPMun*-1 else a.AmountPMun end,
	ImpuestoInt=case when a.Doc='NC' then a.AmountIInt*-1 else a.AmountIInt end,
	NoGravado=case when a.Doc='NC' then a.AmountNGra*-1 else a.AmountNGra end,
	OtrosTributos=case when a.Doc='NC' then a.AmountOTri*-1 else a.AmountOTri end,
	Gravado=isnull(case when a.Doc='NC' then e.AmountGrav*-1 else e.AmountGrav end,0),
	TasaIva=isnull(e.Tasa,0),
	ImporteIva=isnull(case when a.Doc='NC' then e.AmountTax*-1 else e.AmountTax end,0),
	GravDif=isnull(case when a.Doc='NC' then f.AmountGrav*-1 else f.AmountGrav end,0),
	TasaDif=isnull(f.Tasa,0),
	ImpIvaDif=isnull(case when a.Doc='NC' then f.AmountTax*-1 else f.AmountTax end,0),
	a.IvaTasas,
	Total=case when a.Doc='NC' then a.Amount*-1 else a.Amount end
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
	Where a.StdID<>'A'
GO



Create View [acc].[vIvaVentas]
As
Select Periodo=str(year(a.DocDate),4)+Right('00'+Convert(varchar(2),month(a.DocDate)),2),
	FechaReg=a.DocDate,FechaDoc=a.DocDate,
	Comprobante=a.Doc+a.DocLet+
		Right('00000'+Convert(varchar(5),a.DocPto),5)+
		Right('00000000'+Convert(varchar(8),a.DocNum),8),
	Codigo=a.CustomerID,RazonSocial=case when b.TaxName<>'' then b.TaxName else b.Name end,
	b.Cuit,Iva=ISNULL(c.Name,''),
	PercepcionIva=case when a.Doc='NC' then a.AmountPIva*-1 else a.AmountPIva end,
	PercepcionIBr=case when a.Doc='NC' then a.AmountPIbr*-1 else a.AmountPIBr end,
	PercepcionMun=case when a.Doc='NC' then a.AmountPMun*-1 else a.AmountPMun end,
	ImpuestoInt=case when a.Doc='NC' then a.AmountIInt*-1 else a.AmountIInt end,
	NoGravado=case when a.Doc='NC' then a.AmountNGra*-1 else a.AmountNGra end,
	OtrosTributos=case when a.Doc='NC' then a.AmountOTri*-1 else a.AmountOTri end,
	Gravado=isnull(case when a.Doc='NC' then e.AmountGrav*-1 else e.AmountGrav end,0),
	TasaIva=isnull(e.Tasa,0),
	ImporteIva=isnull(case when a.Doc='NC' then e.AmountTax*-1 else e.AmountTax end,0),
	GravDif=isnull(case when a.Doc='NC' then f.AmountGrav*-1 else f.AmountGrav end,0),
	TasaDif=isnull(f.Tasa,0),
	ImpIvaDif=isnull(case when a.Doc='NC' then f.AmountTax*-1 else f.AmountTax end,0),
	a.IvaTasas,
	Total=case when a.Doc='NC' then a.Amount*-1 else a.Amount end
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
	Where a.StdID<>'A'
GO
