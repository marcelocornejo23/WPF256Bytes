IF EXISTS(SELECT 1 from sys.views where name='vDocBankTransfers' and type='v')
	DROP VIEW [fin].[vDocBankTransfers]
IF EXISTS(SELECT 1 from sys.views where name='vBankTransfers' and type='v')
	DROP VIEW [fin].[vBankTransfers]
GO

Create View [fin].[vBankTransfers]
As
	Select a.docid,a.doctyp,
		a.doclet,a.docpto,a.docnum,a.docdate,a.amount,
		a.BankID,BankName=isnull(b.Name,''),b.CurrencyID,
		b.BankAccount,b.BTypeName,b.CBU,b.Currency,
		a.stdid,a.stdcauseid,a.stdnote,a.stdwflowid,a.note,
		a.upduser,a.upddate,a.creuser,a.credate,a.closed
		From [fin].[BankTransfers] a
		Left Outer Join [fin].[vBankAccounts] b On a.BankID=b.BankID
GO

Create View [fin].[vDocBankTransfers]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [fin].[vBankTransfers] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

