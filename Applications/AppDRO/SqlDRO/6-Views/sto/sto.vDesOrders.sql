Create Or Alter View [sto].[vDesOrders]
As
	Select a.docid,a.doctyp,a.docdate,a.stockid,a.WarehID,a.eventtypeid,a.note,
		StockName=isnull(b.name,''),a.DocCauseID,a.Priority,
		a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.upduser,a.upddate,a.creuser,a.credate
		From [sto].[DesOrders] a
		Left Outer Join [sto].[Stocks] b On a.StockID=b.StockID
GO

Create Or Alter View [sto].[vDocDesOrders]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sto].[vDesOrders] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create Or Alter View [sto].[vDopDesOrders]
As
	Select a.DocID,b.PackID,b.ProductID
		From [sto].[DesOrders] a
		Left Outer Join [sto].[Transactions] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WarehID=b.WarehID
		Group By a.DocID,b.PackID,b.ProductID
GO

Create Or Alter View [sto].[vDosDesOrders]
As
	Select a.DocID,b.PackID,b.ProductID,b.SerialID
		From [sto].[DesOrders] a
		Left Outer Join [sto].[Transactions] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WarehID=b.WarehID
GO
