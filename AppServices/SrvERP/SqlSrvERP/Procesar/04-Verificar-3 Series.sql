select StdID,DocTypeID,PEDIDOS=Count(DocID) 
	from [256DRO].[sal].[Orders] 
	Group By StdID,DocTypeID Order By DocTypeID
select State,DocType,PEDIDOS=Count(DocID) 
	from [ERPBosch].[sales].[Orders] 
	Group By State,DocType Order By DocType
GO

Select count(a.ItemID) as Series -- 598336
From [ERPBosch].[Products].[ProdItems] a
Left Outer Join [256DRO].[pro].[ProdSerials] b On a.ItemID=b.SerialID
Where a.Active=b.Active

Select count(a.ItemID) as Series -- 11725
From [ERPBosch].[Products].[ProdItems] a
Left Outer Join [256DRO].[pro].[ProdSerials] b On a.ItemID=b.SerialID
Where a.Active<>b.Active

Select count(a.ItemID) as Series -- 0
From [ERPBosch].[Products].[ProdItems] a
Left Outer Join [256DRO].[pro].[ProdSerials] b On a.ItemID=b.SerialID
Where b.SerialID is null
GO

Select * From ERPBosch.Products.StockItems Where ItemID=100620282 Order By UpdDate
Select * From [256DRO].[sto].[Transactions] Where SerialID=100620282 Order By UpdDate
Select * From [256DRO].[sal].[DispatchNotes] Where DocID=630892
Select * From ERPBosch.Sales.Remits Where SucNo=2 and DocNo=102164
GO
