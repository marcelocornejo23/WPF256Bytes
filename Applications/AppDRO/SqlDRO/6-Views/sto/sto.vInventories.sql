Create Or Alter View [sto].[vInventories]
As
	Select a.docid,a.doctyp,a.docdate,a.stockid,a.LaboratoryID,
		StockName=isnull(b.name,''),LaboratoryName=isnull(c.name,''),
		a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,a.note,
		a.upduser,a.upddate,a.creuser,a.credate
		From [sto].[Inventories] a
		Left Outer Join [sto].[Stocks] b On a.StockID=b.StockID
		Left Outer Join [alf].[Laboratories] c On a.LaboratoryID=c.LaboratoryID
GO

Create Or Alter View [sto].[vDocInventories]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sto].[vInventories] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create Or Alter View [sto].[vDopInventories]
As
	Select a.DocID,b.ProductID
		From [sto].[Inventories] a
		Left Outer Join [sto].[InventoriesDetail] b On a.DocID=b.DocID
		Group By a.DocID,b.ProductID
GO
