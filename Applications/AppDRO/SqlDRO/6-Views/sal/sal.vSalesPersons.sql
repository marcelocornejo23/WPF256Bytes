IF EXISTS(SELECT 1 from sys.views where name='vSalesPersons' and type='v')
	DROP VIEW [sal].[vSalesPersons]
GO
Create View [sal].[vSalesPersons]
As
	Select SPersonID=a.UserID,Name=isnull(b.UserName,''),a.Active,a.Enabled
		From [sal].[SalesPersons] a
		Left Outer Join [dbo].[Users] b On a.UserID=b.UserID
GO