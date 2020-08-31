IF EXISTS(SELECT 1 from sys.views where name='vTransacInfSum' and type='v')
	DROP VIEW [erp].[vTransacInfSum]
GO
Create Or Alter View [erp].[vTransacInfSum]
As
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=0,DocNum=b.DocNo,b.UpdDate as DocDate,
	Convenio=isnull(e.Name,''),a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=b.LogAgentID,Operador=c.Name,
	GLN=a.gln_origen,CUIT=a.cuit_origen,
	EntidadID=b.SupplierID,Entidad=d.Name,a.n_remito,a.n_factura
	From [snt].[TransacInf] a
	Left Outer Join [ERPBosch].[Purchasing].[Receivings] b On a.DocID=b.DocID
	Left Outer Join [ERPBosch].[Purchasing].[Suppliers] c On b.LogAgentID=c.SupplierID
	Left Outer Join [ERPBosch].[Purchasing].[Suppliers] d On b.SupplierID=d.SupplierID
	Left Outer Join [ERPBosch].[Products].[Agreements] e On b.AgreeID=e.AgreeID
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Where a.Doc='IC'
	Group By a.TransNum,a.CreDate,a.Doc,a.DocID,b.DocNo,b.UpdDate,
		e.Name,a.f_evento,a.h_evento,a.id_evento,g.Name,a.State,a.ErrMsg,
		a.gln_origen,a.cuit_origen,a.n_remito,a.n_factura,
		b.LogAgentID,c.Name,b.SupplierID,d.Name
Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=0,DocNum=b.DocNo,b.UpdDate as DocDate,
	Convenio=isnull(e.Name,''),a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=b.LogAgentID,Operador=c.Name,
	GLN=a.gln_destino,CUIT=a.cuit_destino,	
	EntidadID=b.SupplierID,Entidad=d.Name,a.n_remito,a.n_factura
	From [snt].[TransacInf] a
	Left Outer Join [ERPBosch].[Purchasing].[Devolutions] b On a.DocID=b.DocID
	Left Outer Join [ERPBosch].[Purchasing].[Suppliers] c On b.LogAgentID=c.SupplierID
	Left Outer Join [ERPBosch].[Purchasing].[Suppliers] d On b.SupplierID=d.SupplierID
	Left Outer Join [ERPBosch].[Products].[Agreements] e On b.AgreeID=e.AgreeID
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Where a.Doc='DC'
	Group By a.TransNum,a.CreDate,a.Doc,a.DocID,b.DocNo,b.UpdDate,
		e.Name,a.f_evento,a.h_evento,a.id_evento,g.Name,a.State,a.ErrMsg,
		a.gln_destino,a.cuit_destino,a.n_remito,a.n_factura,
		b.LogAgentID,c.Name,b.SupplierID,d.Name
Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=b.SucNo,DocPto=b.DocNo,b.UpdDate as DocDate,
	Convenio=isnull(e.Name,''),a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=b.LogAgentID,Operador=c.Name,
	GLN=a.gln_destino,CUIT=a.cuit_destino,
	EntidadID=b.CustomerID,Entidad=d.Name,a.n_remito,a.n_factura
	From [snt].[TransacInf] a
	Left Outer Join [ERPBosch].[Sales].[Remits] b On a.DocID=b.DocID
	Left Outer Join [ERPBosch].[Sales].[Customers] c On b.LogAgentID=c.CustomerID
	Left Outer Join [ERPBosch].[Sales].[Customers] d On b.CustomerID=d.CustomerID
	Left Outer Join [ERPBosch].[Sales].[InvTypes] e On b.InvType=e.InvTypeID
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Where a.Doc='RV'
	Group By a.TransNum,a.CreDate,a.Doc,a.DocID,b.SucNo,b.DocNo,b.UpdDate,
		e.Name,a.f_evento,a.h_evento,a.id_evento,g.Name,a.State,a.ErrMsg,
		a.gln_destino,a.cuit_destino,a.n_remito,a.n_factura,
		b.LogAgentID,c.Name,b.CustomerID,d.Name
Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=b.SucNo,DocPto=b.DocNo,b.UpdDate as DocDate,
	Convenio=isnull(e.Name,''),a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=b.LogAgentID,Operador=c.Name,
	GLN=a.gln_destino,CUIT=a.cuit_destino,
	EntidadID=b.CustomerID,Entidad=d.Name,a.n_remito,a.n_factura
	From [snt].[TransacInf] a
	Left Outer Join [ERPBosch].[Sales].[Invoices] b On a.DocID=b.DocID
	Left Outer Join [ERPBosch].[Sales].[Customers] c On b.LogAgentID=c.CustomerID
	Left Outer Join [ERPBosch].[Sales].[Customers] d On b.CustomerID=d.CustomerID
	Left Outer Join [ERPBosch].[Sales].[InvTypes] e On b.InvType=e.InvTypeID
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Where a.Doc='FV'
	Group By a.TransNum,a.CreDate,a.Doc,a.DocID,b.SucNo,b.DocNo,b.UpdDate,
		e.Name,a.f_evento,a.h_evento,a.id_evento,g.Name,a.State,a.ErrMsg,
		a.gln_destino,a.cuit_destino,a.n_remito,a.n_factura,
		b.LogAgentID,c.Name,b.CustomerID,d.Name
Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=0,DocNum=b.DocNo,b.UpdDate as DocDate,
	Convenio=isnull(e.Name,''),a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=b.LogAgentID,Operador=c.Name,
	GLN=a.gln_origen,CUIT=a.cuit_origen,
	EntidadID=b.CustomerID,Entidad=d.Name,a.n_remito,a.n_factura
	From [snt].[TransacInf] a
	Left Outer Join [ERPBosch].[Sales].[Devolutions] b On a.DocID=b.DocID
	Left Outer Join [ERPBosch].[Sales].[Customers] c On b.LogAgentID=c.CustomerID
	Left Outer Join [ERPBosch].[Sales].[Customers] d On b.CustomerID=d.CustomerID
	Left Outer Join [ERPBosch].[Products].[Agreements] e On b.AgreeID=e.AgreeID
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Where a.Doc='DV'
	Group By a.TransNum,a.CreDate,a.Doc,a.DocID,b.DocNo,b.UpdDate,
		e.Name,a.f_evento,a.h_evento,a.id_evento,g.Name,a.State,a.ErrMsg,
		a.gln_origen,a.cuit_origen,a.n_remito,a.n_factura,
		b.LogAgentID,c.Name,b.CustomerID,d.Name,b.DocID
Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=0,DocNum=b.DocNo,b.UpdDate as DocDate,
	Convenio=isnull(e.Name,''),a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=0,Operador='',GLN='',Cuit='',EntidadID=0,Entidad='',
	a.n_remito,a.n_factura
	From [snt].[TransacInf] a
	Left Outer Join [ERPBosch].[Products].[StockDest] b On a.DocID=b.DocID
	Left Outer Join [ERPBosch].[Products].[Stocks] e On b.StockID=e.StockID 
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Where a.Doc='DE'
	Group By a.TransNum,a.CreDate,a.Doc,a.DocID,b.DocNo,b.UpdDate,
		e.Name,a.f_evento,a.h_evento,a.id_evento,g.Name,a.State,a.ErrMsg,
		a.gln_origen,a.cuit_origen,a.n_remito,a.n_factura
Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=0,DocNum=b.DocNo,b.UpdDate as DocDate,
	Convenio=isnull(e.Name,''),a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=0,Operador='',GLN='',Cuit='',EntidadID=0,Entidad='',
	a.n_remito,a.n_factura
	From [snt].[TransacInf] a
	Left Outer Join [ERPBosch].[Products].[StockPerd] b On a.DocID=b.DocID
	Left Outer Join [ERPBosch].[Products].[Stocks] e On b.StockID=e.StockID 
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Where a.Doc='PE'
	Group By a.TransNum,a.CreDate,a.Doc,a.DocID,b.DocNo,b.UpdDate,
		e.Name,a.f_evento,a.h_evento,a.id_evento,g.Name,a.State,a.ErrMsg,
		a.gln_origen,a.cuit_origen,a.n_remito,a.n_factura
GO
