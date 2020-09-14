Create Table [erp].[Series]
(
	ItemID int not null,
	Active bit not null,
	Constraint [PK_erp.Series] Primary Key Clustered 
	(ItemID ASC)
)
GO
Create Table [erp].[Products]
(
	ERPProductID int not null,
	ProductID int not null
)
GO
