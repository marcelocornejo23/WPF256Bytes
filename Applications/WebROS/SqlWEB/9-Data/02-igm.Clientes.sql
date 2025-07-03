--Delete [igm].[Clientes]
Insert Into [igm].[Clientes]
	(CodigoCliente,CodigoFacturacion,CustomerID,Descripcion,Localidad,Prv,Direccion,Note)
	Select a.IdCliente,CodigoFacturacion=0,b.CustomerID,
		Descripcion=b.name,Localidad=b.cityid,Prv=b.stateid,
		Direccion=b.Address,Note=case when a.ERPDiferencias=0 then '' else a.note end
		From [igm].[Farmacias] a
		Left Outer Join [ERPRosfar].[Sales].[vCustomers] b On a.CustomerID=b.CustomerID
		Where a.CustomerID>0 and a.ERPVinculado=1
GO

update igm.clientes set Localidad=z.localidad
from igm.clientes y,
(select a.codigocliente,localidad=b.cityname from igm.clientes a
Left Outer Join [ERPRosfar].[Sales].[vCustomers] b On a.CustomerID=b.CustomerID) z
where y.CodigoCliente=z.CodigoCliente and y.localidad in ('SF','SL')
GO

Select * From [igm].[Clientes]
GO

Insert Into [ERPRosfar].[Sales].[InvTypeCust]
	(InvTypeID,CustomerID,Active,OrderNo)
	Select b.InvTypeID,a.CustomerID,Active=1,OrderNo=1
		From [igm].[Clientes] a
		Left Outer Join [igm].[Convenios] b On a.Prv=b.Prv
		Left Outer Join [ERPRosfar].[Sales].[InvTypeCust] z  On b.InvTypeID=z.InvTypeID
			and a.CustomerID=z.CustomerID
		Where a.CustomerID>0 and z.InvTypeID is null
		Group By b.InvTypeID,a.CustomerID
GO
