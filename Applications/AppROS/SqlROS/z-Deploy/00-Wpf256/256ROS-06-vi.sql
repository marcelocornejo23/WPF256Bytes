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

IF EXISTS(SELECT 1 from sys.views where name='vPadMenu' and type='v')
	DROP VIEW [dbo].[vPadMenu]
IF EXISTS(SELECT 1 from sys.views where name='vPadPermissions' and type='v')
	DROP VIEW [dbo].[vPadPermissions]
IF EXISTS(SELECT 1 from sys.views where name='vSubMenuPermissions' and type='v')
	DROP VIEW [dbo].[vSubMenuPermissions]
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

Create View [dbo].[vSubMenuPermissions]
As
Select a.PadID,a.SubMenu,b.UserID
	From [dbo].[Menu] a
	Left Outer Join [dbo].[Permissions] b On a.MenuID=b.MenuID
	Where b.IsEnabled=1 and a.SubMenu<>'' 
	Group By a.PadID,a.SubMenu,b.UserID
GO

IF EXISTS(SELECT 1 from sys.views where name='vPrinterTrays' and type='v')
	DROP VIEW [dbo].[vPrinterTrays]
GO

Create View [dbo].[vPrinterTrays]
As
	Select a.PrintTrayID,a.PrinterID,a.Tray,a.PrintFormID,
		Active=case when b.Active=0 then 0 else a.Active end,
		Enabled=case when b.Enabled=0 then 0 else a.Enabled end,
		a.IsPrivate,Printer=b.Name,PrinterName=b.Name+
			case when b.TraysPrn=1 then '' else '-'+Convert(char(1),a.Tray)+
			case when c.Name is not null then '-'+c.Name else '' end end,
		PrintFormName=isnull(c.Name,''),PaperSize=isnull(d.Name,''),
		PaperType=isnull(e.Name,''),Orientation=isnull(c.Orientation,''),
		BothSides=isnull(c.BothSides,''),PagesPerSheet=isnull(PagesPerSheet,0),
		Location=isnull(f.name,''),LocalPrinter=isnull(g.Name,'')
		From [dbo].[PrinterTrays] a
		Left Outer Join [dbo].[Printers] b On a.PrinterID=b.PrinterID
		Left Outer Join [dbo].[PrintForms] c on a.PrintFormID=c.PrintFormID
		Left Outer Join [dbo].[PaperSizes] d On c.PaperSizeID=d.PaperSizeID
		Left Outer Join [dbo].[PaperTypes] e On c.PaperTypeID=e.PaperTypeID
		Left Outer Join [dbo].[Locations] f On b.LocationID=f.LocationID
		Left Outer Join [dbo].[Computers] g On b.ComputerID=g.ComputerID
GO

Create or Alter View [dbo].[vTemplates]
As
Select a.*,b.PadID,MenuName=b.Header,PadName=c.Name
	From [dbo].[Templates] a
	Left Outer Join [dbo].[Menu] b On a.MenuID=b.MenuID
	Left Outer Join [dbo].[PadMenu] c On b.PadID=c.PadID
GO
