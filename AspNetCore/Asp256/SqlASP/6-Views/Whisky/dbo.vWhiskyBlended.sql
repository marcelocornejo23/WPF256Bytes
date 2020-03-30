IF EXISTS(SELECT 1 from sys.views where name='vWhiskyBlended' and type='v')
	DROP VIEW [dbo].[vWhiskyBlended]
GO

Create View [dbo].[vWhiskyBlended]
As
	Select a.WhiskID,a.BlendID,a.Percentage,
		BlendName=isnull(b.Name,'')
		From [dbo].[WhiskyBlended] a
		Left Outer Join [dbo].[Whiskys] b On a.BlendID=b.WhiskyID
GO

