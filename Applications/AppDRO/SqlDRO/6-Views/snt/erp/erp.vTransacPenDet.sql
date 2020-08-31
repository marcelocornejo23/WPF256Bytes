IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[erp].[ufnEtoDD_MM_YYYY]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [erp].[ufnEtoDD_MM_YYYY]
GO
IF EXISTS(SELECT 1 from sys.views where name='vStockItems' and type='v')
	DROP VIEW [erp].[vStockItems]
IF EXISTS(SELECT 1 from sys.views where name='vTransacPenDet' and type='v')
	DROP VIEW [erp].[vTransacPenDet]
GO
Create Or Alter Function [erp].[ufnEtoDD_MM_YYYY](@ExpDate char(4),@VtoDate varchar(6))
Returns Char(10)
AS
Begin
	Declare @Date smalldatetime 
	IF(@VtoDate)<>''
		Set @Date='20'+@VtoDate
	Else
		Set @Date=DATEADD(mm,1,'20'+@expdate+'01')-1
	Declare @cD char(2),@cM char(2),@cY char(4)
	Set @cD=rtrim(convert(char(2),datepart(day,@Date)))
	If len(@cD)=1 set @cD='0'+@cD
	Set @cM=rtrim(convert(char(2),datepart(month,@Date)))
	If len(@cM)=1 set @cM='0'+@cM
	Set @cY='20'+substring(convert(char(4),datepart(year,@Date)),3,2)
	Return (@cD+'/'+@cM+'/'+@cY)
End
GO
Create Or Alter View [erp].[vStockItems]
As
Select a.StockID,a.SDepID,a.Doc,a.DocID,
	a.ItemID,b.TraceCode,b.tracecgs1,a.UpdDate,
	b.productid,b.productname,b.detail,b.batchid,
	b.batch,b.laboratoryid,b.laboratoryname,
	b.gtin,b.anmat,a.infanmat,
	Vto=erp.ufnEtoDD_MM_YYYY(b.ExpDate,b.VtoDate)
	From [ERPBosch].[Products].[StockItems] a
	Left Outer Join [ERPBosch].[Products].[vProdItems] b On a.ItemID=b.itemid

GO
Create Or Alter View [erp].[vTransacPenDet]
As
Select a.UpdDate,Doc='IC',a.DocID,DocPto=0,DocNum=a.DocNo,Convenio=isnull(f.Name,''),
	OperadorID=a.LogAgentID,
	Operador=case when d.Name is null then '' else d.Name end,
	GLN=case when d.gln is null then '' else d.GLN end,
	Cuit=case when d.Cuit is null then '' else d.Cuit end,
	EntidadID=a.SupplierID,Entidad=e.Name,c.GTIN,
	numero_serial=case when substring(tracecode,1,3)='414' then 
		substring(tracecode,4,13)+SUBSTRING(tracecode,19,7) else SUBSTRING(TraceCode,19,20) end,
	c.ProductID,ProductName=c.productname,c.Detail,lote=c.batch,
	vencimiento=c.Vto,a.UpdDate as DocDate
	From [ERPBosch].[Purchasing].[Receivings] a
	Left Outer Join [ERPBosch].[Purchasing].[ReceivingDetails] b On a.docid=b.docid 
	Left Outer Join [erp].[vStockItems] c On c.Doc='IC' and a.DocID=c.DocID 
		and b.productid=c.productid and b.BatchID=c.batchid 
	Left Outer Join [ERPBosch].[Purchasing].[Suppliers] d On a.LogAgentID=d.SupplierID	
	Left Outer Join [ERPBosch].[Purchasing].[Suppliers] e On a.SupplierID=e.SupplierID	
	Left Outer Join [ERPBosch].[Products].[Agreements] f On a.AgreeID=f.AgreeID
	Left Outer Join [snt].[TransacInf] x On c.Doc=x.Doc
		and a.DocID=x.DocID and c.ItemID=x.SerialID 
	Where b.Printed=1
		and c.Anmat=1 and c.infanmat=0 
		and x.docid is null
Union
Select a.UpdDate,Doc='DC',a.DocID,DocPto=0,DocNum=a.DocNo,Convenio=isnull(f.Name,''),
	OperadorID=a.LogAgentID,
	Operador=case when d.Name is null then '' else d.Name end,
	GLN=case when d.gln is null then '' else d.GLN end,
	Cuit=case when d.Cuit is null then '' else d.Cuit end,
	EntidadID=a.SupplierID,Entidad=e.Name,c.GTIN,
	numero_serial=case when substring(tracecode,1,3)='414' then 
		substring(tracecode,4,13)+SUBSTRING(tracecode,19,7) else SUBSTRING(TraceCode,19,20) end,
	c.ProductID,ProductName=c.productname,c.Detail,lote=c.batch,
	vencimiento=c.Vto,a.UpdDate as DocDate
	From [ERPBosch].[Purchasing].[Devolutions] a
	Left Outer Join [ERPBosch].[Purchasing].[DevolutionDetails] b On a.docid=b.docid 
	Left Outer Join [erp].[vStockItems] c On c.Doc='DC' and a.DocID=c.DocID 
		and b.productid=c.productid and b.BatchID=c.batchid 
	Left Outer Join [ERPBosch].[Purchasing].[Suppliers] d On a.LogAgentID=d.SupplierID	
	Left Outer Join [ERPBosch].[Purchasing].[Suppliers] e On a.SupplierID=e.SupplierID	
	Left Outer Join [ERPBosch].[Products].[Agreements] f On a.AgreeID=f.AgreeID	
	Left Outer Join [snt].[TransacInf] x On c.Doc=x.Doc
		and a.DocID=x.DocID and c.ItemID=x.SerialID
	Where c.Anmat=1 and c.infanmat=0 
		and x.docid is null
Union
Select a.UpdDate,Doc='RV',a.DocID,DocPto=a.SucNo,DocNum=a.DocNo,Convenio=isnull(f.Name,''),
	OperadorID=a.LogAgentID,
	Operador=case when d.Name is null then '' else d.Name end,
	GLN=case when d.gln is null then '' else d.GLN end,
	Cuit=case when d.Cuit is null then '' else d.Cuit end,
	EntidadID=a.CustomerID,Entidad=e.Name,c.GTIN,
	numero_serial=case when substring(tracecode,1,3)='414' then 
		substring(tracecode,4,13)+SUBSTRING(tracecode,19,7) else SUBSTRING(TraceCode,19,20) end,
	c.ProductID,ProductName=c.productname,c.Detail,lote=c.batch,
	vencimiento=c.Vto,a.UpdDate as DocDate
	From [ERPBosch].[Sales].[Remits] a
	Left Outer Join [ERPBosch].[Sales].[RemitDetails] b On a.docid=b.docid 
	Left Outer Join [erp].[vStockItems] c On c.Doc='RV' 
		and a.DocID=c.DocID and b.ItemID=c.itemid
	Left Outer Join [ERPBosch].[Sales].[Customers] d On a.LogAgentID=d.CustomerID
	Left Outer Join [ERPBosch].[Sales].[Customers] e On a.LogAgentID=e.CustomerID
	Left Outer Join [ERPBosch].[Sales].[InvTypes] f On a.InvType=f.InvTypeID	
	Left Outer Join [snt].[TransacInf] x On c.Doc=x.Doc
		and a.DocID=x.DocID and c.ItemID=x.SerialID 
	Where a.State<>'A'
		and c.Anmat=1 and c.infanmat=0 
		and x.docid is null		
Union
Select a.UpdDate,Doc='FV',a.DocID,DocPto=a.SucNo,DocNum=a.DocNo,Convenio=isnull(f.Name,''),
	OperadorID=a.LogAgentID,
	Operador=case when d.Name is null then '' else d.Name end,
	GLN=case when d.gln is null then '' else d.GLN end,
	Cuit=case when d.Cuit is null then '' else d.Cuit end,
	EntidadID=a.CustomerID,Entidad=e.Name,c.GTIN,
	numero_serial=case when substring(tracecode,1,3)='414' then 
		substring(tracecode,4,13)+SUBSTRING(tracecode,19,7) else SUBSTRING(TraceCode,19,20) end,
	c.ProductID,ProductName=c.productname,c.Detail,lote=c.batch,
	vencimiento=c.Vto,a.UpdDate as DocDate
	From [ERPBosch].[Sales].[Invoices] a
	Left Outer Join [ERPBosch].[Sales].[InvoiceDetails] b On a.docid=b.docid 
	Left Outer Join [erp].[vStockItems] c On c.Doc='FV' 
		and a.DocID=c.DocID and b.ItemID=c.itemid
	Left Outer Join [ERPBosch].[Sales].[Customers] d On a.LogAgentID=d.CustomerID
	Left Outer Join [ERPBosch].[Sales].[Customers] e On a.LogAgentID=e.CustomerID
	Left Outer Join [ERPBosch].[Sales].[InvTypes] f On a.InvType=f.InvTypeID	
	Left Outer Join [snt].[TransacInf] x On c.Doc=x.Doc
		and a.DocID=x.DocID and c.ItemID=x.SerialID 
	Where a.Doc='FC' and a.State<>'A' and a.DocType<3
		and c.Anmat=1 and c.infanmat=0 
		and x.docid is null			
Union
Select a.UpdDate,Doc='DV',a.DocID,DocPto=0,DocNum=a.DocID,Convenio=isnull(f.Name,''),
	OperadorID=a.LogAgentID,
	Operador=case when d.Name is null then '' else d.Name end,
	GLN=case when d.gln is null then '' else d.GLN end,
	Cuit=case when d.Cuit is null then '' else d.Cuit end,
	EntidadID=a.CustomerID,Entidad=e.Name,c.GTIN,
	numero_serial=case when substring(tracecode,1,3)='414' then 
		substring(tracecode,4,13)+SUBSTRING(tracecode,19,7) else SUBSTRING(TraceCode,19,20) end,
	c.ProductID,ProductName=c.productname,c.Detail,lote=c.batch,
	vencimiento=c.Vto,a.UpdDate as DocDate
	From [ERPBosch].[Sales].[Devolutions] a
	Left Outer Join [ERPBosch].[Sales].[DevolutionDetails] b On a.docid=b.docid 
	Left Outer Join [erp].[vStockItems] c On c.Doc='DV' and a.DocID=c.DocID 
		and b.productid=c.productid and b.BatchID=c.batchid and b.ItemID=c.itemid
	Left Outer Join [ERPBosch].[Sales].[Customers] d On a.LogAgentID=d.CustomerID
	Left Outer Join [ERPBosch].[Sales].[Customers] e On a.LogAgentID=e.CustomerID
	Left Outer Join [ERPBosch].[Products].[Agreements] f On a.AgreeID=f.AgreeID
	Left Outer Join [snt].[TransacInf] x On c.Doc=x.Doc
		and a.DocID=x.DocID and c.ItemID=x.SerialID
	Where c.Anmat=1 and c.infanmat=0 
		and x.docid is null and a.AppUser<>''
Union
Select a.UpdDate,Doc='DE',a.DocID,DocPto=0,DocNum=a.DocNo,Convenio=d.Name,
	OperadorID=0,Operador='',GLN='',Cuit='',
	EntidadID=0,Entidad='',c.GTIN,
	numero_serial=case when substring(tracecode,1,3)='414' then 
		substring(tracecode,4,13)+SUBSTRING(tracecode,19,7) else SUBSTRING(TraceCode,19,20) end,
	c.ProductID,ProductName=c.productname,c.Detail,lote=c.batch,
	vencimiento=c.Vto,a.UpdDate as DocDate
	From [ERPBosch].[Products].[StockDest] a
	Left Outer Join [ERPBosch].[Products].[StockDestDetails] b On a.docid=b.docid 
	Left Outer Join [erp].[vStockItems] c On c.Doc='DE' and a.DocID=c.DocID 
		and b.productid=c.productid and b.BatchID=c.batchid 
	Left Outer Join [ERPBosch].[Products].[Stocks]	d On a.StockID=d.StockID
	Left Outer Join [snt].[TransacInf] x On c.Doc=x.Doc
		and a.DocID=x.DocID and c.ItemID=x.SerialID 
	Where c.Anmat=1 and c.infanmat=0 
		and x.docid is null	
Union
Select a.UpdDate,Doc='PE',a.DocID,DocPto=0,DocNum=a.DocNo,Convenio=d.Name,
	OperadorID=0,Operador='',GLN='',Cuit='',
	EntidadID=0,Entidad='',c.GTIN,
	numero_serial=case when substring(tracecode,1,3)='414' then 
		substring(tracecode,4,13)+SUBSTRING(tracecode,19,7) else SUBSTRING(TraceCode,19,20) end,
	c.ProductID,ProductName=c.productname,c.Detail,lote=c.batch,
	vencimiento=c.Vto,a.UpdDate as DocDate
	From [ERPBosch].[Products].[StockPerd] a
	Left Outer Join [ERPBosch].[Products].[StockDestDetails] b On a.docid=b.docid 
	Left Outer Join [erp].[vStockItems] c On c.Doc='PE' and a.DocID=c.DocID 
		and b.productid=c.productid and b.BatchID=c.batchid 
	Left Outer Join [ERPBosch].[Products].[Stocks]	d On a.StockID=d.StockID
	Left Outer Join [snt].[TransacInf] x On c.Doc=x.Doc
		and a.DocID=x.DocID and c.ItemID=x.SerialID 
	Where c.Anmat=1 and c.infanmat=0 
		and x.docid is null
GO
