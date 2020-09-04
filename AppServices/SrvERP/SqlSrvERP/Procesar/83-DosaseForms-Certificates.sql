Update [pro].[Products]
	Set DosageID=z.DosageID
	From [pro].[Products] y,
	(Select ProductID,DosageID
		From [tmp].[ProductsDosageForms]) z
	Where y.ProductID=z.ProductID
GO
Update [pro].[Products]
	Set Certificate=z.Certificate
	From [pro].[Products] y,
	(Select ProductID,Certificate
		From [tmp].[ProductsCertificates]) z
	Where y.ProductID=z.ProductID
GO

Select * From [tmp].[ProductsDosageForms]
Select * From [tmp].[ProductsCertificates]