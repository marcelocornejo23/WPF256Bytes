Delete From dbo.Menu Where PadID=9
GO

Insert Into dbo.Menu (PadID,OrdNum,SubMenu,Header,AssemblyName,ParentControl,UserControl,Icon,Parameter,Note,AccessFilterID)
	Values (9,1,'','Estadistica Vtas Facturacion','AppERP','ucReps','cnRepsSttSInvoices','SttReport','','',0)
Insert Into dbo.Menu (PadID,OrdNum,SubMenu,Header,AssemblyName,ParentControl,UserControl,Icon,Parameter,Note,AccessFilterID)
	Values (9,2,'','Estadistica Vtas Productos','AppDRO','ucReps','cnRepsSttSProducts','SttReport','','',0)
Insert Into dbo.Menu (PadID,OrdNum,SubMenu,Header,AssemblyName,ParentControl,UserControl,Icon,Parameter,Note,AccessFilterID)
	Values (9,3,'','Estadistica Cobranzas','AppERP','ucReps','cnRepsSttSPayments','SttReport','','',0)
Insert Into dbo.Menu (PadID,OrdNum,SubMenu,Header,AssemblyName,ParentControl,UserControl,Icon,Parameter,Note,AccessFilterID)
	Values (9,4,'','Estadistica Comp Facturacion','AppERP','ucReps','cnRepsSttPInvoices','SttReport','','',0)
Insert Into dbo.Menu (PadID,OrdNum,SubMenu,Header,AssemblyName,ParentControl,UserControl,Icon,Parameter,Note,AccessFilterID)
	Values (9,5,'','Estadistica Comp Productos','AppDRO','ucReps','cnRepsSttPProducts','SttReport','','',0)
Insert Into dbo.Menu (PadID,OrdNum,SubMenu,Header,AssemblyName,ParentControl,UserControl,Icon,Parameter,Note,AccessFilterID)
	Values (9,6,'','Estadistica Pagos','AppERP','ucReps','cnRepsSttPPayments','SttReport','','',0)
GO

Insert Into dbo.Menu (PadID,OrdNum,SubMenu,Header,AssemblyName,ParentControl,UserControl,Icon,Parameter,Note,AccessFilterID)
	Values (9,2,'','Estadistica Vtas Unidades','AppDRO','ucReps','cnRepsSttSProdsInv','SttReport','','',0)
Insert Into dbo.Menu (PadID,OrdNum,SubMenu,Header,AssemblyName,ParentControl,UserControl,Icon,Parameter,Note,AccessFilterID)
	Values (9,5,'','Estadistica Comp Unidades','AppDRO','ucReps','cnRepsSttPProdsInv','SttReport','','',0)
GO

