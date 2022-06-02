Create Or Alter View [sal].[vDispatchNotes]
As
	Select a.docid,a.doctyp,a.doclet,a.docpto,a.docnum,
		a.invtypeid,a.factypeid,a.facitemid,a.doctypeid,
		a.CustomerID,a.CustInvID,a.CustPayID,a.SPersonID,
		a.stockid,a.agentid,a.eventtypeid,a.purchaseorder,
		a.paytypeid,a.DaysDue,a.paymethid,a.daysval,
		a.fixprice,a.DecPrice,a.fdiscount,a.discountg,
		a.workid,a.cai,a.caiexp,a.trans,a.docdate,
		a.templateid,a.copies,a.signdispatchnotes,
		a.note,a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.upduser,a.upddate,a.creuser,a.credate,
		CustomerName=isnull(b.Name,''),
		Address=isnull(b.AddressStreet,''),
		ProvCode=isnull(b.ProvCode,''),
		CityName=isnull(b.CityName,''),
		PostalCode=isnull(b.PostalCode,''),
		Cuit=isnull(b.cuit,''),FCE=isnull(b.FCE,0),
		IvaName=isnull(b.IvaName,''),
		PayTypeName=isnull(e.Name,''),
		PayMethName=isnull(f.name,''),
		AgentName=isnull(c.name,''),
		AgentAddress=isnull(c.AddressStreet,''),
		AgentAddressNote=isnull(c.AddressNote,''),
		AgentProvinceID=isnull(c.ProvinceID,0),
		AgentProvCode=isnull(c.ProvCode,''),
		AgentCityName=isnull(c.CityName,''),
		AgentPostalCode=isnull(c.PostalCode,''),
		AgentCuit=isnull(c.cuit,''),
		AgentGln=isnull(c.Gln,''),
		AgentTypeName=isnull(c.ATypeName,'')
		From [sal].[DispatchNotes] a
		Left Outer Join [sal].[vCustomers] b On a.CustomerID=b.CustomerID
		Left Outer Join [snt].[vAgents] c On a.AgentID=c.AgentID
		Left Outer Join [acc].[PaymentTypes] e On a.PayTypeID=e.PayTypeID
		Left Outer Join [acc].[PaymentMethods] f On a.PayMethID=f.PayMethID
GO

Create or Alter View [sal].[vDofDispatchNotes]
As
	Select Doc=a.Doc,a.DocLet,a.DocPto,a.DocNum,a.DocDate,a.StdID,b.DisID
		From [sal].[Invoices] a
		Left Outer Join [sal].[InvoicesDetail] b On a.DocID=b.DocID
		Left Outer Join (Select y.DocID,y.DisID,row_number()
			Over (Partition by y.DocID,y.DisID Order By y.DocID Desc) as rn
			From [sal].[InvoicesDetail] y
			Left Outer Join [sal].[Invoices] z On y.DocID=z.DocID
			Where z.Doc='FC'
			Group By y.DocID,y.DisID) as x
			On b.DocID=x.DocID
		Where x.rn=1
			and isnull(b.DisID,0)>0
		Group By a.Doc,a.DocLet,a.DocPto,a.DocNum,a.DocDate,a.StdID,b.DisID	
GO

Create Or Alter View [sal].[vDocDispatchNotes]
As
	Select a.*,
		FacDoc=isnull(q.Doc,''),FacLet=isnull(q.DocLet,''),
		FacPto=isnull(q.DocPto,0),FacNum=isnull(q.DocNum,0),
		FacDate=q.DocDate,FacStd=isnull(q.StdID,''),
		CarrierID=isnull(w.CarrierID,0),CarrierName=isnull(c.name,''),
		PackID=isnull(w.PackID,0),ShipID=isnull(w.ShipID,0),
		ShipDate=s.UpdDate,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sal].[vDispatchNotes] a
		Left Outer Join [sal].[vDofDispatchNotes] q On a.DocID=q.DisID
		Left Outer Join [sal].[WorkOrders] w On a.WorkID=w.WorkID
		Left Outer Join [log].[Carriers] c On w.CarrierID=c.CarrierID
		Left Outer Join [log].[Shipments] s On w.ShipID=s.ShipID
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create Or Alter View [sal].[vDopDispatchNotes]
As
	Select a.DocID,b.ProductID
		From [sal].[DispatchNotes] a
		Left Outer Join [sal].[DispatchNotesDetail] b On a.DocID=b.DocID
		Group By a.DocID,b.ProductID
GO
