Create Or Alter View [pur].[vDispatchNotes]
As
	Select a.docid,a.doctyp,a.doclet,a.docpto,a.docnum,a.SupplierID,
		b.stockid,b.docdate,SupplierName=isnull(c.Name,''),
		ProvCode=isnull(d.ProvCode,''),
		CityName=isnull(d.name,''),	b.agentid,b.ingid,
		b.InvLet,b.InvPto,b.InvNum,
		b.upduser,b.upddate,b.creuser,b.credate,
		AgentName=isnull(e.name,''),
		AgentAddress=isnull(e.Address,''),
		AgentAddressNote=isnull(e.AddressNote,''),
		AgentProvCode=isnull(e.ProvCode,''),
		AgentCityName=isnull(e.CityName,''),
		AgentPostalCode=isnull(e.PostalCode,''),
		AgentCuit=isnull(e.cuit,''),
		AgentGln=isnull(e.Gln,''),
		AgentTypeName=isnull(e.ATypeName,''),
		CarrierID=isnull(f.CarrierID,0),Boxes=isnull(f.Boxes,0),
		CarrierName=isnull(g.name,''),Note=isnull(b.Note,'')
		From [pur].[DispatchNotes] a
		Left Outer Join (Select docid,supplierid,remlet,rempto,remnum,row_number()
		over (partition by supplierid,remlet,rempto,remnum Order by supplierid,remlet,rempto,remnum,credate,docid) as rn
		From [pur].[Receivings] group by supplierid,remlet,rempto,remnum,credate,docid) as w 
			On a.SupplierID=w.SupplierID
			and a.DocLet=w.RemLet and a.DocPto=w.RemPto and a.DocNum=w.RemNum
		Left Outer Join [pur].[Receivings] b On w.DocID=b.DocID 
		Left Outer Join [pur].[Suppliers] c On b.SupplierID=c.SupplierID
		Left Outer Join [gen].[vCities] d On c.CityID=d.CityID
		Left Outer Join [snt].[vAgents] e On b.AgentID=e.AgentID
		Left Outer Join [pur].[Incomes] f On b.IngID=f.DocID
		Left Outer Join [log].[Carriers] g On f.CarrierID=g.CarrierID
		Where w.rn=1
GO

Create Or Alter View [pur].[vDocDispatchNotes]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [pur].[vDispatchNotes] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO
