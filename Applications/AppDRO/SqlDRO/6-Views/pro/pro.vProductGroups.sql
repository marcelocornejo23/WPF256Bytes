Create Or Alter View [pro].[vProductGroups]
As
	Select a.GroupID,a.Name,a.GroupTypeID,GroupTypeName=isnull(b.Name,''),
		a.Active,a.Enabled,a.CreUser,a.CreDate,a.UpdUser,a.UpdDate
		From [pro].[ProductGroups] a
		Left Outer Join [pro].[ProductGroupsTypes] b On a.GroupTypeID=b.GroupTypeID
GO
