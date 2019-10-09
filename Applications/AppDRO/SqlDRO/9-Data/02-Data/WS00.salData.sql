Delete From sal.TenderTypes
Set Identity_Insert sal.TenderTypes On
Insert Into sal.TenderTypes
(TenderTypeID,Name,Active) Values (1,'LICITACION PRIVADA',1)
Insert Into sal.TenderTypes
(TenderTypeID,Name,Active) Values (2,'LICITACION PUBLICA',1)
Insert Into sal.TenderTypes
(TenderTypeID,Name,Active) Values (3,'CONTRATACION DIRECTA',1)
Insert Into sal.TenderTypes
(TenderTypeID,Name,Active) Values (4,'COMPRA DIRECTA',1)
Insert Into sal.TenderTypes
(TenderTypeID,Name,Active) Values (5,'SOLICITUD DE COMPRA',1)
Insert Into sal.TenderTypes
(TenderTypeID,Name,Active) Values (6,'COTIZACION',1)
Set Identity_Insert sal.TenderTypes Off
GO

Update pur.FacTypes set name='PRIVADO' From pur.FacTypes Where FacTypeID=1
Set Identity_Insert pur.FacTypes On
Insert Into pur.FacTypes (factypeid,name,invtypeid,active) Values (4,'PUBLICO',1,1)
Set Identity_Insert pur.FacTypes Off
GO


Delete From sal.BudGets
Delete From sal.Tenders
Delete From sal.Orders
Delete From sal.DispatchNotes
Delete From sal.Invoices
GO
Delete From sal.Templates
If @@ROWCOUNT>0
	DBCC CHECKIDENT ([sal.Templates], reseed, 0)
GO
Set Identity_Insert sal.Templates On
Insert Into sal.Templates
(TemplateID,Name,Active) values (1,'GENERALES',1)
Insert Into sal.Templates
(TemplateID,Name,Active) values (2,'PRESUPUESTOS',1)
Insert Into sal.Templates
(TemplateID,Name,Active) values (3,'LICITACIONES',1)
Set Identity_Insert sal.Templates Off

Delete From sal.InvTypes
If @@ROWCOUNT>0
	DBCC CHECKIDENT ([sal.InvTypes], reseed, 0)
GO
Delete From sal.FacTypes
If @@ROWCOUNT>0
	DBCC CHECKIDENT ([sal.FacTypes], reseed, 0)
GO
Set Identity_Insert sal.InvTypes On
Insert Into sal.InvTypes 
(InvTypeID,Name,Active) values (1,'PRIVADO',1)
Insert Into sal.InvTypes 
(InvTypeID,Name,Active) values (2,'PUBLICO',1)
Insert Into sal.InvTypes 
(InvTypeID,Name,Active) values (99,'CLIPPER',0)
Set Identity_Insert sal.InvTypes Off
Set Identity_Insert sal.FacTypes On
Insert Into sal.FacTypes
(FacTypeID,Name,InvTypeID,Active,StockID,DocTypeID,RemCopies,InvCopies,TemplateID,FixPrice,DecPrice,FinPrice,PayTypeID,LimCredCtr,NoteDoc,PurTypeID)
values (1,'GENERAL',1,1,1,6,2,2,0,1,2,0,2,1,'REMITO POR DUPLICADO, ORIGINAL DENTRO DE LA CAJA DUPLICADO POR FUERA, VUELVE CONFORMADO',1)
Insert Into sal.FacTypes
(FacTypeID,Name,InvTypeID,Active,StockID,DocTypeID,RemCopies,InvCopies,TemplateID,FixPrice,DecPrice,FinPrice,PayTypeID,LimCredCtr,NoteDoc,PurTypeID)
values (2,'PRESUPUESTOS',1,1,1,6,2,2,1,1,2,0,1,1,'REMITO POR DUPLICADO, ORIGINAL DENTRO DE LA CAJA DUPLICADO POR FUERA, VUELVE CONFORMADO',1)
Insert Into sal.FacTypes
(FacTypeID,Name,InvTypeID,Active,StockID,DocTypeID,RemCopies,InvCopies,TemplateID,FixPrice,DecPrice,FinPrice,PayTypeID,LimCredCtr,NoteDoc,PurTypeID)
values (3,'LICITACIONES',2,1,1,6,3,2,2,2,3,1,1,0,'REMITO POR TRIPLICADO, ORIGINAL DENTRO DE LA CAJA DUPLICADO Y TRIPLICADO POR FUERA, VUELVE CONFORMADO',4)
Set Identity_Insert sal.FacTypes Off
Insert Into sal.FacTypesEnt
(CustomerID,FacTypeID,Active,OrdNum) Values (111,1,1,1)
Insert Into sal.FacTypesEnt
(CustomerID,FacTypeID,Active,OrdNum) Values (111,2,1,2)
Insert Into sal.FacTypesEnt
(CustomerID,FacTypeID,Active,OrdNum) Values (111,3,1,3)
GO







DBCC CHECKIDENT ('[sal].[DevOrderTypes]', RESEED, 0);
DBCC CHECKIDENT ('[sal].[CustomerTypes]', RESEED, 0);
DBCC CHECKIDENT ('[sal].[BusinessAgentTypes]', RESEED, 0);
DBCC CHECKIDENT ('[sal].[BusinessAgents]', RESEED, 0);
GO

Delete From sal.DevOrderTypes 
Set Identity_Insert [sal].[DevOrderTypes] On
Insert Into [sal].[DevOrderTypes]
	(DOrdTypeID,Name,Active) Values (1,'SOLICITADA POR EL CLIENTE',1)
Insert Into [sal].[DevOrderTypes]
	(DOrdTypeID,Name,Active) Values (2,'SOLICITADA POR DROGUERIA',1)
Insert Into [sal].[DevOrderTypes]
	(DOrdTypeID,Name,Active) Values (3,'RECLAMOS',1)
Set Identity_Insert [sal].[DevOrderTypes] Off	
GO
Delete From sal.CustomerTypes
Set Identity_Insert [sal].[CustomerTypes] On
Insert Into [sal].[CustomerTypes]
	(CustTypeID,Name) Values (1,'FARMACIAS')		
Insert Into [sal].[CustomerTypes]
	(CustTypeID,Name) Values (2,'DROGUERIAS')		
Insert Into [sal].[CustomerTypes]
	(CustTypeID,Name) Values (3,'OBRAS SOCIALES')		
Insert Into [sal].[CustomerTypes]
	(CustTypeID,Name) Values (99,'OPERADORES LOGISTICOS')	
Set Identity_Insert [sal].[CustomerTypes] Off		
GO
DBCC CHECKIDENT ('[sal].[CustomerTypes]', RESEED, 3);
GO


Delete From sal.BusinessAgentTypes
Set Identity_Insert sal.BusinessAgentTypes On
Insert Into [sal].[BusinessAgentTypes] (BAgentTypeID,Name) Values (1,'AREA DE VENTA')
Insert Into [sal].[BusinessAgentTypes] (BAgentTypeID,Name) Values (2,'SUPERVISOR DE VENTAS')
Insert Into [sal].[BusinessAgentTypes] (BAgentTypeID,Name) Values (3,'SUPERVIDOR DE CUENTAS')
Insert Into [sal].[BusinessAgentTypes] (BAgentTypeID,Name) Values (4,'REPRESENTANTE COMERCIAL')
Insert Into [sal].[BusinessAgentTypes] (BAgentTypeID,Name) Values (5,'AGENTE DE VENTA')
Insert Into [sal].[BusinessAgentTypes] (BAgentTypeID,Name) Values (6,'AGENTE DE CUENTAS')
Set Identity_Insert sal.BusinessAgentTypes Off
GO

Delete From sal.BusinessAgents
Set Identity_Insert sal.BusinessAgents On
Insert Into [sal].[BusinessAgents] (BAgentID,Name,Active,BAgentTypeID) Values (1,'VENTAS PRIVADAS',1,1)
Insert Into [sal].[BusinessAgents] (BAgentID,Name,Active,BAgentTypeID) Values (2,'VENTAS PUBLICAS',1,1)
Insert Into [sal].[BusinessAgents] (BAgentID,Name,Active,BAgentTypeID) Values (3,'CAROLINA SOSA',1,2)
Insert Into [sal].[BusinessAgents] (BAgentID,Name,Active,BAgentTypeID) Values (4,'EDUARDO HAUSCARRIAGUE',1,2)
Insert Into [sal].[BusinessAgents] (BAgentID,Name,Active,BAgentTypeID) Values (5,'EDUARDO TOPINO',1,2)
Insert Into [sal].[BusinessAgents] (BAgentID,Name,Active,BAgentTypeID) Values (6,'MAXIMILIANO BOSCH',1,3)
Insert Into [sal].[BusinessAgents] (BAgentID,Name,Active,BAgentTypeID) Values (7,'MATIAS GHIONE',1,6)
Insert Into [sal].[BusinessAgents] (BAgentID,Name,Active,BAgentTypeID) Values (8,'GUSTAVO BOSCH',1,6)
Insert Into [sal].[BusinessAgents] (BAgentID,Name,Active,BAgentTypeID) Values (9,'GUSTAVO SANTORO',1,4)
Insert Into [sal].[BusinessAgents] (BAgentID,Name,Active,BAgentTypeID) Values (10,'AGUSTINA KRESIC',1,5)
Insert Into [sal].[BusinessAgents] (BAgentID,Name,Active,BAgentTypeID) Values (11,'MARIA PINTOS',1,5)
Insert Into [sal].[BusinessAgents] (BAgentID,Name,Active,BAgentTypeID) Values (12,'AGUSTINA MUÑOZ',1,5)
Insert Into [sal].[BusinessAgents] (BAgentID,Name,Active,BAgentTypeID) Values (13,'LOANA TORRES',1,5)
Insert Into [sal].[BusinessAgents] (BAgentID,Name,Active,BAgentTypeID) Values (14,'BRENDA SCARPA',1,5)
Insert Into [sal].[BusinessAgents] (BAgentID,Name,Active,BAgentTypeID) Values (15,'JAQUELINA BRACONI',1,5)
Insert Into [sal].[BusinessAgents] (BAgentID,Name,Active,BAgentTypeID) Values (16,'SOLANGE AQUINO',1,5)
Insert Into [sal].[BusinessAgents] (BAgentID,Name,Active,BAgentTypeID) Values (17,'MELISA DANGUISE',1,5)
Set Identity_Insert sal.BusinessAgents Off
GO

