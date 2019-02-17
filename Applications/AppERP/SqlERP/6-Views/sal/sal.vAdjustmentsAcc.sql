IF EXISTS(SELECT 1 from sys.views where name='vDocAdjustmentsAcc' and type='v')
	DROP VIEW [sal].[vDocAdjustmentsAcc]
IF EXISTS(SELECT 1 from sys.views where name='vAdjustmentsAcc' and type='v')
	DROP VIEW [sal].[vAdjustmentsAcc]
GO

Create View [sal].[vAdjustmentsAcc]
As
	Select a.docid,a.doctyp,a.invtypeid,a.doclet,a.doc,a.docpto,a.docnum,a.docdate,
		a.customerid,CustomerName=isnull(b.Name,''),
		ProvinceID=isnull(c.ProvinceID,''),
		CityName=isnull(c.name,''),
		a.amount,a.stdid,a.stdcauseid,a.stdnote,a.stdwflowid,a.note,
		a.upduser,a.upddate,a.creuser,a.credate
		From [sal].[AdjustmentsAcc] a
		Left Outer Join [sal].[Customers] b On a.customerid=b.customerid
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
GO

Create View [sal].[vDocAdjustmentsAcc]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sal].[vAdjustmentsAcc] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

