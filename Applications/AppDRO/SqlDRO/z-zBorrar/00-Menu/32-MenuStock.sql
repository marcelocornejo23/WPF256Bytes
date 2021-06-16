Delete From dbo.Menu Where PadID=32
GO

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (32,01,'Reportes de Stock','AppDRO','ucReps','cnRepsStockProducts','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (32,02,'Reportes de Series','AppDRO','ucReps','cnRepsStockSerials','Report')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (32,03,'Reportes de Vencimientos','AppDRO','ucReps','cnRepsStockExps','Report')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (32,04,'Ajustes Negativos','AppDRO','ucDocs','cnDocsAdjustmentsNeg','AdjNeg')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (32,05,'Ajustes Positivos','AppDRO','ucDocs','cnDocsAdjustmentsPos','AdjPos')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (32,06,'Perdidas','AppDRO','ucDocs','cnDocsLosses','FileDnLoad')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu,Parameter)
	Values (32,07,'Transmision SNT Perdidas','AppDRO','ucRegs','cnRegsTransacInf','Antena','','Perdidas')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (32,08,'Ordenes de Destruccion','AppDRO','ucDocs','cnDocsDesOrders','DocTrash')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (32,09,'Despacho de Destrucciones','AppDRO','ucRegs','cnRegsDestructions','Trash')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (32,12,'Consulta de Destrucciones','AppDRO','ucDocs','cnDocsDestructions','Recover')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu,Parameter)
	Values (32,13,'Transmision SNT Destruccion','AppDRO','ucRegs','cnRegsTransacInf','Antena','','Desp Destrucciones')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (32,14,'Inventarios','AppDRO','ucDocs','cnDocsInventories','Document')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (32,15,'Transferencias','AppDRO','ucDocs','cnDocsTransfers','DocTransfer')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (32,19,'Productos Stock','AppDRO','ucCrud','cnCrudStockProducts','Pills')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (32,21,'Tipos de Stock','AppDRO','ucCrud','cnCrudStocks','Crud','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (32,22,'Depositos','AppDRO','ucCrud','cnCrudWarehouses','Crud','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (32,23,'Reportes de Faltantes','AppDRO','ucReps','cnRepsProdLosses','Report','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (32,24,'Control de Stock','AppDRO','ucDocs','cnDocsStockControl','Document','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (32,25,'Reportes de Control','AppDRO','ucReps','cnRepsStockControl','Report','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (32,26,'Ordenes de Serializacion','AppDRO','ucDocs','cnDocsSerOrders','QRCode','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (32,27,'Armado de Packs','AppDRO','ucRegs','cnRegsPacks','BarCode','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (32,28,'Impresion de Etiquetas','AppDRO','ucRegs','cnRegsSerLabels','QRCode','Varios')
GO