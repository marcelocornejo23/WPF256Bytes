Create Table [erp].[Series]
(
	ItemID int not null,
	Active bit not null,
	Constraint [PK_erp.Series] Primary Key Clustered 
	(ItemID ASC)
)
GO

--SE CORRIGEN PORQUE EL MOVIMIENTO DE STOCK COINCIDE CON EL PROCESO
Insert Into [erp].[Series]
	(ItemID,Active)
	Select a.ItemID,Active=sum(case when a.doc in ('IC','IN','DV') then 1 else -1 end)
		From ERPBosch.Products.StockItems a
		Left Outer Join ERPBosch.Products.proditems b on a.itemid=b.itemid
		Left Outer Join [256DRO].[pro].[ProdSerials] c On a.itemid=c.SerialID
		Where a.doc not in ('AN','AP','OD','TR','TP')
			and b.active<>c.Active
		Group By a.itemid,b.active,c.Active
		Having sum(case when a.doc in ('IC','IN','DV') then 1 else -1 end)<>b.Active
			and c.active=sum(case when a.doc in ('IC','IN','DV') then 1 else -1 end)
GO

Update [ERPBosch].[Products].[ProdItems]
	Set Active=z.Active
	From [ERPBosch].[Products].[ProdItems] y,
	(Select ItemID,Active
		From [erp].[Series]) z
	Where y.ItemID=z.ItemID
GO

Update [ERPBosch].[Sales].[Devolutions] 
	Set UpdDate='20120521 05:35:31.440'
	From [ERPBosch].[Sales].[Devolutions] 
	Where DocID=4
Update [ERPBosch].[Sales].[DevolutionDetails]
	Set QtyDev=1
	From [ERPBosch].[Sales].[DevolutionDetails]
	Where ItemID>0 and
		QtyDev+QtyCli+QtyMan+QtySeg+QtyDes+QtyVal+QtyPsc=0
Update [ERPBosch].[Sales].[InvoiceDetails]
	Set RemID=6
	From [ERPBosch].[Sales].[InvoiceDetails]
	Where DocID=94 and ItemID=100010703
GO
