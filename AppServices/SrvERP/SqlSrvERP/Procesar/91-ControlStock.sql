Select * From sto.ProductStock where units<0	--1
Select * From sto.ProductStock where wstocon<0
Select * From sto.ProductStock where wstoeti<0
Select * From sto.ProductStock where wstoser<0	--35
Select * From sto.ProductStock where wstosnt<0
Select * From sto.ProductStock where wstorep<0
Select * From sto.ProductStock where wstorev<0	--2
Select * From sto.ProductStock where wstoaut<0
Select * From sto.ProductStock where wretdec<0	--1
Select * From sto.ProductStock where wretdes<0
Select * From sto.ProductStock where wretfal<0
Select * From sto.ProductStock where wreting<0
Select * From sto.ProductStock where wretrdv<0
Select * From sto.ProductStock where wretsnt<0
Select * From sto.ProductStock where wstoman<0	--29
Select * From sto.ProductStock where qtysres<0
Select * From sto.ProductStock where qtysseg<0
Select * From sto.ProductStock where qtysadj<0
Select * From sto.ProductStock where qtypman<0
Select * From sto.ProductStock where qtypaut<0
Select * From sto.ProductStock where qtydisp<0	--9
Select * From sto.ProductStock where qtypord<0
Select * From sto.ProductStock where qtysord<0	

--2
Select a.*,b.active
From [256DRO].[pro].[ProdSerials] a
Left Outer Join [ERPBosch].[Products].[ProdItems] b On a.SerialID=b.ItemID
Where a.Active<>isnull(b.Active,9)
GO

--2
Select a.*,b.active
From [ERPBosch].[Products].[ProdItems] a
Left Outer Join [256DRO].[pro].[ProdSerials] b On b.SerialID=a.ItemID
Where a.Active<>isnull(b.Active,9)
GO

--62
Select a.*,b.units,b.QtyDisp
From [256DRO].[sto].[ProductStock] a
Left Outer Join [ERPBosch].[Products].[ProductStock] b On a.StockID=b.StockID
	and a.ProductID=b.ProductID
Where a.Units<>b.Units

--85
Select a.*,b.units,b.QtyDisp
From [256DRO].[sto].[ProductStock] a
Left Outer Join [ERPBosch].[Products].[ProductStock] b On a.StockID=b.StockID
	and a.ProductID=b.ProductID
Where a.QtyDisp<>b.QtyDisp 



---CONTROL DE STOCK
Select a.ProductID,b.Name,b.Detail,a.Units,a.QtyDisp,c.Units,c.QtyDisp,b.ProdFoxID
From [256DRO].[sto].[ProductStock] a
Left Outer Join [256DRO].[pro].[Products] b On a.ProductID=b.ProductID
Left Outer Join [ERPBosch].[Products].[ProductStock] c
	On c.ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID)
Where a.QtyDisp<>c.QtyDisp and a.ProductID<80000