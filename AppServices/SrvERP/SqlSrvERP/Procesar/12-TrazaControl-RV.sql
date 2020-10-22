--601.258
Select c.DocDate,c.DocPto,c.DocNum,a.SerialID,b.TransNum,
	e.SucNo,e.DocNo,f.DocID,f.ItemID,f.InfAnmat,g.TransNo
From [256DRO].[sto].[Transactions] a
Left Outer Join [256DRO].[snt].[TransacInf] b On a.Doc=b.Doc
	and a.DocID=b.DocID and a.SerialID=b.SerialID
	and b.State='' and b.ErrMsg=''
Left Outer Join [256DRO].[sal].[DispatchNotes] c On a.DocID=c.DocID
Left Outer Join [256SRV].[erp].[vDocDocID] d On a.Doc=d.Doc 
	and a.DocID=d.DocID
Left Outer Join [ERPBosch].[Sales].[Remits] e On d.ERPDocID=e.DocID
Left Outer Join [ERPBosch].[Products].[StockItems] f On a.Doc=f.Doc
	and e.DocID=f.DocID and a.SerialID=f.ItemID
Left Outer Join [MTSBosch].[Trace].[AnmatTransc] g On f.Doc=g.Doc
	and f.DocID=g.DocID and f.ItemID=g.ItemID
	and g.State='' and g.ErrMsg='' and g.AnnUser=''
	and b.TransNum=g.TransNo
Where a.Doc='RV' 
	and b.SerialID is null
	and g.TransNo is null


--600.899
Select SerialID
From [256DRO].[sto].[Transactions] a
Where a.Doc='RV' 

--600.915
Select c.DocDate,c.DocPto,c.DocNum,a.SerialID,b.TransNum,
	e.SucNo,e.DocNo,f.ItemID,f.InfAnmat
From [256DRO].[sto].[Transactions] a
Left Outer Join [256DRO].[snt].[TransacInf] b On a.Doc=b.Doc
	and a.DocID=b.DocID and a.SerialID=b.SerialID
	and b.State='' and b.ErrMsg=''
Left Outer Join [256DRO].[sal].[DispatchNotes] c On a.DocID=c.DocID
Left Outer Join [256SRV].[erp].[vDocDocID] d On a.Doc=d.Doc 
	and a.DocID=d.DocID
Left Outer Join [ERPBosch].[Sales].[Remits] e On d.ERPDocID=e.DocID
Left Outer Join [ERPBosch].[Products].[StockItems] f On a.Doc=f.Doc
	and e.DocID=f.DocID and a.SerialID=f.ItemID
Where a.Doc='RV'

--600915-600899=16 series con mas de una transaccion aprobada
--controlar cual es la transaccion correcta
Select x.Doc,x.DocID,x.SerialID,x.CreDate,x.CreUser,x.TransNum,
	x.Gtin,x.numero_serial,x.lote,x.vencimiento,
	x.id_evento,x.f_evento,x.h_evento
	From [256DRO].[snt].[TransacInf] x
	--16 series con mas de un numero de transaccion aprobado
	Left Outer Join 
		(Select c.DocDate,c.DocPto,c.DocNum,a.Doc,a.DocID,a.SerialID
	From [256DRO].[sto].[Transactions] a
	Left Outer Join [256DRO].[snt].[TransacInf] b On a.Doc=b.Doc
		and a.DocID=b.DocID and a.SerialID=b.SerialID
		and b.State='' and b.ErrMsg=''
	Left Outer Join [256DRO].[sal].[DispatchNotes] c On a.DocID=c.DocID
	Where a.Doc='RV' 
	Group By c.DocDate,c.DocPto,c.DocNum,a.Doc,a.DocID,a.SerialID
	Having count(b.TransNum)>1) y On x.Doc=y.Doc
		and x.DocID=y.DocID and x.SerialID=y.SerialID
	Where x.Doc='RV' and y.SerialID is not null
		and x.State='' and x.ErrMsg=''
	Order By x.SerialID
