Select a.SupplierID,b.Name,f.LaboratoryID,g.Name
From ERPBosch.Purchasing.Receivings a
Left Outer Join ERPBosch.Purchasing.Suppliers b On a.SupplierID=b.SupplierID
Left Outer Join ERPBosch.Purchasing.ReceivingsDetails e On a.DocID=e.DocID 
Left Outer Join ERPBosch.Products.Products f On e.ProductID=f.ProductID
Left Outer Join ERPBosch.AlfaBeta.Laboratories g On f.LaboratoryID=g.LaboratoryID
Where a.SupplierID in (Select SupplierID From ERPBosch.Purchasing.Suppliers
	Where Name like 'DISPROFARMA%')
Group By a.SupplierID,b.Name,f.LaboratoryID,g.Name
Order By b.Name 
	