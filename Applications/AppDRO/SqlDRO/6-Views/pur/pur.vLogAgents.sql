Create Or Alter View [pur].[vLogAgents]
As
	Select *
		From [snt].[vAgents] a
		Where a.Compras=1
GO
