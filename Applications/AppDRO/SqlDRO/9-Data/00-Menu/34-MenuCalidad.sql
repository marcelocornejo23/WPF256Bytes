Delete From dbo.Menu Where PadID=34 
GO

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (34,1,'Registro de Reclamos','AppERP','ucDocs','cnDocsComplaints','Complaint')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (34,2,'Registro de Desvios','AppERP','ucDocs','cnDocsDetours','Detour')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (34,3,'Registro de Gestiones','AppERP','ucDocs','cnDocsTickets','Ticket')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (34,4,'Reportes de Reclamos','AppERP','ucReps','cnRepsComplaints','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (34,5,'Reportes de Desvios','AppERP','ucReps','cnRepsDetours','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (34,6,'Reportes de Gestiones','AppERP','ucReps','cnRepsTickets','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (34,7,'Tipos de Reclamos','AppERP','ucCrud','cnCrudComplaints','Crud')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (34,8,'Tipos de Desvios','AppERP','ucCrud','cnCrudDetours','Crud')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (34,9,'Tipos de Gestiones','AppERP','ucCrud','cnCrudTickets','Crud')
GO