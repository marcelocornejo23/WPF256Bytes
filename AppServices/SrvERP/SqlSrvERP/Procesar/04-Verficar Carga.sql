Use [256DRO]

Select StdID,Count(DocID) From sto.Inventories Group By StdID
Select * From sto.InventoriesDetail

Select StdID,Count(DocID) From pur.Receivings Group By StdID
Select * From pur.ReceivingsDetail where sntinf=0

Select StdID,Count(DocID) From pur.DevOrders Group By StdID
Select * From pur.DevOrdersDetail

Select StdID,Count(DocID) From pur.Devolutions Group By StdID
Select * From pur.DevolutionsDetail
Select * From pur.DevOrdersCancel

Select StdID,Count(DocID) From sto.AdjustmentsNeg Group By StdID
Select * From sto.AdjustmentsNegDetail

Select StdID,Count(DocID) From sto.AdjustmentsPos Group By StdID
Select * From sto.AdjustmentsPosDetail
Select * From sto.AdjustmentsNegCancel

Select StdID,Count(DocID) From sto.DesOrders Group By StdID
Select * From sto.DesOrdersDetail

Select StdID,Count(DocID) From sto.Destructions Group By StdID
Select * From sto.DestructionsDetail

Select StdID,Count(DocID) From sto.Transfers Group By StdID
Select * From sto.TransfersDetail

Select StdID,Count(DocID) From sto.Losses Group By StdID
Select * From sto.LossesDetail

Select StdID,Count(DocID) From sal.DevOrders Group By StdID
Select * From sal.DevOrdersDetail

Select StdID,Count(DocID) From sal.Devolutions Group By StdID
Select * From sal.DevolutionsDetail

select StdID,DocTypeID,PEDIDOS=Count(DocID) 
	from [256DRO].[sal].[Orders] 
	Group By StdID,DocTypeID Order By DocTypeID
select State,DocType,PEDIDOS=Count(DocID) 
	from [ERPBosch].[sales].[Orders] 
	Group By State,DocType Order By DocType
select * from [256DRO].[sal].[OrdersDetail] Where QtyInv>0
select * from [256DRO].[sal].[OrdersReserve]
select * from [256DRO].[sal].[OrdersProcess]

Select StdID,Count(DocID) From sal.DispatchNotes Group By StdID
Select * From sal.DispatchNotesDetail

Select doc,count(docid) From sto.Transactions Group By doc
