--Update [pro].[Products]
--	Set Active=0
--	From [pro].[Products]
--GO
Update [pro].[Products]
	Set Active=1
	From [pro].[Products]
	Where ProductID In (Select a.ProductID
	From [WS02].[ERPBosch].[Products].[ProductStock] a
	Left Outer Join [WS02].[ERPBosch].[Products].[Products] b On a.Productid=b.ProductID
	Where b.Active=1)
GO

Update [pro].[Products] 
	Set ZTypeID=11
	From [pro].[Products]
	Where ZTypeID=9
Update [pro].[Products] 
	Set ZTypeID=10
	From [pro].[Products]
	Where ZTypeID=0
Update [pro].[Products] 
	Set Units=1000
	From [pro].[Products]
	Where Units=999
Delete From [alf].[SizeTypes] Where ZTypeID=9
GO


-- BARCODE REPETIDO PERO DESACTIVADOS
Select *
From pro.Products 
Where barcode in 
(Select barcode from pro.products
	where barcode<>'' 
	group by barcode
	having count(barcode)>1)
Order By barcode 
GO
