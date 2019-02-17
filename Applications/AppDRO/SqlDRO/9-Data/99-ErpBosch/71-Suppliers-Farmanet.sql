Update ERPBosch.Purchasing.Suppliers Set Active=0
	From ERPBosch.Purchasing.Suppliers Where SupplierID in (10020,10022,10023)
Update ERPBosch.Purchasing.Receivings
	Set SupplierID=427,SuppInvID=427
	From ERPBosch.Purchasing.Receivings
	Where SupplierID=10016
Update ERPBosch.Purchasing.Receivings
	Set SupplierID=433,SuppInvID=433
	From ERPBosch.Purchasing.Receivings
	Where SupplierID=10022	
Update ERPBosch.Purchasing.Receivings
	Set SupplierID=435,SuppInvID=435
	From ERPBosch.Purchasing.Receivings
	Where SupplierID=10019
Update ERPBosch.Purchasing.Receivings
	Set SupplierID=434,SuppInvID=434
	From ERPBosch.Purchasing.Receivings
	Where SupplierID=10023	
Update ERPBosch.Purchasing.Receivings
	Set SupplierID=430,SuppInvID=430
	From ERPBosch.Purchasing.Receivings
	Where SupplierID=10022		
Update ERPBosch.Purchasing.Receivings
	Set SupplierID=431,SuppInvID=431
	From ERPBosch.Purchasing.Receivings
	Where SupplierID=10020	
Update ERPBosch.Purchasing.Receivings
	Set SupplierID=431,SuppInvID=431
	From ERPBosch.Purchasing.Receivings
	Where DocID in (Select a.DocID
		From ERPBosch.Purchasing.Receivings a
		Left Outer Join ERPBosch.Purchasing.ReceivingsDetails e On a.DocID=e.DocID 
		Left Outer Join ERPBosch.Products.Products f On e.ProductID=f.ProductID
		Where a.SupplierID in (Select SupplierID From ERPBosch.Purchasing.Suppliers
			Where Name like 'FARMANET%')
			and a.SupplierID=104 and f.LaboratoryID=45
		Group By a.DocID)
Update ERPBosch.Purchasing.Receivings
	Set SupplierID=433,SuppInvID=433
	From ERPBosch.Purchasing.Receivings
	Where DocID in (Select a.DocID
		From ERPBosch.Purchasing.Receivings a
		Left Outer Join ERPBosch.Purchasing.ReceivingsDetails e On a.DocID=e.DocID 
		Left Outer Join ERPBosch.Products.Products f On e.ProductID=f.ProductID
		Where a.SupplierID in (Select SupplierID From ERPBosch.Purchasing.Suppliers
			Where Name like 'FARMANET%')
			and a.SupplierID=104 and f.LaboratoryID=103
		Group By a.DocID)		
Update ERPBosch.Purchasing.Receivings
	Set SupplierID=435,SuppInvID=435
	From ERPBosch.Purchasing.Receivings
	Where DocID in (Select a.DocID
		From ERPBosch.Purchasing.Receivings a
		Left Outer Join ERPBosch.Purchasing.ReceivingsDetails e On a.DocID=e.DocID 
		Left Outer Join ERPBosch.Products.Products f On e.ProductID=f.ProductID
		Where a.SupplierID in (Select SupplierID From ERPBosch.Purchasing.Suppliers
			Where Name like 'FARMANET%')
			and a.SupplierID=10024 and f.LaboratoryID=39
		Group By a.DocID)
Update ERPBosch.Purchasing.Receivings
	Set SupplierID=435,SuppInvID=435
	From ERPBosch.Purchasing.Receivings
	Where DocID in (Select a.DocID
		From ERPBosch.Purchasing.Receivings a
		Left Outer Join ERPBosch.Purchasing.ReceivingsDetails e On a.DocID=e.DocID 
		Left Outer Join ERPBosch.Products.Products f On e.ProductID=f.ProductID
		Where a.SupplierID in (Select SupplierID From ERPBosch.Purchasing.Suppliers
			Where Name like 'FARMANET%')
			and a.SupplierID=104 and f.LaboratoryID=39
		Group By a.DocID)		
Update ERPBosch.Purchasing.Receivings
	Set SupplierID=434,SuppInvID=434
	From ERPBosch.Purchasing.Receivings
	Where DocID in (Select a.DocID
		From ERPBosch.Purchasing.Receivings a
		Left Outer Join ERPBosch.Purchasing.ReceivingsDetails e On a.DocID=e.DocID 
		Left Outer Join ERPBosch.Products.Products f On e.ProductID=f.ProductID
		Where a.SupplierID in (Select SupplierID From ERPBosch.Purchasing.Suppliers
			Where Name like 'FARMANET%')
			and a.SupplierID=104 and f.LaboratoryID in (803,49,193)
		Group By a.DocID)	
Update ERPBosch.Purchasing.Receivings
	Set SupplierID=435,SuppInvID=435
	From ERPBosch.Purchasing.Receivings
	Where DocID in (Select a.DocID
		From ERPBosch.Purchasing.Receivings a
		Left Outer Join ERPBosch.Purchasing.ReceivingsDetails e On a.DocID=e.DocID 
		Left Outer Join ERPBosch.Products.Products f On e.ProductID=f.ProductID
		Where a.SupplierID in (Select SupplierID From ERPBosch.Purchasing.Suppliers
			Where Name like 'FARMANET%')
			and a.SupplierID=10024 and f.LaboratoryID=39
		Group By a.DocID)
Update ERPBosch.Purchasing.Receivings
	Set SupplierID=430,SuppInvID=430
	From ERPBosch.Purchasing.Receivings
	Where DocID in (Select a.DocID
		From ERPBosch.Purchasing.Receivings a
		Left Outer Join ERPBosch.Purchasing.ReceivingsDetails e On a.DocID=e.DocID 
		Left Outer Join ERPBosch.Products.Products f On e.ProductID=f.ProductID
		Where a.SupplierID in (Select SupplierID From ERPBosch.Purchasing.Suppliers
			Where Name like 'FARMANET%')
			and a.SupplierID=435 and f.LaboratoryID=36
		Group By a.DocID)	
Update ERPBosch.Purchasing.Suppliers
	Set Name='FARMANET S.A. (GLAXOSMITHKLINE)'
	From ERPBosch.Purchasing.Suppliers
	Where SupplierID=10016	
Update ERPBosch.Purchasing.Receivings
	Set SupplierID=10016,SuppInvID=10016
	From ERPBosch.Purchasing.Receivings
	Where DocID in (Select a.DocID
		From ERPBosch.Purchasing.Receivings a
		Left Outer Join ERPBosch.Purchasing.ReceivingsDetails e On a.DocID=e.DocID 
		Left Outer Join ERPBosch.Products.Products f On e.ProductID=f.ProductID
		Where a.SupplierID in (Select SupplierID From ERPBosch.Purchasing.Suppliers
			Where Name like 'FARMANET%')
			and a.SupplierID=434 and f.LaboratoryID=107
		Group By a.DocID)		
Update ERPBosch.Purchasing.Suppliers
	Set Name='FARMANET S.A. (RAYMOS)'
	From ERPBosch.Purchasing.Suppliers
	Where SupplierID=10019	
Update ERPBosch.Purchasing.Receivings
	Set SupplierID=10019,SuppInvID=10019
	From ERPBosch.Purchasing.Receivings
	Where DocID in (Select a.DocID
		From ERPBosch.Purchasing.Receivings a
		Left Outer Join ERPBosch.Purchasing.ReceivingsDetails e On a.DocID=e.DocID 
		Left Outer Join ERPBosch.Products.Products f On e.ProductID=f.ProductID
		Where a.SupplierID in (Select SupplierID From ERPBosch.Purchasing.Suppliers
			Where Name like 'FARMANET%')
			and a.SupplierID=434 and f.LaboratoryID=193
		Group By a.DocID)	
Update ERPBosch.Purchasing.Suppliers
	Set Name='FARMANET S.A. (NOVARTIS-MSD)'
	From ERPBosch.Purchasing.Suppliers
	Where SupplierID=434		
Update ERPBosch.Purchasing.Receivings
	Set SupplierID=434,SuppInvID=434
	From ERPBosch.Purchasing.Receivings
	Where DocID in (Select a.DocID
		From ERPBosch.Purchasing.Receivings a
		Left Outer Join ERPBosch.Purchasing.ReceivingsDetails e On a.DocID=e.DocID 
		Left Outer Join ERPBosch.Products.Products f On e.ProductID=f.ProductID
		Where a.SupplierID in (Select SupplierID From ERPBosch.Purchasing.Suppliers
			Where Name like 'FARMANET%')
			and (f.LaboratoryID=49 OR f.LaboratoryID=803)
		Group By a.DocID)		
GO		
	
		
	

