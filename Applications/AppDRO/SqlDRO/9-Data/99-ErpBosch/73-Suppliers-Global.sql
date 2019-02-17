Update ERPBosch.Purchasing.Suppliers
	Set Name='GLOBAL FARM S.A. (PHOENIX-MSD)'
	From ERPBosch.Purchasing.Suppliers
	Where SupplierID=415
Update ERPBosch.Purchasing.Suppliers
	Set Name='GLOBAL FARM S.A.(GLAXO-RAFFO)'
	From ERPBosch.Purchasing.Suppliers
	Where SupplierID=235            	
Update ERPBosch.Purchasing.Receivings
	Set SupplierID=419,SuppInvID=419
	From ERPBosch.Purchasing.Receivings
	Where DocID in (Select a.DocID
		From ERPBosch.Purchasing.Receivings a
		Left Outer Join ERPBosch.Purchasing.ReceivingsDetails e On a.DocID=e.DocID 
		Left Outer Join ERPBosch.Products.Products f On e.ProductID=f.ProductID
		Where a.SupplierID in (Select SupplierID From ERPBosch.Purchasing.Suppliers
			Where Name like 'GLOBAL%')
			and f.LaboratoryID=824
		Group By a.DocID)
Update ERPBosch.Purchasing.Receivings
	Set SupplierID=415,SuppInvID=415
	From ERPBosch.Purchasing.Receivings
	Where DocID in (Select a.DocID
		From ERPBosch.Purchasing.Receivings a
		Left Outer Join ERPBosch.Purchasing.ReceivingsDetails e On a.DocID=e.DocID 
		Left Outer Join ERPBosch.Products.Products f On e.ProductID=f.ProductID
		Where a.SupplierID in (Select SupplierID From ERPBosch.Purchasing.Suppliers
			Where Name like 'GLOBAL%')
			and f.LaboratoryID=803
		Group By a.DocID)		
GO		