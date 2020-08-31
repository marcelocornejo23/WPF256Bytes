Create Or Alter View [sal].[vAccountsManagers]
As
	Select AManagerID=a.UserID,Name=isnull(b.UserName,''),a.Active
		From [sal].[AccountsManagers] a
		Left Outer Join [dbo].[Users] b On a.UserID=b.UserID
GO