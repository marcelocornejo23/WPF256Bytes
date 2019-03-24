IF EXISTS(SELECT 1 from sys.views where name='vDocCashTransfers' and type='v')
	DROP VIEW [fin].[vDocCashTransfers]
IF EXISTS(SELECT 1 from sys.views where name='vCashTransfers' and type='v')
	DROP VIEW [fin].[vCashTransfers]
GO

Create View [fin].[vCashTransfers]
As
	Select a.docid,a.doctyp,
		a.doclet,a.docpto,a.docnum,a.docdate,
		a.CashID,CashName=isnull(b.Name,''),a.amount,
		a.stdid,a.stdcauseid,a.stdnote,a.stdwflowid,a.note,
		a.upduser,a.upddate,a.creuser,a.credate,a.closed
		From [fin].[CashTransfers] a
		Left Outer Join [fin].[Cash] b On a.CashID=b.CashID
GO

Create View [fin].[vDocCashTransfers]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [fin].[vCashTransfers] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO
