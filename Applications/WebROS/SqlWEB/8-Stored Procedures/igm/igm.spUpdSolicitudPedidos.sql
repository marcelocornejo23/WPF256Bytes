ALTER Procedure [igm].[uspUpdSolicitudPedidos]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathDetail varchar(100)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Begin Transaction
			Declare @IdEstadoPedidoOk int=1,@IdEstadoPedidoRechazado int=2
			Declare @CreDate datetime=getdate()
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			--Clientes ---------------------------------------------------------------------
			Insert Into [igm].[Clientes]
				(CodigoCliente,CodigoFacturacion,Descripcion,Localidad,Direccion,Prv,Note)
				Select x.CodigoCliente,CodigoFacturacion=0,
					Descripcion=upper(a.Nombre),
					Localidad=upper(a.Localidad),
					Direccion=upper(a.Direccion),
					Prv=case when upper(a.Provincia)='SANTA FE' then 'SF'
						when upper(a.Provincia)='SAN LUIS' then 'SL' else '' end,
					Note='FARMACIA NO CONTROLADA EN ERP'
					From OpenXml (@iDoc,@XmlPath,2) 
					With (CodigoCliente int) x
					Left Outer Join [igm].[Farmacias]  a On x.CodigoCliente=convert(int,a.IdCliente)
					Left Outer Join [igm].[Clientes] b On x.CodigoCliente=b.CodigoCliente
					Where b.CodigoCliente is null and a.IdCliente is not null

			--Pedido -----------------------------------------------------------------------
			Insert Into [igm].[Pedidos]
				(CreDate,NumeroPedido,CodigoCliente,CodigoFacturacion,CodigoConvenio,
					CriterioReposicion,TipoPedido,TipoEnvio,IdEstadoCliente,
					FechaEntrega,YaSolicitado)
				Select @CreDate,x.NumeroPedido,x.CodigoCliente,x.CodigoFacturacion,
					x.CodigoConvenio,x.CriterioReposicion,x.TipoPedido,x.TipoEnvio,
					IdEstadoCliente=[igm].[ufnGetEstadoCliente](x.CodigoCliente,x.CodigoConvenio),
					FechaEntrega=dateadd(day,1,getdate()),
					YaSolicitado=case when y.IdPedido is null then 0 else 1 end
					From OpenXml (@iDoc,@XmlPath,2) 
					With (NumeroPedido int,CodigoCliente int,
						CodigoFacturacion int,CodigoConvenio varchar(20),
						CriterioReposicion varchar(20),
						TipoPedido char(1),TipoEnvio int) x
					Left Outer Join [igm].[Pedidos] y On x.NumeroPedido=y.NumeroPedido
						and y.YaSolicitado=0 and y.IdEstadoPedido<>@IdEstadoPedidoRechazado
			Insert Into [igm].[PedidosRenglones]
				(IdPedido,NumeroPedido,NumeroRenglon,CodigoAlfaBeta,CodigoBarras,
					Troquel,PrecioPublico,PrecioReferencia,CantidadPedida,
					AutorizacionNumero,AutorizacionNumeroRenglon)
				Select y.IdPedido,x.NumeroPedido,x.NumeroRenglon,
					x.CodigoAlfaBeta,x.CodigoBarras,x.Troquel,
					x.PrecioPublico,x.PrecioReferencia,x.CantidadPedida,
					x.AutorizacionNumero,x.AutorizacionNumeroRenglon
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (NumeroPedido int,NumeroRenglon int,
						CodigoAlfaBeta int,CodigoBarras char(13),
						Troquel varchar(8),PrecioPublico money,
						PrecioReferencia money,CantidadPedida int,
						AutorizacionNumero varchar(30),
						AutorizacionNumeroRenglon int) x
					Left Outer Join [igm].[Pedidos] y On x.NumeroPedido=y.NumeroPedido
						and y.CreDate=@CreDate

			--Motivo de Rechazo, Estado del Pedido ----------------------------------------
			Update [igm].[Pedidos]
				Set IdMotivoRechazo=z.IdMotivoRechazo,
					DescripcionMotivoRechazo=z.DescripcionMotivoRechazo,
					IdEstadoPedido=z.IdEstadoPedido
				From [igm].[Pedidos] y,
				(Select b.IdPedido,
					IdMotivoRechazo=isnull(z.IdMotivoRechazo,0),
					DescripcionMotivoRechazo=isnull(z.Descripcion,''),
					IdEstadoPedido=case when isnull(z.IdMotivoRechazo,0)>0 
						then @IdEstadoPedidoRechazado else @IdEstadoPedidoOk end
					From OpenXml (@iDoc,@XmlPath,2) With (NumeroPedido int) a
					Left Outer Join [igm].[Pedidos] b On a.NumeroPedido=b.NumeroPedido
						and b.CreDate=@CreDate
					Left Outer Join [igm].[Convenios] c On b.CodigoConvenio=c.CodigoConvenio
					Left Outer Join [igm].[MotivosRechazos] z On z.IdMotivoRechazo=case
						when c.CodigoConvenio is null then 997
						when b.YaSolicitado=1 then 998
						when b.IdEstadoCliente=0 then 1
						when b.IdEstadoCliente=3 then 3
						when b.IdEstadoCliente=4 then 4 else 0 end
					Group By b.IdPedido,z.IdMotivoRechazo,z.Descripcion
					) z
				Where y.IdPedido=z.IdPedido

			--Reserva de Stock ----------------------------------------
			Declare @IdPedido int
			Declare C_PEDIDOS Cursor Static For
				Select b.IdPedido 
					From OpenXml (@iDoc,@XmlPath,2) With (NumeroPedido int) a
					Left Outer Join [igm].[Pedidos] b On a.NumeroPedido=b.NumeroPedido
						and b.CreDate=@CreDate
					Where b.IdEstadoPedido=1 and b.DocID=0 
					Order By b.IdPedido
			Open C_PEDIDOS
			Fetch Next From C_Pedidos Into @IdPedido
			While @@Fetch_Status<>-1
				Begin
					--control cantidadenfalta--------------------------------------------------------
					Declare @IdMotivoConflicto int=100 --producto no habilitado
					Update [igm].[PedidosRenglones]
						Set CantidadEnFalta=z.CantidadEnFalta,
							CantidadEnConflicto=z.CantidadEnConflicto,
							MotivoConflicto=z.MotivoConflicto,
							CantidadFacturada=CantidadPedida-z.CantidadEnFalta-z.CantidadEnConflicto
						From [igm].[PedidosRenglones] y,
						(Select a.IdPedido,a.CodigoAlfabeta,CantidadEnFalta=case
							when b.SinFalta=1 then 0
							when b.CodigoAlfaBeta is null then 0 
							when a.CantidadPedida>case when b.CantidadDisponible<0 then 0 else b.CantidadDisponible end
							then a.CantidadPedida-case when b.CantidadDisponible<0 then 0 else b.CantidadDisponible end 
							else 0 end,
							CantidadEnConflicto=case when b.CodigoAlfaBeta is null
								then a.CantidadPedida else 0 end,
							MotivoConflicto=case when b.CodigoAlfaBeta is null
								then @IdMotivoConflicto else 0 end
							From [igm].[PedidosRenglones] a
							Left Outer Join [igm].[Productos] b On a.CodigoAlfaBeta=b.CodigoAlfabeta
							Where a.IdPedido=@IdPedido) z
						Where y.IdPedido=z.IdPedido and y.CodigoAlfabeta=z.CodigoAlfabeta
					--Estado del Pedido-----------------------------------------------------------
					Declare @FaltanteStock int=996,@ProductoNoHabilitado int=995
					Update [igm].[Pedidos]
						Set IdMotivoRechazo=z.IdMotivoRechazo,
							DescripcionMotivoRechazo=z.DescripcionMotivoRechazo,
							IdEstadoPedido=z.IdEstadoPedido
						From [igm].[Pedidos] y,
						(Select b.IdPedido,
							IdMotivoRechazo=isnull(z.IdMotivoRechazo,0),
							DescripcionMotivoRechazo=isnull(z.Descripcion,''),
							IdEstadoPedido=case when isnull(z.IdMotivoRechazo,0)>0 
								then @IdEstadoPedidoRechazado else @IdEstadoPedidoOk end
							From [igm].[Pedidos] b
							Left Outer Join [igm].[Convenios] c On b.CodigoConvenio=c.CodigoConvenio
							Left Outer Join (Select IdPedido,
								IdMotivoRechazo=case 
									when isnull(sum(CantidadPedida),0)=
										isnull(sum(CantidadEnConflicto),0) then @ProductoNoHabilitado
									when isnull(sum(CantidadPedida),0)=
										isnull(sum(CantidadEnFalta+CantidadEnConflicto),0) 
										then @FaltanteStock
									else 0 end
								From [igm].[PedidosRenglones] Where IdPedido=@IdPedido
								Group By IdPedido) d On b.IdPedido=d.IdPedido
							Left Outer Join [igm].[MotivosRechazos] z On z.IdMotivoRechazo=d.IdMotivoRechazo
							Where b.IdPedido=@IdPedido and b.IdEstadoPedido=@IdEstadoPedidoOk
							Group By b.IdPedido,z.IdMotivoRechazo,z.Descripcion
							) z
						Where y.IdPedido=z.IdPedido
					--ReservaStock-----------------------------------------------------------------
					Update [igm].[Productos] Set Reservado=y.Reservado+z.Reservado
						From [igm].[Productos] y,
						(Select b.CodigoAlfabeta,Reservado=sum(b.CantidadPedida-isnull(b.CantidadEnFalta,0))
							From [igm].[Pedidos] a
							Left Outer Join [igm].[PedidosRenglones] b On a.IdPedido=b.IdPedido
							Where a.IdPedido=@IdPedido and a.IdEstadoPedido=@IdEstadoPedidoOk and a.DocID=0
							Group By b.CodigoAlfabeta) z
						Where y.CodigoAlfabeta=z.CodigoAlfabeta

					Fetch Next From C_Pedidos Into @IdPedido
				End
			Close C_PEDIDOS
			Deallocate C_PEDIDOS


			--Respuesta--------------------------------------------------------------------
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
					and b.CreDate=@CreDate				
				Left Outer Join [igm].[PedidosRenglones] c On b.IdPedido=c.IdPedido
				Left Outer Join [igm].[Productos] d On c.CodigoAlfaBeta=d.CodigoAlfaBeta
			Exec sp_xml_removedocument @iDoc

			--Exec [igm].[uspUpdSolicitudPedidosERP]
		Commit Transaction
	End Try
	Begin Catch
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@ErrorMessage Nvarchar(100),
			@ErrorSeverity Int,@ErrorState Int
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Select @ErrorMessage='Error Nº: '+Right('00000000'+Convert(varchar(8),@ErrorID),8)+
			' No se pudo grabar este proceso',
			@ErrorSeverity=Error_Severity(),@ErrorState=Error_State();
		Raiserror (@ErrorMessage,@ErrorSeverity,@ErrorState)
	End Catch
End
GO
