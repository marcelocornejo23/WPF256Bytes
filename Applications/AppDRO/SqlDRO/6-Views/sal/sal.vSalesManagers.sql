IF EXISTS(SELECT 1 from sys.views where name='vSalesManagers' and type='v')
	DROP VIEW [sal].[vSalesManagers]
GO
Create View [sal].[vSalesManagers]
As
	Select SManagerID=a.UserID,Name=isnull(b.UserName,''),a.Active,a.Enabled
		From [sal].[SalesManagers] a
		Left Outer Join [dbo].[Users] b On a.UserID=b.UserID
GO