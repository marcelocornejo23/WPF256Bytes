Create Or Alter View [sal].[vInvoices]
As
	Select a.docid,a.doctyp,a.invtypeid,a.factypeid,a.facitemid,a.doctypeid,
		a.doclet,a.doc,a.docpto,a.docnum,a.trans,a.daystol,
		a.docdate,a.duedate,a.findate,a.concepto,a.perserini,a.perserend,
		daysdue=case when a.docdate is not null and a.duedate is not null 
			then datediff(dd,a.docdate,a.duedate) else 0 end,
		daysfin=case when a.docdate is not null and a.findate is not null 
			then datediff(dd,a.docdate,a.findate) else 0 end,
		a.customerid,a.custpayid,
		a.paytypeid,a.paymethid,a.daysval,a.DiscDue,a.discfin,
		CustomerName=isnull(b.Name,''),
		ProvCode=isnull(c.ProvCode,''),
		CityName=isnull(c.name,''),
		a.amount,a.amountgrav,a.amountngra,a.amountiva,a.ivatasas,
		a.amountpiva,a.amountpibr,a.amountpmun,a.amountiint,
		a.amountotri,a.amountifac,a.discountg,a.discfinc,
		a.cbtetipo,fce=case when a.cbtetipo>200 then 1 else 0 end,
		a.cai,a.caiexp,a.stdid,a.stdcauseid,a.stdnote,a.stdwflowid,
		a.stddocid,a.note,
		NoteHeader=case 
			when substring(a.Note,1,4)='98  ' and len(rtrim(a.Note))>4 then 'ORDEN DE COMPRA '+substring(a.Note,5,len(a.Note)-4)
			when substring(a.Note,1,3)='98 ' and len(rtrim(a.Note))>3 then 'ORDEN DE COMPRA '+substring(a.Note,4,len(a.Note)-3)
			when substring(a.Note,1,2)='98' and len(rtrim(a.Note))>2 then 'ORDEN DE COMPRA '+substring(a.Note,3,len(a.Note)-2)
			when substring(a.Note,1,2)='00' and  len(rtrim(a.Note))=2 then ''
			when substring(a.Note,1,2)='00' and len(rtrim(a.Note))>2 then substring(a.Note,3,len(a.Note)-2)
			when substring(a.Note,1,2)='97' and len(rtrim(a.Note))>2 then substring(a.Note,3,len(a.Note)-2)
			else a.Note end,
		a.notefooter,a.copies,
		a.upduser,a.upddate,a.creuser,a.credate,a.closed,
		b.cuit,b.ivaid,ivaname=isnull(d.Name,''),
		paytypename=isnull(e.Name,''),paymethname=isnull(f.name,''),
		postalcode=case when b.postalcode<>'' then b.postalcode
			else c.postalcode end,c.provincename,
		address=rtrim(b.addressstreet)+' '+rtrim(b.addressnumber)+
			case when b.addressfloor=0 then '' else +rtrim(b.addressfloor) end,
		z.ObsAdicionales1,z.ObsAdicionales2,z.ObsAdicionales3,
		z.ObsAdicionales4,z.ObsAdicionales5,z.ObsAdicionales6,
		a.AsocDocID,AsocDoc=isnull(g.Doc,''),AsocDocLet=isnull(g.DocLet,''),
		AsocDocPto=isnull(g.DocPto,0),AsocDocNum=isnull(g.DocNum,0),
		AsocCbteTipo=isnull(g.CbteTipo,0),AsocCbteFch=g.DocDate,
		AsocFCE=case when isnull(g.CbteTipo,0)>200 then 1 else 0 end,
		a.SPersonID,a.PerSale,a.PerPaid,a.WorkID,a.StockID,a.TemplateID,
		a.AgentID,a.EventTypeID,Gln=isnull(h.Gln,''),a.purchaseorder,
		a.SignInvoices,a.Printed,a.TmpPto,a.TmpNum,a.AmountCost,
		AgentName=isnull(h.name,''),
		AgentAddress=isnull(h.Address,''),
		AgentAddressNote=isnull(h.AddressNote,''),
		AgentProvCode=isnull(h.ProvCode,''),
		AgentCityName=isnull(h.CityName,''),
		AgentPostalCode=isnull(h.PostalCode,''),
		AgentCuit=isnull(h.cuit,''),
		AgentGln=isnull(h.Gln,''),
		AgentTypeName=isnull(h.ATypeName,'')
		From [sal].[Invoices] a
		Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
		Left Outer Join [acc].[Iva] d On b.IvaID=d.IvaID
		Left Outer Join [acc].[PaymentTypes] e On a.PayTypeID=e.PayTypeID
		Left Outer Join [acc].[PaymentMethods] f On a.PayMethID=f.PayMethID
		Left Outer Join [sal].[Invoices] g On a.AsocDocID=g.DocID
		Left Outer Join [snt].[vAgents] h On a.AgentID=h.AgentID
		Left Outer Join [dbo].[Parameters] z On z.ParameterID=1
GO

Create Or Alter View [sal].[vDocInvoices]
As
	Select a.*,
		CarrierID=isnull(w.CarrierID,0),CarrierName=isnull(c.name,''),
		PackID=isnull(w.PackID,0),ShipID=isnull(w.ShipID,0),
		ShipDate=s.UpdDate,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0),
		StdDoc=case when q.DocID is null then '' else q.Doc+q.DocLet+
			Right('00000'+Convert(varchar(5),q.DocPto),5)+
			Right('00000000'+Convert(varchar(8),q.DocNum),8)+' '+ 
			Convert(varchar,q.DocDate,105)end
		From [sal].[vInvoices] a
		Left Outer Join [sal].[WorkOrders] w On a.WorkID=w.WorkID
		Left Outer Join [log].[Carriers] c On w.CarrierID=c.CarrierID
		Left Outer Join [log].[Shipments] s On w.ShipID=s.ShipID
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
		Left Outer Join [sal].[Invoices] q On a.StdDocID=q.DocID
GO
