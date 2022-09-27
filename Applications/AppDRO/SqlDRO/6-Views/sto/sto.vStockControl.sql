Create Or Alter View [sto].[vStockControl]
As
	Select a.docid,a.doctyp,a.docdate,a.note,
		a.stockid,StockName=isnull(b.name,''),
		a.warehid,WarehName=isnull(c.name,''),
		a.CTempID,CTempName=isnull(d.name,''),
		a.ProductID,ProductName=isnull(e.name,''),
		Detail=isnull(e.detail,''),
		a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.upduser,a.upddate,a.creuser,a.credate
		From [sto].[StockControl] a
		Left Outer Join [sto].[Stocks] b On a.StockID=b.StockID
		Left Outer Join [sto].[WareHouses] c On a.WarehID=c.WarehID
		Left Outer Join [pro].[ConservationTemps] d On a.CTempID=d.CTempID
		Left Outer Join [pro].[Products] e On a.ProductID=e.ProductID
GO

Create Or Alter View [sto].[vDocStockControl]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sto].[vStockControl] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO
