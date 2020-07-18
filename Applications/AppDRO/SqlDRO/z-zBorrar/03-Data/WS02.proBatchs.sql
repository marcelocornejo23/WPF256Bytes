Delete From pro.Batchs
Set Identity_Insert pro.Batchs On
Insert Into pro.Batchs
	(BatchID,Batch,VtoDate,Active,ProductID,Gtin,BarCode,Troquel,UpdUser,UpdDate,CreUser,CreDate)
	Select a.BatchID,a.Batch,VtoDate=a.ExpDate+case when substring(a.expdate,3,2)='02' then '28'
		when substring(a.expdate,3,2) in ('01','03','05','07','08','10','12') then '31' else '30' end,
		a.Active,a.ProductID,b.Gtin,b.BarCode,b.Troquel,
		UpdUser='',UpdDate=getdate(),CreUser='',CreDate=getdate()
		From WS02.ERPBosch.Products.Batchs a
		Left Outer Join WS02.ERPBosch.Products.Products b On a.ProductID=b.ProductID
Set Identity_Insert pro.Batchs Off
GO
