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

Insert Into [256SRV].[erp].[Products]
	(ERPProductID,ProductID) Values (84406,25603)
Insert Into [256SRV].[erp].[Products]
	(ERPProductID,ProductID) Values (98560,52297)
Insert Into [256SRV].[erp].[Products]
	(ERPProductID,ProductID) Values (98803,50933)
GO

Insert Into [256SRV].[erp].[Products]
	(ERPProductID,ProductID)
	Select ERPProductID=a.ProductID,b.productid
	From [ERPBosch].[Products].[Products] a
	Left Outer Join [256DRO].[pro].[Products] b On a.BarCode=b.BarCode and a.BarCode<>'' and b.BarCode<>''
	Left Outer Join [256SRV].[erp].[Products] c On a.ProductID=c.ERPProductID
	Where a.ProductID<>b.ProductID and b.ProductID is not null
		and a.productid>60000 
		and c.ERPProductID is null
GO

Delete From [256SRV].[erp].[Products]
Where ERPProductID=98203