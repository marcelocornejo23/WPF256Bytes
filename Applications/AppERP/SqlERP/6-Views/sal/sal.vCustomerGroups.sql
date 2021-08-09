Create Or Alter View [sal].[vCustomerGroups]
As
	Select a.GroupID,a.Name,a.GroupTypeID,GroupTypeName=isnull(b.Name,''),
		a.Active,a.Enabled,a.CreUser,a.CreDate,a.UpdUser,a.UpdDate
		From [sal].[CustomerGroups] a
		Left Outer Join [sal].[CustomerGroupsTypes] b On a.GroupTypeID=b.GroupTypeID
GO

