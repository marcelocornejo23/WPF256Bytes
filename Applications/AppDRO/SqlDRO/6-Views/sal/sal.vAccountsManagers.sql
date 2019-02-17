IF EXISTS(SELECT 1 from sys.views where name='vAccountsManagers' and type='v')
	DROP VIEW [sal].[vAccountsManagers]
GO
Create View [sal].[vAccountsManagers]
As
	Select AManagerID=a.UserID,Name=isnull(b.UserName,''),a.Active
		From [sal].[AccountsManagers] a
		Left Outer Join [dbo].[Users] b On a.UserID=b.UserID
GO