Delete From [dbo].[PrintServers]
Set Identity_Insert [dbo].[PrintServers] On 
Insert Into [dbo].[PrintServers]
	(PrintServerID,Name,Location) Values (1,'VSBOSCH02','2P')
Set Identity_Insert [dbo].[PrintServers] Off
GO

Delete From [dbo].[Printers]
Set Identity_Insert [dbo].[Printers] On 
Insert Into [dbo].[Printers]
	(PrinterID,Name,Description,Trays,Location) Values (1,'HP-LJ-4015-01','',3,'2P-OPERATIVO')
Insert Into [dbo].[Printers]
	(PrinterID,Name,Description,Trays,Location) Values (2,'HP-LJ-4015-02','',2,'2P-VENTAS')
Insert Into [dbo].[Printers]
	(PrinterID,Name,Description,Trays,Location) Values (3,'HP-LJ-4015-03','',2,'1P-PRODUCCION')
Insert Into [dbo].[Printers]
	(PrinterID,Name,Description,Trays,Location) Values (4,'HP-LJ-M602-01','',2,'2P-OPERATIVO')
Insert Into [dbo].[Printers]
	(PrinterID,Name,Description,Trays,Location) Values (5,'HP-LJ-M602-02','',2,'PB-DESPACHO')
Insert Into [dbo].[Printers]
	(PrinterID,Name,Description,Trays,Location) Values (6,'HP-LJ-M402-01','',2,'2P-FINANZAS')
Insert Into [dbo].[Printers]
	(PrinterID,Name,Description,Trays,Location) Values (7,'HP-LJ-M402-02','',2,'2P-VENTAS')
Insert Into [dbo].[Printers]
	(PrinterID,Name,Description,Trays,Location) Values (8,'HP-LJ-2014-01','',1,'2P-GERENCIA')
Insert Into [dbo].[Printers]
	(PrinterID,Name,Description,Trays,Location) Values (9,'HP-MF-1536-01','',2,'1P-COMPRAS')
Insert Into [dbo].[Printers]
	(PrinterID,Name,Description,Trays,Location) Values (10,'ZE-TP-GK420-01','',1,'PB-PRODUCCION')
Insert Into [dbo].[Printers]
	(PrinterID,Name,Description,Trays,Location) Values (11,'ZE-TP-GK420-02','',1,'PB-PRODUCCION')
Set Identity_Insert [dbo].[Printers] Off
GO

Delete From [dbo].[Computers]
Set Identity_Insert [dbo].[Computers] On 
Insert Into [dbo].[Computers]
	(ComputerID,Name,Description,Location) Values (1,'WS01','','1P')
Insert Into [dbo].[Computers]
	(ComputerID,Name,Description,Location) Values (2,'WS02','','2P')
Insert Into [dbo].[Computers]
	(ComputerID,Name,Description,Location) Values (3,'PCMARSHALL','','2P')
Set Identity_Insert [dbo].[Computers] Off
GO

--Insert Into dbo.Printers
--(name,description,trays,location) 
--values ('PDFCreator','',1,'2P-SISTEMAS')
--Insert Into dbo.PrinterTrays
--(printerid,tray,PrintFormID,active) values (12,1,1,1)
Insert Into dbo.PrintServers
(name,active,location) values ('WS02',1,'')
Insert Into dbo.PrintServers
(name,active,location) values ('PCMARSHALL',1,'')
Update dbo.Computers Set PrintServerID=2
From dbo.Computers Where ComputerID=2
GO