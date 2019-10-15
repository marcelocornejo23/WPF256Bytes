IF EXISTS(SELECT 1 from sys.views where name='vDopReceivings' and type='v')
	DROP VIEW [pur].[vDopReceivings]
IF EXISTS(SELECT 1 from sys.views where name='vDocReceivings' and type='v')
	DROP VIEW [pur].[vDocReceivings]
IF EXISTS(SELECT 1 from sys.views where name='vReceivings' and type='v')
	DROP VIEW [pur].[vReceivings]
GO

Create View [pur].[vReceivings]
As
	Select a.DocID,a.DocTyp,a.StockID,a.InvTypeID,a.FacTypeID,a.FacItemID,a.DocDate,
		a.RemLet,a.RemPto,a.RemNum,a.InvLet,a.InvPto,a.InvNum,
		a.Supplierid,a.SuppPayID,a.LaboratoryID,a.LogAgentID,
		a.CarrierID,a.EventTypeID,a.Priority,
		SupplierName=isnull(b.Name,''),
		ProvCode=isnull(c.ProvCode,''),
		CityName=isnull(c.name,''),
		LaboratoryName=isnull(d.name,''),
		a.Note,a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [pur].[Receivings] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
		Left Outer Join [alf].[Laboratories] d On a.LaboratoryID=d.LaboratoryID
GO

Create View [pur].[vDocReceivings]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [pur].[vReceivings] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create View [pur].[vDopReceivings]
As
	Select a.DocID,b.ProductID
		From [pur].[Receivings] a
		Left Outer Join [pur].[ReceivingsDetail] b On a.DocID=b.DocID
		Group By a.DocID,b.ProductID
GO