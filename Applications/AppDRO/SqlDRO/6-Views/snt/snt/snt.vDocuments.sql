IF EXISTS(SELECT 1 from sys.views where name='vReceivings' and type='v')
	DROP VIEW [snt].[vReceivings]
IF EXISTS(SELECT 1 from sys.views where name='vDispatchNotes' and type='v')
	DROP VIEW [snt].[vDispatchNotes]
IF EXISTS(SELECT 1 from sys.views where name='vInvoices' and type='v')
	DROP VIEW [snt].[vInvoices]
IF EXISTS(SELECT 1 from sys.views where name='vPDevolutions' and type='v')
	DROP VIEW [snt].[vPDevolutions]
IF EXISTS(SELECT 1 from sys.views where name='vSDevolutions' and type='v')
	DROP VIEW [snt].[vSDevolutions]
IF EXISTS(SELECT 1 from sys.views where name='vDestructions' and type='v')
	DROP VIEW [snt].[vDestructions]
IF EXISTS(SELECT 1 from sys.views where name='vLosses' and type='v')
	DROP VIEW [snt].[vLosses]
GO

Create View [snt].[vReceivings]
As
	Select a.DocID,a.DocDate,a.RemLet,a.RemPto,a.RemNum,
		a.InvLet,a.InvPto,a.InvNum,
		EntityID=a.SupplierID,EntityName=isnull(b.Name,''),
		a.LogAgentID,LogAgentName=isnull(c.Name,''),
		Gln=isnull(c.Gln,''),Cuit=isnull(c.Cuit,''),
		EventID=isnull(d.EventID,0),
		EventName=isnull(d.EventName,''),EventType=isnull(d.EventType,'')
		From [pur].[Receivings] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [pur].[Suppliers] c On a.LogAgentID=c.SupplierID
		Left Outer Join [snt].[vEvents] d On a.EventTypeID=d.EventTypeID
			and d.ATypeTID=1 and d.ATypeSID=c.ATypeID
GO

Create View [snt].[vDispatchNotes]
As
	Select a.DocID,a.DocDate,
		RemLet=a.DocLet,RemPto=a.DocPto,RemNum=a.DocNum,
		InvLet='',InvPto=0,InvNum=0,
		EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
		a.LogAgentID,LogAgentName=isnull(c.Name,''),
		Gln=isnull(c.Gln,''),Cuit=isnull(c.Cuit,''),
		EventID=isnull(d.EventID,0),
		EventName=isnull(d.EventName,''),EventType=isnull(d.EventType,'')
		From [sal].[DispatchNotes] a
		Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
		Left Outer Join [sal].[Customers] c On a.LogAgentID=c.CustomerID
		Left Outer Join [snt].[vEvents] d On a.EventTypeID=d.EventTypeID
			and d.ATypeSID=1 and d.ATypeTID=c.ATypeID
GO

Create View [snt].[vInvoices]
As
	Select a.DocID,a.DocDate,
		RemLet='',RemPto=0,RemNum=0,
		InvLet=a.DocLet,InvPto=a.DocPto,InvNum=a.DocNum,
		EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
		a.LogAgentID,LogAgentName=isnull(c.Name,''),
		Gln=isnull(c.Gln,''),Cuit=isnull(c.Cuit,''),
		EventID=isnull(d.EventID,0),
		EventName=isnull(d.EventName,''),EventType=isnull(d.EventType,'')
		From [sal].[Invoices] a
		Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
		Left Outer Join [sal].[Customers] c On a.LogAgentID=c.CustomerID
		Left Outer Join [snt].[vEvents] d On a.EventTypeID=d.EventTypeID
			and d.ATypeSID=1 and d.ATypeTID=c.ATypeID
GO

Create View [snt].[vPDevolutions]
As
	Select a.DocID,a.DocDate,
		RemLet=a.DocLet,RemPto=a.DocPto,RemNum=a.DocNum,
		InvLet='',InvPto=0,InvNum=0,
		EntityID=a.SupplierID,EntityName=isnull(b.Name,''),
		a.LogAgentID,LogAgentName=isnull(c.Name,''),
		Gln=isnull(c.Gln,''),Cuit=isnull(c.Cuit,''),
		EventID=isnull(d.EventID,0),
		EventName=isnull(d.EventName,''),EventType=isnull(d.EventType,'')
		From [pur].[Devolutions] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [pur].[Suppliers] c On a.LogAgentID=c.SupplierID
		Left Outer Join [snt].[vEvents] d On a.EventTypeID=d.EventTypeID
			and d.ATypeSID=1 and d.ATypeTID=c.ATypeID
GO

Create View [snt].[vSDevolutions]
As
	Select a.DocID,a.DocDate,
		RemLet=case when c.DocLet='R' then c.DocLet else '' end,
		RemPto=case when c.DocLet='R' then c.DocPto else 0 end,
		RemNum=case when c.DocLet='R' then c.DocNum else 0 end,
		InvLet=case when c.DocLet='R' then '' else c.DocLet end,
		InvPto=case when c.DocLet='R' then 0 else c.DocPto end,
		InvNum=case when c.DocLet='R' then 0 else c.DocNum end,
		EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
		c.LogAgentID,LogAgentName=isnull(d.Name,''),
		Gln=isnull(d.Gln,''),Cuit=isnull(d.Cuit,''),
		EventID=isnull(z.EventID,0),
		EventName=isnull(z.EventName,''),EventType=isnull(z.EventType,'')
		From [sal].[Devolutions] a
		Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
		Left Outer Join [sal].[vDevOrders] c On a.OrdID=c.DocID
		Left Outer Join [sal].[Customers] d On c.LogAgentID=d.CustomerID
		Left Outer Join [snt].[vEvents] z On c.EventTypeID=z.EventTypeID
			and z.ATypeTID=1 and z.ATypeSID=d.ATypeID
GO

Create View [snt].[vDestructions]
As
	Select a.DocID,a.DocDate,
		RemLet=a.DocLet,RemPto=a.DocPto,RemNum=a.DocNum,
		InvLet='',InvPto=0,InvNum=0,
		EntityID=0,EntityName='',
		LogAgentID=0,LogAgentName='',
		Gln='',Cuit='',
		EventID=isnull(d.EventID,0),
		EventName=isnull(d.EventName,''),EventType=isnull(d.EventType,'')
		From [sto].[Destructions] a
		Left Outer Join [snt].[vEvents] d On a.EventTypeID=d.EventTypeID
GO

Create View [snt].[vLosses]
As
	Select a.DocID,a.DocDate,
		RemLet='',RemPto=0,RemNum=0,
		InvLet='',InvPto=0,InvNum=0,
		EntityID=0,EntityName='',
		LogAgentID=0,LogAgentName='',
		Gln='',Cuit='',
		EventID=isnull(d.EventID,0),
		EventName=isnull(d.EventName,''),EventType=isnull(d.EventType,'')
		From [sto].[Losses] a
		Left Outer Join [snt].[vEvents] d On a.EventTypeID=d.EventTypeID
GO