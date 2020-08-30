Create Table [erp].[Products]
(
	ERPProductID int not null,
	ProductID int not null
)
GO

Insert Into [256SRV].[erp].[Products]
	(ERPProductID,ProductID)
	Select ERPProductID=a.ProductID,c.ProductID
	From [256DRO].[pro].[Products] a
	Left Outer Join [MTSBosch].[Trace].[AnmatTransc] b On a.ProductID=b.ProductID
	Left Outer Join [256DRO].[pro].[Products] c On b.gtin=c.Gtin
	Left Outer Join [256SRV].[erp].[Products] z On a.ProductID=z.ERPProductID
	Where a.AlfaBetaID=0 
		and b.gtin is not null 
		and c.ProductID is not null and c.AlfaBetaID>0
		and z.ERPProductID is null
	Group By a.ProductID,c.ProductID
GO
