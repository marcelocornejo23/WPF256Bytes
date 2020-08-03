IF EXISTS(SELECT 1 from sys.views where name='vDopQuoteRequests' and type='v')
	DROP VIEW [pur].[vDopQuoteRequests]
IF EXISTS(SELECT 1 from sys.views where name='vDocQuoteRequests' and type='v')
	DROP VIEW [pur].[vDocQuoteRequests]
IF EXISTS(SELECT 1 from sys.views where name='vQuoteRequests' and type='v')
	DROP VIEW [pur].[vQuoteRequests]
GO

Create View [pur].[vQuoteRequests]
As
	Select a.docid,a.doctyp,a.stockid,a.invtypeid,a.factypeid,a.facitemid,a.docdate,
		a.Supplierid,a.LaboratoryID,a.Priority,
		a.paytypeid,a.DaysDue,a.paymethid,a.daysval,a.discfinc,a.DecPrice,
		SupplierName=isnull(b.Name,''),
		ProvCode=isnull(c.ProvCode,''),
		CityName=isnull(c.name,''),
		LaboratoryName=isnull(d.name,''),
		a.note,a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.upduser,a.upddate,a.creuser,a.credate
		From [pur].[QuoteRequests] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
		Left Outer Join [alf].[Laboratories] d On a.LaboratoryID=d.LaboratoryID
GO

Create View [pur].[vDocQuoteRequests]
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

Create View [pur].[vDopQuoteRequests]
As
	Select a.DocID,b.ProductID
		From [pur].[QuoteRequests] a
		Left Outer Join [pur].[QuoteRequestsDetail] b On a.DocID=b.DocID
		Group By a.DocID,b.ProductID
GO