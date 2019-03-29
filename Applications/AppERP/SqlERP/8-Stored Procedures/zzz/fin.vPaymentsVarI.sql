IF EXISTS(SELECT 1 from sys.views where name='vDocPaymentsVarI' and type='v')
	DROP VIEW [fin].[vDocPaymentsVarI]
IF EXISTS(SELECT 1 from sys.views where name='vPaymentsVarI' and type='v')
	DROP VIEW [fin].[vPaymentsVarI]
GO

Create View [fin].[vPaymentsVarI]
As
	Select a.docid,a.doctyp,a.description,
		a.doclet,a.docpto,a.docnum,a.docdate,a.amount,a.AmountVar,
		a.stdid,a.stdcauseid,a.stdnote,a.stdwflowid,a.note,
		a.upduser,a.upddate,a.creuser,a.credate,a.closed
		From [fin].[PaymentsVarI] a
GO

Create View [fin].[vDocPaymentsVarI]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [fin].[vPaymentsVarI] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

