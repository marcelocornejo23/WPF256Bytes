Delete From [dbo].[FileTablesMenu]
Insert Into [dbo].[FileTablesMenu]
	(MenuID,ParentSchema,ParentTable)
	Select MenuID,ParentSchema='dbo',ParentTable=REPLACE(UserControl,'cnCrud','')
	From [dbo].[Menu] Where PadID In (1,2) and ParentControl='ucCrud'
		and REPLACE(UserControl,'cnCrud','') In ('Users','Computers','Printers')
	Union
	Select MenuID,ParentSchema='sal',ParentTable=REPLACE(UserControl,'cnCrud','')
	From [dbo].[Menu] Where PadID=4 and ParentControl='ucCrud'
		and REPLACE(UserControl,'cnCrud','') In ('Customers')
	Union
	Select MenuID,ParentSchema='sal',ParentTable=case 
		when UserControl='cnDocsSInvDes' 
		then 'Invoices' else 'Payments' end
	From [dbo].[Menu] Where PadID=4 and ParentControl='ucDocs'
		and REPLACE(UserControl,'cnDocs','') In ('SInvDes','SPayments')
	Union
	Select MenuID,ParentSchema='pur',ParentTable=REPLACE(UserControl,'cnCrud','')
	From [dbo].[Menu] Where PadID=5 and ParentControl='ucCrud'
		and REPLACE(UserControl,'cnCrud','') In ('Suppliers')
	Union
	Select MenuID,ParentSchema='pur',ParentTable=case 
		when UserControl='cnDocsPInvDes' or UserControl='cnDocsPInvDocs'
		then 'Invoices' else 'Payments' end
	From [dbo].[Menu] Where PadID=5 and ParentControl='ucDocs'
		and REPLACE(UserControl,'cnDocs','') In ('PInvDocs','PInvDes','PPayments')
	Union
	Select MenuID,ParentSchema='acc',ParentTable=REPLACE(UserControl,'cnCrud','')
	From [dbo].[Menu] Where PadID=6 and ParentControl='ucCrud'
		and REPLACE(UserControl,'cnCrud','') In ('Taxes')
	Union
	Select MenuID,ParentSchema='fin',ParentTable=REPLACE(UserControl,'cnCrud','')
	From [dbo].[Menu] Where PadID=7 and ParentControl='ucCrud'
		and REPLACE(UserControl,'cnCrud','') In ('BankAccounts')
	Union
	Select MenuID,ParentSchema='fin',ParentTable=case 
		when REPLACE(UserControl,'cnDocs','')='PayVar' then 'PaymentsVarE'
		when REPLACE(UserControl,'cnDocs','')='IngVar' then 'PaymentsVarI'
		when REPLACE(UserControl,'cnDocs','')='TransBank' then 'BankTransfers'
		when REPLACE(UserControl,'cnDocs','')='TransCash' then 'CashTransfers'
		when REPLACE(UserControl,'cnDocs','')='BankAccounts' then 'BankStatements'
		else REPLACE(UserControl,'cnDocs','') end
	From [dbo].[Menu] Where PadID=7 and ParentControl='ucDocs'
	Union
	Select MenuID,ParentSchema='qms',ParentTable=REPLACE(UserControl,'cnDocs','')
	From [dbo].[Menu] Where PadID=8 and ParentControl='ucDocs'
		and REPLACE(UserControl,'cnDocs','') In ('Complaints','Detours','Tickets')
	Union
	Select MenuID,ParentSchema='sal',ParentTable=REPLACE(UserControl,'cnDocsS','')
	From [dbo].[Menu] Where PadID=13 and ParentControl='ucDocs'
		and REPLACE(UserControl,'cnDocs','') In ('STenders','SBudGets','SOrders')
	Union
	Select MenuID,ParentSchema='pur',ParentTable=REPLACE(UserControl,'cnDocsP','')
	From [dbo].[Menu] Where PadID=14 and ParentControl='ucDocs'
		and REPLACE(UserControl,'cnDocs','') In ('PQuoteRequest','POrders','PReceivings','PDispatchNotes','PInvoices','PPricesList')
	Union
	Select MenuID,ParentSchema='pro',ParentTable=REPLACE(UserControl,'cnCrud','')
	From [dbo].[Menu] Where PadID=31 and ParentControl='ucCrud'
		and REPLACE(UserControl,'cnCrud','') In ('Products')
GO

Delete From [dbo].[FileTypes]
If @@ROWCOUNT>0
	DBCC CHECKIDENT ([dbo.FileTypes], reseed, 0)
GO
Insert Into [dbo].[FileTypes]
	(name) values ('LEGAJO')
Insert Into [dbo].[FileTypes]
	(name) values ('DRIVERS')
Insert Into [dbo].[FileTypes]
	(name) values ('MANUALES')
Insert Into [dbo].[FileTypes]
	(name) values ('PRESUPUESTOS')
Insert Into [dbo].[FileTypes]
	(name) values ('REPARACIONES')
Insert Into [dbo].[FileTypes]
	(name) values ('FACTURAS')
Insert Into [dbo].[FileTypes]
	(name) values ('CONSTANCIA DE CUIT')
Insert Into [dbo].[FileTypes]
	(name) values ('CONSTANCIA DE ING.BRUTOS')
Insert Into [dbo].[FileTypes]
	(name) values ('CONSTANCIA DE INSC.GCIAS')
Insert Into [dbo].[FileTypes]
	(name) values ('INSTRUCTIVOS')
Insert Into [dbo].[FileTypes]
	(name) values ('RESUMEN BANCARIO')
Insert Into [dbo].[FileTypes]
	(name) values ('CHEQUES')
Insert Into [dbo].[FileTypes]
	(name) values ('TRANSFERENCIAS')
Insert Into [dbo].[FileTypes]
	(name) values ('VARIOS')
Insert Into [dbo].[FileTypes]
	(name) values ('ALFABETA')
Insert Into [dbo].[FileTypes]
	(name) values ('LISTA DE PRECIOS DE LABORATORIOS')
Insert Into [dbo].[FileTypes]
	(name) values ('ORDENES DE COMPRA')
Insert Into [dbo].[FileTypes]
	(name) values ('PLIEGOS DE LICITACIONES')
Insert Into [dbo].[FileTypes]
	(name) values ('CONSTANCIA DE GLN')
GO


Delete From  [dbo].[FileTypesMenu]
Insert Into [dbo].[FileTypesMenu]
	(MenuID,FileTypeID,Active,IsDefault)
	Select a.MenuID,b.FileTypeID,1,0
		From [dbo].[FileTablesMenu] a
		Left Outer Join [dbo].[FileTypes] b On b.Name='LEGAJO'
		Where a.ParentTable In ('Users','BankAccounts')
	Union
	Select a.MenuID,b.FileTypeID,1,0
		From [dbo].[FileTablesMenu] a
		Left Outer Join [dbo].[FileTypes] b On b.Name in ('DRIVERS','MANUALES','PRESUPUESTOS','REPARACIONES','FACTURAS')
		Where a.ParentTable In ('Computers','Printers')
	Union
	Select a.MenuID,b.FileTypeID,1,0
		From [dbo].[FileTablesMenu] a
		Left Outer Join [dbo].[FileTypes] b On b.Name='FACTURAS'
		Where a.ParentTable In ('Invoices')
	Union
	Select a.MenuID,b.FileTypeID,1,0
		From [dbo].[FileTablesMenu] a
		Left Outer Join [dbo].[FileTypes] b On b.Name In ('LEGAJO','CONSTANCIA DE CUIT','CONSTANCIA DE ING.BRUTOS','CONSTANCIA DE INSC.GCIAS','CONSTANCIA DE GLN')
		Where a.ParentTable In ('Customers','Suppliers')
	Union
	Select a.MenuID,b.FileTypeID,1,0
		From [dbo].[FileTablesMenu] a
		Left Outer Join [dbo].[FileTypes] b On b.Name='INSTRUCTIVOS'
		Where a.ParentTable In ('Taxes')
	Union
	Select a.MenuID,b.FileTypeID,1,0
		From [dbo].[FileTablesMenu] a
		Left Outer Join [dbo].[FileTypes] b On b.Name='RESUMEN BANCARIO'
		Where a.ParentTable In ('BankStatements')
	Union
	Select a.MenuID,b.FileTypeID,1,0
		From [dbo].[FileTablesMenu] a
		Left Outer Join [dbo].[FileTypes] b On b.Name In ('CHEQUES','TRANSFERENCIAS')
		Where a.ParentTable In ('Payments','PaymentsVarE','PaymentsVarI')
	Union
	Select a.MenuID,b.FileTypeID,1,0
		From [dbo].[FileTablesMenu] a
		Left Outer Join [dbo].[FileTypes] b On b.Name='TRANSFERENCIAS'
		Where a.ParentTable In ('BankTransfers','CashTransfers')
	Union
	Select a.MenuID,b.FileTypeID,1,0
		From [dbo].[FileTablesMenu] a
		Left Outer Join [dbo].[FileTypes] b On b.Name='VARIOS'
		Where a.ParentTable In ('Complaints','Detours','Tickets')
	Union
	Select a.MenuID,b.FileTypeID,1,0
		From [dbo].[FileTablesMenu] a
		Left Outer Join [dbo].[FileTypes] b On b.Name='VARIOS'
		Where a.ParentTable In ('Complaints','Detours','Tickets')
	Union
	Select a.MenuID,b.FileTypeID,1,0
		From [dbo].[FileTablesMenu] a
		Left Outer Join [dbo].[FileTypes] b On b.Name='PLIEGOS DE LICITACIONES'
		Where a.ParentTable='Tenders'
	Union
	Select a.MenuID,b.FileTypeID,1,0
		From [dbo].[FileTablesMenu] a
		Left Outer Join [dbo].[FileTypes] b On b.Name='ORDENES DE COMPRA'
		Where a.ParentTable In ('Tenders','BudGets','Orders')
	Union
	Select a.MenuID,b.FileTypeID,1,1
		From [dbo].[FileTablesMenu] a
		Left Outer Join [dbo].[FileTypes] b On b.Name='LISTA DE PRECIOS DE LABORATORIOS'
		Where a.ParentTable='PricesList' and a.ParentSchema='pur'
	Union
	Select (Select MenuID From [dbo].[Menu] Where Header='Actualizacion de AlfaBeta'),b.FileTypeID,1,1
		From [dbo].[FileTypes] b 
		Where b.Name='ALFABETA'
GO
