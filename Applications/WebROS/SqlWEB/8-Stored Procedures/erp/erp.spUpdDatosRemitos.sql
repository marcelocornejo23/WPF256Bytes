ALTER Procedure [erp].[uspUpdDatosRemitos]
As
--EXEC [erp].[uspUpdDatosRemitos]
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Begin Transaction
			Declare @IdEstadoPedidoFacturado int=4,@StdID char(1)='X'
			Update [igm].[PedidosRenglones]
				Set PrecioPublico=z.PrecioPublico,PrecioReferencia=z.PrecioReferencia,
					PrecioFacturado=z.PrecioFacturado,
					FechaEntrega=z.FechaEntrega,CantidadEntregada=z.CantidadEntregada
				From [igm].[PedidosRenglones] y,
				(Select IdPedido=a.IdPedido,
					PrecioPublico=d.PrecioPublico,PrecioReferencia=d.PrecioReferencia,
					PrecioFacturado=d.PrecioFacturado,
					FechaEntrega=d.FechaEntrega,
					CantidadEntregada=d.CantidadEntregada
					From [igm].[Pedidos] a
					Left Outer Join [igm].[PedidosRenglones] b On a.IdPedido=b.IdPedido
					Left Outer Join [igm].[Productos] c On b.CodigoAlfabeta=c.CodigoAlfabeta
					Left Outer Join [erp].[vRemitos] d On a.DocID=d.DocID
						and c.ProductID=d.ProductID
					Where a.DocID>0 and isnull(a.NumeroComprobanteRemito,'')='') z
				Where y.IdPedido=z.IdPedido
			Update [igm].[Pedidos]
				Set FechaEntrega=z.FechaEntrega,
					NumeroComprobanteRemito=z.NumeroComprobanteRemito,
					IdEstadoPedido=@IdEstadoPedidoFacturado,StdID=@StdID
				From [igm].[Pedidos] y,
				(Select IdPedido=a.IdPedido,
					NumeroComprobanteRemito=b.NumeroComprobanteRemito,
					FechaEntrega=b.FechaEntrega
					From [igm].[Pedidos] a
					Left Outer Join [erp].[vRemitos] b On a.DocID=b.DocID
					Where a.DocID>0 and isnull(a.NumeroComprobanteRemito,'')=''
					Group By a.IdPedido,
						b.NumeroComprobanteRemito,b.FechaEntrega) z
				Where y.IdPedido=z.IdPedido
			Insert Into [dbo].[Jobs] (JobName) 
				Values('[WebRosfar].[erp].[uspUpdDatosRemitos]')
		Commit Transaction
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@ErrorMessage Nvarchar(100),
			@ErrorSeverity Int,@ErrorState Int
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Insert Into [dbo].[Jobs] (JobName,ErrorLogID) 
			Values('[WebRosfar].[erp].[uspUpdDatosRemitos]',@ErrorID)
		Select @ErrorMessage='Error Nº: '+Right('00000000'+Convert(varchar(8),@ErrorID),8)+
			' No se pudo grabar este proceso',
			@ErrorSeverity=Error_Severity(),@ErrorState=Error_State();
		Raiserror (@ErrorMessage,@ErrorSeverity,@ErrorState)
	End Catch
End
GO
