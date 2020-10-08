select StdID,DocTypeID,PEDIDOS=Count(DocID) 
	from [256DRO].[sal].[Orders] 
	Group By StdID,DocTypeID Order By DocTypeID
select State,DocType,PEDIDOS=Count(DocID) 
	from [ERPBosch].[sales].[Orders] 
	Group By State,DocType Order By DocType
GO

Select count(a.ItemID) as Series -- 613168
From [ERPBosch].[Products].[ProdItems] a
Left Outer Join [256DRO].[pro].[ProdSerials] b On a.ItemID=b.SerialID
Where a.Active=b.Active

Select count(a.ItemID) as Series -- 2
From [ERPBosch].[Products].[ProdItems] a
Left Outer Join [256DRO].[pro].[ProdSerials] b On a.ItemID=b.SerialID
Where a.Active<>b.Active

Select count(a.ItemID) as Series -- 0
From [ERPBosch].[Products].[ProdItems] a
Left Outer Join [256DRO].[pro].[ProdSerials] b On a.ItemID=b.SerialID
Where b.SerialID is null

--2
Select a.ItemID,a.Active,b.Active
From [ERPBosch].[Products].[ProdItems] a
Left Outer Join [256DRO].[pro].[ProdSerials] b On a.ItemID=b.SerialID
Where a.Active<>b.Active
GO

--2
Select a.productid,a.ItemID,a.Active,b.Active,a.TraceCode,c.doc,c.docid,c.UpdDate,d.doc,d.docid,d.UpdDate
From [ERPBosch].[Products].[ProdItems] a
Left Outer Join [256DRO].[pro].[ProdSerials] b On a.ItemID=b.SerialID
Left Outer Join ERPBosch.Products.StockItems c on a.ItemID=c.ItemID
Left Outer Join [256DRO].[sto].[Transactions] d on 
	b.SerialID=d.SerialID and
	case when c.doc='IC' then 'OS' else c.doc end=d.doc
Where a.Active<>b.Active
Order by a.ProductID,a.ItemID,c.UpdDate
GO


Select * From [256DRO].[sal].[DispatchNotes] Where DocID=630892
Select * From ERPBosch.Sales.Remits Where SucNo=2 and DocNo=102164
GO

Select count(a.DocID) --0
From [256DRO].[sal].[Invoices] a
Left Outer Join [256DRO].[sto].[Transactions] b On b.Doc='FV' and a.DocID=b.DocID
Where a.FromERP=1 and a.DocTypeID=1 and b.docid is null
GO

Select * From [256DRO].[sal].[Invoices] Where  docnum=127256
Select * From [256DRO].[sal].[InvoicesDetail] Where docid=79953 
Select * From [256DRO].[sto].[Transactions] where doc='FV' and docid=79953
Select * From ERPBosch.Sales.Invoices Where docid=94
Select * From erpbosch.sales.InvoiceDetails where docid=94

GO

Select distinct b.ingid
From [ERPBosch].[Products].[ProdItems] a
Left Outer Join [256DRO].[pro].[ProdSerials] b On a.ItemID=b.SerialID
Where a.Active<>b.Active
GO

Select a.ItemID,Act=sum(case when a.doc in ('IC','IN','DV') then 1 else -1 end),b.Active,c.Active
From ERPBosch.Products.StockItems a
Left Outer Join ERPBosch.Products.proditems b on a.itemid=b.itemid
Left Outer Join [256DRO].[pro].[ProdSerials] c On a.itemid=c.SerialID
Where a.doc not in ('AN','AP','OD','TR','TP')
	and b.active<>c.Active
Group By a.itemid,b.active,c.Active
GO

Declare @ItemID int=100010703
Select b.name,a.*
From ERPBosch.Products.StockItems a
Left Outer Join ERPBosch.Products.StockDep b On a.SDepID=b.SDepID
Where a.ItemID=@ItemID Order By a.UpdDate
Select b.name,a.*
From [256DRO].[sto].[Transactions] a
Left Outer Join [256DRO].[sto].[WareHouses] b On a.WarehID=b.WareHID
Where a.SerialID=@ItemID Order By a.UpdDate
GO
