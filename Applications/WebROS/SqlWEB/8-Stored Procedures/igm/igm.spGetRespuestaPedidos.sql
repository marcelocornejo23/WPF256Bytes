ALTER Procedure [igm].[uspGetRespuestaPedidos]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max)
)
As
Begin
	Declare @iDoc int,@XmlDoc varchar(max)	
	Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
	Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
	Select b.NumeroPedido,b.CodigoEstado,b.IdEstadoCliente,
		b.IdMotivoRechazo,b.DescripcionMotivoRechazo,b.NumeroReferencia,
		b.NumeroComprobanteRemito,b.FechaEntrega,b.YaSolicitado,
		c.NumeroRenglon,c.NumeroReferenciaRenglon,
		c.Troquel,c.CodigoBarras,c.CodigoAlfabeta,
		c.PrecioFacturado,c.CantidadFacturada,c.CantidadEnFalta,
		c.CantidadEnConflicto,c.MotivoConflicto,
		Producto=isnull(d.Descripcion,'')
		From OpenXml (@iDoc,@XmlPath,2)
		With (NumeroPedido int) a
		Left Outer Join [igm].[vPedidos] b On a.NumeroPedido=b.NumeroPedido
			and b.YaSolicitado=0			
		Left Outer Join [igm].[PedidosRenglones] c On b.IdPedido=c.IdPedido
		Left Outer Join [igm].[Productos] d On c.CodigoAlfaBeta=d.CodigoAlfaBeta
	Exec sp_xml_removedocument @iDoc
End
GO
