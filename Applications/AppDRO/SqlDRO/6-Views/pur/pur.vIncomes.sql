Create Or Alter View [pur].[vIncomes]
As
	Select a.DocID,a.DocTyp,a.Supplierid,a.AgentID,a.CarrierID,a.DocDate,
		FechaDia=convert(date,a.DocDate),
		FechaHor=convert(int,datepart(hour,a.DocDate)),
		FechaMin=convert(int,datepart(minute,a.DocDate)),
		SupplierName=isnull(b.Name,''),
		ProvCode=isnull(c.ProvCode,''),
		CityName=isnull(c.name,''),
		Cuit=isnull(b.Cuit,''),
		AgentName=isnull(e.name,''),
		AgentAddress=isnull(e.Address,''),
		AgentAddressNote=isnull(e.AddressNote,''),
		AgentProvCode=isnull(e.ProvCode,''),
		AgentCityName=isnull(e.CityName,''),
		AgentPostalCode=isnull(e.PostalCode,''),
		AgentCuit=isnull(e.cuit,''),
		AgentGln=isnull(e.Gln,''),
		AgentTypeName=isnull(e.ATypeName,''),
		CarrierName=isnull(d.name,''),a.Boxes,
		a.CondVehID,CondVehName=isnull(f.Name,''),
		a.CondEmbID,CondEmbName=isnull(g.Name,''),
		a.Note,a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [pur].[Incomes] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
		Left Outer Join [snt].[vAgents] e On a.AgentID=e.AgentID
		Left Outer Join [log].[Carriers] d On a.CarrierID=d.CarrierID
		Left Outer Join [pur].[IncomesCond] f On a.CondVehID=f.ConditionID
		Left Outer Join [pur].[IncomesCond] g On a.CondEmbID=g.ConditionID
GO

Create Or Alter View [pur].[vDocIncomes]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [pur].[vIncomes] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create Or Alter View [pur].[vDopIncomes]
As
	Select a.DocID,b.IngID
		From [pur].[Incomes] a
		Left Outer Join [pur].[IncomesDetail] b On a.DocID=b.DocID
		Group By a.DocID,b.IngID
GO


Create Or Alter View [pur].[vIncomesDetail]
As
	Select a.DocID,a.IngID,a.IngStd,a.CreDate,
		RemLet=case when isnull(b.RemNum,0)=0 then '' else isnull(b.RemLet,'') end,
		RemPto=isnull(b.RemPto,0),RemNum=isnull(b.RemNum,0),
		InvLet=case when isnull(b.InvNum,0)=0 then '' else isnull(b.InvLet,'') end,
		InvPto=isnull(b.InvPto,0),InvNum=isnull(b.InvNum,0)
		From [pur].[IncomesDetail] a
		Left Outer Join [pur].[Receivings] b On a.IngID=b.DocID
GO
