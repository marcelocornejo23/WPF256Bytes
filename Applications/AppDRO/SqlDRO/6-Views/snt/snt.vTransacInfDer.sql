Create or Alter View [snt].[vTransacInfDer]
As
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=0,DocNum=b.DocID,b.DocDate as DocDate,
	Convenio=e.Name,a.f_evento,a.h_evento,
	id_evento=b.EventID,evento=b.EventName,
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=b.AgentID,Operador=b.AgentName,GLN=b.Gln,CUIT=b.Cuit,
	EntidadID=b.EntityID,Entidad=b.EntityName,
	b.RemLet,b.RemPto,b.RemNum,b.InvLet,b.InvPto,b.InvNum,
	a.SerialID,a.GTIN,
	numero_serial=case when substring(tracecode,1,3)='414' then 
		substring(tracecode,4,13)+SUBSTRING(tracecode,19,7) else SUBSTRING(TraceCode,19,20) end,
	i.ProductID,ProductName=i.Name,i.Detail,
	Lote=j.Batch,Vencimiento=convert(nvarchar(MAX),j.VtoDate,103)
	From [snt].[TransacInf] a
	Left Outer Join [snt].[vReceivings] b On a.DocID=b.DocID
	Left Outer Join [pur].[InvTypes] e On b.InvTypeID=e.InvTypeID
	Left Outer Join [pro].[ProdSerials] h On a.SerialID=h.SerialID
	Left Outer Join [pro].[Products] i On h.ProductID=i.ProductID
	Left Outer Join [pro].[Batchs] j On h.BatchID=j.BatchID
	Where a.Doc='IC'

Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=0,DocNum=b.DocID,b.DocDate as DocDate,
	Convenio=e.Name,a.f_evento,a.h_evento,
	id_evento=b.EventID,evento=b.EventName,
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=b.AgentID,Operador=b.AgentName,GLN=b.Gln,CUIT=b.Cuit,
	EntidadID=b.EntityID,Entidad=b.EntityName,
	b.RemLet,b.RemPto,b.RemNum,b.InvLet,b.InvPto,b.InvNum,
	a.SerialID,a.GTIN,a.numero_serial,
	h.ProductID,ProductName=i.Name,i.Detail,a.lote,a.vencimiento
	From [snt].[TransacInf] a
	Left Outer Join [snt].[vPDevolutions] b On a.DocID=b.DocID
	Left Outer Join [pur].[WorkOrdersDev] x On b.WorkID=x.WorkID
	Left Outer Join [sto].[Stocks] e On b.StockID=e.StockID
	Left Outer Join [pro].[ProdSerials] h On a.SerialID=h.SerialID
	Left Outer Join [pro].[Products] i On h.ProductID=i.ProductID
	Where a.Doc='DC'
Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=b.RemPto,DocNum=b.RemNum,b.DocDate as DocDate,
	Convenio=e.Name,a.f_evento,a.h_evento,
	id_evento=b.EventID,evento=b.EventName,
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=b.AgentID,Operador=b.AgentName,GLN=b.Gln,CUIT=b.Cuit,
	EntidadID=b.EntityID,Entidad=b.EntityName,
	b.RemLet,b.RemPto,b.RemNum,b.InvLet,b.InvPto,b.InvNum,
	a.SerialID,a.GTIN,a.numero_serial,
	h.ProductID,ProductName=i.Name,i.Detail,a.lote,a.vencimiento
	From [snt].[TransacInf] a
	Left Outer Join [snt].[vDispatchNotes] b On a.DocID=b.DocID
	Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
	Left Outer Join [pro].[ProdSerials] h On a.SerialID=h.SerialID
	Left Outer Join [pro].[Products] i On h.ProductID=i.ProductID
	Where a.Doc='RV' 
Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=b.InvPto,DocPto=b.InvNum,b.DocDate as DocDate,
	Convenio=e.Name,a.f_evento,a.h_evento,
	id_evento=b.EventID,evento=b.EventName,
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=b.AgentID,Operador=b.AgentName,GLN=b.Gln,CUIT=b.Cuit,
	EntidadID=b.EntityID,Entidad=b.EntityName,
	b.RemLet,b.RemPto,b.RemNum,b.InvLet,b.InvPto,b.InvNum,
	a.SerialID,a.GTIN,a.numero_serial,
	h.ProductID,ProductName=i.Name,i.Detail,a.lote,a.vencimiento
	From [snt].[TransacInf] a
	Left Outer Join [snt].[vInvoices] b On a.DocID=b.DocID
	Left Outer Join [sal].[InvTypes] e On b.InvTypeID=e.InvTypeID
	Left Outer Join [pro].[ProdSerials] h On a.SerialID=h.SerialID
	Left Outer Join [pro].[Products] i On h.ProductID=i.ProductID
	Where a.Doc='FV' 	
Union
Select a.TransNum,a.CreDate,a.Doc,a.DocID,
	DocPto=0,DocNum=b.DocID,b.DocDate as DocDate,
	Convenio=e.Name,a.f_evento,a.h_evento,
	id_evento=b.EventID,evento=b.EventName,
	ErrMsg=case when a.State='A' then 'Transaccion Anulada '+RTRIM(a.ErrMsg)
		else RTRIM(a.ErrMsg) end,a.State,	
	OperadorID=b.AgentID,Operador=b.AgentName,GLN=b.Gln,CUIT=b.Cuit,
	EntidadID=b.EntityID,Entidad=b.EntityName,
	b.RemLet,b.RemPto,b.RemNum,b.InvLet,b.InvPto,b.InvNum,
	a.SerialID,a.GTIN,a.numero_serial,
	h.ProductID,ProductName=i.Name,i.Detail,a.lote,a.vencimiento
	From [snt].[TransacInf] a
	Left Outer Join [snt].[vSDevolutions] b On a.DocID=b.DocID
		and a.SerialID=b.SerialID
	Left Outer Join [sal].[WorkOrdersDev] x On b.WorkID=x.WorkID
	Left Outer Join [sto].[Stocks] e On b.StockID=e.StockID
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
	b.RemLet,b.RemPto,b.RemNum,b.InvLet,b.InvPto,b.InvNum,
	a.SerialID,a.GTIN,a.numero_serial,
	h.ProductID,ProductName=i.Name,i.Detail,a.lote,a.vencimiento
	From [snt].[TransacInf] a
	Left Outer Join [snt].[vDestructions] b On a.DocID=b.DocID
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
	b.RemLet,b.RemPto,b.RemNum,b.InvLet,b.InvPto,b.InvNum,
	a.SerialID,a.GTIN,a.numero_serial,
	h.ProductID,ProductName=i.Name,i.Detail,a.lote,a.vencimiento
	From [snt].[TransacInf] a
	Left Outer Join [snt].[vLosses] b On a.DocID=b.DocID
	Left Outer Join [sto].[Stocks] e On b.StockID=e.StockID 
	Left Outer Join [snt].[Events] f On a.id_evento=f.EventID
	Left Outer Join [snt].[EventTypes] g On f.EventTypeID=g.EventTypeID
	Left Outer Join [pro].[ProdSerials] h On a.SerialID=h.SerialID
	Left Outer Join [pro].[Products] i On h.ProductID=i.ProductID
	Where a.Doc='PE'
GO
