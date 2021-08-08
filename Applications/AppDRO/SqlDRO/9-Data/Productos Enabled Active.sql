Update [256DRO].[pro].[Products] Set Active=0 Where PPriceDate<'20200101' and Active=1
GO
Update [256DRO].[pro].[Products] Set Active=1 Where ProductID In 
	(Select a.ProductID
	From [256DRO].[pro].[Products] a
	Left Outer Join [256DRO].[sal].[InvDesProds] b On a.AlfaBetaID=b.ProductID
	Left Outer Join [256DRO].[pur].[PricesListProducts] c On a.AlfaBetaID=c.ProductID
	Where a.AlfaBetaID>0 and PPriceDate>='20200101' and a.active=0 
		and (b.Productid is not null or c.ProductID is not null)
	Group By a.ProductID)
GO
Update [256DRO].[pro].[Products] Set Enabled=1 Where ProductID In 
	(Select a.ProductID
	From [256DRO].[pro].[Products] a
	Left Outer Join [256DRO].[sal].[InvDesProds] b On a.AlfaBetaID=b.ProductID
	Left Outer Join [256DRO].[pur].[PricesListProducts] c On a.AlfaBetaID=c.ProductID
	Where a.AlfaBetaID>0 and Enabled=0 
		and (b.Productid is not null or c.ProductID is not null)
	Group By a.ProductID)
Update [256DRO].[pro].[Products] Set Enabled=0 Where ProductID In 
	(Select a.ProductID
	From [256DRO].[pro].[Products] a
	Left Outer Join [256DRO].[sal].[InvDesProds] b On a.AlfaBetaID=b.ProductID
	Left Outer Join [256DRO].[pur].[PricesListProducts] c On a.AlfaBetaID=c.ProductID
	Where a.AlfaBetaID>0 and Enabled=1 
		and b.Productid is null and c.ProductID is null
	Group By a.ProductID)
GO



--se activan los productos con precio actualizado posterior al 2020
Update [256DRO].[pro].[Products] Set Active=1 Where PPriceDate>='20200101' and Active=0
	and BarCode Not In (Select BarCode
			From [256DRO].[pro].[Products]
			Where BarCode<>''
			Group By BarCode
			Having Count(ProductID)>1)
--se inactivan productos con precio actualizado anterior al 2020
Update [256DRO].[pro].[Products] Set Active=0 Where PPriceDate<'20200101' and Active=1
--se inhabilitan productos inactivos que no fueron facturados desde el 2018
Update [256DRO].[pro].[Products] Set Enabled=0 Where ProductID In 
	(Select a.ProductID
	From [256DRO].[pro].[Products] a
	Left Outer Join [256DRO].[sal].[InvDesProds] b On a.AlfaBetaID=b.ProductID
	Left Outer Join [256DRO].[pur].[PricesListProducts] c On a.AlfaBetaID=c.ProductID
	Where a.AlfaBetaID>0 and a.Active=0 and Enabled=1 
		and b.Productid is null and c.Productid is null
	Group By a.ProductID)
--se habilitan productos que fueron facturados desde el 2018
Update [256DRO].[pro].[Products] Set Enabled=1 Where ProductID In 
	(Select a.ProductID
	From [256DRO].[pro].[Products] a
	Left Outer Join [256DRO].[sal].[InvDesProds] b On a.AlfaBetaID=b.ProductID
	Left Outer Join [256DRO].[pur].[PricesListProducts] c On a.AlfaBetaID=c.ProductID
	Where a.AlfaBetaID>0 and Enabled=0
		and (b.Productid is not null or c.ProductID is not null)
	Group By a.ProductID)
GO

--19508/19068 se activan los de precio actualizados desde 2020
Select count(productid)
From [256DRO].[pro].[Products] 
Where active=1
--34927/34715 se inactian los de precios actualizaos antes del 2020
Select count(productid)
From [256DRO].[pro].[Products] 
Where active=0


--7910/7023 Activos Habilitados
Select count(productid)
From [256DRO].[pro].[Products] 
Where Enabled=1 and active=1
--988/776 Inactivos Habilitados
Select count(productid)
From [256DRO].[pro].[Products] 
Where Enabled=1 and active=0
--11598/12045 Activos Inhabilitados
Select count(productid)
From [256DRO].[pro].[Products] 
Where Enabled=0 and active=1
--33939 Inactivos Inhabilitados
Select count(productid)
From [256DRO].[pro].[Products] 
Where Enabled=0 and active=0
