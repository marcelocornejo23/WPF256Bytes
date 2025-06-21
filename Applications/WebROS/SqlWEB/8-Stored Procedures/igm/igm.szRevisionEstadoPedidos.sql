--Actualizacion de Stock-------------------------------------------------------------
Declare @IdEstadoPedidoOk int=1,@IdEstadoPedidoRechazado int=2
Update [igm].[Productos] Set Reservado=0
Exec [erp].[uspUpdProductosDisponibilidad]

--Estado del Pedido-----------------------------------------------------------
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
		Left Outer Join [igm].[MotivosRechazos] z On z.IdMotivoRechazo=case
			when c.CodigoConvenio is null then 997
			when b.YaSolicitado=1 then 998
			when b.IdEstadoCliente=0 then 1
			when b.IdEstadoCliente=3 then 3
			when b.IdEstadoCliente=4 then 4 else 0 end
		Where b.DocID=0
		Group By b.IdPedido,z.IdMotivoRechazo,z.Descripcion
		) z
	Where y.IdPedido=z.IdPedido

--Control de Pedidos--------------------------------------------------------------------
Declare @IdPedido int
Declare C_PEDIDOS Cursor Static For
	Select IdPedido From [igm].[Pedidos] 
		Where DocID=0 Order By IdPedido
Open C_PEDIDOS
Fetch Next From C_Pedidos Into @IdPedido
While @@Fetch_Status<>-1
	Begin
		--control cantidadenfalta--------------------------------------------------------
		Declare @IdMotivoConflicto int=100 --producto no habilitado
		Update [igm].[PedidosRenglones]
			Set CantidadEnFalta=z.CantidadEnFalta,
				CantidadEnConflicto=z.CantidadEnConflicto,
				MotivoConflicto=z.MotivoConflicto
			From [igm].[PedidosRenglones] y,
			(Select a.IdPedido,a.CodigoAlfabeta,CantidadEnFalta=case
				when b.CodigoAlfaBeta is null then 0 
				when a.CantidadPedida>b.CantidadDisponible
				then a.CantidadPedida-b.CantidadDisponible else 0 end,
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
				Where b.IdPedido=@IdPedido 
				and b.IdEstadoPedido=1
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
GO

--------------------------------------------------------------------------------------
Select a.IdPedido,a.NumeroPedido,a.CreDate,
	a.CodigoConvenio,Convenio=b.Descripcion,
	a.CodigoEstado,Estado=c.Descripcion,
	a.IdMotivoRechazo,a.DescripcionMotivoRechazo
From igm.Pedidos a
Left Outer Join igm.Convenios b On a.CodigoConvenio=b.CodigoConvenio
Left Outer Join igm.CodigosEstados c On c.CodigoEstado=a.CodigoEstado
Order By a.CodigoEstado Desc,a.IdPedido
GO

Select idpedido,numeropedido,CodigoAlfabeta,CantidadPedida,CantidadEnFalta
From igm.PedidosRenglones Where CantidadEnFalta>0
GO
Select * From igm.Productos Where Reservado<>0
GO

Select * from igm.PedidosRenglones where MotivoConflicto>0
GO
