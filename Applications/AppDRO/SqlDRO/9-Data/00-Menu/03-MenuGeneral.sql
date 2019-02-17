Delete From dbo.Menu Where PadID=3 
GO

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (3,1,'Localidades','AppERP','ucCrud','cnCrudCities','City')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (3,2,'Provincias','AppERP','ucCrud','cnCrudProvinces','Crud')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (3,3,'Regiones','AppERP','ucCrud','cnCrudRegions','Crud')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (3,4,'Comprobantes','AppERP','ucCrud','cnCrudAppDocs','Document2')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (3,5,'Numeracion de Comprobantes','AppERP','ucRegs','cnRegsDocNums','Document')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (3,6,'Causas','AppERP','ucCrud','cnCrudDocCauses','Crud')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (3,7,'Documentacion','AppERP','ucCrud','cnCrudAdmDocs','Document')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (3,8,'Feriados','AppERP','ucCrud','cnCrudHolidays','Calendar1')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (3,9,'Parametros Generales','AppERP','ucProc','cnProcParGeneral','FileSetting1')
GO

