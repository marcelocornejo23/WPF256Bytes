Create Or Alter View [snt].[vReceivings]
As
	Select a.DocID,a.DocDate,a.RemLet,a.RemPto,a.RemNum,
		a.InvLet,a.InvPto,a.InvNum,
		EntityID=a.SupplierID,EntityName=isnull(b.Name,''),
		a.AgentID,AgentName=isnull(c.Name,''),
		Gln=isnull(c.Gln,''),Cuit=isnull(c.Cuit,''),
		EventID=isnull(d.EventID,0),
		EventName=isnull(d.EventName,''),EventType=isnull(d.EventType,'')
		From [pur].[Receivings] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [snt].[Agents] c On a.AgentID=c.AgentID
		Left Outer Join [snt].[vEvents] d On a.EventTypeID=d.EventTypeID
			and d.ATypeTID=1 and d.ATypeSID=c.ATypeID
GO

Create Or Alter View [snt].[vDispatchNotes]
As
	Select a.DocID,a.DocDate,
		RemLet=a.DocLet,RemPto=a.DocPto,RemNum=a.DocNum,
		InvLet='',InvPto=0,InvNum=0,
		EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
		a.AgentID,AgentName=isnull(c.Name,''),
		Gln=isnull(c.Gln,''),Cuit=isnull(c.Cuit,''),
		EventID=isnull(d.EventID,0),
		EventName=isnull(d.EventName,''),EventType=isnull(d.EventType,'')
		From [sal].[DispatchNotes] a
		Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
		Left Outer Join [snt].[Agents] c On a.AgentID=c.AgentID
		Left Outer Join [snt].[vEvents] d On a.EventTypeID=d.EventTypeID
			and d.ATypeSID=1 and d.ATypeTID=c.ATypeID
GO

Create Or Alter View [snt].[vInvoices]
As
	Select a.DocID,a.DocDate,
		RemLet='',RemPto=0,RemNum=0,
		InvLet=a.DocLet,InvPto=a.DocPto,InvNum=a.DocNum,
		EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
		a.AgentID,AgentName=isnull(c.Name,''),
		Gln=isnull(c.Gln,''),Cuit=isnull(c.Cuit,''),
		EventID=isnull(d.EventID,0),
		EventName=isnull(d.EventName,''),EventType=isnull(d.EventType,'')
		From [sal].[Invoices] a
		Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
		Left Outer Join [snt].[Agents] c On a.AgentID=c.AgentID
		Left Outer Join [snt].[vEvents] d On a.EventTypeID=d.EventTypeID
			and d.ATypeSID=1 and d.ATypeTID=c.ATypeID
GO

Create Or Alter View [snt].[vPDevolutions]
As
	Select a.DocID,a.DocDate,RemLet=isnull(c.DocLet,''),
		RemPto=isnull(c.DocPto,0),RemNum=isnull(c.DocNum,0),
		InvLet='',InvPto=0,InvNum=0,
		EntityID=b.SupplierID,EntityName=isnull(d.Name,''),
		b.AgentID,AgentName=isnull(e.Name,''),
		Gln=isnull(e.Gln,''),Cuit=isnull(e.Cuit,''),
		EventID=isnull(f.EventID,0),
		EventName=isnull(f.EventName,''),EventType=isnull(f.EventType,'')
		From [pur].[Devolutions] a
		Left Outer Join [pur].[WorkOrdersDev] b On a.WorkID=b.WorkID
		Left Outer Join [pur].[DispatchNotes] c On a.DisID=c.DocID
		Left Outer Join [pur].[Suppliers] d On b.SupplierID=d.SupplierID
		Left Outer Join [snt].[Agents] e On b.AgentID=e.AgentID
		Left Outer Join [snt].[vEvents] f On a.EventTypeID=f.EventTypeID
			and f.ATypeSID=1 and f.ATypeTID=e.ATypeID
GO


Create Or Alter View [snt].[vSDevolutions]
As
	Select a.DocID,a.DocDate,
		RemLet=case when c.DocLet='R' then c.DocLet else '' end,
		RemPto=case when c.DocLet='R' then c.DocPto else 0 end,
		RemNum=case when c.DocLet='R' then c.DocNum else 0 end,
		InvLet=case when c.DocLet='R' then '' else c.DocLet end,
		InvPto=case when c.DocLet='R' then 0 else c.DocPto end,
		InvNum=case when c.DocLet='R' then 0 else c.DocNum end,
		EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
		c.AgentID,AgentName=isnull(d.Name,''),
		Gln=isnull(d.Gln,''),Cuit=isnull(d.Cuit,''),
		EventID=isnull(z.EventID,0),
		EventName=isnull(z.EventName,''),EventType=isnull(z.EventType,'')
		From [sal].[DevReceivings] a
		Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
		Left Outer Join [sal].[vDevOrders] c On a.OrdID=c.DocID
		Left Outer Join [snt].[Agents] d On a.AgentID=d.AgentID
		Left Outer Join [snt].[vEvents] z On c.EventTypeID=z.EventTypeID
			and z.ATypeTID=1 and z.ATypeSID=d.ATypeID
GO

Create Or Alter View [snt].[vDestructions]
As
	Select a.DocID,a.DocDate,RemLet=isnull(c.DocLet,''),
		RemPto=isnull(c.DocPto,0),RemNum=isnull(c.DocNum,0),
		InvLet='',InvPto=0,InvNum=0,
		EntityID=0,EntityName='',
		AgentID=0,AgentName='',
		Gln='',Cuit='',
		EventID=isnull(d.EventID,0),
		EventName=isnull(d.EventName,''),EventType=isnull(d.EventType,'')
		From [sto].[Destructions] a
		Left Outer Join [sto].[DispatchNotes] c On a.DisID=c.DocID
		Left Outer Join [snt].[vEvents] d On a.EventTypeID=d.EventTypeID
GO

Create Or Alter View [snt].[vLosses]
As
	Select a.DocID,a.DocDate,
		RemLet='',RemPto=0,RemNum=0,
		InvLet='',InvPto=0,InvNum=0,
		EntityID=0,EntityName='',
		AgentID=0,AgentName='',
		Gln='',Cuit='',
		EventID=isnull(d.EventID,0),
		EventName=isnull(d.EventName,''),EventType=isnull(d.EventType,'')
		From [sto].[Losses] a
		Left Outer Join [snt].[vEvents] d On a.EventTypeID=d.EventTypeID
GO