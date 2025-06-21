--Create View [igm].[vOrders]
--As
--	Select a.DocID,a.UpdUser,a.UpdDate,a.ResUser,a.ResDate,
--		FechaEntrega=c.DocDate,
--		NumeroComprobanteRemito=case when c.DocNo is null then '' else 
--			'R'+Right('00000'+Convert(varchar(5),c.SucNo),5)+
--			Right('00000000'+Convert(varchar(8),c.DocNo),8) end,
--		FechaFactura=e.DocDate,
--		NumeroComprobanteFactura=case when e.DocNo is null then '' else 
--			e.DocL+Right('00000'+Convert(varchar(5),e.SucNo),5)+
--			Right('00000000'+Convert(varchar(8),e.DocNo),8) end
--		From [ERPRosfar].[Sales].[Orders] a
--		Left Outer Join [ERPRosfar].[Sales].[RemitDetails] b On a.DocID=b.OrdID
--		Left Outer Join [ERPRosfar].[Sales].[Remits] c On b.DocID=c.DocID
--			and c.State<>'A'
--		Left Outer Join [ERPRosfar].[Sales].[InvoiceDetails] d On a.DocID=d.OrdID
--		Left Outer Join [ERPRosfar].[Sales].[Invoices] e On d.DocID=e.DocID
--			and c.State<>'A'
--		Group By a.DocID,a.UpdUser,a.UpdDate,a.ResUser,a.ResDate,
--			c.DocDate,c.SucNo,c.DocNo,e.DocDate,e.DocL,e.SucNo,e.DocNo
--GO

Create View [igm].[vPedidos]
As
Select a.IdPedido,a.NumeroPedido,a.CodigoCliente,a.CodigoFacturacion,
	a.CodigoConvenio,a.CriterioReposicion,a.TipoPedido,a.TipoEnvio,
	a.IdEstadoPedido,
	CodigoEstado=case when a.IdEstadoPedido=2 then 1 
		when a.IdEstadoPedido=3 then 2 
		when a.IdEstadoPedido=5 then 2 else 0 end,
	EstadoPedido=case when a.IdEstadoPedido=4 then 1 
		when a.IdEstadoPedido=5 then 2 else 0 end,
	a.IdMotivoRechazo,a.DescripcionMotivoRechazo,
	a.IdEstadoCliente,NumeroReferencia=isnull(a.NumeroReferencia,0),
	a.ResUser,a.ResDate,a.YaSolicitado,
	a.UpdUser,a.UpdDate,a.CreUser,a.CreDate,a.DocID,a.StdID,
	CustomerID=isnull(b.CustomerID,0),CustomerName=isnull(b.Descripcion,''),
	Localidad=isnull(b.Localidad,''),Prv=isnull(b.Prv,''),
	a.FechaEntrega,a.NumeroComprobanteRemito,
	a.FechaFactura,a.NumeroComprobanteFactura
From [igm].[Pedidos] a
Left Outer Join [igm].[vClientes] b On a.CodigoCliente=b.CodigoCliente
GO

Create View [igm].[vPedidosRenglones]
As
Select a.IdPedido,a.NumeroPedido,a.NumeroRenglon,
	a.CodigoAlfabeta,a.CodigoBarras,a.Troquel,
	Producto=isnull(b.Descripcion,''),
	Laboratorio=isnull(b.Laboratorio,''),
	a.PrecioPublico,a.PrecioReferencia,
	a.CantidadPedida,a.OfertaCantidadFacturar,
	a.AutorizacionNumero,a.AutorizacionNumeroRenglon,
	a.OfertaNumero,a.OfertaNumeroCombo,
	a.OfertaCodigo,a.OfertaCodigoLaboratorio,
	a.NumeroReferenciaRenglon,
	a.CantidadFacturada,a.PrecioFacturado,
	a.CantidadEnConflicto,a.CantidadEnFalta,
	a.FechaEntrega,a.CantidadEntregada,
	a.MotivoConflicto,a.NumeroReferencia,
	a.ImporteNetoRenglon,a.ImporteTotalRenglon
From [igm].[PedidosRenglones] a
Left Outer Join [igm].[Productos] b On a.CodigoAlfabeta=b.CodigoAlfaBeta
GO
