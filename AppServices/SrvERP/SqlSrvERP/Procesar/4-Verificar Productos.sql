--601 
Select a.ProductID,a.Name,a.Detail,a.BarCode,Gtin=isnull(b.Gtin,''),
	ProdIDByGtin=isnull(c.ProductID,0),
	ProdIDByBarCode=isnull(d.ProductID,0)
From [256DRO].[pro].[Products] a
Left Outer Join [MTSBosch].[Trace].[AnmatTransc] b On a.ProductID=b.ProductiD
Left Outer Join [256DRO].[pro].[Products] c On b.Gtin=c.Gtin 
	and c.AlfaBetaID>0 and c.Gtin<>''
Left Outer Join [256DRO].[pro].[Products] d On a.BarCode=d.BarCode 
	and c.AlfaBetaID>0 and d.BarCode<>''
Where a.AlfaBetaID=0 
Group By a.ProductID,a.Name,a.Detail,a.BarCode,b.Gtin,c.ProductID,d.ProductID
Order By b.Gtin desc

--Select a.ProductID,a.Name,a.Detail,b.Gtin,c.ProductID,c.Name,c.Detail
--From [256DRO].[pro].[Products] a
--Left Outer Join [MTSBosch].[Trace].[AnmatTransc] b On a.ProductID=b.ProductID
--Left Outer Join [256DRO].[pro].[Products] c On b.gtin=c.Gtin
--Where a.AlfaBetaID=0 
--	and b.gtin is not null 
--	and c.ProductID is not null and c.AlfaBetaID>0
--Group By a.ProductID,a.Name,a.Detail,b.Gtin,c.ProductID,c.Name,c.Detail
--Order By a.Name,a.Detail
	

--Insert Into [256SRV].[erp].[Products]
--	(ERPProductID,ProductID)
--	Select ERPProductID=a.ProductID,c.ProductID
--	From [256DRO].[pro].[Products] a
--	Left Outer Join [MTSBosch].[Trace].[AnmatTransc] b On a.ProductID=b.ProductID
--	Left Outer Join [256DRO].[pro].[Products] c On b.gtin=c.Gtin
--	Left Outer Join [256SRV].[erp].[Products] z On a.ProductID=z.ERPProductID
--	Where a.AlfaBetaID=0 
--		and b.gtin is not null 
--		and c.ProductID is not null and c.AlfaBetaID>0
--		and z.ERPProductID is null
--	Group By a.ProductID,c.ProductID
--GO

--Select a.ProductID,b.Name,b.Detail,b.Gtin,a.ERPProductID,c.Name,c.Detail
--From [256SRV].[erp].[Products] a
--Left Outer Join [256DRO].[pro].[Products] b On a.ProductID=b.ProductID
--Left Outer Join [ERPBosch].[Products].[Products] c On a.ERPProductID=c.ProductID
