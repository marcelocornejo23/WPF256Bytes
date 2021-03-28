Create Or Alter View [pur].[vDevolutions]
As
	Select a.docid,a.doctyp,a.stockid,a.WarehID,a.docdate,
		b.Supplierid,SupplierName=isnull(c.Name,''),
		ProvCode=isnull(d.ProvCode,''),
		CityName=isnull(d.name,''),
		a.eventtypeid,b.agentid,
		DocLet=isnull(r.DocLet,''),
		DocPto=isnull(r.DocPto,0),DocNum=isnull(r.DocNum,0),
		b.priority,b.notdispatch,b.coldtype,b.LargeVolumes,
		b.carrierid,b.packid,b.shiptypeid,b.shipid,b.shipdate,
		a.note,a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.upduser,a.upddate,a.creuser,a.credate
		From [pur].[Devolutions] a
		Left Outer Join [pur].[WorkOrdersDev] b On a.WorkID=b.WorkID
		Left Outer Join [pur].[Suppliers] c On b.SupplierID=c.SupplierID
		Left Outer Join [gen].[vCities] d On c.CityID=d.CityID
		Left Outer Join [sto].[DispatchNotes] r On a.DisID=r.DocID
GO

Create Or Alter View [pur].[vDocDevolutions]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [pur].[vDevolutions] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create Or Alter View [pur].[vDopDevolutions]
As
	Select a.DocID,b.PackID,b.ProductID
		From [pur].[Devolutions] a
		Left Outer Join [sto].[Transactions] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WarehID=b.WarehID
		Group By a.DocID,b.PackID,b.ProductID
GO

Create Or Alter View [pur].[vDosDevolutions]
As
	Select a.DocID,b.PackID,b.ProductID,b.SerialID
		From [pur].[Devolutions] a
		Left Outer Join [sto].[Transactions] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WarehID=b.WarehID
GO

