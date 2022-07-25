Create Or Alter View [sto].[vIncomesControl]
As
	Select a.docid,a.doctyp,a.docdate,a.ing,a.ingid,
		a.stockid,a.WarehID,a.ProductID,
		ProductName=isnull(b.name,''),Detail=isnull(b.detail,''),
		a.BatchID,BatchName=isnull(c.Batch,''),c.VtoDate,
		a.Serialized,a.QtyIng,a.QtyRet,a.Incidence,a.DocCauseID,
		a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,a.Note,
		a.upduser,a.upddate,a.creuser,a.credate
		From [sto].[IncomesControl] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
GO

Create Or Alter View [sto].[vDocIncomesControl]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sto].[vIncomesControl] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create Or Alter View [sto].[vDopIncomesControl]
As
	Select a.DocID,b.PackID,b.ProductID
		From [sto].[IncomesControl] a
		Left Outer Join [sto].[Transactions] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and b.SerialID=0
		Group By a.DocID,b.PackID,b.ProductID
GO

Create Or Alter View [sto].[vDosIncomesControl]
As
	Select a.DocID,b.PackID,b.ProductID,b.SerialID
		From [sto].[IncomesControl] a
		Left Outer Join [sto].[Transactions] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and b.SerialID<>0
GO