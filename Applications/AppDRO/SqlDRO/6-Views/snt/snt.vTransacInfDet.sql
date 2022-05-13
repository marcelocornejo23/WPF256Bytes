Create Or Alter View [snt].[vTransacInfDet]
As
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=0,DocNum=b.DocID,b.DocDate as DocDate,
	Convenio=e.Name,a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=b.AgentID,Operador=c.Name,
	GLN=a.gln_origen,CUIT=a.cuit_origen,
	EntidadID=b.SupplierID,Entidad=d.Name,a.n_remito,a.n_factura,
	a.SerialID,a.GTIN,a.numero_serial,
	i.ProductID,ProductName=i.Name,i.Detail,a.lote,a.vencimiento
	From [snt].[TransacInf] a
	Left Outer Join [pur].[Receivings] b On a.DocID=b.DocID
	Left Outer Join [snt].[Agents] c On b.AgentID=c.AgentID
	Left Outer Join [pur].[Suppliers] d On b.SupplierID=d.SupplierID
	Left Outer Join [pur].[InvTypes] e On b.InvTypeID=e.InvTypeID
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Left Outer Join [pro].[ProdSerials] h On a.SerialID=h.SerialID
	Left Outer Join [pro].[Products] i On h.ProductID=i.ProductID
	Where a.Doc='IC'

Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=0,DocNum=b.DocID,b.DocDate as DocDate,
	Convenio=e.Name,a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=x.AgentID,Operador=c.Name,
	GLN=a.gln_destino,CUIT=a.cuit_destino,	
	EntidadID=x.SupplierID,Entidad=d.Name,a.n_remito,a.n_factura,
	a.SerialID,a.GTIN,a.numero_serial,
	h.ProductID,ProductName=i.Name,i.Detail,a.lote,a.vencimiento
	From [snt].[TransacInf] a
	Left Outer Join [pur].[Devolutions] b On a.DocID=b.DocID
	Left Outer Join [pur].[WorkOrdersDev] x On b.WorkID=x.WorkID
	Left Outer Join [snt].[Agents] c On x.AgentID=c.AgentID
	Left Outer Join [pur].[Suppliers] d On x.SupplierID=d.SupplierID
	Left Outer Join [sto].[Stocks] e On b.StockID=e.StockID
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Left Outer Join [pro].[ProdSerials] h On a.SerialID=h.SerialID
	Left Outer Join [pro].[Products] i On h.ProductID=i.ProductID
	Where a.Doc='DC'  and a.State=' ' and a.ErrMsg<>''
Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=b.DocPto,DocNum=b.DocNum,b.DocDate as DocDate,
	Convenio=e.Name,a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=b.AgentID,Operador=c.Name,
	GLN=a.gln_destino,CUIT=a.cuit_destino,
	EntidadID=b.CustomerID,Entidad=d.Name,a.n_remito,a.n_factura,
	a.SerialID,a.GTIN,a.numero_serial,
	h.ProductID,ProductName=i.Name,i.Detail,a.lote,a.vencimiento
	From [snt].[TransacInf] a
	Left Outer Join [sal].[DispatchNotes] b On a.DocID=b.DocID
	Left Outer Join [snt].[Agents] c On b.AgentID=c.AgentID
	Left Outer Join [sal].[Customers] d On b.CustomerID=d.CustomerID
	Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Left Outer Join [pro].[ProdSerials] h On a.SerialID=h.SerialID
	Left Outer Join [pro].[Products] i On h.ProductID=i.ProductID
	Where a.Doc='RV' 
Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=b.DocPto,DocPto=b.DocNum,b.DocDate as DocDate,
	Convenio=e.Name,a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=b.AgentID,Operador=c.Name,
	GLN=a.gln_destino,CUIT=a.cuit_destino,
	EntidadID=b.CustomerID,Entidad=d.Name,a.n_remito,a.n_factura,
	a.SerialID,a.GTIN,a.numero_serial,
	h.ProductID,ProductName=i.Name,i.Detail,a.lote,a.vencimiento
	From [snt].[TransacInf] a
	Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
	Left Outer Join [snt].[Agents] c On b.AgentID=c.AgentID
	Left Outer Join [sal].[Customers] d On b.CustomerID=d.CustomerID
	Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Left Outer Join [pro].[ProdSerials] h On a.SerialID=h.SerialID
	Left Outer Join [pro].[Products] i On h.ProductID=i.ProductID
	Where a.Doc='FV' 	
Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=0,DocNum=b.DocID,b.DocDate as DocDate,
	Convenio=e.Name,a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=x.AgentID,Operador=c.Name,
	GLN=a.gln_origen,CUIT=a.cuit_origen,
	EntidadID=x.CustomerID,Entidad=d.Name,a.n_remito,a.n_factura,
	a.SerialID,a.GTIN,a.numero_serial,
	h.ProductID,ProductName=i.Name,i.Detail,a.lote,a.vencimiento
	From [snt].[TransacInf] a
	Left Outer Join [sal].[DevReceivings] b On a.DocID=b.DocID
	Left Outer Join [sal].[WorkOrdersDev] x On b.WorkID=x.WorkID
	Left Outer Join [snt].[Agents] c On x.AgentID=c.AgentID
	Left Outer Join [sal].[Customers] d On x.CustomerID=d.CustomerID
	Left Outer Join [sto].[Stocks] e On b.StockID=e.StockID
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Left Outer Join [pro].[ProdSerials] h On a.SerialID=h.SerialID
	Left Outer Join [pro].[Products] i On h.ProductID=i.ProductID
	Where a.Doc='ID'
Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=0,DocNum=b.DocID,b.DocDate as DocDate,
	Convenio=e.Name,a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=0,Operador='',GLN='',Cuit='',EntidadID=0,Entidad='',
	a.n_remito,a.n_factura,a.SerialID,a.GTIN,a.numero_serial,
	h.ProductID,ProductName=i.Name,i.Detail,a.lote,a.vencimiento
	From [snt].[TransacInf] a
	Left Outer Join [sto].[Destructions] b On a.DocID=b.DocID
	Left Outer Join [sto].[Stocks] e On b.StockID=e.StockID 
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Left Outer Join [pro].[ProdSerials] h On a.SerialID=h.SerialID
	Left Outer Join [pro].[Products] i On h.ProductID=i.ProductID
	Where a.Doc='DE'
Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=0,DocNum=b.DocID,b.DocDate as DocDate,
	Convenio=e.Name,a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=0,Operador='',GLN='',Cuit='',EntidadID=0,Entidad='',
	a.n_remito,a.n_factura,a.SerialID,a.GTIN,a.numero_serial,
	h.ProductID,ProductName=i.Name,i.Detail,a.lote,a.vencimiento
	From [snt].[TransacInf] a
	Left Outer Join [sto].[Losses] b On a.DocID=b.DocID
	Left Outer Join [sto].[Stocks] e On b.StockID=e.StockID 
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Left Outer Join [pro].[ProdSerials] h On a.SerialID=h.SerialID
	Left Outer Join [pro].[Products] i On h.ProductID=i.ProductID
	Where a.Doc='PE'
GO

Create Or Alter View [snt].[vTransacAnnDet]
As
	Select a.* From [snt].[vTransacInfDet] a
		Left Outer Join [snt].[TransacAnn] b On a.Doc=b.Doc and a.DocID=b.DocID 
			and a.SerialID=b.SerialID and a.TransNum=b.TransNum
		Where a.State='A' and b.AnnTransNum is not null
GO


