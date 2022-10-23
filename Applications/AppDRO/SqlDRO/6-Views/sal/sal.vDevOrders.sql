Create Or Alter View [sal].[vDevOrders]
As
	Select a.DocID,a.DocTyp,a.DevLet,a.DevID,a.StockID,a.DocDate,
		a.CustomerID,a.AgentID,a.CarrierID,a.DOrdTypeID,a.Recall,
		a.DocCauseID,a.Priority,a.InTransit,a.SNTCancel,
		a.FileName,a.Note,
		a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate,
		CustomerName=isnull(b.Name,''),
		ProvCode=isnull(c.ProvCode,''),
		CityName=isnull(c.name,''),	
		AgentName=isnull(g.name,''),
		AgentAddress=isnull(g.Address,''),
		AgentAddressNote=isnull(g.AddressNote,''),
		AgentProvinceID=isnull(g.ProvinceID,0),
		AgentProvCode=isnull(g.ProvCode,''),
		AgentCityID=isnull(g.CityID,0),
		AgentCityName=isnull(g.CityName,''),
		AgentPostalCode=isnull(g.PostalCode,''),
		AgentCuit=isnull(g.cuit,''),
		AgentGln=isnull(g.Gln,''),
		CarrierName=isnull(h.Name,''),
		DevFCE=case when a.DevLet In ('A','B','C') then case when e.CbteTipo<200 then 1 else 0 end else 0 end,
		DevPto=case when a.DevLet='R' then d.DocPto when a.DevLet='X' then 0 else isnull(e.DocPto,0) end,
		DevNum=case when a.DevLet='R' then d.DocNum when a.DevLet='X' then f.DocID  else isnull(e.DocNum,0) end
		From [sal].[DevOrders] a
		Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
		Left Outer Join [sal].[DispatchNotes] d On a.DevID=d.DocID and a.DevLet='R'
		Left Outer Join [sal].[Invoices] e On a.DevID=e.DocID and a.DevLet In ('A','B','C')
		Left Outer Join [sto].[AdjustmentsNeg] f On a.DevID=e.DocID and a.DevLet='X'
		Left Outer Join [snt].[vAgents] g On a.AgentID=g.AgentID
		Left Outer Join [log].[Carriers] h On a.CarrierID=h.CarrierID
GO

Create Or Alter View [sal].[vDocDevOrders]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sal].[vDevOrders] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create Or Alter View [sal].[vDopDevOrders]
As
	Select a.DocID,b.ProductID,b.BatchID,b.SerialID
		From [sal].[DevOrders] a
		Left Outer Join [sal].[DevOrdersDetail] b On a.DocID=b.DocID
		Group By a.DocID,b.ProductID,b.BatchID,b.SerialID
GO