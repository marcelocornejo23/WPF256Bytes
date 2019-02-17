IF EXISTS(SELECT 1 from sys.views where name='vPadMenu' and type='v')
	DROP VIEW [dbo].[vPadMenu]
IF EXISTS(SELECT 1 from sys.views where name='vPadPermissions' and type='v')
	DROP VIEW [dbo].[vPadPermissions]
GO

Create View [dbo].[vPadMenu]
As
	Select PadID,PadOrdNum=OrdNum,PadName=Name,MenuID=0,SubMenu='',
		Header=Name,AssemblyName='',ParentControl='',UserControl='',
		Icon,Parameter='',OrdNum=0
		From [dbo].[PadMenu]
	Union	
	Select a.PadID,PadOrdNum=b.OrdNum,PadName=b.Name,a.MenuID,
		a.SubMenu,a.Header,a.AssemblyName,a.ParentControl,a.UserControl,
		a.Icon,a.Parameter,a.OrdNum
		From [dbo].[Menu] a
		Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
	Union	
	Select a.PadID,PadOrdNum=b.OrdNum,PadName=b.Name,MenuID=0,SubMenu='',
		Header=SubMenu,AssemblyName='',ParentControl='',UserControl='',
		Icon='SubMenu',Parameter='',OrdNum=99
		From [dbo].[Menu] a
		Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
		Where a.SubMenu<>''		
GO

Create View [dbo].[vPadPermissions]
As
Select a.PadID,b.UserID
	From [dbo].[Menu] a
	Left Outer Join [dbo].[Permissions] b On a.MenuID=b.MenuID
	Where b.IsEnabled=1
	Group By a.PadID,b.UserID
GO
