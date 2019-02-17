Select a.*
From dbo.Permissions a
Select *
From dbo.Users 

Insert Into dbo.Permissions
	(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD)
	Select a.UserID,c.MenuID,c.IsVisible,c.IsEnabled,c.UserLevelID,c.TemplateID,c.IsEnabledQ,c.IsEnabledR,c.IsEnabledI,c.IsEnabledU,c.IsEnabledD
		From dbo.Users a
		Left Outer Join dbo.Permissions b On a.UserID=b.UserID
		Left Outer Join dbo.Permissions c On c.UserID=9
		Where b.UserID is null 
GO

Insert Into dbo.MenuUsers
	(UserGroupID,UserID,MenuID,IsOpen,OrdNum)
	Select UserGroupID=0,a.UserID,c.MenuID,IsOpen=case when c.MenuID=274 Then 1 else 0 end,c.OrdNum
		From dbo.Users a
		Left Outer Join dbo.MenuUsers b On a.UserID=b.UserID
		Left Outer Join dbo.MenuUsers c On c.UserID=12 and c.MenuID<>278
		Where b.MenuID is null
GO
