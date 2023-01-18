Delete From dbo.AssemblyMenu
Delete From dbo.PadMenu
Delete From dbo.MenuUsers 
GO

Set Identity_Insert dbo.AssemblyMenu On
Insert Into dbo.AssemblyMenu	
	(assemblyid,name)
	Values (1,'AppWPF')
Set Identity_Insert dbo.AssemblyMenu Off
GO

Set Identity_Insert dbo.PadMenu On
Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (1,'Utilidades','Gear',1)
Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (2,'Sistema','Windows',2)
Set Identity_Insert dbo.PadMenu Off
GO

Delete From dbo.Menu
IF @@ROWCOUNT>0
	DBCC CHECKIDENT ('[Menu]', RESEED, 0)
GO
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (1,1,'Usuarios','AppWPF','ucCrud','cnCrudUsers','User1')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (1,2,'Usuarios Niveles','AppWPF','ucCrud','cnCrudUserLevels','UserLevel')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (1,3,'Usuarios Grupos','AppWPF','ucCrud','cnCrudUserGroups','UserGroup')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (1,4,'Permisos Grupos','AppWPF','ucRegs','cnRegsPermisGroup','Lock2')	
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (1,5,'Permisos Usuarios','AppWPF','ucRegs','cnRegsPermissions','KeyAccess')	
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (1,6,'Accesos Directos','AppWPF','ucRegs','cnRegsMenuUsers','Menu')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (1,7,'Combinacion de Teclas','AppWPF','ucRegs','cnRegsKeyBindings','Keyboard')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (1,8,'Reporte de Usuarios','AppWPF','ucReps','cnRepsUsers','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (1,9,'Reporte de Permisos','AppWPF','ucReps','cnRepsPermissions','Report')	
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (1,10,'Computadoras','AppWPF','ucCrud','cnCrudComputers','Computer1','Impresoras')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (1,11,'Servidores de Impresion','AppWPF','ucCrud','cnCrudPrintServers','CPU','Impresoras')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (1,12,'Impresoras','AppWPF','ucCrud','cnCrudPrinters','Printer','Impresoras')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (1,13,'Formularios','AppWPF','ucCrud','cnCrudPrintForms','Document','Impresoras')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (1,14,'Tamaños de Papel','AppWPF','ucCrud','cnCrudPaperSizes','Crud','Impresoras')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (1,15,'Tipos de Papel','AppWPF','ucCrud','cnCrudPaperTypes','Crud','Impresoras')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (1,16,'Reporte de Computadoras','AppWPF','ucReps','cnRepsComputers','Report','Impresoras')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (1,17,'Reporte de Impresoras','AppWPF','ucReps','cnRepsPrinters','Report','Impresoras')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (2,1,'Assemblies','AppWPF','ucRegs','cnRegsAssemblyMenu','Nuclear')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (2,2,'PadMenu','AppWPF','ucRegs','cnRegsPadMenu','PadMenu')	
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (2,3,'Menu','AppWPF','ucRegs','cnRegsMenu','Menu')	
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (2,4,'Templates','AppWPF','ucCrud','cnCrudTemplates','Crud')	
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (2,5,'Temas','AppWPF','ucCrud','cnCrudThemes','Film')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (2,6,'Reporte Menu','AppWPF','ucReps','cnRepsMenu','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (2,7,'Procesos','AppWPF','ucCrud','cnCrudProcess','Crud')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (2,8,'Servicios','AppWPF','ucProc','cnProcServices','Process')
GO

Delete From [dbo].[UserGroups]
Set Identity_Insert [dbo].[UserGroups] On
Insert Into dbo.UserGroups (UserGroupID,Name) values (1,'SISTEMAS')
Insert Into dbo.UserGroups (UserGroupID,Name) values (2,'ADMINISTRACION')
Set Identity_Insert [dbo].[UserGroups] Off
GO

Delete From [dbo].[UserLevels]
Set Identity_Insert [dbo].[UserLevels] On
Insert Into [dbo].[UserLevels] (UserLevelID,Name) values (1,'ADMINISTRADOR')
Insert Into [dbo].[UserLevels] (UserLevelID,Name) values (2,'SUPERVISOR')
Insert Into [dbo].[UserLevels] (UserLevelID,Name) values (3,'NIVEL ALTO')
Insert Into [dbo].[UserLevels] (UserLevelID,Name) values (4,'NIVEL MEDIO')
Insert Into [dbo].[UserLevels] (UserLevelID,Name) values (5,'NIVEL BASICO')
Set Identity_Insert [dbo].[UserLevels] Off
GO


Delete From [dbo].[PaperSizes]
Set Identity_Insert [dbo].[PaperSizes] On 
Insert Into [dbo].[PaperSizes]	
	(PaperSizeID,Name,Width,Length) Values (1,'CARTA',216,279)
Insert Into [dbo].[PaperSizes]	
	(PaperSizeID,Name,Width,Length) Values (2,'OFICIO',216,355)
Insert Into [dbo].[PaperSizes]	
	(PaperSizeID,Name,Width,Length) Values (3,'EJECUTIVO',184,267)
Insert Into [dbo].[PaperSizes]	
	(PaperSizeID,Name,Width,Length) Values (4,'A4',210,297)
Insert Into [dbo].[PaperSizes]	
	(PaperSizeID,Name,Width,Length) Values (5,'A5',148,210)
Insert Into [dbo].[PaperSizes]	
	(PaperSizeID,Name,Width,Length) Values (6,'A6',105,148)
Insert Into [dbo].[PaperSizes]	
	(PaperSizeID,Name,Width,Length) Values (7,'ETIQDESP',80,130)
Insert Into [dbo].[PaperSizes]	
	(PaperSizeID,Name,Width,Length) Values (8,'ETIQSERIE',40,20)
Set Identity_Insert [dbo].[PaperSizes] Off
GO


Delete From [dbo].[PaperTypes]
Set Identity_Insert [dbo].[PaperTypes] On 
Insert Into [dbo].[PaperTypes]	
	(PaperTypeID,Name) Values (1,'NORMAL')
Insert Into [dbo].[PaperTypes]	
	(PaperTypeID,Name) Values (2,'PREIMPRESO')
Insert Into [dbo].[PaperTypes]	
	(PaperTypeID,Name) Values (3,'MEMBRETE')
Insert Into [dbo].[PaperTypes]	
	(PaperTypeID,Name) Values (4,'RECICLADO')
Insert Into [dbo].[PaperTypes]	
	(PaperTypeID,Name) Values (5,'ETIQUETA')
Set Identity_Insert [dbo].[PaperTypes] Off
GO

Delete From [dbo].[PrintForms]
Set Identity_Insert [dbo].[PrintForms] On 
Insert Into [dbo].[PrintForms]
	(PrintFormID,Name,PaperSizeID,PaperTypeID,Orientation,BothSides,PagesPerSheet,Active)
	Values (1,'GENERAL',4,1,'VERTICAL','NO',1,1)
Insert Into [dbo].[PrintForms]
	(PrintFormID,Name,PaperSizeID,PaperTypeID,Orientation,BothSides,PagesPerSheet,Active)
	Values (2,'REMITOS',4,2,'VERTICAL','NO',1,1)
Insert Into [dbo].[PrintForms]
	(PrintFormID,Name,PaperSizeID,PaperTypeID,Orientation,BothSides,PagesPerSheet,Active)
	Values (3,'FACTURAS',4,3,'VERTICAL','NO',1,1)
Insert Into [dbo].[PrintForms]
	(PrintFormID,Name,PaperSizeID,PaperTypeID,Orientation,BothSides,PagesPerSheet,Active)
	Values (4,'ETIQDESP',7,5,'HORIZONTAL','NO',1,1)
Insert Into [dbo].[PrintForms]
	(PrintFormID,Name,PaperSizeID,PaperTypeID,Orientation,BothSides,PagesPerSheet,Active)
	Values (5,'ETIQSERIE',8,1,'VERTICAL','NO',1,1)
Insert Into [dbo].[PrintForms]
	(PrintFormID,Name,PaperSizeID,PaperTypeID,Orientation,BothSides,PagesPerSheet,Active)
	Values (6,'BORRADOR',4,4,'VERTICAL','NO',1,1)

Insert Into [dbo].[PrintForms]
	(PrintFormID,Name,PaperSizeID,PaperTypeID,Orientation,BothSides,PagesPerSheet,Active)
	Values (7,'GRALOFICIO',2,1,'VERTICAL','NO',1,1)
Insert Into [dbo].[PrintForms]
	(PrintFormID,Name,PaperSizeID,PaperTypeID,Orientation,BothSides,PagesPerSheet,Active)
	Values (8,'GENERAL2P',4,1,'VERTICAL','NO',2,1)
Insert Into [dbo].[PrintForms]
	(PrintFormID,Name,PaperSizeID,PaperTypeID,Orientation,BothSides,PagesPerSheet,Active)
	Values (9,'BORRADOR2P',4,4,'VERTICAL','NO',2,1)
Insert Into [dbo].[PrintForms]
	(PrintFormID,Name,PaperSizeID,PaperTypeID,Orientation,BothSides,PagesPerSheet,Active)
	Values (10,'GENERALAC',4,1,'VERTICAL','SI, GIRAR',2,1)
Insert Into [dbo].[PrintForms]
	(PrintFormID,Name,PaperSizeID,PaperTypeID,Orientation,BothSides,PagesPerSheet,Active)
	Values (11,'BORRADORAC',4,4,'VERTICAL','SI, GIRAR',2,1)

Insert Into [dbo].[PrintForms]
	(PrintFormID,Name,PaperSizeID,PaperTypeID,Orientation,BothSides,PagesPerSheet,Active)
	Values (12,'REMITOSVAR',4,2,'VERTICAL','NO',1,1)
Set Identity_Insert [dbo].[PrintForms] Off

GO

Insert Into [dbo].[PrintForms]
(Name,Active,Enabled,PaperSizeID,PaperTypeID,Orientation,BothSides,PagesPerSheet,CreUser)
Values ('ETIQPACK',1,1,7,5,'HORIZONTAL','NO',1,'MARCELO.CORNEJO')
GO
Insert Into [dbo].[PaperSizes]	
	(Name,Width,Length) Values ('ETIQPACK',80,130)
Update [dbo].[PrintForms] Set PaperSizeID=9 Where Name='ETIQPACK'
GO
Insert Into [dbo].[PrinterTrays]
	(PrinterID,Tray,PrintFormID,Active,Enabled,IsPrivate,UpdUser)
	Select PrinterID,Tray,PrintFormID=11,Active,Enabled,IsPrivate,UpdUser
		From [dbo].[PrinterTrays] 
		Where PrintFormID=8
GO
Select * From [dbo].[PaperSizes] Where PaperSizeID=9
Select * From [dbo].[PrintForms] Where PrintFormID=11
GO
Insert Into [gen].[AppDocs]
	(DocTyp,Name,DocType,PrintFormName,PrintAfterInsert,PrintAfterUpdate,CreUser)
	Values ('EP','ETIQUETA PACK','STOCK','ETIQPACK',1,1,'MARCELO.CORNEJO')
GO
Select * From gen.AppDocs where doctyp in ('ED','EP')
GO

