Create Or Alter View [sto].[vAdjustmentsNeg]
As
	Select a.docid,a.doctyp,a.docdate,a.stockid,a.WarehID,a.note,
		a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		StockName=isnull(b.name,''),a.DocCauseID,
		a.upduser,a.upddate,a.creuser,a.credate
		From [sto].[AdjustmentsNeg] a
		Left Outer Join [sto].[Stocks] b On a.StockID=b.StockID
GO

Create Or Alter View [sto].[vDocAdjustmentsNeg]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sto].[vAdjustmentsNeg] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create Or Alter View [sto].[vDopAdjustmentsNeg]
As
	Select a.DocID,b.PackID,b.ProductID
		From [sto].[AdjustmentsNeg] a
		Left Outer Join [sto].[Transactions] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WarehID=b.WarehID
		Group By a.DocID,b.PackID,b.ProductID
GO

Create Or Alter View [sto].[vDosAdjustmentsNeg]
As
	Select a.DocID,b.PackID,b.ProductID,b.SerialID
		From [sto].[AdjustmentsNeg] a
		Left Outer Join [sto].[Transactions] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WarehID=b.WarehID
GO