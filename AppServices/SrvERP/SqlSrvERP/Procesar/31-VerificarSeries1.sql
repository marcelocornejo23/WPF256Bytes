--10 series con numeros de transacciones aprobadas repetidas
Select a.Doc,a.DocID,a.UpdDate,a.SerialID,a.TransNum
From [256DRO].[sto].[Transactions] a
Left Outer Join [256DRO].[snt].[TransacInf] b On a.Doc=b.Doc
	and a.DocID=b.DocID and a.SerialID=b.SerialID 
	and b.TransNum>0 and b.ErrMsg='' and b.State=''
Where a.Doc='RV'
Group By a.Doc,a.DocID,a.UpdDate,a.SerialID,a.TransNum
Having count(b.TransNum)>1



Select a.Doc,a.DocID,a.UpdDate,a.SerialID,a.TransNum,b.TransNum
From [256DRO].[sto].[Transactions] a
Left Outer Join [256DRO].[snt].[TransacInf] b On a.Doc=b.Doc
	and a.DocID=b.DocID and a.SerialID=b.SerialID 
	and b.TransNum>0 and b.ErrMsg='' and b.State=''
Where a.Doc='RV' and a.SerialID=100174493

Declare @SerieID int=100174493
Select * From [256DRO].[snt].[TransacInf] Where SerialID=@SerieID and Doc='RV' Order By CreDate
Select * From [MTSBosch].[Trace].[AnmatTransc] Where ItemID=@SerieID and Doc='RV' Order By UpdDate


Select a.Doc,a.DocID,a.UpdDate,a.SerialID,a.TransNum,z.TransNo
From [256DRO].[sto].[Transactions] a
Left Outer Join [256DRO].[snt].[TransacInf] b On a.Doc=b.Doc
	and a.DocID=b.DocID and a.SerialID=b.SerialID 
	and b.TransNum>0 and b.ErrMsg='' and b.State=''
Left Outer Join [256DRO].[sal].[DispatchNotes] c On a.DocID=c.DocID
Left Outer Join [256SRV].[erp].[vDocDocID] x On a.Doc=x.Doc 
	and a.DocID=x.DocID
Left Outer Join [ERPBosch].[Sales].[Remits] y On y.DocID=x.ERPDocID
Left Outer Join [MTSBosch].[Trace].[AnmatTransc] z On a.Doc=z.Doc
	and y.DocID=z.DocID and a.SerialID=z.ItemID
	and b.CreDate=z.UpdDate 
	and b.TransNum=z.TransNo
	and z.ErrMsg='' and z.AnnUser=''
Where a.Doc='RV'

--596.863
Select a.Doc,a.DocID,a.UpdDate,a.SerialID,a.TransNum
From [256DRO].[sto].[Transactions] a
Where a.Doc='RV'

--596.873
Select a.Doc,a.DocID,a.UpdDate,a.SerialID,a.TransNum,b.TransNum
From [256DRO].[sto].[Transactions] a
Left Outer Join [256DRO].[snt].[TransacInf] b On a.Doc=b.Doc
	and a.DocID=b.DocID and a.SerialID=b.SerialID 
	and b.TransNum>0 and b.ErrMsg='' and b.State=''
Where a.Doc='RV