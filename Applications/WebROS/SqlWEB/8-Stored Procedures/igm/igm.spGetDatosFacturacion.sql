ALTER Procedure [igm].[uspGetDatosFacturacion]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathDetail varchar(100)
)
As
Begin
	Declare @iDoc int,@XmlDoc varchar(max)	
	Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
	Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
	Select a.NumeroPedido,b.CodigoCliente,
		b.NumeroReferencia,b.EstadoPedido,
		b.NumeroComprobanteFactura,b.FechaFactura,
		c.NumeroRenglon,c.NumeroReferenciaRenglon,
		c.Troquel,c.CodigoBarras,c.CodigoAlfabeta,
		c.PrecioFacturado,c.CantidadFacturada,c.CantidadEnFalta,
		c.CantidadEnConflicto,c.MotivoConflicto,
		c.ImporteTotalRenglon,c.ImporteNetoRenglon
		From OpenXml (@iDoc,@XmlPathDetail,2)
		With (NumeroPedido int) a
		Left Outer Join [igm].[vPedidos] b On a.NumeroPedido=b.NumeroPedido
			and b.YaSolicitado=0 and b.IdMotivoRechazo=0			
		Left Outer Join [igm].[PedidosRenglones] c On b.IdPedido=c.IdPedido
	Exec sp_xml_removedocument @iDoc
End
GO
