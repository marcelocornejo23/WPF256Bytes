Use [256SRV]
GO

Update [ERPBosch].[Products].[ProdItems]
	Set Active=z.Active
	From [ERPBosch].[Products].[ProdItems] y,
	(Select ItemID,Active
		From [erp].[Series]) z
	Where y.ItemID=z.ItemID
GO