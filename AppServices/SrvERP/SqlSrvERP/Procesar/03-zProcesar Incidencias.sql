--INCIDENCIAS CON CAUSAS 161 y 3 SIN CAUSAS
Insert Into [sto].[IncomesManagement]
	(Ing,IngID,ProductID,BatchID,Controlled,CreUser,CreDate,DocCauseID,Note)
	Select Ing='IC',c.DocID,c.ProductID,c.BatchID,a.Control,a.ConUser,a.ConDate,
		DocCauseID=[256SRV].[erp].[ufnGetCauseID](b.CauseID),b.Note
		From [ERPBosch].[Purchasing].[ReceivingDetails] a
		Left Outer Join [ERPBosch].[Purchasing].[Receivings] b On a.DocID=b.DocID
		Left Outer Join [256DRO].[pur].[ReceivingsDetail] c On b.DocNo=c.DocID
			and c.ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID)
			and a.BatchID=c.BatchID
		Where b.State<>'A' and a.Control=1 and c.Controlled=0
			and a.QtyRem=c.QtyRem and a.QtyIng=c.QtyIng
GO
--INCIDENCIAS SOLO QTYREM>0 23
Insert Into [sto].[IncomesManagement]
	(Ing,IngID,ProductID,BatchID,Controlled,CreUser,CreDate,DocCauseID,Note)
	Select Ing='IC',c.DocID,c.ProductID,c.BatchID,Controlled=1,b.UpdUser,b.UpdDate,
		DocCauseID=[256SRV].[erp].[ufnGetCauseID](b.CauseID),b.Note
		From [ERPBosch].[Purchasing].[ReceivingDetails] a
		Left Outer Join [ERPBosch].[Purchasing].[Receivings] b On a.DocID=b.DocID
		Left Outer Join [256DRO].[pur].[ReceivingsDetail] c On b.DocNo=c.DocID
			and c.ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID)
			and a.BatchID=c.BatchID
		Where b.State<>'A' and a.Control=0 and c.Controlled=0
			and a.QtyIng=0
GO

--INCIDENCIAS CON CAUSAS 161 y 3 SIN CAUSAS
Select b.UpdDate,a.ProductID,a.BatchID,a.QtyRem,a.QtyIng,a.QtyDev,a.QtySer,a.Control,a.ConRet,
	c.DocID,c.ProductID,c.BatchID,c.QtyRem,c.QtyIng,c.QtyDev,c.QtyRet,c.Controlled,c.Serialized,c.SNTInf,b.Note,b.CauseID,d.Name,Series=count(e.ItemID)
From [ERPBosch].[Purchasing].[ReceivingDetails] a
Left Outer Join [ERPBosch].[Purchasing].[Receivings] b On a.DocID=b.DocID
Left Outer Join [256DRO].[pur].[ReceivingsDetail] c On b.DocNo=c.DocID
	and c.ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID)
	and a.BatchID=c.BatchID
Left Outer Join [ERPBosch].[dbo].[RegCauses] d On b.CauseID=d.CauseID
Left Outer Join [ERPBosch].[Products].[vStockItems] e On e.Doc='IC'
	and a.DocID=e.DocID and a.ProductID=e.ProductID and a.BatchID=e.batchid
Where b.State<>'A' and a.Control=1 and c.Controlled=0 
	and a.QtyRem=c.QtyRem and a.QtyIng=c.QtyIng
Group By a.DocID,b.UpdDate,b.State,a.ProductID,a.BatchID,a.QtyRem,a.QtyIng,a.QtyDev,a.QtySer,a.Control,a.ConRet,
	c.DocID,c.ProductID,c.BatchID,c.QtyRem,c.QtyIng,c.QtyDev,c.QtyRet,c.Controlled,c.Serialized,c.SNTInf,b.Note,b.CauseID,d.Name
GO

--MARCADOS COMO CONTROLADOS SIN SERIES A PERO QUE EL PRODUCTO INDICA QUE DEBERIA ESTAR SERIALIZADO
Select b.UpdDate,a.ProductID,a.BatchID,a.QtyRem,a.QtyIng,a.QtyDev,a.QtySer,a.Control,a.ConRet,
	c.DocID,c.ProductID,c.BatchID,c.QtyRem,c.QtyIng,c.QtyDev,c.QtyRet,c.Controlled,c.Serialized,c.SNTInf,b.Note,b.CauseID,d.Name,Series=count(e.ItemID)
From [ERPBosch].[Purchasing].[ReceivingDetails] a
Left Outer Join [ERPBosch].[Purchasing].[Receivings] b On a.DocID=b.DocID
Left Outer Join [256DRO].[pur].[ReceivingsDetail] c On b.DocNo=c.DocID
	and c.ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID)
	and a.BatchID=c.BatchID
Left Outer Join [ERPBosch].[dbo].[RegCauses] d On b.CauseID=d.CauseID
Left Outer Join [ERPBosch].[Products].[vStockItems] e On e.Doc='IC'
	and a.DocID=e.DocID and a.ProductID=e.ProductID and a.BatchID=e.batchid
Where b.State<>'A' and a.Control=1 and c.Controlled=0 
	and (a.QtyRem<>c.QtyRem OR a.QtyIng<>c.QtyIng)
Group By a.DocID,b.UpdDate,b.State,a.ProductID,a.BatchID,a.QtyRem,a.QtyIng,a.QtyDev,a.QtySer,a.Control,a.ConRet,
	c.DocID,c.ProductID,c.BatchID,c.QtyRem,c.QtyIng,c.QtyDev,c.QtyRet,c.Controlled,c.Serialized,c.SNTInf,b.Note,b.CauseID,d.Name
GO

--194
Select b.CreDate,a.*
From [256DRO].[pur].[ReceivingsDetail] a
Left Outer Join [256DRO].[pur].[Receivings] b On a.DocID=b.DocID
Where b.StdID<>'A' and a.Controlled=0

Select * From [256DRO].[pur].[ReceivingsDetail] 
Where Incidence=1

Select b.name,a.*
From [256DRO].[pro].[ProdSerials] a
Left Outer Join [256DRO].[sto].[WareHouses] b On a.WarehID=b.WareHID
Where a.active=1
Order by a.WarehID

Select *
From [256DRO].[sto].[ProductStock] Where QtyDisp<>0