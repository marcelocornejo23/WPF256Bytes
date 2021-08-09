Create Or Alter View [pur].[vSupplierGroups]
As
	Select a.GroupID,a.Name,a.GroupTypeID,GroupTypeName=isnull(b.Name,''),
		a.Active,a.Enabled,a.CreUser,a.CreDate,a.UpdUser,a.UpdDate
		From [pur].[SupplierGroups] a
		Left Outer Join [pur].[SupplierGroupsTypes] b On a.GroupTypeID=b.GroupTypeID
GO
