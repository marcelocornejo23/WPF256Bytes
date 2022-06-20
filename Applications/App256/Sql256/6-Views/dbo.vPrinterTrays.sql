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
