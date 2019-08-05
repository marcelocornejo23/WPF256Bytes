IF EXISTS(SELECT 1 from sys.views where name='vSalesPersons' and type='v')
	DROP VIEW [sal].[vSalesPersons]
GO
Create View [sal].[vSalesPersons]
As
	Select *
		From [sal].[SalesPersons] a
GO