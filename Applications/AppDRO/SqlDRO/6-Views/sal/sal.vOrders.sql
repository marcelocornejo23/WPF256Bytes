Create Or Alter View [sal].[vOrders]
As
	Select a.docid,a.doctyp,
		a.invtypeid,a.factypeid,a.facitemid,a.doctypeid,
		a.CustomerID,a.CustInvID,a.CustPayID,a.SPersonID,
		a.stockid,a.agentid,a.eventtypeid,a.purchaseorder,
		a.templateid,a.destyp,a.desid,
		a.paytypeid,a.DaysDue,a.paymethid,a.daysval,
		a.fixprice,a.DecPrice,a.fdiscount,a.discountg,
		a.fragile,a.highvalue,a.deliverypayment,
		a.Priority,a.PerUtiMin,a.PerUtiSug,
		a.notdispatch,a.shipnote,
		a.coldtype,a.largevolumes,a.fixcarrier,
		a.preptype,a.prepman,a.pordman,
		a.reservar,a.facturar,a.resnum,a.workid,
		a.siscauseid,a.filename,a.invdate,
		a.note,a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.resuser,a.resdate,a.prouser,a.prodate,
		a.upduser,a.upddate,a.creuser,a.credate,
		CustomerName=isnull(b.Name,''),
		Address=isnull(b.AddressStreet,''),
		ProvCode=isnull(b.ProvCode,''),
		CityName=isnull(b.CityName,''),
		PostalCode=isnull(b.PostalCode,''),
		Cuit=isnull(b.cuit,''),
		IvaName=isnull(b.IvaName,''),
		PayTypeName=isnull(e.Name,''),
		PayMethName=isnull(f.name,''),
		AgentName=isnull(c.name,''),
		AgentAddress=isnull(c.Address,''),
		AgentAddressNote=isnull(c.AddressNote,''),
		AgentProvCode=isnull(c.ProvCode,''),
		AgentCityName=isnull(c.CityName,''),
		AgentPostalCode=isnull(c.PostalCode,''),
		AgentCuit=isnull(c.cuit,''),
		AgentGln=isnull(c.Gln,''),
		AgentTypeName=isnull(c.ATypeName,''),
		CarrierID=case when w.CarrierID is not null then w.CarrierID else a.CarrierID end,
		CarrierName=isnull(x.name,''),
		PackID=isnull(w.PackID,0),ShipID=isnull(w.ShipID,0),
		ShipDate=y.UpdDate,a.DisDate,a.DisNum
		From [sal].[Orders] a
		Left Outer Join [sal].[vCustomers] b On a.CustomerID=b.CustomerID
		Left Outer Join [snt].[vAgents] c On a.AgentID=c.AgentID
		Left Outer Join [acc].[PaymentTypes] e On a.PayTypeID=e.PayTypeID
		Left Outer Join [acc].[PaymentMethods] f On a.PayMethID=f.PayMethID
		Left Outer Join [sal].[WorkOrders] w On a.WorkID=w.WorkID
		Left Outer Join [log].[Carriers] x On case when w.CarrierID is not null 
			then w.CarrierID else a.CarrierID end=x.CarrierID
		Left Outer Join [log].[Shipments] y On w.ShipID=y.ShipID
GO

Create or Alter View [sal].[vDofOrders]
As
	Select Doc=a.DocTyp,a.DocLet,a.DocPto,a.DocNum,a.DocDate,a.StdID,b.OrdID
		From [sal].[DispatchNotes] a
		Left Outer Join [sal].[DispatchNotesDetail] b On a.DocID=b.DocID
		Left Outer Join (Select y.DocID,y.OrdID,row_number()
			Over (Partition by y.DocID,y.OrdID Order By y.DocID Desc) as rn
			From [sal].[DispatchNotesDetail] y
			Left Outer Join [sal].[DispatchNotes] z On y.DocID=z.DocID
			Group By y.DocID,y.OrdID) as x
			On b.DocID=x.DocID
		Where x.rn=1
			and isnull(b.OrdID,0)>0
		Group By a.DocTyp,a.DocLet,a.DocPto,a.DocNum,a.DocDate,a.StdID,b.OrdID	
	Union
	Select Doc=a.Doc,a.DocLet,a.DocPto,a.DocNum,a.DocDate,a.StdID,b.OrdID
		From [sal].[Invoices] a
		Left Outer Join [sal].[InvoicesDetail] b On a.DocID=b.DocID
		Left Outer Join (Select y.DocID,y.OrdID,row_number()
			Over (Partition by y.DocID,y.OrdID Order By y.DocID Desc) as rn
			From [sal].[InvoicesDetail] y
			Left Outer Join [sal].[Invoices] z On y.DocID=z.DocID
			Where z.Doc='FC' and z.DocTypeID in (11,12,91)
			Group By y.DocID,y.OrdID) as x
			On b.DocID=x.DocID
		Where x.rn=1
			and isnull(b.OrdID,0)>0
		Group By a.Doc,a.DocLet,a.DocPto,a.DocNum,a.DocDate,a.StdID,b.OrdID	
GO

Create Or Alter View [sal].[vDocOrders]
As
	Select a.*,
		FacDoc=isnull(q.Doc,''),FacLet=isnull(q.DocLet,''),
		FacPto=isnull(q.DocPto,0),FacNum=isnull(q.DocNum,0),
		FacDate=q.DocDate,FacStd=isnull(q.StdID,''),
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sal].[vOrders] a
		Left Outer Join [sal].[vDofOrders] q On a.DocID=q.OrdID
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create Or Alter View [sal].[vDopOrders]
As
	Select a.DocID,b.ProductID
		From [sal].[Orders] a
		Left Outer Join [sal].[OrdersDetail] b On a.DocID=b.DocID
		Group By a.DocID,b.ProductID
GO
