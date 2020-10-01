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
	(ERPProductID,ProductID) Values (90001,51532)
Insert Into [256SRV].[erp].[Products]
	(ERPProductID,ProductID) Values (90002,51533)
Insert Into [256SRV].[erp].[Products]
	(ERPProductID,ProductID) Values (98000,13518)
Insert Into [256SRV].[erp].[Products]
	(ERPProductID,ProductID) Values (98622,52340)
Insert Into [256SRV].[erp].[Products]
	(ERPProductID,ProductID) Values (98623,52339)
Insert Into [256SRV].[erp].[Products]
	(ERPProductID,ProductID) Values (98673,52284)
Insert Into [256SRV].[erp].[Products]
	(ERPProductID,ProductID) Values (98720,49343)
Insert Into [256SRV].[erp].[Products]
	(ERPProductID,ProductID) Values (98800,52309)
Insert Into [256SRV].[erp].[Products]
	(ERPProductID,ProductID) Values (98813,50449)
Insert Into [256SRV].[erp].[Products]
	(ERPProductID,ProductID) Values (98864,52152)
Insert Into [256SRV].[erp].[Products]
	(ERPProductID,ProductID) Values (98939,31833)
Insert Into [256SRV].[erp].[Products]
	(ERPProductID,ProductID) Values (99035,32647)
GO


Insert Into [256SRV].[erp].[Products]
	(ERPProductID,ProductID) Values (98916,14043)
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

 