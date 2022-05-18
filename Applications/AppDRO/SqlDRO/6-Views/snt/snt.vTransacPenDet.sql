Create Or Alter View [snt].[vTransacSerials]
As
Select a.StockID,a.WarehID,a.DocTyp,a.DocTypID,
	a.SerialID,b.TraceCode,a.UpdDate,
	b.productid,b.productname,b.detail,b.batchid,
	b.BatchName,b.laboratoryname,
	b.gtin,b.SNTInf,a.TransNum,
	Vto=convert(char(10), b.vtodate, 103)
	From [sto].[Transactions] a
	Left Outer Join [pro].[vProdSerials] b On a.SerialID=b.SerialID
	Where a.SerialID>0
GO

Create Or Alter View [snt].[vTransacPenDet]
As
Select a.CreDate,Doc='IC',a.DocID,DocPto=0,DocNum=a.DocID,Convenio=isnull(f.Name,''),
	OperadorID=a.AgentID,
	Operador=case when d.Name is null then '' else d.Name end,
	GLN=case when d.gln is null then '' else d.GLN end,
	Cuit=case when d.Cuit is null then '' else d.Cuit end,
	EntidadID=a.SupplierID,Entidad=e.Name,c.GTIN,
	numero_serial=case when substring(tracecode,1,3)='414' then 
		substring(tracecode,4,13)+SUBSTRING(tracecode,19,7) else SUBSTRING(TraceCode,19,20) end,
	c.ProductID,ProductName=c.productname,c.Detail,lote=c.BatchName,
	vencimiento=c.Vto,a.DocDate as DocDate
	From [pur].[Receivings] a
	Left Outer Join [pur].[ReceivingsDetail] b On a.docid=b.docid 
	Left Outer Join [snt].[vTransacSerials] c On c.DocTyp='IC' and a.DocID=c.DocTypID 
		and b.productid=c.productid and b.BatchID=c.batchid 
	Left Outer Join [snt].[Agents] d On a.AgentID=d.AgentID	
	Left Outer Join [pur].[Suppliers] e On a.SupplierID=e.SupplierID	
	Left Outer Join [sal].[InvTypes] f On a.InvTypeID=f.InvTypeID
	Left Outer Join [snt].[TransacInf] x On c.DocTyp=x.Doc
		and a.DocID=x.DocID and c.SerialID=x.SerialID 
	Where a.StdID<>'A'
		and c.SNTInf=1 and c.TransNum=0 
		and x.DocID is null	
Union
Select a.CreDate,Doc='DC',a.DocID,DocPto=0,DocNum=a.DocID,Convenio=isnull(f.Name,''),
	OperadorID=z.AgentID,
	Operador=case when d.Name is null then '' else d.Name end,
	GLN=case when d.gln is null then '' else d.GLN end,
	Cuit=case when d.Cuit is null then '' else d.Cuit end,
	EntidadID=z.SupplierID,Entidad=e.Name,c.GTIN,
	numero_serial=case when substring(tracecode,1,3)='414' then 
		substring(tracecode,4,13)+SUBSTRING(tracecode,19,7) else SUBSTRING(TraceCode,19,20) end,
	c.ProductID,ProductName=c.productname,c.Detail,lote=c.batchname,
	vencimiento=c.Vto,a.DocDate as DocDate
	From [pur].[Devolutions] a
	Left Outer Join [pur].[WorkOrdersDev] z On a.WorkID=z.WorkID
	Left Outer Join [pur].[DevolutionsDetail] b On a.docid=b.docid 
	Left Outer Join [snt].[vTransacSerials] c On c.DocTyp='DC' and a.DocID=c.DocTypID 
		and b.productid=c.productid and b.BatchID=c.batchid 
	Left Outer Join [snt].[Agents] d On z.AgentID=d.AgentID	
	Left Outer Join [pur].[Suppliers] e On z.SupplierID=e.SupplierID	
	Left Outer Join [sto].[Stocks] f On a.StockID=f.StockID	
	Left Outer Join [snt].[TransacInf] x On c.DocTyp=x.Doc
		and a.DocID=x.DocID and c.SerialID=x.SerialID
	Where a.StdID<>'A'
		and c.SNTInf=1 and c.TransNum=0 
		and x.DocID is null	
Union
Select a.CreDate,Doc='RV',a.DocID,DocPto=a.DocPto,DocNum=a.DocNum,Convenio=isnull(f.Name,''),
	OperadorID=a.AgentID,
	Operador=case when d.Name is null then '' else d.Name end,
	GLN=case when d.gln is null then '' else d.GLN end,
	Cuit=case when d.Cuit is null then '' else d.Cuit end,
	EntidadID=a.CustomerID,Entidad=e.Name,c.GTIN,
	numero_serial=case when substring(tracecode,1,3)='414' then 
		substring(tracecode,4,13)+SUBSTRING(tracecode,19,7) else SUBSTRING(TraceCode,19,20) end,
	c.ProductID,ProductName=c.productname,c.Detail,lote=c.BatchName,
	vencimiento=c.Vto,a.DocDate as DocDate
	From [sal].[DispatchNotes] a
	Left Outer Join [sal].[DispatchNotesDetail] b On a.docid=b.docid 
	Left Outer Join [snt].[vTransacSerials] c On c.DocTyp='RV' 
		and a.DocID=c.DocTypID and b.SerialID=c.SerialID
	Left Outer Join [snt].[Agents] d On a.AgentID=d.AgentID
	Left Outer Join [sal].[Customers] e On a.AgentID=e.CustomerID
	Left Outer Join [sal].[InvTypes] f On a.InvTypeID=f.InvTypeID	
	Left Outer Join [snt].[TransacInf] x On c.DocTyp=x.Doc
		and a.DocID=x.DocID and c.SerialID=x.SerialID 
	Where a.StdID<>'A'
		and c.SNTInf=1 and c.TransNum=0 
		and x.DocID is null		
Union
Select a.CreDate,Doc='FV',a.DocID,DocPto=a.DocPto,DocNum=a.DocNum,Convenio=isnull(f.Name,''),
	OperadorID=a.AgentID,
	Operador=case when d.Name is null then '' else d.Name end,
	GLN=case when d.gln is null then '' else d.GLN end,
	Cuit=case when d.Cuit is null then '' else d.Cuit end,
	EntidadID=a.CustomerID,Entidad=e.Name,c.GTIN,
	numero_serial=case when substring(tracecode,1,3)='414' then 
		substring(tracecode,4,13)+SUBSTRING(tracecode,19,7) else SUBSTRING(TraceCode,19,20) end,
	c.ProductID,ProductName=c.productname,c.Detail,lote=c.BatchName,
	vencimiento=c.Vto,a.DocDate as DocDate
	From [sal].[Invoices] a
	Left Outer Join [sal].[InvoicesDetail] b On a.docid=b.docid 
	Left Outer Join [snt].[vTransacSerials] c On c.DocTyp='FV' 
		and a.DocID=c.DocTypID and b.SerialID=c.SerialID
	Left Outer Join [snt].[Agents] d On a.AgentID=d.AgentID
	Left Outer Join [sal].[Customers] e On a.AgentID=e.CustomerID
	Left Outer Join [sal].[InvTypes] f On a.InvTypeID=f.InvTypeID	
	Left Outer Join [snt].[TransacInf] x On c.DocTyp=x.Doc
		and a.DocID=x.DocID and c.SerialID=x.SerialID 
	Where a.Doc='FC' and a.StdID<>'A' and a.DocTypeID<3
		and c.SerialID=1 and c.TraceCode=0 
		and x.DocID is null			
Union
Select a.CreDate,Doc='ID',a.DocID,DocPto=0,DocNum=a.DocID,Convenio=isnull(f.Name,''),
	OperadorID=z.AgentID,
	Operador=case when d.Name is null then '' else d.Name end,
	GLN=case when d.gln is null then '' else d.GLN end,
	Cuit=case when d.Cuit is null then '' else d.Cuit end,
	EntidadID=z.CustomerID,Entidad=e.Name,c.GTIN,
	numero_serial=case when substring(tracecode,1,3)='414' then 
		substring(tracecode,4,13)+SUBSTRING(tracecode,19,7) else SUBSTRING(TraceCode,19,20) end,
	c.ProductID,ProductName=c.productname,c.Detail,lote=c.BatchName,
	vencimiento=c.Vto,a.DocDate as DocDate
	From [sal].[DevReceivings] a
	Left Outer Join [sal].[WorkOrdersDev] z On a.WorkID=z.WorkID
	Left Outer Join [sal].[DevReceivingsDetail] b On a.docid=b.docid 
	Left Outer Join [snt].[vTransacSerials] c On c.DocTyp='ID' and a.DocID=c.DocTypID 
		and b.productid=c.productid and b.BatchID=c.batchid and b.SerialID=c.SerialID
	Left Outer Join [snt].[Agents] d On z.AgentID=d.AgentID
	Left Outer Join [sal].[Customers] e On z.AgentID=e.CustomerID
	Left Outer Join [sto].[Stocks] f On a.StockID=f.StockID
	Left Outer Join [snt].[TransacInf] x On c.DocTyp=x.Doc
		and a.DocID=x.DocID and c.SerialID=x.SerialID
	Where a.StdID<>'A'
		and c.SNTInf=1 and c.TransNum=0 
		and x.DocID is null	
Union
Select a.CreDate,Doc='DE',a.DocID,DocPto=0,DocNum=a.DocID,Convenio=d.Name,
	OperadorID=0,Operador='',GLN='',Cuit='',
	EntidadID=0,Entidad='',c.GTIN,
	numero_serial=case when substring(tracecode,1,3)='414' then 
		substring(tracecode,4,13)+SUBSTRING(tracecode,19,7) else SUBSTRING(TraceCode,19,20) end,
	c.ProductID,ProductName=c.productname,c.Detail,lote=c.BatchName,
	vencimiento=c.Vto,a.DocDate as DocDate
	From [sto].[Destructions] a
	Left Outer Join [sto].[DestructionsDetail] b On a.docid=b.docid 
	Left Outer Join [snt].[vTransacSerials] c On c.DocTyp='DE' and a.DocID=c.DocTypID 
		and b.productid=c.productid and b.BatchID=c.batchid 
	Left Outer Join [sto].[Stocks]	d On a.StockID=d.StockID
	Left Outer Join [snt].[TransacInf] x On c.DocTyp=x.Doc
		and a.DocID=x.DocID and c.SerialID=x.SerialID 
	Where a.StdID<>'A'
		and c.SNTInf=1 and c.TransNum=0 
		and x.DocID is null	
Union
Select a.CreDate,Doc='PE',a.DocID,DocPto=0,DocNum=a.DocID,Convenio=d.Name,
	OperadorID=0,Operador='',GLN='',Cuit='',
	EntidadID=0,Entidad='',c.GTIN,
	numero_serial=case when substring(tracecode,1,3)='414' then 
		substring(tracecode,4,13)+SUBSTRING(tracecode,19,7) else SUBSTRING(TraceCode,19,20) end,
	c.ProductID,ProductName=c.productname,c.Detail,lote=c.BatchName,
	vencimiento=c.Vto,a.DocDate as DocDate
	From [sto].[Losses] a
	Left Outer Join [sto].[LossesDetail] b On a.docid=b.docid 
	Left Outer Join [snt].[vTransacSerials] c On c.DocTyp='PE' and a.DocID=c.DocTypID 
		and b.productid=c.productid and b.BatchID=c.batchid 
	Left Outer Join [sto].[Stocks]	d On a.StockID=d.StockID
	Left Outer Join [snt].[TransacInf] x On c.DocTyp=x.Doc
		and a.DocID=x.DocID and c.SerialID=x.SerialID 
	Where a.StdID<>'A'
		and c.SNTInf=1 and c.TransNum=0 
		and x.DocID is null	
GO
