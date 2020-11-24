Create Or Alter View [sal].[vAgents]
As
	Select *
		From [snt].[vAgents] a
		Where a.Ventas=1
GO