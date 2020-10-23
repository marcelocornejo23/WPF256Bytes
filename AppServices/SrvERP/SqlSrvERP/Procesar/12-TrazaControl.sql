-- 1.237.828
Select a.UpdDate,a.Doc,a.DocID,a.ERPDocID,a.ItemID,a.Gtin,
	a.ProductID,a.ProductName,a.Presentacion,a.TraceCode,
	a.TransNo
From [256SRV].[snt].[SeriesBienInformadas] a

-- 1.238.308
Select a.UpdDate,a.Doc,a.DocID,a.ERPDocID,a.ItemID,a.Gtin,
	a.ProductID,a.ProductName,a.Presentacion,a.TraceCode,
	a.TransNo,b.TransNum,c.TransNum,c.numero_serial
From [256SRV].[snt].[SeriesBienInformadas] a
Left Outer Join [256DRO].[sto].[Transactions] b On a.Doc=b.DocTyp
	and a.DocID=b.DocTypID and a.ItemID=b.SerialID
Left Outer Join [256DRO].[snt].[TransacInf] c On b.DocTyp=c.Doc
	and b.DocTypID=c.DocID and a.ItemID=c.SerialID
	and c.TransNum>0 and c.ErrMsg='' and c.State=''
GO

-- 1.237.462
Select a.UpdDate,a.Doc,a.DocID,a.ERPDocID,a.ItemID,a.Gtin,
	a.ProductID,a.ProductName,a.Presentacion,a.TraceCode,
	a.TransNo,b.TransNum,c.TransNum,c.numero_serial
From [256SRV].[snt].[SeriesBienInformadas] a
Left Outer Join [256DRO].[sto].[Transactions] b On a.Doc=b.DocTyp
	and a.DocID=b.DocTypID and a.ItemID=b.SerialID
Left Outer Join [256DRO].[snt].[TransacInf] c On b.DocTyp=c.Doc
	and b.DocTypID=c.DocID and a.ItemID=c.SerialID
	and c.TransNum>0 and c.ErrMsg='' and c.State=''
Where a.TransNo=isnull(b.TransNum,0) and a.TransNo=isnull(c.TransNum,0)
GO

-- 846
Select a.UpdDate,a.Doc,a.DocID,a.ERPDocID,a.ItemID,a.Gtin,
	a.ProductID,a.ProductName,a.Presentacion,a.TraceCode,
	a.TransNo,b.TransNum,c.TransNum,c.numero_serial
From [256SRV].[snt].[SeriesBienInformadas] a
Left Outer Join [256DRO].[sto].[Transactions] b On a.Doc=b.DocTyp
	and a.DocID=b.DocTypID and a.ItemID=b.SerialID
Left Outer Join [256DRO].[snt].[TransacInf] c On b.DocTyp=c.Doc
	and b.DocTypID=c.DocID and a.ItemID=c.SerialID
	and c.TransNum>0 and c.ErrMsg='' and c.State=''
Where (a.TransNo<>isnull(b.TransNum,0) or a.TransNo<>isnull(c.TransNum,0))
GO


Declare @Doc char(2)='IC',@ItemID int=100266138
Select *
From [MTSBosch].[Trace].[AnmatTransc] 
Where ItemID=@ItemID and Doc=@Doc
Order By UpdDate
Select *
From [256DRO].[snt].[TransacInf]
Where SerialID=@ItemID and Doc=@Doc
Order By CreDate
Select *
From [256DRO].[sto].[Transactions]
Where SerialID=@ItemID and DocTyp=@Doc
Order By UpdDate

Select * From [256DRO].[sto].[Transactions] Where SerialID=100012220 Order By UpdDate
Select * From [256DRO].[snt].[TransacInf] Where SerialID=100012220 Order By CreDate
Select * From [256SRV].[snt].[SeriesBienInformadas] Where ItemID=100012220 Order By UpdDate