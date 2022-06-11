IF EXISTS(SELECT 1 from sys.views where name='vPrinters' and type='v')
	DROP VIEW [dbo].[vPrinters]
GO

Create View [dbo].[vPrinters]
As
	Select a.*,LocationName=isnull(b.Name,'')
		From [dbo].[Printers] a
		Left Outer Join [dbo].[Locations] b On a.LocationID=b.LocationID
GO
