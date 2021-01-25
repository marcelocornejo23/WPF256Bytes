Create Or Alter View [pur].[vDispatchNotes]
As
	Select a.docid,a.doctyp,a.stockid,a.docdate,
		a.Supplierid,SupplierName=isnull(b.Name,''),
		ProvCode=isnull(c.ProvCode,''),
		CityName=isnull(c.name,''),
		a.agentid,a.templateid,
		a.doclet,a.docpto,a.docnum,
		a.note,a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.upduser,a.upddate,a.creuser,a.credate
		From [pur].[DispatchNotes] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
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

Create Or Alter View [pur].[vDopDispatchNotes]
As
	Select a.DocID,PackID=0,b.ProductID
		From [pur].[DispatchNotes] a
		Left Outer Join [pur].[DispatchNotesDetail] b 
			On a.DocID=b.DocID
		Group By a.DocID,b.ProductID
GO
