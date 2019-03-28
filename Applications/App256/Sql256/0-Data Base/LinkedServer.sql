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
