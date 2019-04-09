Declare @SQLSrvInstance Sysname Set @SQLSrvInstance = 'DRIVER={SQL Server};SERVER=WS02\SQL2016'
Declare @LinkedName     Sysname Set @LinkedName     = 'SQL2016'
Declare @DataBase          Sysname Set @DataBase    = 'ERPRosfar'
Declare @LocalLogin     Sysname Set @LocalLogin     = null
Declare @RemoteLogin Sysname Set @RemoteLogin       = null
Declare @RemotePassword    Sysname Set @RemotePassword = null
If NOT EXISTS (Select * From Master..Sysservers Where SrvName = @LinkedName)
Begin
       Execute SP_ADDLINKEDSERVER
       @server = @LinkedName,
       @srvproduct = '',
       @provider = 'MSDASQL',
       @provstr = @SQLSrvInstance,
       @catalog = @DataBase

       Execute sp_addlinkedsrvlogin 
       @rmtsrvname = @LinkedName,
       @useself = 'false', 
       @locallogin = @LocalLogin,
       @rmtuser= @RemoteLogin,
       @rmtpassword=@RemotePassword
End
GO


Select EntityID=CustomerID,EntityName=Name,Cuit From [SQL2016].[ERPRosfar].[Sales].[Customers] Where Active=1
GO


Declare @SQLSrvInstance Sysname Set @SQLSrvInstance = 'DRIVER={SQL Server};SERVER=172.18.0.178'
Declare @LinkedName     Sysname Set @LinkedName     = 'ROSFARWS'
Declare @DataBase          Sysname Set @DataBase             = 'WEBRosfar'
Declare @LocalLogin     Sysname Set @LocalLogin     = null
Declare @RemoteLogin Sysname Set @RemoteLogin    = 'sa'
Declare @RemotePassword    Sysname Set @RemotePassword = 'Rosfar*2019+'
If NOT EXISTS (Select * From Master..Sysservers Where SrvName = @LinkedName)
Begin
       Execute SP_ADDLINKEDSERVER
       @server = @LinkedName,
       @srvproduct = '',
       @provider = 'MSDASQL',
       @provstr = @SQLSrvInstance,
       @catalog = @DataBase

       Execute sp_addlinkedsrvlogin 
       @rmtsrvname = @LinkedName,
       @useself = 'false', 
       @locallogin = @LocalLogin,
       @rmtuser= @RemoteLogin,
       @rmtpassword=@RemotePassword
End
GO

Select * From [ROSFARWS].[WEBRosfar].[com].[Proveedores]
GO

Create View Sales.vCustomersCuit
As
Select EntityID=a.CustomerID,EntityName=a.Name,a.Cuit,
	Facturas=isnull((select count(docid) From [ERPRosfar].[Sales].[Invoices] 
	Where CustomerID=a.CustomerID and DocDate>'20180101'),0)
	From [ERPRosfar].[Sales].[Customers] a
	Where a.Active=1
GO

Create View Purchasing.vSuppliersCuit
As
Select EntityID=a.SupplierID,EntityName=a.Name,a.Cuit,
	Facturas=isnull((select count(docid) From [ERPRosfar].[Purchasing].[Invoices] 
	Where SupplierID=a.SupplierID and DocDate>'20180101'),0)
	From [ERPRosfar].[Purchasing].[Suppliers] a
	Where a.Active=1
GO

Create Function [Sales].[ufnFacturacion]
(
	@Date char(8)
)
Returns Table
As
Return
	(
	Select a.DocID,DocLet=a.DocL,TmpNum=a.DocNo,a.DocDate,
		Doc=case when a.Doc in ('FC','FS') then 'FC'
				when a.Doc in ('CD','CV','CA') then 'NC'
				when a.Doc in ('DV','DH','DA') then 'ND' end,
		ConceptoID=case when a.Doc in ('FS','DH') then 2 else 1 end,
		Concepto=case when a.Doc in ('FS','DH') 
			then 'SERVICIOS' else 'PRODUCTOS' end,
		ClienteID=a.CustomerID,Cliente=isnull(b.Name,''),Cuit=isnull(b.Cuit,''),
		AmountTotal=a.Amount,AmountTributos=a.AmountPIb,
		AmountNeto=a.Amount-a.AmountPib,
		TaxID=case when c.AmountPer is not null then 7 else 0 end,
		TaxName=case when c.AmountPer is not null 
			then 'PERCEPCION IB '+isnull(d.Name,'') else '' end,
		AmountBase=isnull(c.AmountBase,0),Tasa=isnull(c.Tasa,0),
		AmountTax=isnull(c.AmountPer,0)
		From [Sales].[Invoices] a
		Left Outer Join [Sales].[Customers] b On a.CustomerID=b.CustomerID
		Left Outer Join [Accounting].[PerIBBookPasivo] c On a.DocID=c.DocID
		Left Outer Join [dbo].[States] d On c.ProvinceID=d.StateID
		Where a.DocDate>=@Date and a.DocDate<dateadd(dd,1,@Date)
			and a.State<>'A'
	)
GO

Select * From  [Sales].[ufnFacturacion]('20190311')

-- no tiene grabadas las percepciones en peribookpasivo
Select * From Sales.Invoices Where SUCNO=5 and docno=540579
select * from Accounting.PerIBBookPasivo where docid=2191329
select * from Accounting.EntryDetails where EntryID=2008654
