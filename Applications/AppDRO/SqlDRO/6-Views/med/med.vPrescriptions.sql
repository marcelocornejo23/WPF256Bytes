Create or Alter View [med].[vPrescriptions]
As
Select a.*,MedInsName=isnull(b.Name,''),RNOS=isnull(b.RNOS,''),
	MemberName=isnull(c.Name,''),MembCode=isnull(c.MembCode,'')
	From [med].[Prescriptions] a
	Left Outer Join [med].[Insurances] b On a.MedInsID=b.MedInsID
	Left Outer Join [med].[Members] c On a.MemberID=c.MemberID
GO

Create Or Alter View [med].[vDocPrescriptions]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [med].[vPrescriptions] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO