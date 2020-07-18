Delete From [gen].[Cities]
GO
Set Identity_Insert [gen].[Cities] On
GO
--Insert Into [gen].[Cities]
--	(cityid,name,provinceid,postalcode,active)
--	Select cityid,name,stateid,postalcode,1
--		From ERPBosch.dbo.Cities
--		Where postalcode<>0 and cityid<>14560
--Insert Into [gen].[Cities]
--	(cityid,name,provinceid,postalcode,active)
--	values (1,'CIUDAD AUTONOMA BUENOS AIRES','CF','',1)

Insert Into [gen].[Cities]
	(cityid,name,provinceid,postalcode,active)
	Select cityid,name,stateid,postalcode,1
		From [WS02].[ERPBosch].[dbo].[Cities]
		Where cityid<>14560
--Insert Into [gen].[Cities]
--	(cityid,name,provinceid,postalcode,active)
--	values (1,'CIUDAD AUTONOMA BUENOS AIRES','CF','',1)
GO
Set Identity_Insert [gen].[Cities] Off
GO

Delete From [dbo].[PrintServers]
Set Identity_Insert [dbo].[PrintServers] On
Insert Into [dbo].[PrintServers]
	(PrintServerID,Name,Active,Location)
	Select PrintServerID,Name,Active,Location
		From [256WPF].[dbo].[PrintServers]
Set Identity_Insert [dbo].[PrintServers] Off
GO

Delete From [dbo].[Computers]
Set Identity_Insert [dbo].[Computers] On
Insert Into [dbo].[Computers]
	(ComputerID,Name,Description,Active,Maintenance,MacAddress,Location)
	Select ComputerID,Name,'',Active,Maintenance,MacAddress,Location
		From [256WPF].[dbo].[Computers]
Set Identity_Insert [dbo].[Computers] Off
GO

Delete From [dbo].[Printers]
Set Identity_Insert [dbo].[Printers] On
Insert Into [dbo].[Printers]
	(PrinterID,Name,Description,Active,Trays,Maintenance,Driver,Location)
	Select PrinterID,Name,'',Active,Trays,Maintenance,Driver,Location
		From [256WPF].[dbo].[Printers]
Set Identity_Insert [dbo].[Printers] Off
GO

Delete From [dbo].[PrinterTrays]
Set Identity_Insert [dbo].[PrinterTrays] On
Insert Into [dbo].[PrinterTrays]
	(PrintTrayID,PrinterID,Tray,PrintFormID,Active,IsPrivate)
	Select PrintTrayID,PrinterID,Tray,PrintFormID,Active,IsPrivate
		From [256WPF].[dbo].[PrinterTrays]
Set Identity_Insert [dbo].[PrinterTrays] Off
GO

Delete From [dbo].[ComputerForms]
Insert Into [dbo].[ComputerForms]
	(ComputerID,PrintFormID,PrintTrayID)
	Select ComputerID,PrintFormID,PrintTrayID
		From [256WPF].[dbo].[ComputerForms]
GO
