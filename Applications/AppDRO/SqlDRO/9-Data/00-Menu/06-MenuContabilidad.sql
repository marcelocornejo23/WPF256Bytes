Delete From dbo.Menu Where PadID=6
GO

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (6,1,'Registro de Asientos','AppERP','ucDocs','cnDocsEntries','Abacus')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (6,2,'Reportes de Asientos','AppERP','ucReps','cnRepsEntries','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (6,3,'Plan de Cuentas','AppERP','ucCrud','cnCrudAccounts','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (6,4,'Subdiarios','AppERP','ucCrud','cnCrudSubDialy','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (6,5,'Reportes IVA','AppERP','ucReps','cnRepsIva','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (6,6,'Reportes Ganancias','AppERP','ucReps','cnRepsGanancias','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (6,7,'Reportes Ingresos Brutos','AppERP','ucReps','cnRepsIngBrutos','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (6,8,'Tipos Insc. IVA','AppERP','ucCrud','cnCrudIva','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (6,9,'Tipos Insc. Ganancias','AppERP','ucCrud','cnCrudInscGciasTypes','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (6,10,'Tipos Insc. Ing.Brutos','AppERP','ucCrud','cnCrudIngBrutosTypes','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (6,11,'Grupos de Impuestos','AppERP','ucCrud','cnCrudTaxGroups','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (6,12,'Tipos Impuestos','AppERP','ucCrud','cnCrudTaxTypes','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (6,13,'Impuestos','AppERP','ucCrud','cnCrudTaxes','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (6,14,'Parametros Ganancias','AppERP','ucRegs','cnRegsParGanancias','FileSetting2')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (6,15,'Parametros Ing.Brutos','AppERP','ucRegs','cnRegsParIngBrutos','DocSetting1')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (6,16,'Formas de Pago','AppERP','ucCrud','cnCrudPaymentTypes','Crud')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl)
	Values (6,17,'Tasas de Iva','AppERP','ucCrud','cnCrudIvaTasas')
GO
