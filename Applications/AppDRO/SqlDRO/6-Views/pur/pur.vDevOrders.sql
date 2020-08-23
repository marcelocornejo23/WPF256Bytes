IF EXISTS(SELECT 1 from sys.views where name='vDosDevOrders' and type='v')
	DROP VIEW [pur].[vDosDevOrders]
IF EXISTS(SELECT 1 from sys.views where name='vDopDevOrders' and type='v')
	DROP VIEW [pur].[vDopDevOrders]
IF EXISTS(SELECT 1 from sys.views where name='vDocDevOrders' and type='v')
	DROP VIEW [pur].[vDocDevOrders]
IF EXISTS(SELECT 1 from sys.views where name='vDevOrders' and type='v')
	DROP VIEW [pur].[vDevOrders]
GO

Create View [pur].[vDevOrders]
As
	Select a.docid,a.doctyp,a.stockid,a.DocCauseID,a.DOrdTypeID,
		a.docdate,a.Priority,a.ingdoc,a.ingid,a.WarehID,
		a.Supplierid,SupplierName=isnull(b.Name,''),
		ProvCode=isnull(c.ProvCode,''),
		CityName=isnull(c.name,''),
		a.note,a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.upduser,a.upddate,a.creuser,a.credate
		From [pur].[DevOrders] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
GO

Create View [pur].[vDocDevOrders]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [pur].[vDevOrders] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create View [pur].[vDopDevOrders]
As
	Select a.DocID,b.PackID,b.ProductID
		From [pur].[DevOrders] a
		Left Outer Join [sto].[Transactions] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WarehID=b.WarehID
		Group By a.DocID,b.PackID,b.ProductID
GO

Create View [pur].[vDosDevOrders]
As
	Select a.DocID,b.PackID,b.ProductID,b.SerialID
		From [pur].[DevOrders] a
		Left Outer Join [sto].[Transactions] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WarehID=b.WarehID
GO

