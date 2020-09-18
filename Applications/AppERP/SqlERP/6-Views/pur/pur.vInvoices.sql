IF EXISTS(SELECT 1 from sys.views where name='vDocInvoices' and type='v')
	DROP VIEW [pur].[vDocInvoices]
IF EXISTS(SELECT 1 from sys.views where name='vInvoices' and type='v')
	DROP VIEW [pur].[vInvoices]
GO

Create View [pur].[vInvoices]
As
	Select a.docid,a.doctyp,a.invtypeid,a.factypeid,a.facitemid,
		a.doclet,a.doc,a.docpto,a.docnum,a.trans,
		a.cbtetipo,fce=case when a.cbtetipo>200 then 1 else 0 end,
		a.docdate,a.duedate,a.findate,a.regdate,a.recdate,
		a.Supplierid,a.SuppPayid,a.GciaTypeID,
		a.paytypeid,a.paymethid,a.daysval,a.discdue,a.discfin,
		SupplierName=isnull(b.Name,''),
		ProvCode=isnull(c.ProvCode,''),
		CityName=isnull(c.name,''),
		daysdue=case when a.recdate is not null and a.duedate is not null 
			then datediff(dd,a.recdate,a.duedate) else 0 end,
		daysfin=case when a.recdate is not null and a.findate is not null 
			then datediff(dd,a.recdate,a.findate) else 0 end,
		a.amount,a.amountgrav,a.amountngra,a.amountiva,a.ivatasas,
		a.amountpiva,a.amountpibr,a.amountpmun,a.amountiint,
		a.amountotri,a.amountifac,a.discountg,a.discfinc,
		a.amountdiscf,a.dociddiscf,docdiscf=isnull(d.doc,''),a.purchaseorder,
		a.cai,a.caiexp,a.stdid,a.stdcauseid,a.stdnote,a.stdwflowid,a.note,
		a.upduser,a.upddate,a.creuser,a.credate,a.closed
		From [pur].[Invoices] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
		Left Outer Join [pur].[Accounts] d On a.dociddiscf=d.docid
GO

Create View [pur].[vDocInvoices]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [pur].[vInvoices] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO
