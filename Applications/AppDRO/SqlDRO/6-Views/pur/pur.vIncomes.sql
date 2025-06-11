Create Or Alter View [pur].[vIncomes]
As
	Select a.DocID,a.DocTyp,a.Supplierid,a.AgentID,a.CarrierID,
		SupplierName=isnull(b.Name,''),
		AgentName=isnull(c.name,''),
		CarrierName=isnull(d.name,''),a.BoxNum,
		a.CondVehID,CondVehName=isnull(e.Name,''),
		a.CondEmbID,CondEmbName=isnull(f.Name,''),
		a.Note,a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [pur].[Incomes] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [snt].[vAgents] c On a.AgentID=c.AgentID
		Left Outer Join [log].[Carriers] d On a.CarrierID=d.CarrierID
		Left Outer Join [pur].[IncomesCond] e On a.CondVehID=e.ConditionID
		Left Outer Join [pur].[IncomesCond] f On a.CondEmbID=f.ConditionID
GO
