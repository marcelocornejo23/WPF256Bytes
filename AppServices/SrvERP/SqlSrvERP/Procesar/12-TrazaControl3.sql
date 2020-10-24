--TRANSMISIONES PENDIENTES
Select a.DocTyp,Series=count(a.SerialID)
From [256DRO].[sto].[Transactions] a
Left Outer Join [256DRO].[pro].[ProdSerials] b On a.SerialID=b.SerialID
Left Outer Join [256DRO].[pro].[Products] c On b.ProductID=c.ProductID
Left Outer Join [256DRO].[pro].[Batchs] d On b.BatchID=d.BatchID
--DV marcadas como transmitidas pero no esta grabada en anmattransac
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

--TRANSMISIONES PENDIENTES
Select a.Doc,Series=count(a.ItemID)
From [ERPBosch].[Products].[StockItems] a
Left Outer Join [ERPBosch].[Products].[ProdItems] b On a.ItemID=b.ItemID
Left Outer Join [ERPBosch].[Products].[Products] c On b.ProductID=c.ProductID
Left Outer Join [ERPBosch].[Products].[Batchs] d On b.BatchID=d.BatchID
Left Outer Join [MTSBosch].[Trace].[AnmatTransc] x On a.Doc=x.Doc
	and a.DocID=x.DocID and a.ItemID=x.ItemID 
	and x.State<>'A'	
Where a.Doc In ('IC','DC','DE','DV','FV','RV')
	and a.InfAnmat=0 and b.Anmat=1
	and x.docid is null
Group By a.Doc

