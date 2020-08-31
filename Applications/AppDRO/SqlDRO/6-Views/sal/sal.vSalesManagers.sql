Create Or Alter View [sal].[vSalesManagers]
As
	Select SManagerID=a.UserID,Name=isnull(b.UserName,''),a.Active,a.Enabled
		From [sal].[SalesManagers] a
		Left Outer Join [dbo].[Users] b On a.UserID=b.UserID
GO