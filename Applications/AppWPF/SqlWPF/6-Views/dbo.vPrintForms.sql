IF EXISTS(SELECT 1 from sys.views where name='vPrintForms' and type='v')
	DROP VIEW [dbo].[vPrintForms]
GO

Create View [dbo].[vPrintForms]
As
	Select a.PrintFormID,a.Name,a.PaperSizeID,PaperSize=isnull(b.Name,''),
		a.PaperTypeID,PaperType=isnull(c.Name,''),a.Orientation,
		a.BothSides,a.PagesPerSheet,a.Active,a.Enabled
		From [dbo].[PrintForms] a
		Left Outer Join [dbo].[PaperSizes] b On a.PaperSizeID=b.PaperSizeID
		Left Outer Join [dbo].[PaperTypes] c On a.PaperTypeID=c.PaperTypeID
GO
