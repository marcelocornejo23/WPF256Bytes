IF EXISTS(SELECT 1 from sys.views where name='vDosAdjustmentsNeg' and type='v')
	DROP VIEW [sto].[vDosAdjustmentsNeg]
IF EXISTS(SELECT 1 from sys.views where name='vDopAdjustmentsNeg' and type='v')
	DROP VIEW [sto].[vDopAdjustmentsNeg]
IF EXISTS(SELECT 1 from sys.views where name='vDocAdjustmentsNeg' and type='v')
	DROP VIEW [sto].[vDocAdjustmentsNeg]
IF EXISTS(SELECT 1 from sys.views where name='vAdjustmentsNeg' and type='v')
	DROP VIEW [sto].[vAdjustmentsNeg]
GO

Create View [sto].[vAdjustmentsNeg]
As
	Select a.docid,a.doctyp,a.docdate,a.stockid,a.WarehID,a.note,
		a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		StockName=isnull(b.name,''),a.DocCauseID,
		a.upduser,a.upddate,a.creuser,a.credate
		From [sto].[AdjustmentsNeg] a
		Left Outer Join [sto].[Stocks] b On a.StockID=b.StockID
GO

Create View [sto].[vDocAdjustmentsNeg]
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

Create View [sto].[vDopAdjustmentsNeg]
As
	Select a.DocID,b.PackID,b.ProductID
		From [sto].[AdjustmentsNeg] a
		Left Outer Join [sto].[Transactions] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WarehID=b.WarehID
		Group By a.DocID,b.PackID,b.ProductID
GO

Create View [sto].[vDosAdjustmentsNeg]
As
	Select a.DocID,b.PackID,b.ProductID,b.SerialID
		From [sto].[AdjustmentsNeg] a
		Left Outer Join [sto].[Transactions] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WarehID=b.WarehID
GO