IF EXISTS(SELECT 1 from sys.views where name='vDosTransfers' and type='v')
	DROP VIEW [sto].[vDosTransfers]
IF EXISTS(SELECT 1 from sys.views where name='vDopTransfers' and type='v')
	DROP VIEW [sto].[vDopTransfers]
IF EXISTS(SELECT 1 from sys.views where name='vDocTransfers' and type='v')
	DROP VIEW [sto].[vDocTransfers]
IF EXISTS(SELECT 1 from sys.views where name='vTransfers' and type='v')
	DROP VIEW [sto].[vTransfers]
GO

Create View [sto].[vTransfers]
As
	Select a.docid,a.doctyp,a.docdate,a.stockid,a.WarehID,a.note,
		StockName=isnull(b.name,''),a.doccauseid,
		a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.upduser,a.upddate,a.creuser,a.credate
		From [sto].[Transfers] a
		Left Outer Join [sto].[Stocks] b On a.StockID=b.StockID
GO

Create View [sto].[vDocTransfers]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sto].[vTransfers] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create View [sto].[vDopTransfers]
As
	Select a.DocID,b.PackID,b.ProductID
		From [sto].[Transfers] a
		Left Outer Join [sto].[Transactions] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WarehID=b.WarehID
		Group By a.DocID,b.PackID,b.ProductID
GO

Create View [sto].[vDosTransfers]
As
	Select a.DocID,b.PackID,b.ProductID,b.SerialID
		From [sto].[Transfers] a
		Left Outer Join [sto].[Transactions] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WarehID=b.WarehID
GO
