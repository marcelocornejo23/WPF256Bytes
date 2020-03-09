IF EXISTS(SELECT 1 from sys.views where name='vBusinessAgents' and type='v')
	DROP VIEW [sal].[vBusinessAgents]
GO

Create View [sal].[vBusinessAgents]
As
	Select a.BAgentID,a.name,a.active,a.enabled,
		a.BAgentTypeID,BAgentTypeName=isnull(c.Name,''),
		a.note,a.upduser,a.upddate,a.creuser,a.credate
		From [sal].[BusinessAgents] a
		Left Outer Join [sal].[BusinessAgentTypes] c On a.BAgentTypeID=c.BAgentTypeID
GO