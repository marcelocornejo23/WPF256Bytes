ALTER Procedure [igm].[uspGetConsultaDisponibilidad]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathDetail varchar(100)
)
As
Begin
	Declare @iDoc int,@XmlDoc varchar(max)	
	Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
	Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
	Declare @CodigoCliente int,@CodigoFacturacion int
	Select @CodigoCliente=a.CodigoCliente,
		@CodigoFacturacion=isnull(b.CodigoFacturacion,0)
		From OpenXml (@iDoc,@XmlPath,2)
		With (CodigoCliente int) a
		Left Outer Join [igm].[Clientes] b On a.CodigoCliente=b.CodigoCliente
	Select CodigoCliente=@CodigoCliente,CodigoFacturacion=@CodigoFacturacion,
		Producto=isnull(b.Descripcion,''),
		a.Troquel,a.CodigoBarras,a.CodigoAlfabeta,
		CantidadDisponible=isnull(b.CantidadDisponible,0),
		PrecioAFacturar=isnull(b.PrecioAFacturar,0),
		IdDisponibilidad=case when a.Cantidad<=isnull(b.CantidadDisponible,0)
			then 1 else 2 end
		From OpenXml (@iDoc,@XmlPathDetail,2)
		With (CodigoAlfaBeta int,Troquel varchar(8),CodigoBarras char(13),
				Cantidad int) a
		Left Outer Join [igm].[Productos] b On a.CodigoAlfaBeta=b.CodigoAlfaBeta
	Exec sp_xml_removedocument @iDoc
End
GO
