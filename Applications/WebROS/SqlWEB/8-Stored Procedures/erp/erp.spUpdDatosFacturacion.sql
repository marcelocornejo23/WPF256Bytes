ALTER View [igm].[vOrdersAnn]
As
	Select a.IdPedido,b.AnnUser,b.AnnDate
		From [igm].[Pedidos] a
		Left Outer Join  [ERPRosfar].[Sales].[Orders] b On a.DocID=b.DocID
		Where a.IdEstadoPedido=1 and b.state='A'
GO

ALTER Procedure [erp].[uspUpdDatosFacturacion]
As
--EXEC [erp].[uspUpdDatosFacturacion]
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Begin Transaction
			Declare @IdEstadoPedidoOk int=1,@IdEstadoPedidoAnulado int=5
			Update [igm].[PedidosRenglones]
				Set CantidadEnFalta=CantidadPedida,
					CantidadFacturada=0,CantidadEntregada=0
				From [igm].[PedidosRenglones] y,
				(Select a.idPedido
					From [igm].[vOrdersAnn] a
					Left Outer Join [igm].[Pedidos] y On a.IdPedido=y.IdPedido
					Where y.IdEstadoPedido=@IdEstadoPedidoOk
						and y.StdID='W') z
				Where y.IdPedido=z.IdPedido
			Update [igm].[Pedidos]
				Set ResUser='',ResDate=NULL,StdID='A',
					IdEstadoPedido=@IdEstadoPedidoAnulado,IdMotivoRechazo=996,
					DescripcionMotivoRechazo='FALTANTES DE STOCK',
					UpdUser=z.AnnUser,UpdDate=z.AnnDate
				From [igm].[Pedidos] y,
				(Select a.idPedido,a.AnnUser,a.AnnDate
					From [igm].[vOrdersAnn] a
					Left Outer Join [igm].[Pedidos] y On a.IdPedido=y.IdPedido
					Where y.IdEstadoPedido=@IdEstadoPedidoOk
						and y.StdID='W') z
				Where y.IdPedido=z.IdPedido

			Declare @IdEstadoPedidoFacturado int=4,@StdID char(1)='X'
			Update [igm].[PedidosRenglones]
				Set PrecioPublico=z.PrecioPublico,PrecioReferencia=z.PrecioReferencia,
					PrecioFacturado=z.PrecioFacturado,
					CantidadEntregada=z.CantidadFacturada,
					CantidadFacturada=z.CantidadFacturada,
					ImporteNetoRenglon=round(z.PrecioFacturado*z.CantidadFacturada,2),
					ImporteTotalRenglon=round(z.PrecioPublico*z.CantidadFacturada,2)
				From [igm].[PedidosRenglones] y,
				(Select IdPedido=a.IdPedido,
					PrecioPublico=d.PrecioPublico,PrecioReferencia=d.PrecioReferencia,
					PrecioFacturado=d.PrecioFacturado,
					CantidadFacturada=d.CantidadFacturada
					From [igm].[Pedidos] a
					Left Outer Join [igm].[PedidosRenglones] b On a.IdPedido=b.IdPedido
					Left Outer Join [igm].[Productos] c On b.CodigoAlfabeta=c.CodigoAlfabeta
					Left Outer Join [erp].[vFacturas] d On a.DocID=d.DocID
						and c.ProductID=d.ProductID
					Where a.DocID>0 and isnull(a.NumeroComprobanteFactura,'')=''
						and d.DocID is not null) z
				Where y.IdPedido=z.IdPedido
			Update [igm].[Pedidos]
				Set FechaFactura=z.FechaFactura,
					NumeroComprobanteFactura=z.NumeroComprobanteFactura,
					IdEstadoPedido=@IdEstadoPedidoFacturado,StdID=@StdID
				From [igm].[Pedidos] y,
				(Select IdPedido=a.IdPedido,
					NumeroComprobanteFactura=b.NumeroComprobanteFactura,
					FechaFactura=b.FechaFactura
					From [igm].[Pedidos] a
					Left Outer Join [erp].[vFacturas] b On a.DocID=b.DocID
					Where a.DocID>0 and isnull(a.NumeroComprobanteFactura,'')=''
						and b.DocID is not null
					Group By a.IdPedido,
						b.NumeroComprobanteFactura,b.FechaFactura) z
				Where y.IdPedido=z.IdPedido
				Insert Into [dbo].[Jobs] (JobName) 
					Values('[WebRosfar].[erp].[uspUpdDatosFacturacion]')
		Commit Transaction
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@ErrorMessage Nvarchar(100),
			@ErrorSeverity Int,@ErrorState Int
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Insert Into [dbo].[Jobs] (JobName,ErrorLogID) 
			Values('[WebRosfar].[erp].[uspUpdDatosFacturacion]',@ErrorID)
		Select @ErrorMessage='Error Nº: '+Right('00000000'+Convert(varchar(8),@ErrorID),8)+
			' No se pudo grabar este proceso',
			@ErrorSeverity=Error_Severity(),@ErrorState=Error_State();
		Raiserror (@ErrorMessage,@ErrorSeverity,@ErrorState)
	End Catch
End
GO
