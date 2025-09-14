Create Or Alter View [pur].[vQuoteRequests]
As
	Select a.docid,a.doctyp,a.stockid,a.invtypeid,a.factypeid,a.facitemid,a.docdate,
		a.Supplierid,a.LaboratoryID,a.Priority,
		a.paytypeid,a.DaysDue,a.paymethid,a.daysval,a.discountg,a.DecPrice,
		a.templateid,a.destyp,a.desid,a.daysdel,SupplierName=isnull(b.Name,''),
		ProvCode=isnull(c.ProvCode,''),CityName=isnull(c.name,''),
		Address=isnull(b.AddressStreet,''),b.Cuit,IvaName=isnull(g.Name,''),
		PayTypeName=isnull(e.Name,''),PayMethName=isnull(f.Name,''),
		LaboratoryName=isnull(d.name,''),c.PostalCode,c.ProvinceName,
		a.note,a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.upduser,a.upddate,a.creuser,a.credate
		From [pur].[QuoteRequests] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
		Left Outer Join [alf].[Laboratories] d On a.LaboratoryID=d.LaboratoryID
		Left Outer Join [acc].[PaymentTypes] e On a.PayTypeID=e.PayTypeID
		Left Outer Join [acc].[PaymentMethods] f On a.PayMethID=f.PayMethID
		Left Outer Join [acc].[Iva] g On b.IvaID=g.IvaID
GO

Create Or Alter View [pur].[vDocQuoteRequests]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [pur].[vQuoteRequests] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create Or Alter View [pur].[vDopQuoteRequests]
As
	Select a.DocID,b.ProductID
		From [pur].[QuoteRequests] a
		Left Outer Join [pur].[QuoteRequestsDetail] b On a.DocID=b.DocID
		Group By a.DocID,b.ProductID
GO