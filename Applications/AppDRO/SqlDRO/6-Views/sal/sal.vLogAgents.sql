Create Or Alter View [sal].[vLogAgents]
As
	Select *
		From [snt].[vAgents] a
		Where a.Ventas=1
GO