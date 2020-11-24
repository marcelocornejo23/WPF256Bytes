Create Or Alter View [pur].[vAgents]
As
	Select *
		From [snt].[vAgents] a
		Where a.Compras=1
GO
