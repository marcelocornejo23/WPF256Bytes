Delete From dbo.Menu Where PadID=7
GO

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,1,'Cuentas Bancarias','AppERP','ucCrud','cnCrudBankAccounts','Bank1','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,2,'Conciliacion Cuentas Bancarias','AppERP','ucDocs','cnDocsBankAccounts','Finance2','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,3,'Reportes Cuentas Bancarias','AppERP','ucReps','cnRepsBankAccounts','Report','')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,4,'Registro de Depositos','AppERP','ucDocs','cnDocsDeposits','MoneyTransfer3','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,5,'Transferencias entre Bancos','AppERP','ucDocs','cnDocsTransBank','MoneyTransfer1','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,6,'Transferencias entre Cajas','AppERP','ucDocs','cnDocsTransCash','MoneyTransfer2','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,7,'Registro de Pagos Varios','AppERP','ucDocs','cnDocsPayVar','Banker1','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,8,'Registro de Ingresos Varios','AppERP','ucDocs','cnDocsIngVar','Banker2','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,9,'Transferencias Recibidas','AppERP','ucReps','cnRepsTransfRec','Report','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,10,'Reportes de Cajas','AppERP','ucReps','cnRepsCash','Report','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,11,'Reportes Comprobantes','AppERP','ucReps','cnRepsFDocs','Report','')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,12,'Cheques Emitidos','AppERP','ucCrud','cnCrudCheckPBook','Cheque1','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,13,'Cheques Recibidos','AppERP','ucCrud','cnCrudCheckTBook','Cheque2','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,14,'Chequeras','AppERP','ucCrud','cnCrudChecksBook','Crud','')


Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,15,'Reportes de Cheques','AppERP','ucReps','cnRepsChecks','Report','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,16,'Entidades Bancarias','AppERP','ucCrud','cnCrudBanks','Bank2','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,17,'Tipos de Cuentas Bancarias','AppERP','ucCrud','cnCrudBankAccountTypes','Crud','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,18,'Cajas','AppERP','ucCrud','cnCrudCash','Cash','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,19,'Monedas','AppERP','ucCrud','cnCrudCurrencies','Coin1','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,20,'Gastos Bancarios','AppERP','ucCrud','cnCrudBankExpenses','Crud','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,21,'Modelo de Gastos','AppERP','ucProc','cnProcBankExpenses','Process','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,22,'Tipos de Transferencias','AppERP','ucCrud','cnCrudTransfTypes','Crud','Varios')

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,23,'Parametros Generales','AppERP','ucProc','cnProcParFinances','FileSetting1','Varios')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon,SubMenu)
	Values (7,24,'Asignacion de Cajas','AppERP','ucProc','cnProcUserCash','Process','Varios')
GO

