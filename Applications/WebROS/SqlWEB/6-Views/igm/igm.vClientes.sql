ALTER View [igm].[vClientes]
As
	Select a.CodigoCliente,a.CodigoFacturacion,
		a.Active,a.Enabled,a.CustomerID,
		a.Descripcion,a.Direccion,
		a.Localidad,a.Prv,
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [igm].[Clientes] a
GO
