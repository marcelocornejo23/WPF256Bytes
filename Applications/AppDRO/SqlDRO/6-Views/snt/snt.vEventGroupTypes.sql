IF EXISTS(SELECT 1 from sys.views where name='vEventGroupTypes' and type='v')
	DROP VIEW [snt].[vEventGroupTypes]
GO

Create View [snt].[vEventGroupTypes]
As
	Select a.EventGroupID,EventGroupName=a.Name,
		EventTypeID=isnull(b.EventTypeID,0),
		EventTypeName=isnull(c.Name,''),
		a.TransTypeID,TransType=case when a.TransTypeID=1 then 'SERIE'
			when a.TransTypeID=2 then 'PRODUCTO' else 'COMPROBANTE' end,
		DocType=isnull(c.DocType,'')
		From [snt].[EventGroups] a
		Left Outer Join [snt].[EventGroupTypes] b On a.EventGroupID=b.EventGroupID
		Left Outer Join [snt].[EventTypes] c On b.EventTypeID=c.EventTypeID
GO
