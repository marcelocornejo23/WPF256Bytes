Create Or Alter View [sal].[vDevolutions]
As
	Select a.DocID,a.DocTyp,a.StockID,a.DocDate,a.CustomerID,
		a.IngID,a.OrdID,a.Note,a.StdID,
		a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate,
		CustomerName=isnull(b.Name,''),
		ProvCode=isnull(c.ProvCode,''),
		CityName=isnull(c.name,''),	
		AgentID=isnull(d.AgentID,0),
		AgentName=isnull(d.AgentName,''),
		DevLet=isnull(d.DevLet,''),
		DevFce=isnull(d.DevFce,0),
		DevPto=isnull(d.DevPto,0),
		DevNum=isnull(d.DevNum,0)
		From [sal].[Devolutions] a
		Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
		Left Outer Join [sal].[vDevOrders] d On a.OrdID=d.DocID
GO

Create Or Alter View [sal].[vDocDevolutions]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sal].[vDevolutions] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create Or Alter View [sal].[vDopDevolutions]
As
	Select a.DocID,b.ProductID,b.BatchID,b.SerialID
		From [sal].[Devolutions] a
		Left Outer Join [sal].[DevolutionsDetail] b On a.DocID=b.DocID
		Group By a.DocID,b.ProductID,b.BatchID,b.SerialID
GO
