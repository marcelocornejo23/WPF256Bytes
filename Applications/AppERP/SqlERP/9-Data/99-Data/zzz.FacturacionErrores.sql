Select a.DocID,a.DocDate,a.CustomerID,b.Name,a.Amount,
	Detalle=a.AmountGrav+a.AmountIva+a.AmountNGra+a.AmountPIva+a.AmountPIBr+a.AmountPMun+a.AmountOTri,
	Diferencia=a.Amount-(a.AmountGrav+a.AmountIva+a.AmountNGra+a.AmountPIva+a.AmountPIBr+a.AmountPMun+a.AmountOTri)
	From sal.Invoices a
	Left Outer Join sal.Customers b On a.CustomerID=b.CustomerID
	Where a.Amount<>a.AmountGrav+a.AmountIva+a.AmountNGra+a.AmountPIva+a.AmountPIBr+a.AmountPMun+a.AmountOTri




Select a.DocID,a.DocDate,a.SupplierID,b.Name,a.FacTypeID,a.InvTypeID,a.Amount,
	Detalle=a.AmountGrav+a.AmountIva+a.AmountNGra+a.AmountPIva+a.AmountPIBr+a.AmountPMun+a.AmountOTri,
	Diferencia=a.Amount-(a.AmountGrav+a.AmountIva+a.AmountNGra+a.AmountPIva+a.AmountPIBr+a.AmountPMun+a.AmountOTri)
	From pur.Invoices a
	Left Outer Join pur.Suppliers b On a.SupplierID=b.SupplierID
	Where a.Amount<>a.AmountGrav+a.AmountIva+a.AmountNGra+a.AmountPIva+a.AmountPIBr+a.AmountPMun+a.AmountOTri
		--and a.DocNum=86183