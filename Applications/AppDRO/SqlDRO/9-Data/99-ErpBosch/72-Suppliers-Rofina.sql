Update ERPBosch.Purchasing.Suppliers
	Set Name='ROFINA S.A.I.C.F.(ROCHE-GP)'
	From ERPBosch.Purchasing.Suppliers
	Where SupplierID=239	
Update ERPBosch.Purchasing.Suppliers
	Set Name='ROFINA S.A.I.C.F.(RAYMOS-MAX VISION)'
	From ERPBosch.Purchasing.Suppliers
	Where SupplierID=358	
Update ERPBosch.Purchasing.Receivings
	Set SupplierID=245,SuppInvID=245
	From ERPBosch.Purchasing.Receivings
	Where DocID in (Select a.DocID
		From ERPBosch.Purchasing.Receivings a
		Left Outer Join ERPBosch.Purchasing.ReceivingsDetails e On a.DocID=e.DocID 
		Left Outer Join ERPBosch.Products.Products f On e.ProductID=f.ProductID
		Where a.SupplierID in (Select SupplierID From ERPBosch.Purchasing.Suppliers
			Where Name like 'ROFINA%')
				and f.LaboratoryID=444
		Group By a.DocID)
Update ERPBosch.Purchasing.Receivings
	Set SupplierID=239,SuppInvID=239
	From ERPBosch.Purchasing.Receivings
	Where DocID in (Select a.DocID
		From ERPBosch.Purchasing.Receivings a
		Left Outer Join ERPBosch.Purchasing.ReceivingsDetails e On a.DocID=e.DocID 
		Left Outer Join ERPBosch.Products.Products f On e.ProductID=f.ProductID
		Where a.SupplierID in (Select SupplierID From ERPBosch.Purchasing.Suppliers
			Where Name like 'ROFINA%')
				and f.LaboratoryID=202
		Group By a.DocID)	
Update ERPBosch.Purchasing.Receivings
	Set SupplierID=251,SuppInvID=251
	From ERPBosch.Purchasing.Receivings
	Where DocID in (Select a.DocID
		From ERPBosch.Purchasing.Receivings a
		Left Outer Join ERPBosch.Purchasing.ReceivingsDetails e On a.DocID=e.DocID 
		Left Outer Join ERPBosch.Products.Products f On e.ProductID=f.ProductID
		Where a.SupplierID in (Select SupplierID From ERPBosch.Purchasing.Suppliers
			Where Name like 'ROFINA%')
				and f.LaboratoryID=582
		Group By a.DocID)	
Update ERPBosch.Purchasing.Receivings
	Set SupplierID=324,SuppInvID=324
	From ERPBosch.Purchasing.Receivings
	Where DocID in (Select a.DocID
		From ERPBosch.Purchasing.Receivings a
		Left Outer Join ERPBosch.Purchasing.ReceivingsDetails e On a.DocID=e.DocID 
		Left Outer Join ERPBosch.Products.Products f On e.ProductID=f.ProductID
		Where a.SupplierID in (Select SupplierID From ERPBosch.Purchasing.Suppliers
			Where Name like 'ROFINA%')
				and f.LaboratoryID=125
		Group By a.DocID)				
GO		