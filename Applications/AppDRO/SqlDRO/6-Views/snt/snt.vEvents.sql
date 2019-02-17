IF EXISTS(SELECT 1 from sys.views where name='vEvents' and type='v')
	DROP VIEW [snt].[vEvents]
GO

Create View [snt].[vEvents]
As
Select a.EventID,a.EventTypeID,EventTypeName=isnull(b.Name,''),
	EventType=isnull(b.DocType,''),
	EventName=case when d.name is not null and e.name is not null then 
		rtrim(b.name)+' ('+RTRIM(d.name)+'-'+RTRIM(e.name)+')' else b.Name end,
	a.ATypeNID,ATypeNName=isnull(c.name,''),
	a.ATypeSID,ATypeSName=isnull(d.name,''),
	a.ATypeTID,ATypeTName=isnull(e.name,''),
	a.CreUser,a.CreDate,a.UpdUser,a.UpdDate
	From [snt].[Events] a
	Left Outer Join [snt].[EventTypes] b On a.EventTypeID=b.EventTypeID
	Left Outer Join [snt].[AgentTypes] c On a.ATypeNID=c.ATypeID
	Left Outer Join [snt].[AgentTypes] d On a.ATypeSID=d.ATypeID
	Left Outer Join [snt].[AgentTypes] e On a.ATypeTID=e.ATypeID
GO