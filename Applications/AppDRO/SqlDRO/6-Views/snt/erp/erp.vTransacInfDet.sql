--Create Schema erp
--GO
IF EXISTS(SELECT 1 from sys.views where name='vTransacAnnDet' and type='v')
	DROP VIEW [erp].[vTransacAnnDet]
IF EXISTS(SELECT 1 from sys.views where name='vTransacInfDet' and type='v')
	DROP VIEW [erp].[vTransacInfDet]
GO
Create Or Alter View [erp].[vTransacInfDet]
As
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=0,DocNum=b.DocNo,b.UpdDate as DocDate,
	Convenio=e.Name,a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=b.LogAgentID,Operador=c.Name,
	GLN=a.gln_origen,CUIT=a.cuit_origen,
	EntidadID=b.SupplierID,Entidad=d.Name,a.n_remito,a.n_factura,
	a.SerialID,a.GTIN,a.numero_serial,
	i.ProductID,ProductName=i.Name,i.Detail,a.lote,a.vencimiento
	From [snt].[TransacInf] a
	Left Outer Join [ERPBosch].[Purchasing].[Receivings] b On a.DocID=b.DocID
	Left Outer Join [ERPBosch].[Purchasing].[Suppliers] c On b.LogAgentID=c.SupplierID
	Left Outer Join [ERPBosch].[Purchasing].[Suppliers] d On b.SupplierID=d.SupplierID
	Left Outer Join [ERPBosch].[Products].[Agreements] e On b.AgreeID=e.AgreeID
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Left Outer Join [ERPBosch].[Products].[ProdItems] h On a.SerialID=h.ItemID
	Left Outer Join [ERPBosch].[Products].[Products] i On h.ProductID=i.ProductID
	Where a.Doc='IC'

Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=0,DocNum=b.DocNo,b.UpdDate as DocDate,
	Convenio=e.Name,a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=b.LogAgentID,Operador=c.Name,
	GLN=a.gln_destino,CUIT=a.cuit_destino,	
	EntidadID=b.SupplierID,Entidad=d.Name,a.n_remito,a.n_factura,
	a.SerialID,a.GTIN,a.numero_serial,
	h.ProductID,ProductName=i.Name,i.Detail,a.lote,a.vencimiento
	From [snt].[TransacInf] a
	Left Outer Join [ERPBosch].[Purchasing].[Devolutions] b On a.DocID=b.DocID
	Left Outer Join [ERPBosch].[Purchasing].[Suppliers] c On b.LogAgentID=c.SupplierID
	Left Outer Join [ERPBosch].[Purchasing].[Suppliers] d On b.SupplierID=d.SupplierID
	Left Outer Join [ERPBosch].[Products].[Agreements] e On b.AgreeID=e.AgreeID
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Left Outer Join [ERPBosch].[Products].[ProdItems] h On a.SerialID=h.ItemID
	Left Outer Join [ERPBosch].[Products].[Products] i On h.ProductID=i.ProductID
	Where a.Doc='DC'  and a.State=' ' and a.ErrMsg<>''
Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=b.SucNo,DocNum=b.DocNo,b.UpdDate as DocDate,
	Convenio=e.Name,a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=b.LogAgentID,Operador=c.Name,
	GLN=a.gln_destino,CUIT=a.cuit_destino,
	EntidadID=b.CustomerID,Entidad=d.Name,a.n_remito,a.n_factura,
	a.SerialID,a.GTIN,a.numero_serial,
	h.ProductID,ProductName=i.Name,i.Detail,a.lote,a.vencimiento
	From [snt].[TransacInf] a
	Left Outer Join [ERPBosch].[Sales].[Remits] b On a.DocID=b.DocID
	Left Outer Join [ERPBosch].[Sales].[Customers] c On b.LogAgentID=c.CustomerID
	Left Outer Join [ERPBosch].[Sales].[Customers] d On b.CustomerID=d.CustomerID
	Left Outer Join [ERPBosch].[Sales].[InvTypes] e On b.InvType=e.InvTypeID
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Left Outer Join [ERPBosch].[Products].[ProdItems] h On a.SerialID=h.ItemID
	Left Outer Join [ERPBosch].[Products].[Products] i On h.ProductID=i.ProductID
	Where a.Doc='RV' 
Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=b.SucNo,DocPto=b.DocNo,b.UpdDate as DocDate,
	Convenio=e.Name,a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=b.LogAgentID,Operador=c.Name,
	GLN=a.gln_destino,CUIT=a.cuit_destino,
	EntidadID=b.CustomerID,Entidad=d.Name,a.n_remito,a.n_factura,
	a.SerialID,a.GTIN,a.numero_serial,
	h.ProductID,ProductName=i.Name,i.Detail,a.lote,a.vencimiento
	From [snt].[TransacInf] a
	Left Outer Join [ERPBosch].[Sales].[Invoices] b On a.DocID=b.DocID
	Left Outer Join [ERPBosch].[Sales].[Customers] c On b.LogAgentID=c.CustomerID
	Left Outer Join [ERPBosch].[Sales].[Customers] d On b.CustomerID=d.CustomerID
	Left Outer Join [ERPBosch].[Sales].[InvTypes] e On b.InvType=e.InvTypeID
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Left Outer Join [ERPBosch].[Products].[ProdItems] h On a.SerialID=h.ItemID
	Left Outer Join [ERPBosch].[Products].[Products] i On h.ProductID=i.ProductID
	Where a.Doc='FV' 	
Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=0,DocNum=b.DocID,b.UpdDate as DocDate,
	Convenio=e.Name,a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=b.LogAgentID,Operador=c.Name,
	GLN=a.gln_origen,CUIT=a.cuit_origen,
	EntidadID=b.CustomerID,Entidad=d.Name,a.n_remito,a.n_factura,
	a.SerialID,a.GTIN,a.numero_serial,
	h.ProductID,ProductName=i.Name,i.Detail,a.lote,a.vencimiento
	From [snt].[TransacInf] a
	Left Outer Join [ERPBosch].[Sales].[Devolutions] b On a.DocID=b.DocID
	Left Outer Join [ERPBosch].[Sales].[Customers] c On b.LogAgentID=c.CustomerID
	Left Outer Join [ERPBosch].[Sales].[Customers] d On b.CustomerID=d.CustomerID
	Left Outer Join [ERPBosch].[Products].[Agreements] e On b.AgreeID=e.AgreeID
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Left Outer Join [ERPBosch].[Products].[ProdItems] h On a.SerialID=h.ItemID
	Left Outer Join [ERPBosch].[Products].[Products] i On h.ProductID=i.ProductID
	Where a.Doc='DV'
Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=0,DocNum=b.DocNo,b.UpdDate as DocDate,
	Convenio=e.Name,a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=0,Operador='',GLN='',Cuit='',EntidadID=0,Entidad='',
	a.n_remito,a.n_factura,a.SerialID,a.GTIN,a.numero_serial,
	h.ProductID,ProductName=i.Name,i.Detail,a.lote,a.vencimiento
	From [snt].[TransacInf] a
	Left Outer Join [ERPBosch].[Products].[StockDest] b On a.DocID=b.DocID
	Left Outer Join [ERPBosch].[Products].[Stocks] e On b.StockID=e.StockID 
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Left Outer Join [ERPBosch].[Products].[ProdItems] h On a.SerialID=h.ItemID
	Left Outer Join [ERPBosch].[Products].[Products] i On h.ProductID=i.ProductID
	Where a.Doc='DE'
Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=0,DocNum=b.DocNo,b.UpdDate as DocDate,
	Convenio=e.Name,a.f_evento,a.h_evento,a.id_evento,evento=isnull(g.Name,''),
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=0,Operador='',GLN='',Cuit='',EntidadID=0,Entidad='',
	a.n_remito,a.n_factura,a.SerialID,a.GTIN,a.numero_serial,
	h.ProductID,ProductName=i.Name,i.Detail,a.lote,a.vencimiento
	From [snt].[TransacInf] a
	Left Outer Join [ERPBosch].[Products].[StockPerd] b On a.DocID=b.DocID
	Left Outer Join [ERPBosch].[Products].[Stocks] e On b.StockID=e.StockID 
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Left Outer Join [ERPBosch].[Products].[ProdItems] h On a.SerialID=h.ItemID
	Left Outer Join [ERPBosch].[Products].[Products] i On h.ProductID=i.ProductID
	Where a.Doc='PE'
GO

Create Or Alter View [erp].[vTransacAnnDet]
As
	Select a.* From [erp].[vTransacInfDet] a
		Left Outer Join [snt].[TransacAnn] b On a.Doc=b.Doc and a.DocID=b.DocID 
			and a.SerialID=b.SerialID and a.TransNum=b.TransNum
		Where a.State='A' and b.AnnTransNum is not null
GO
