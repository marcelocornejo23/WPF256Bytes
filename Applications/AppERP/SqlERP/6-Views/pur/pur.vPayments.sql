IF EXISTS(SELECT 1 from sys.views where name='vDocPayments' and type='v')
	DROP VIEW [pur].[vDocPayments]
IF EXISTS(SELECT 1 from sys.views where name='vPayments' and type='v')
	DROP VIEW [pur].[vPayments]
GO

Create View [pur].[vPayments]
As
	Select a.docid,a.doctyp,
		a.doclet,a.docpto,a.docnum,a.docdate,
		a.Supplierid,a.SuppPayid,
		SupplierName=isnull(b.Name,''),
		ProvinceID=isnull(c.ProvinceID,''),
		CityName=isnull(c.name,''),
		a.amount,a.amountvar,
		a.stdid,a.stdcauseid,a.stdnote,a.stdwflowid,a.note,
		a.upduser,a.upddate,a.creuser,a.credate,a.closed
		From [pur].[Payments] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
GO

Create View [pur].[vDocPayments]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [pur].[vPayments] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO
