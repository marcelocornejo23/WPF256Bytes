IF EXISTS(SELECT 1 from sys.views where name='vDocBankStatements' and type='v')
	DROP VIEW [fin].[vDocBankStatements]
IF EXISTS(SELECT 1 from sys.views where name='vBankStatements' and type='v')
	DROP VIEW [fin].[vBankStatements]
GO

Create View [fin].[vBankStatements]
As
	Select a.docid,a.doctyp,a.doclet,a.docpto,a.docnum,
		a.docdate,a.AmountSRB,a.AmountSIB,
		a.BankID,BankName=isnull(b.Name,''),b.CurrencyID,
		b.BankAccount,b.BTypeName,
		a.stdid,a.stdcauseid,a.stdnote,a.stdwflowid,a.note,
		a.upduser,a.upddate,a.creuser,a.credate,a.closed
		From [fin].[BankStatements] a
		Left Outer Join [fin].[vBankAccounts] b On a.BankID=b.BankID
GO

Create View [fin].[vDocBankStatements]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [fin].[vBankStatements] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

