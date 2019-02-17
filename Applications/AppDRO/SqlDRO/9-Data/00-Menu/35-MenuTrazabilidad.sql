Delete From dbo.Menu Where PadID=35 
GO
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (35,01,'Transmision SNT Informes','AppDRO','ucRegs','cnRegsTransacInf','Antena','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (35,02,'Correcciones de Rechazos','AppDRO','ucRegs','cnRegsTransacErr','Pills','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (35,03,'Anulacion de Transacciones','AppDRO','ucRegs','cnRegsTransacAnn','Document2','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (35,04,'Reportes SNT Informes','AppDRO','ucReps','cnRepsTransacInf','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (35,05,'Reportes SNT Rechazos','AppDRO','ucReps','cnRepsTransacErr','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (35,06,'Reportes SNT Anulaciones','AppDRO','ucReps','cnRepsTransacAnn','Report')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (35,81,'Tipos de Agentes','AppDRO','ucCrud','cnCrudAgentTypes','Crud','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (35,82,'Eventos','AppDRO','ucCrud','cnCrudEvents','Crud','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (35,83,'Tipos de Eventos','AppDRO','ucCrud','cnCrudEventTypes','Crud','Varios')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (35,84,'Grupos de Eventos','AppDRO','ucCrud','cnCrudEventGroups','Crud','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (35,85,'Tipos de Errores','AppDRO','ucCrud','cnCrudErrorTypes','Crud','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (35,86,'Anexos','AppDRO','ucCrud','cnCrudAnexos','Crud','Varios')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (35,87,'Inclusion SNT','AppDRO','ucCrud','cnCrudIncludeTypes','Crud','Varios')
GO