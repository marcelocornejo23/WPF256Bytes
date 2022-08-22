Create Or Alter View [snt].[vReceivings]
As
	Select a.DocID,a.DocDate,a.RemLet,a.RemPto,a.RemNum,
		a.InvLet,a.InvPto,a.InvNum,a.InvTypeID,
		EntityID=a.SupplierID,EntityName=isnull(b.Name,''),
		a.AgentID,AgentName=isnull(c.Name,''),
		Gln=isnull(c.Gln,''),Cuit=isnull(c.Cuit,''),
		EventID=isnull(d.EventID,0),
		EventName=isnull(d.EventName,''),EventType=isnull(d.EventType,'')
		From [pur].[Receivings] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [snt].[Agents] c On a.AgentID=c.AgentID
		Left Outer Join [snt].[vEvents] d On a.EventTypeID=d.EventTypeID
			and d.ATypeTID=4 and d.ATypeSID=c.ATypeID
GO

Create Or Alter View [snt].[vDispatchNotes]
As
	Select a.DocID,a.DocDate,a.WorkID,a.InvTypeID,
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
			and d.ATypeSID=4 and d.ATypeTID=c.ATypeID
GO

Create Or Alter View [snt].[vInvoices]
As
	Select a.DocID,a.DocDate,a.WorkID,a.InvTypeID,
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
			and d.ATypeSID=4 and d.ATypeTID=c.ATypeID
GO

Create Or Alter View [snt].[vPDevolutions]
As
	Select a.DocID,a.DocDate,a.WorkID,RemLet=isnull(c.DocLet,''),
		RemPto=isnull(c.DocPto,0),RemNum=isnull(c.DocNum,0),
		InvLet='',InvPto=0,InvNum=0,a.StockID,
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
			and f.ATypeSID=4 and f.ATypeTID=e.ATypeID
GO


Create Or Alter View [snt].[vSDevolutions]
As
	Select a.DocID,a.DocDate,a.StockID,a.WorkID,b.SerialID,
		RemLet=case when f.DevLet='R' then f.DevLet else '' end,
		RemPto=case when f.DevLet='R' then f.DevPto else 0 end,
		RemNum=case when f.DevLet='R' then f.DevNum else 0 end,
		InvLet=case when f.DevLet='R' then '' else f.DevLet end,
		InvPto=case when f.DevLet='R' then 0 else f.DevPto end,
		InvNum=case when f.DevLet='R' then 0 else f.DevNum end,
		EntityID=c.CustomerID,EntityName=isnull(d.Name,''),
		c.AgentID,AgentName=isnull(e.Name,''),
		Gln=isnull(e.Gln,''),Cuit=isnull(e.Cuit,''),
		EventID=isnull(z.EventID,0),
		EventName=isnull(z.EventName,''),EventType=isnull(z.EventType,'')
		From [sal].[DevReceivings] a
		Left Outer Join [sal].[DevReceivingsDetail] b On a.DocID=b.DocID
		Left Outer Join [sal].[WorkOrdersDev] c On a.WorkID=c.WorkID
		Left Outer Join [sal].[Customers] d On c.CustomerID=d.CustomerID
		Left Outer Join [snt].[Agents] e On c.AgentID=e.AgentID
		Left Outer Join [sal].[vDevOrders] f On b.OrdID=f.DocID
		Left Outer Join [snt].[vEvents] z On a.EventTypeID=z.EventTypeID
			and z.ATypeTID=4 and z.ATypeSID=e.ATypeID
		Group By a.DocID,a.DocDate,a.StockID,a.WorkID,
			f.DevLet,f.DevPto,f.DevNum,
			c.CustomerID,d.Name,c.AgentID,e.Name,e.ATypeID,
			e.Gln,e.Cuit,z.EventID,z.EventName,z.EventType
GO

Create Or Alter View [snt].[vDestructions]
As
	Select a.DocID,a.DocDate,a.WorkID,a.StockID,
		RemLet=isnull(c.DocLet,''),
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
	Select a.DocID,a.DocDate,a.StockID,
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