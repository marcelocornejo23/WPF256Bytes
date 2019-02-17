Delete From dbo.Menu Where PadID=8
GO

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (8,1,'Registro de Reclamos','AppERP','ucDocs','cnDocsComplaints','Complaint')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (8,2,'Registro de Desvios','AppERP','ucDocs','cnDocsDetours','Detour')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (8,3,'Registro de Gestiones','AppERP','ucDocs','cnDocsTickets','Ticket')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (8,4,'Reportes de Reclamos','AppERP','ucReps','cnRepsComplaints','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (8,5,'Reportes de Desvios','AppERP','ucReps','cnRepsDetours','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (8,6,'Reportes de Gestiones','AppERP','ucReps','cnRepsTickets','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (8,7,'Tipos de Reclamos','AppERP','ucCrud','cnCrudComplaints','Crud')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (8,8,'Tipos de Desvios','AppERP','ucCrud','cnCrudDetours','Crud')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (8,9,'Tipos de Gestiones','AppERP','ucCrud','cnCrudTickets','Crud')
GO
