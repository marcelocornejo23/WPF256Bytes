IF EXISTS(SELECT 1 from sys.views where name='vMenu' and type='v')
	DROP VIEW [dbo].[vMenu]
GO

Create View [dbo].[vMenu]
As
Select a.MenuID,a.PadID,PadName=b.Name,PadIcon=b.Icon,PadOrdNum=b.OrdNum,
	a.SubMenu,a.Header,a.AssemblyName,a.ParentControl,a.UserControl,a.Icon,
	a.Parameter,a.OrdNum,a.Note,
	a.AccessFilterID,AccessFilterName=isnull(c.Name,'')
	From [dbo].[Menu] a
	Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
	Left Outer Join [dbo].[AccessFilters] c On a.AccessFilterID=c.AccessFilterID
GO
