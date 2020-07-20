Delete From dbo.Menu Where PadID=11
GO
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (11,01,'Planificacion de Pedidos','AppDRO','ucCrud','cnRegsOrdersScheduling','Sorting','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (11,02,'Franjas Horarias','AppDRO','ucCrud','cnCrudSchedules','Hour24','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (11,03,'Prioridades de Pedidos','AppDRO','ucCrud','cnCrudOrderPriorities','Crud','')
GO

