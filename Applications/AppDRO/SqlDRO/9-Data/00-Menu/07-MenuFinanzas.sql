Delete From dbo.Menu Where PadID=7
GO

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (7,1,'Cuentas Bancarias','AppERP','ucCrud','cnCrudBankAccounts','Bank1')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (7,2,'Conciliacion de Cuentas','AppERP','ucDocs','cnDocsBankAccounts','Finance2')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (7,3,'Reportes Cuentas Bancarias','AppERP','ucReps','cnRepsBankAccounts','')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (7,4,'Depositos','AppERP','ucDocs','cnDocsDeposits','MoneyTransfer3')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (7,5,'Transferencias a Bancos','AppERP','ucDocs','cnDocsTransBank','MoneyTransfer1')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (7,6,'Transferencias a Cajas','AppERP','ucDocs','cnDocsTransCash','MoneyTransfer2')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (7,7,'Pagos Varios','AppERP','ucDocs','cnDocsPayVar','Banker1')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (7,8,'Ingresos Varios','AppERP','ucDocs','cnDocsIngVar','Banker2')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (7,6,'Transferencias Recibidas','AppERP','ucReps','cnRepsTransfRec','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (7,10,'Reportes de Cajas','AppERP','ucReps','cnRepsCash','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (7,11,'Reportes Comprobantes','AppERP','ucReps','cnRepsDocs','')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (7,12,'Cheques Emitidos','AppERP','ucCrud','cnCrudCheckPBook','Cheque1')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (7,13,'Cheques Recibidos','AppERP','ucCrud','cnCrudCheckTBook','Cheque2')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (7,14,'Chequeras','AppERP','ucCrud','cnCrudChecksBook','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (7,15,'Reportes de Cheques','AppERP','ucReps','cnRepsChecks','')


Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,16,'Entidades Bancarias','AppERP','ucCrud','cnCrudBanks','Bank2','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,17,'Tipos de Cuentas Bancarias','AppERP','ucCrud','cnCrudBankAccountTypes','','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,18,'Cajas','AppERP','ucCrud','cnCrudCash','Cash','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,19,'Monedas','AppERP','ucCrud','cnCrudCurrencies','Coin1','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,20,'Gastos Bancarios','AppERP','ucCrud','cnCrudBankExpenses','','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,21,'Modelo de Gastos','AppERP','ucProc','cnProcBankExpenses','','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,22,'Tipos de Transferencias','AppERP','ucCrud','cnCrudTransfTypes','','Varios')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,23,'Parametros Generales','AppERP','ucProc','cnProcParFinances','FileSetting1','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,24,'Asignacion de Cajas','AppERP','ucProc','cnProcUserCash','','Varios')
GO
