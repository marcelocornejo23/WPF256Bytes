Create Or Alter View [snt].[vTransacInfSum]
As
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=0,DocNum=a.DocID,b.DocDate as DocDate,
	Convenio=isnull(e.Name,''),a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=b.AgentID,Operador=c.Name,
	GLN=a.gln_origen,CUIT=a.cuit_origen,
	EntidadID=b.SupplierID,Entidad=d.Name,a.n_remito,a.n_factura
	From [snt].[TransacInf] a
	Left Outer Join [pur].[Receivings] b On a.DocID=b.DocID
	Left Outer Join [snt].[Agents] c On b.AgentID=c.AgentID	
	Left Outer Join [pur].[Suppliers] d On b.SupplierID=d.SupplierID
	Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Where a.Doc='IC'
	Group By a.TransNum,a.CreDate,a.Doc,a.DocID,b.DocDate,
		e.Name,a.f_evento,a.h_evento,a.id_evento,g.Name,a.State,a.ErrMsg,
		a.gln_origen,a.cuit_origen,a.n_remito,a.n_factura,
		b.AgentID,c.Name,b.SupplierID,d.Name
Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=0,DocNum=b.DocID,b.DocDate as DocDate,
	Convenio=isnull(e.Name,''),a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=x.AgentID,Operador=c.Name,
	GLN=a.gln_destino,CUIT=a.cuit_destino,	
	EntidadID=x.SupplierID,Entidad=d.Name,a.n_remito,a.n_factura
	From [snt].[TransacInf] a
	Left Outer Join [pur].[Devolutions] b On a.DocID=b.DocID
	Left Outer Join [pur].[WorkOrdersDev] x On b.WorkID=x.WorkID
	Left Outer Join [snt].[Agents] c On x.AgentID=c.AgentID
	Left Outer Join [pur].[Suppliers] d On x.SupplierID=d.SupplierID
	Left Outer Join [sto].[Stocks] e On b.StockID=e.StockID	
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Where a.Doc='DC'
	Group By a.TransNum,a.CreDate,a.Doc,a.DocID,b.DocID,b.DocDate,
		e.Name,a.f_evento,a.h_evento,a.id_evento,g.Name,a.State,a.ErrMsg,
		a.gln_destino,a.cuit_destino,a.n_remito,a.n_factura,
		x.AgentID,c.Name,x.SupplierID,d.Name
Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=b.DocPto,DocPto=b.DocNum,b.DocDate as DocDate,
	Convenio=isnull(e.Name,''),a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=b.AgentID,Operador=c.Name,
	GLN=a.gln_destino,CUIT=a.cuit_destino,
	EntidadID=b.CustomerID,Entidad=d.Name,a.n_remito,a.n_factura
	From [snt].[TransacInf] a
	Left Outer Join [sal].[DispatchNotes] b On a.DocID=b.DocID
	Left Outer Join [snt].[Agents] c On b.AgentID=c.AgentID	
	Left Outer Join [sal].[Customers] d On b.CustomerID=d.CustomerID
	Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Where a.Doc='RV'
	Group By a.TransNum,a.CreDate,a.Doc,a.DocID,b.DocPto,b.DocNum,b.DocDate,
		e.Name,a.f_evento,a.h_evento,a.id_evento,g.Name,a.State,a.ErrMsg,
		a.gln_destino,a.cuit_destino,a.n_remito,a.n_factura,
		b.AgentID,c.Name,b.CustomerID,d.Name
Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=b.DocPto,DocPto=b.DocNum,b.DocDate as DocDate,
	Convenio=isnull(e.Name,''),a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=b.AgentID,Operador=c.Name,
	GLN=a.gln_destino,CUIT=a.cuit_destino,
	EntidadID=b.CustomerID,Entidad=d.Name,a.n_remito,a.n_factura
	From [snt].[TransacInf] a
	Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
	Left Outer Join [snt].[Agents] c On b.AgentID=c.AgentID	
	Left Outer Join [sal].[Customers] d On b.CustomerID=d.CustomerID
	Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Where a.Doc='FV'
	Group By a.TransNum,a.CreDate,a.Doc,a.DocID,b.DocPto,b.DocNum,b.DocDate,
		e.Name,a.f_evento,a.h_evento,a.id_evento,g.Name,a.State,a.ErrMsg,
		a.gln_destino,a.cuit_destino,a.n_remito,a.n_factura,
		b.AgentID,c.Name,b.CustomerID,d.Name
Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=0,DocNum=a.DocID,b.DocDate as DocDate,
	Convenio=isnull(e.Name,''),a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=x.AgentID,Operador=c.Name,
	GLN=a.gln_origen,CUIT=a.cuit_origen,
	EntidadID=x.CustomerID,Entidad=d.Name,a.n_remito,a.n_factura
	From [snt].[TransacInf] a
	Left Outer Join [sal].[DevReceivings] b On a.DocID=b.DocID
	Left Outer Join [sal].[WorkOrdersDev] x On b.WorkID=x.WorkID
	Left Outer Join [snt].[Agents] c On x.AgentID=c.AgentID
	Left Outer Join [sal].[Customers] d On x.CustomerID=d.CustomerID
	Left Outer Join [sto].[Stocks] e On b.StockID=e.StockID
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Where a.Doc='ID'
	Group By a.TransNum,a.CreDate,a.Doc,a.DocID,b.DocDate,
		e.Name,a.f_evento,a.h_evento,a.id_evento,g.Name,a.State,a.ErrMsg,
		a.gln_origen,a.cuit_origen,a.n_remito,a.n_factura,
		x.AgentID,c.Name,x.CustomerID,d.Name,b.DocID
Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=0,DocNum=a.DocID,b.DocDate as DocDate,
	Convenio=isnull(e.Name,''),a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=0,Operador='',GLN='',Cuit='',EntidadID=0,Entidad='',
	a.n_remito,a.n_factura
	From [snt].[TransacInf] a
	Left Outer Join [sto].[Destructions] b On a.DocID=b.DocID
	Left Outer Join [sto].[Stocks] e On b.StockID=e.StockID
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Where a.Doc='DE'
	Group By a.TransNum,a.CreDate,a.Doc,a.DocID,b.DocDate,
		e.Name,a.f_evento,a.h_evento,a.id_evento,g.Name,a.State,a.ErrMsg,
		a.gln_origen,a.cuit_origen,a.n_remito,a.n_factura
Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=0,DocNum=a.DocID,b.DocDate as DocDate,
	Convenio=isnull(e.Name,''),a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=0,Operador='',GLN='',Cuit='',EntidadID=0,Entidad='',
	a.n_remito,a.n_factura
	From [snt].[TransacInf] a
	Left Outer Join [sto].[Losses] b On a.DocID=b.DocID
	Left Outer Join [sto].[Stocks] e On b.StockID=e.StockID
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Where a.Doc='PE'
	Group By a.TransNum,a.CreDate,a.Doc,a.DocID,b.DocDate,
		e.Name,a.f_evento,a.h_evento,a.id_evento,g.Name,a.State,a.ErrMsg,
		a.gln_origen,a.cuit_origen,a.n_remito,a.n_factura
GO
