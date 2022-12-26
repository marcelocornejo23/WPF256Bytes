Create Or Alter View [pur].[vReceivingsRev]
As
	Select a.DocID,a.DocTyp,a.IngID,
		b.StockID,b.InvTypeID,b.FacTypeID,b.FacItemID,b.DocDate,
		b.RemLet,b.RemPto,b.RemNum,b.InvLet,b.InvPto,b.InvNum,
		b.Supplierid,b.SuppPayID,b.LaboratoryID,b.AgentID,
		b.CarrierID,b.EventTypeID,b.Priority,
		b.SupplierName,b.ProvCode,
		b.CityName,b.LaboratoryName,
		b.AgentName,b.AgentAddress,
		b.AgentAddressNote,b.AgentProvCode,
		b.AgentCityName,b.AgentPostalCode,
		b.AgentCuit,b.AgentGln,
		b.AgentTypeName,b.CarrierName,
		a.Note,a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [pur].[ReceivingsRev] a
		Left Outer Join [pur].[vReceivings] b On a.IngID=b.DocID
GO

Create Or Alter View [pur].[vDocReceivingsRev]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [pur].[vReceivingsRev] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create Or Alter View [pur].[vDopReceivingsRev]
As
	Select a.DocID,b.ProductID
		From [pur].[ReceivingsRev] a
		Left Outer Join [pur].[ReceivingsRevDetail] b On a.DocID=b.DocID
		Group By a.DocID,b.ProductID
GO

Create Or Alter View [pur].[vReceivingsRevDetail]
As
	Select a.DocID,b.ProductID,b.BatchID,
		b.WarehID,b.Item,
		b.Labelled,b.Serialized,b.SNTInf,
		b.Controlled,b.ConUser,b.ConDate,b.Incidence,
		b.QtyRem,b.QtyIng,b.QtyRet,
		b.SntApp,b.SntErr,b.SntPen,
		QtyAnn=isnull(c.QtyAnn,0),QtyDev=isnull(c.QtyDev,0),
		QtyDes=isnull(c.QtyDes,0),QtySto=isnull(c.QtySto,0),
		SerialID=isnull(c.SerialID,0),
		TraceCode=isnull(d.TraceCode,''),
		LabelCode=isnull(d.LabelCode,''),
		Finalized=isnull(c.Finalized,0)
		From [pur].[ReceivingsRev] a
		Left Outer Join [pur].[vReceivingsDetail] b On a.IngID=b.DocID
		Left Outer Join [pur].[ReceivingsRevDetail] c On a.DocID=c.DocID
			and b.ProductID=c.ProductID and b.BatchID=c.BatchID
		Left Outer Join [pro].[vProdSeries] d On c.SerialID=d.SerialID
GO
