IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboPrinterTrays_dboPrinters_Cascade')
	ALTER TABLE [dbo].[PrinterTrays] DROP CONSTRAINT [FK_dboPrinterTrays_dboPrinters_Cascade]	
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Printers' AND TABLE_SCHEMA = 'dbo') and
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PrinterTrays' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[PrinterTrays]
		   ADD CONSTRAINT FK_dboPrinterTrays_dboPrinters_Cascade
		   FOREIGN KEY (PrinterID) REFERENCES [dbo].[Printers](PrinterID) ON DELETE CASCADE
	END
GO
