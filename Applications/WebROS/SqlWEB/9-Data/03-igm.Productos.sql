
Insert Into WEBRosfar.igm.Productos
	(CodigoAlfabeta,CodigoBarras,Troquel,Descripcion,laboratorio,ProductID,Active,Enabled)
	Select b.productid,codigobarras=convert(char(13),a.f1),
	troquel=convert(varchar(8),convert(int,a.f2)),producto=a.f3,
	laboratorio=upper(a.f4),b.productid,1,1
	From tmp.[VdmProductos20250618] a
	Left Outer Join [ERPRosfar].Products.Products b On rtrim(a.f1)=b.BarCode
	where A.F1 IN ('7796285298722','7796285298739','7796285298746')
GO

select * from WEBRosfar.igm.Productos where productid in (63348,63349,63350)
GO

Insert Into WEBRosfar.igm.Productos
	(CodigoAlfabeta,CodigoBarras,Troquel,Descripcion,laboratorio,ProductID,Active,Enabled)
	Select b.productid,codigobarras='7795336294461',
	troquel='6304551',producto='ERTAPENEM RICHET PVO.LIOF. F.A.X 1',
	laboratorio='RICHET',b.productid,1,1
	From [ERPRosfar].Products.Products b
	where b.ProductID=58645 and b.BarCode='7795336294461'
GO
