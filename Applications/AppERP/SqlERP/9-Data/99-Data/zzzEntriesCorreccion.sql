Update acc.Entries
	Set EntDate=z.RegDate,EntDesc=z.EntDesc,SubDiaID=1
	From acc.Entries y,
	(Select EntDesc=a.Doc+a.DocLet+
		Right('00000'+Convert(varchar(5),a.DocPto),5)+
		Right('00000000'+Convert(varchar(8),a.DocNum),8)+
		' ('+Right('00000'+Convert(varchar(5),a.SupplierID),5)+') '+b.Name,
		a.RegDate,a.DocID 
		From pur.Invoices a
		Left Outer Join pur.Suppliers b On a.SupplierID=b.SupplierID) z
	Where y.DocID=z.DocID 
GO
Update acc.Entries
	Set EntDate=z.DocDate,EntDesc=z.EntDesc,SubDiaID=3
	From acc.Entries y,
	(Select EntDesc=a.Doc+a.DocLet+
		Right('00000'+Convert(varchar(5),a.DocPto),5)+
		Right('00000000'+Convert(varchar(8),a.DocNum),8)+
		' ('+Right('00000'+Convert(varchar(5),a.CustomerID),5)+') '+b.Name,
		a.DocDate,a.DocID 
		From sal.Invoices a
		Left Outer Join sal.Customers b On a.CustomerID=b.CustomerID) z
	Where y.DocID=z.DocID 
GO
