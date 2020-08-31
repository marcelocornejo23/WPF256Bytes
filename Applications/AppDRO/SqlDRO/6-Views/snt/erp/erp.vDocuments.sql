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

Create Or Alter View [snt].[vReceivings]
As
	Select DocID=a.DocNo,a.DocDate,
		RemLet='R',RemPto=a.RemSucNo,RemNum=a.RemNo,
		InvLet=a.InvL,InvPto=a.InvSucNo,InvNum=a.InvNo,
		EntityID=a.SupplierID,EntityName=isnull(b.Name,''),
		a.LogAgentID,LogAgentName=isnull(c.Name,''),
		Gln=isnull(c.Gln,''),Cuit=isnull(c.Cuit,''),
		EventID=isnull(d.EventID,0),
		EventName=isnull(d.EventName,''),EventType=isnull(d.EventType,'')
		From [ERPBosch].[Purchasing].[Receivings] a
		Left Outer Join [ERPBosch].[Purchasing].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [ERPBosch].[Purchasing].[Suppliers] c On a.LogAgentID=c.SupplierID
		Left Outer Join [snt].[vEvents] d On d.EventTypeID=2
			and d.ATypeTID=1 and d.ATypeSID=c.AgentID
GO

Create Or Alter View [snt].[vDispatchNotes]
As
	Select a.DocID,a.DocDate,
		RemLet='R',RemPto=a.SucNo,RemNum=a.DocNo,
		InvLet='',InvPto=0,InvNum=0,
		EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
		a.LogAgentID,LogAgentName=isnull(c.Name,''),
		Gln=isnull(c.Gln,''),Cuit=isnull(c.Cuit,''),
		EventID=isnull(d.EventID,0),
		EventName=isnull(d.EventName,''),EventType=isnull(d.EventType,'')
		From [ERPBosch].[Sales].[Remits] a
		Left Outer Join [ERPBosch].[Sales].[Customers] b On a.CustomerID=b.CustomerID
		Left Outer Join [ERPBosch].[Sales].[Customers] c On a.LogAgentID=c.CustomerID
		Left Outer Join [snt].[vEvents] d On d.EventTypeID=1
			and d.ATypeTID=c.AgentID and d.ATypeSID=1
GO

Create Or Alter View [snt].[vInvoices]
As
	Select a.DocID,a.DocDate,
		RemLet='',RemPto=0,RemNum=0,
		InvLet=a.DocL,InvPto=a.SucNo,InvNum=a.DocNo,
		EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
		a.LogAgentID,LogAgentName=isnull(c.Name,''),
		Gln=isnull(c.Gln,''),Cuit=isnull(c.Cuit,''),
		EventID=isnull(d.EventID,0),
		EventName=isnull(d.EventName,''),EventType=isnull(d.EventType,'')
		From [ERPBosch].[Sales].[Invoices] a
		Left Outer Join [ERPBosch].[Sales].[Customers] b On a.CustomerID=b.CustomerID
		Left Outer Join [ERPBosch].[Sales].[Customers] c On a.LogAgentID=c.CustomerID
		Left Outer Join [snt].[vEvents] d On d.EventTypeID=1
			and d.ATypeTID=c.AgentID and d.ATypeSID=1
GO

Create Or Alter View [snt].[vPDevolutions]
As
	Select a.DocID,a.DocDate,
		RemLet='R',RemPto=0,RemNum=a.DocNo,
		InvLet='',InvPto=0,InvNum=0,
		EntityID=a.SupplierID,EntityName=isnull(b.Name,''),
		a.LogAgentID,LogAgentName=isnull(c.Name,''),
		Gln=isnull(c.Gln,''),Cuit=isnull(c.Cuit,''),
		EventID=isnull(d.EventID,0),
		EventName=isnull(d.EventName,''),EventType=isnull(d.EventType,'')
		From [ERPBosch].[Purchasing].[Devolutions] a
		Left Outer Join [ERPBosch].[Purchasing].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [ERPBosch].[Purchasing].[Suppliers] c On a.LogAgentID=c.SupplierID
		Left Outer Join [snt].[vEvents] d On d.EventTypeID=
			case when a.EventID in (45,46,47,48) then 5
				when a.EventID in (55,56,57,58) then 18
				when a.EventID in (63,64,65,66) then 20 end
			and d.ATypeTID=c.AgentID and d.ATypeSID=1
GO

Create Or Alter View [snt].[vSDevolutions]
As
	Select a.DocID,DocDate=a.UpdDate,
		RemLet=case when f.DevL='R' then f.DevL else '' end,
		RemPto=case when f.DevL='R' then f.SucNo else 0 end,
		RemNum=case when f.DevL='R' then f.DocNo else 0 end,
		InvLet=case when f.DevL='R' then '' else f.DevL end,
		InvPto=case when f.DevL='R' then 0 else f.SucNo end,
		InvNum=case when f.DevL='R' then 0 else f.DocNo end,
		EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
		c.LogAgentID,LogAgentName=isnull(c.Name,''),
		Gln=isnull(c.Gln,''),Cuit=isnull(c.Cuit,''),
		EventID=isnull(d.EventID,0),
		EventName=isnull(d.EventName,''),EventType=isnull(d.EventType,'')
		From [ERPBosch].[Sales].[Devolutions] a
		Left Outer Join [ERPBosch].[Sales].[Customers] b On a.CustomerID=b.CustomerID
		Left Outer Join [ERPBosch].[Sales].[Customers] c On a.LogAgentID=c.CustomerID
		Left Outer Join [snt].[vEvents] d On d.EventTypeID=
			case when a.EventID in (49,50,51,52,281) then 6
				when a.EventID in (59,60,61,62,285) then 19 
				when a.EventID in (67,68,69,70,289) then 21 end
					and d.ATypeTID=1 and d.ATypeSID=c.AgentID
		Left Outer Join [ERPBosch].[Sales].[vDevOrders] f On a.OrdID=f.DocID
GO

Create Or Alter View [snt].[vDestructions]
As
	Select a.DocID,a.DocDate,
		RemLet='R',RemPto=0,RemNum=a.DocNo,
		InvLet='',InvPto=0,InvNum=0,
		EntityID=0,EntityName='',
		LogAgentID=0,LogAgentName='',
		Gln='',Cuit='',
		EventID=isnull(d.EventID,0),
		EventName=isnull(d.EventName,''),EventType=isnull(d.EventType,'')
		From [ERPBosch].[Products].[StockDest] a
		Left Outer Join [snt].[vEvents] d On d.EventTypeID=7
GO

Create Or Alter View [snt].[vLosses]
As
	Select a.DocID,a.DocDate,
		RemLet='R',RemPto=0,RemNum=a.DocNo,
		InvLet='',InvPto=0,InvNum=0,
		EntityID=0,EntityName='',
		LogAgentID=0,LogAgentName='',
		Gln='',Cuit='',
		EventID=isnull(d.EventID,0),
		EventName=isnull(d.EventName,''),EventType=isnull(d.EventType,'')
		From [ERPBosch].[Products].[StockPerd] a
		Left Outer Join [snt].[vEvents] d On d.EventTypeID=9
GO