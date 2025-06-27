Create Or Alter View [pur].[vReceivings]
As
	Select a.DocID,a.DocTyp,a.StockID,a.InvTypeID,a.FacTypeID,a.FacItemID,a.DocDate,
		a.RemLet,a.RemPto,a.RemNum,a.InvLet,a.InvPto,a.InvNum,
		a.Supplierid,a.SuppPayID,a.LaboratoryID,a.AgentID,
		a.IngID,a.IngStd,a.EventTypeID,a.Priority,
		SupplierName=isnull(b.Name,''),
		ProvCode=isnull(c.ProvCode,''),
		CityName=isnull(c.name,''),
		LaboratoryName=isnull(d.name,''),
		AgentName=isnull(e.name,''),
		AgentAddress=isnull(e.Address,''),
		AgentAddressNote=isnull(e.AddressNote,''),
		AgentProvCode=isnull(e.ProvCode,''),
		AgentCityName=isnull(e.CityName,''),
		AgentPostalCode=isnull(e.PostalCode,''),
		AgentCuit=isnull(e.cuit,''),
		AgentGln=isnull(e.Gln,''),
		AgentTypeName=isnull(e.ATypeName,''),
		CarrierID=isnull(f.CarrierID,0),Boxes=isnull(f.Boxes,0),
		CarrierName=isnull(g.name,''),
		a.Note,a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [pur].[Receivings] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
		Left Outer Join [alf].[Laboratories] d On a.LaboratoryID=d.LaboratoryID
		Left Outer Join [snt].[vAgents] e On a.AgentID=e.AgentID
		Left Outer Join [pur].[Incomes] f On a.IngID=f.DocID
		Left Outer Join [log].[Carriers] g On f.CarrierID=g.CarrierID
GO

Create Or Alter View [pur].[vDocReceivings]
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

Create Or Alter View [pur].[vDopReceivings]
As
	Select a.DocID,b.ProductID
		From [pur].[Receivings] a
		Left Outer Join [pur].[ReceivingsDetail] b On a.DocID=b.DocID
		Group By a.DocID,b.ProductID
GO


Create Or Alter View [pur].[vReceivingsDetail]
As
	Select a.DocID,a.WarehID,a.Item,a.ProductID,a.BatchID,
		a.Labelled,a.Serialized,a.SNTInf,
		a.Controlled,a.ConUser,a.ConDate,a.Incidence,
		a.QtyRem,a.QtyIng,a.QtyRet,a.QtyDev,
		a.SntApp,a.SntErr,
		SntPen=case when a.SntInf=0 then 0 else a.QtyIng+a.QtyRet-a.QtyDev-a.SntErr-a.SntApp end
		From [snt].[vReceivingsDetail] a
GO