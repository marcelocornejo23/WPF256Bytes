Create or Alter View [dbo].[vTemplates]
As
Select a.*,b.PadID,MenuName=b.Header,PadName=c.Name
	From [dbo].[Templates] a
	Left Outer Join [dbo].[Menu] b On a.MenuID=b.MenuID
	Left Outer Join [dbo].[PadMenu] c On b.PadID=c.PadID
GO
