IF EXISTS(SELECT 1 from sys.views where name='vDosLosses' and type='v')
	DROP VIEW [sto].[vDosLosses]
IF EXISTS(SELECT 1 from sys.views where name='vDopLosses' and type='v')
	DROP VIEW [sto].[vDopLosses]
IF EXISTS(SELECT 1 from sys.views where name='vDocLosses' and type='v')
	DROP VIEW [sto].[vDocLosses]
IF EXISTS(SELECT 1 from sys.views where name='vLosses' and type='v')
	DROP VIEW [sto].[vLosses]
GO

Create View [sto].[vLosses]
As
	Select a.docid,a.doctyp,a.docdate,a.stockid,a.eventtypeid,a.note,
		StockName=isnull(b.name,''),a.DocCauseID,
		a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.upduser,a.upddate,a.creuser,a.credate
		From [sto].[Losses] a
		Left Outer Join [sto].[Stocks] b On a.StockID=b.StockID
GO

Create View [sto].[vDocLosses]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sto].[vLosses] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create View [sto].[vDopLosses]
As
	Select a.DocID,b.PackID,b.ProductID
		From [sto].[Losses] a
		Left Outer Join [sto].[Transactions] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID
		Group By a.DocID,b.PackID,b.ProductID
GO

Create View [sto].[vDosLosses]
As
	Select a.DocID,b.PackID,b.ProductID,b.SerialID
		From [sto].[Losses] a
		Left Outer Join [sto].[Transactions] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID
GO