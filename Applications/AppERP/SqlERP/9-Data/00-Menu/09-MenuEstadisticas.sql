Delete From dbo.Menu Where PadID=9
GO

Insert Into dbo.Menu (PadID,OrdNum,SubMenu,Header,AssemblyName,ParentControl,UserControl,Icon,Parameter,Note,AccessFilterID)
	Values (9,1,'','Estadistica Ventas','AppERP','ucReps','cnRepsSttSInvoices','SttReport','','',0)
Insert Into dbo.Menu (PadID,OrdNum,SubMenu,Header,AssemblyName,ParentControl,UserControl,Icon,Parameter,Note,AccessFilterID)
	Values (9,3,'','Estadistica Cobranzas','AppERP','ucReps','cnRepsSttSPayments','SttReport','','',0)
Insert Into dbo.Menu (PadID,OrdNum,SubMenu,Header,AssemblyName,ParentControl,UserControl,Icon,Parameter,Note,AccessFilterID)
	Values (9,4,'','Estadistica Compras','AppERP','ucReps','cnRepsSttPInvoices','SttReport','','',0)
Insert Into dbo.Menu (PadID,OrdNum,SubMenu,Header,AssemblyName,ParentControl,UserControl,Icon,Parameter,Note,AccessFilterID)
	Values (9,6,'','Estadistica Pagos','AppERP','ucReps','cnRepsSttPPayments','SttReport','','',0)
GO
