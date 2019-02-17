IF EXISTS(SELECT 1 from sys.views where name='vAdjustmentsAcc' and type='v')
	DROP VIEW [pur].[vAdjustmentsAcc]
IF EXISTS(SELECT 1 from sys.views where name='vDocAdjustmentsAcc' and type='v')
	DROP VIEW [pur].[vDocAdjustmentsAcc]
GO

Create View [pur].[vAdjustmentsAcc]
As
	Select a.docid,a.doctyp,a.invtypeid,a.doclet,a.doc,a.docpto,a.docnum,a.docdate,
		a.supplierid,SupplierName=isnull(b.Name,''),
		ProvinceID=isnull(c.ProvinceID,''),
		CityName=isnull(c.name,''),
		a.amount,a.stdid,a.stdcauseid,a.stdnote,a.stdwflowid,a.note,
		a.upduser,a.upddate,a.creuser,a.credate
		From [pur].[AdjustmentsAcc] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
GO

Create View [pur].[vDocAdjustmentsAcc]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [pur].[vAdjustmentsAcc] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO
