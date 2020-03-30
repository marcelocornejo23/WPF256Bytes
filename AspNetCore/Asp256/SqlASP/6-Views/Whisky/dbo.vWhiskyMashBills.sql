IF EXISTS(SELECT 1 from sys.views where name='vWhiskyMashBills' and type='v')
	DROP VIEW [dbo].[vWhiskyMashBills]
GO

Create View [dbo].[vWhiskyMashBills]
As
	Select a.WhiskID,a.CerealID,a.Percentage,
		CerealName=isnull(b.Name,'')
		From [dbo].[WhiskyMashBills] a
		Left Outer Join [dbo].[Cereals] b On a.CountryID=b.CountryID
GO

