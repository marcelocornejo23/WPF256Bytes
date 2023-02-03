Delete From dbo.Menu Where PadID=31 
GO

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,01,'Productos','AppDRO','ucCrud','cnCrudProducts','Pills','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,02,'Lotes','AppDRO','ucCrud','cnCrudBatchs','Crud','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,03,'Series','AppDRO','ucCrud','cnCrudProdSerials','QRCode','')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,04,'Packs','AppDRO','ucCrud','cnCrudProdPacks','Box','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,05,'Reportes de Productos','AppDRO','ucReps','cnRepsProducts','Report','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,06,'Actualizacion de AlfaBeta','AppDRO','ucProf','cnProcUpdAlfaBeta','Pharmacy','')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,07,'Tipos de Productos','AppDRO','ucCrud','cnCrudProductTypes','Crud','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,08,'Laboratorios','AppDRO','ucCrud','cnCrudLaboratories','Laboratory','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,09,'Drogas','AppDRO','ucCrud','cnCrudDrugs','Crud','')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,10,'Tipos de Conservacion','AppDRO','ucCrud','cnCrudConservationTemps','Temperature','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,11,'Agrupacion de Productos','AppDRO','ucRegs','cnRegsProductGroups','Gear','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,12,'Grupos','AppDRO','ucCrud','cnCrudProductGroups','Crud','')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (31,13,'Reportes de Productos','AppDRO','ucReps','cnRepsProducts','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,14,'Tipos de Comercializacion','AppDRO','ucCrud','cnCrudProdSaleTypes','Crud','')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,81,'MultiDrogas','AppDRO','ucCrud','cnCrudMultiDrugs','Crud','AlfaBeta')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,82,'Accion Farmacologica','AppDRO','ucCrud','cnCrudTherapeuticClass','Crud','AlfaBeta')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,83,'Formas Farmaceuticas','AppDRO','ucCrud','cnCrudDosageForms','Crud','AlfaBeta')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,84,'Unidades de Medidas','AppDRO','ucCrud','cnCrudUnitsOfMeasurement','Crud','AlfaBeta')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,85,'Vias de Administracion','AppDRO','ucCrud','cnCrudAdministrationMethods','Crud','AlfaBeta')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,86,'Tipos de Unidades','AppDRO','ucCrud','cnCrudUnitTypes','Crud','AlfaBeta')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,87,'Tipos de Control','AppDRO','ucCrud','cnCrudControlTypes','Crud','AlfaBeta')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,88,'Tipos de Venta','AppDRO','ucCrud','cnCrudSaleTypes','Crud','AlfaBeta')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,89,'Tipos de Tamaños','AppDRO','ucCrud','cnCrudSizeTypes','Crud','AlfaBeta')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,90,'Productos Hospitalarios','AppDRO','ucRegs','cnRegsProductsHosp','Pills','AlfaBeta')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,91,'Productos Datos Tecnicos','AppDRO','ucRegs','cnRegsProductsData','Medicine','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,83,'Formas Farmaceuticas Compatibles','AppDRO','ucCrud','cnCrudDosageComps','Crud','AlfaBeta')
GO

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (31,83,'Formas Farmaceuticas Compatibles','AppDRO','ucCrud','cnCrudDosageComps','Crud','AlfaBeta')
GO
insert IntO Dbo.PermissionGroups
(UserGroupID,UserProfileID,UserLevelID,MenuID,IsVisible,IsEnabled,TemplateID,IsShortCut,IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledS,UpdUser,UpdDate)
SelECt UserGroupID,UserProfileID,UserLevelID,MenuID=379,IsVisible,IsEnabled,TemplateID,IsShortCut,IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledS,UpdUser,UpdDate
froM dBo.PermissionGroups where meNuid=198
gO
