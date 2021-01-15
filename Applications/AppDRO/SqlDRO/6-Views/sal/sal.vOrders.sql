Create Or Alter View [sal].[vOrders]
As
	Select a.docid,a.doctyp,
		a.invtypeid,a.factypeid,a.facitemid,a.doctypeid,
		a.CustomerID,a.CustInvID,a.CustPayID,
		a.stockid,a.agentid,a.eventtypeid,a.purchaseorder,
		a.templateid,a.destyp,a.desid,
		a.paytypeid,a.DaysDue,a.paymethid,a.daysval,
		a.fixprice,a.DecPrice,a.fdiscount,a.discountg,
		a.fragile,a.deliverypayment,a.Priority,a.notdispatch,
		a.coldtype,a.largevolumes,a.fixcarrier,a.carrierid,
		a.preptype,a.prepman,a.pordman,a.resid,a.workid,
		a.siscauseid,a.retcauseid,a.filename,
		CustomerName=isnull(b.Name,''),
		ProvCode=isnull(c.ProvCode,''),
		CityName=isnull(c.name,''),
		AgentName=isnull(d.name,''),CarrierName=isnull(e.name,''),
		a.note,a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.upduser,a.upddate,a.creuser,a.credate
		From [sal].[Orders] a
		Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
		Left Outer Join [snt].[Agents] d On a.AgentID=d.AgentID
		Left Outer Join [log].[Carriers] e On a.CarrierID=e.CarrierID
GO

Create Or Alter View [sal].[vDocOrders]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sal].[vOrders] a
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


