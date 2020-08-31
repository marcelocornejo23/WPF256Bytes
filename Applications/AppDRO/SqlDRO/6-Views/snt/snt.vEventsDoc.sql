Create Or Alter View [snt].[vEventsDoc]
As
	Select a.DocTyp,a.SNTInf,
		a.EventTypeID,EventTypeName=b.name,
		c.ATypeNID,c.ATypeNName,
		c.ATypeSID,c.ATypeSName,
		c.ATypeTID,c.ATypeTName
		From [snt].[EventsDoc] a
		Left Outer Join [snt].[EventTypes] b On a.EventTypeID=b.EventTypeID
		Left Outer Join [snt].[vEvents] c On a.EventTypeID=c.EventTypeID
GO