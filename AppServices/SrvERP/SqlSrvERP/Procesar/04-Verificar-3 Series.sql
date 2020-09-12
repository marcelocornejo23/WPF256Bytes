select StdID,DocTypeID,PEDIDOS=Count(DocID) 
	from [256DRO].[sal].[Orders] 
	Group By StdID,DocTypeID Order By DocTypeID
select State,DocType,PEDIDOS=Count(DocID) 
	from [ERPBosch].[sales].[Orders] 
	Group By State,DocType Order By DocType
GO

Select count(a.ItemID) as Series -- 609902
From [ERPBosch].[Products].[ProdItems] a
Left Outer Join [256DRO].[pro].[ProdSerials] b On a.ItemID=b.SerialID
Where a.Active=b.Active

Select count(a.ItemID) as Series -- 159
From [ERPBosch].[Products].[ProdItems] a
Left Outer Join [256DRO].[pro].[ProdSerials] b On a.ItemID=b.SerialID
Where a.Active<>b.Active

Select count(a.ItemID) as Series -- 0
From [ERPBosch].[Products].[ProdItems] a
Left Outer Join [256DRO].[pro].[ProdSerials] b On a.ItemID=b.SerialID
Where b.SerialID is null

Select a.ItemID,a.Active,b.Active
From [ERPBosch].[Products].[ProdItems] a
Left Outer Join [256DRO].[pro].[ProdSerials] b On a.ItemID=b.SerialID
Where a.Active<>b.Active
GO

Select * From ERPBosch.Products.StockItems Where ItemID=100620282 Order By UpdDate
Select * From [256DRO].[sto].[Transactions] Where SerialID=100620282 Order By UpdDate
Select * From [256DRO].[sal].[DispatchNotes] Where DocID=630892
Select * From ERPBosch.Sales.Remits Where SucNo=2 and DocNo=102164
GO

Select count(a.DocID) --0
From [256DRO].[sal].[Invoices] a
Left Outer Join [256DRO].[sto].[Transactions] b On b.Doc='FV' and a.DocID=b.DocID
Where a.FromERP=1 and a.DocTypeID=1 and b.docid is null
GO

Select * From [256DRO].[sal].[Invoices] Where docpto=1 and docnum=132315
Select * From [256DRO].[sal].[InvoicesDetail] Where docid=81755 and serialid=100013863
Select * From ERPBosch.Sales.Invoices Where SucNo=1 and DocNo=132315
Select * From erpbosch.sales.InvoiceDetails where docid=248 and itemid=100013863
GO

Select distinct b.ingid
From [ERPBosch].[Products].[ProdItems] a
Left Outer Join [256DRO].[pro].[ProdSerials] b On a.ItemID=b.SerialID
Where a.Active<>b.Active
GO