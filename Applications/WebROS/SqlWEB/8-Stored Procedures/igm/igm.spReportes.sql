Create or Alter View [igm].[vFarmacias]
As
	Select a.IdCliente,a.IdPraxys,a.Nombre,a.Provincia,a.Localidad,
		a.Direccion,a.CodigoPami,a.GLN,a.CUIT,a.Active,
		a.ERPVinculado,a.ERPDiferencias,a.Note,a.CustomerID,
		b.CodigoProvincia,CodigoLocalidad=isnull(c.CodigoLocalidad,0),
		Prv=case when a.Provincia='SANTA FE' then 'SF' 
			when a.Provincia='SAN LUIS' then 'SL' else '' end
	From [WebRosfar].[igm].[Farmacias] a
	Left Outer Join [WebRosfar].[igm].[Provincias] b On a.Provincia=b.Descripcion
	Left Outer Join [WebRosfar].[igm].[Localidades] c On b.CodigoProvincia=c.CodigoProvincia
		and a.Localidad=c.Descripcion
GO


Create or Alter View [igm].[vClientes]
As
	Select a.*,
		c.CodigoProvincia,c.CodigoLocalidad,Provincia=b.Descripcion
	From [WebRosfar].[igm].[Clientes] a
	Left Outer Join [WebRosfar].[igm].[Provincias] b On 
		case when a.Prv='SF' then 'SANTA FE' 
		when a.Prv='SL' then 'SAN LUIS' else '' end=b.Descripcion
	Left Outer Join [WebRosfar].[igm].[Localidades] c On b.CodigoProvincia=c.CodigoProvincia
		and a.Localidad=c.Descripcion
GO


Create or Alter View [igm].[vProductos]
As
	Select a.CodigoAlfabeta,a.CodigoBarras,a.Troquel,a.Descripcion,a.SinFalta,
		a.Stock,a.Reservado,a.CantidadDisponible,a.IdDisponibilidad,a.PrecioAFacturar,
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate,a.Active,a.Enabled,a.ProductID,
		CodigoLaboratorio=isnull(b.CodigoLaboratorio,0),a.Laboratorio
		From [WebRosfar].[igm].[Productos] a
		Left Outer Join [WebRosfar].[igm].[Laboratorios] b On a.Laboratorio=b.Descripcion
GO

Create or Alter View [igm].[vPedidos]
As
	Select a.*,
		Convenio=isnull(b.Descripcion,''),EstadoPedido=isnull(c.Descripcion,''),
		EstadoCliente=isnull(d.Descripcion,''),
		Cliente=isnull(e.Descripcion,''),Prv=isnull(e.Prv,''),
		Localidad=isnull(e.Localidad,''),CustomerID=isnull(e.CustomerID,0)
		From (Select x.IdPedido,x.NumeroPedido,x.CodigoCliente,x.CodigoFacturacion,x.CodigoConvenio,
			x.CriterioReposicion,x.TipoPedido,x.IdEstadoPedido,x.IdMotivoRechazo,
			x.DescripcionMotivoRechazo,x.IdEstadoCliente,x.NumeroReferencia,
			x.NumeroComprobanteRemito,x.FechaEntrega,
			x.NumeroComprobanteFactura,x.FechaFactura,x.YaSolicitado,
			x.DocID,x.ResDate,x.ResUser,x.UpdDate,x.UpdUser,x.CreDate,x.CreUser,x.StdID,
			y.AutorizacionNumero,row_number() 
				over(partition by y.AutorizacionNumero 
				Order By y.IdPedido,y.NumeroRenglon) as rn
			From [WebRosfar].[igm].[Pedidos] x
			Left Outer Join [WebRosfar].[igm].[PedidosRenglones] y On x.IdPedido=y.IdPedido) a
		Left Outer Join [WebRosfar].[igm].[Convenios] b On a.CodigoConvenio=b.CodigoConvenio
		Left Outer Join [WebRosfar].[igm].[CodigosEstados] c On a.IdEstadoPedido=c.IdEstadoPedido
		Left Outer Join [WebRosfar].[igm].[EstadosClientes] d On a.IdEstadoCliente=d.IdEstadoCliente
		Left Outer Join [WebRosfar].[igm].[Clientes] e on a.CodigoCliente=e.CodigoCliente
		Where a.rn=1
GO

Create or Alter View [igm].[vPedidosRenglones]
As
	Select a.*,
		Producto=isnull(b.Descripcion,''),
		CodigoLaboratorio=isnull(b.CodigoLaboratorio,0),
		Laboratorio=isnull(b.Laboratorio,'')
		From [WebRosfar].[igm].[PedidosRenglones] a
		Left Outer Join [igm].[vProductos] b On a.CodigoAlfaBeta=b.CodigoAlfaBeta
GO



Create Or Alter Procedure [igm].[uspRepPedidosSum]
(
	@Report tinyint=0,
	@CodigoConvenio int,@CodigoCliente int,
	@IdEstadoPedido int,@IdMotivoRechazo int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
--EXEC [igm].[uspRepPedidosSum] 0,0,0,0,0,'20250601','20251231','MC'
--EXEC [igm].[uspRepPedidosSum] 1,0,0,0,0,'20250601','20251231','MC'
Begin
	Begin Try
		Select a.CreDate,a.IdPedido,a.NumeroPedido,a.AutorizacionNumero,
			a.CodigoCliente,a.Cliente,a.Prv,a.Localidad,a.CustomerID,
			a.CodigoConvenio,a.Convenio,
			a.IdEstadoPedido,a.EstadoPedido,
			a.IdMotivoRechazo,a.DescripcionMotivoRechazo,
			a.DocID,a.ResDate,a.StdID,
			a.NumeroComprobanteFactura,a.FechaFactura,a.FechaEntrega
		From [igm].[vPedidos] a
		Where a.CreDate>=@DateIni and a.CreDate<dateadd(dd,1,@DateEnd)
			and (@Report=1 or a.IdEstadoPedido=1)
			and (@CodigoConvenio=0 or @CodigoConvenio=a.CodigoConvenio)
			and (@CodigoCliente=0 or @CodigoCliente=a.CodigoCliente)
			and (@IdEstadoPedido=0 or @IdEstadoPedido=a.IdEstadoPedido)
			and (@IdMotivoRechazo=0 or @IdMotivoRechazo=a.IdMotivoRechazo)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [igm].[uspRepPedidosDet]
(
	@Report tinyint=0,
	@CodigoConvenio int,@CodigoCliente int,
	@IdEstadoPedido int,@IdMotivoRechazo int,
	@CodigoAlfaBeta int,@CodigoLaboratorio int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
--EXEC [igm].[uspRepPedidosDet] 0,0,0,0,0,0,0,'20250601','20251231','MC'
--EXEC [igm].[uspRepPedidosDet] 1,0,0,0,0,0,0,'20250601','20251231','MC'
Begin
	Begin Try
		Select a.CreDate,a.IdPedido,a.NumeroPedido,a.AutorizacionNumero,
			a.CodigoCliente,a.Cliente,a.Prv,a.Localidad,a.CustomerID,
			a.CodigoConvenio,a.Convenio,
			a.IdEstadoPedido,a.EstadoPedido,
			a.IdMotivoRechazo,a.DescripcionMotivoRechazo,
			a.DocID,a.ResDate,a.StdID,
			a.NumeroComprobanteFactura,a.FechaFactura,a.FechaEntrega,
			b.CodigoAlfabeta,b.Producto,b.CodigoLaboratorio,b.Laboratorio,
			b.CantidadPedida,b.CantidadEnConflicto,b.CantidadEnFalta,
			b.CantidadEntregada,b.CantidadFacturada
		From [igm].[vPedidos] a
		Left Outer Join [igm].[vPedidosRenglones] b On a.IdPedido=b.IdPedido
		Where a.CreDate>=@DateIni and a.CreDate<dateadd(dd,1,@DateEnd)
			and (@Report=1 or a.IdEstadoPedido=1)
			and (@CodigoConvenio=0 or @CodigoConvenio=a.CodigoConvenio)
			and (@CodigoCliente=0 or @CodigoCliente=a.CodigoCliente)
			and (@IdEstadoPedido=0 or @IdEstadoPedido=a.IdEstadoPedido)
			and (@IdMotivoRechazo=0 or @IdMotivoRechazo=a.IdMotivoRechazo)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [igm].[uspRepPedidosFal]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
--EXEC [igm].[uspRepPedidosFal] '20250601','20251231','MC'
Begin
	Begin Try
		Select b.CodigoAlfabeta,c.Descripcion,Faltas=sum(b.CantidadPedida)
		From [WebRosfar].[igm].[Pedidos] a
		Left Outer Join [WebRosfar].[igm].[PedidosRenglones] b On a.IdPedido=b.IdPedido
		Left Outer Join [WebRosfar].[igm].[Productos] c On b.CodigoAlfabeta=c.CodigoAlfabeta
		Where a.CreDate>=@DateIni and a.CreDate<dateadd(dd,1,@DateEnd) 
			and a.IdMotivoRechazo=996
		Group By b.CodigoAlfabeta,c.Descripcion
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [igm].[uspRepClienes]
(
	@CodigoLocalidad int,@CodigoProvincia int,
		@UserLog varchar(20)
)
As
--EXEC [igm].[uspRepClienes] 2,0,'MC'
Begin
	Begin Try
		Select CodigoCliente,Descripcion,Direccion,Localidad,
			Prv,Provincia,CodigoProvincia,CodigoLocalidad,
			CustomerID,Active
			From [igm].[vClientes]
			Where (@CodigoLocalidad=0 or @CodigoLocalidad=CodigoLocalidad)
				and (@CodigoProvincia=0 or @CodigoProvincia=CodigoProvincia)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [igm].[uspRepFarmacias]
(
	@CodigoLocalidad int,@CodigoProvincia int,
	@ErpVinculado bit,@UserLog varchar(20)
)
As
--EXEC [igm].[uspRepFarmacias] 0,0,1,'MC'
Begin
	Begin Try
		Select IdCliente,IdPraxys,Nombre,CodigoPami,GLN,CUIT,
			ErpVinculado,ERPDiferencias,Note,
			Direccion,Localidad,
			Prv,Provincia,CodigoProvincia,CodigoLocalidad,
			CustomerID,Active
			From [igm].[vFarmacias]
			Where (@ErpVinculado=0 or ErpVinculado=0)
				and (@CodigoLocalidad=0 or @CodigoLocalidad=CodigoLocalidad)
				and (@CodigoProvincia=0 or @CodigoProvincia=CodigoProvincia)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [igm].[uspRepProductos]
(
	@CodigoLaboratorio int,@UserLog varchar(20)
)
As
--EXEC [igm].[uspRepProductos] 1,'MC'
Begin
	Begin Try
		Select *
		From [igm].[vProductos] 
		Where (@CodigoLaboratorio=0 or @CodigoLaboratorio=CodigoLaboratorio)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
