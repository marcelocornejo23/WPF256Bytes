IF EXISTS(SELECT 1 from sys.views where name='vDocDevOrders' and type='v')
	DROP VIEW [sal].[vDocDevOrders]
IF EXISTS(SELECT 1 from sys.views where name='vDevOrders' and type='v')
	DROP VIEW [sal].[vDevOrders]
GO

Create View [sal].[vDevOrders]
As
	Select a.DocID,a.DocTyp,a.DevLet,a.DevID,a.StockID,a.DocDate,
		a.CustomerID,a.DOrdTypeID,a.EventTypeID,a.DocCauseID,
		a.DocSerial,a.FileName,a.Note,
		a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate,
		CustomerName=isnull(b.Name,''),
		ProvinceID=isnull(c.ProvinceID,''),
		CityName=isnull(c.name,''),	DocLet=a.DevLet,
		DocPto=case when a.DevLet='R' then d.DocPto else e.DocPto end,
		DocNum=case when a.DevLet='R' then d.DocPto else e.DocNum end,
		LogAgentID=case when a.DevLet='R' then d.LogAgentID else e.LogAgentID end
		From [sal].[DevOrders] a
		Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
		Left Outer Join [sal].[DispatchNotes] d On a.DevID=d.DocID and a.DevLet='R'
		Left Outer Join [sal].[Invoices] e On a.DevID=e.DocID and a.DevLet<>'R'
GO

Create View [sal].[vDocDevOrders]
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
