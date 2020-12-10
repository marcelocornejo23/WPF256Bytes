Exec [256SRV].[snt].[uspGetTransacInf] 'IC'	--21
Exec [256SRV].[snt].[uspGetTransacInf] 'IN'
Exec [256SRV].[snt].[uspGetTransacInf] 'DC'	--117
Exec [256SRV].[snt].[uspGetTransacInf] 'DE'	--207
Exec [256SRV].[snt].[uspGetTransacInf] 'ID' --1177 MIRAR DV MARCADAS COMO TRANSMITIDAS Y QUE NO ESTAN EN ANMMATRANSC
Exec [256SRV].[snt].[uspGetTransacInf] 'RV'	--942
GO

--TRANSMISIONES PENDIENTES
Select a.DocTyp,Series=count(a.SerialID)
From [256DRO].[sto].[Transactions] a
Left Outer Join [256DRO].[pro].[ProdSerials] b On a.SerialID=b.SerialID
Left Outer Join [256DRO].[pro].[Products] c On b.ProductID=c.ProductID
Left Outer Join [256DRO].[pro].[Batchs] d On b.BatchID=d.BatchID
-----------------------------------------------------
--DV marcadas como transmitidas pero no esta grabada en anmattransac
-------------------
Left Outer Join (Select DocTyp='ID',DocTypID=a.DocID,SerialID=a.ItemID
	From [ERPBosch].[Products].[StockItems] a
	Left Outer Join [MTSBosch].[Trace].[AnmatTransc] b On a.Doc=b.Doc
		and a.DocID=b.DocID and a.ItemID=b.ItemID
	Where a.Doc='DV' and a.InfAnmat=1 and b.ItemID is null) y
	On a.DocTyp=y.DocTyp and a.DocTypID=y.DocTypID and a.SerialID=y.SerialID
Left Outer Join [256DRO].[snt].[TransacInf] z On a.DocTyp=z.Doc 
	and a.DocTypID=z.DocID 
	and a.SerialID=z.SerialID
Where a.DocTyp<>''
	and a.SerialID>0
	and a.SNTInf=1
	and y.SerialID is null
	and z.DocID is null
	and b.SerialID is not null
Group By a.DocTyp

Select a.*,b.SNTInf
From [256DRO].sto.Transactions a
Left Outer Join [256DRO].pro.ProdSerials b On a.SerialID=b.SerialID
Where DocTyp in ('IC','ID','RV','PE','DE','FV')
	and a.SerialID>0
	and a.SNTInf<>b.SNTInf
GO
