IF EXISTS(SELECT 1 from sys.views where name='vDocPayments' and type='v')
	DROP VIEW [pur].[vDocPayments]
IF EXISTS(SELECT 1 from sys.views where name='vPayments' and type='v')
	DROP VIEW [pur].[vPayments]
GO

Create View [pur].[vPayments]
As
	Select a.docid,a.doctyp,a.doclet,a.docpto,a.docnum,a.docdate,
		a.Supplierid,SupplierName=isnull(b.Name,''),
		a.SuppPayid,SuppPayName=isnull(e.Name,''),
		ProvCode=isnull(c.ProvCode,''),CityName=isnull(c.name,''),
		b.cuit,ivaname=isnull(d.Name,''),
		postalcode=case when b.postalcode<>'' then b.postalcode
			else c.postalcode end,c.provincename,
		address=rtrim(b.addressstreet)+' '+rtrim(b.addressnumber)+
			case when b.addressfloor=0 then '' else +rtrim(b.addressfloor) end,
		a.amount,a.amountvar,
		a.stdid,a.stdcauseid,a.stdnote,a.stdwflowid,a.note,
		a.noteheader,a.notefooter,a.closed,
		a.upduser,a.upddate,a.creuser,a.credate
		From [pur].[Payments] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
		Left Outer Join [acc].[Iva] d On b.IvaID=d.IvaID
		Left Outer Join [pur].[Suppliers] e On a.SuppPayID=e.SupplierID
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
