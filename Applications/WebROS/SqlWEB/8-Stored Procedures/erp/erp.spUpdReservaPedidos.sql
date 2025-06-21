ALTER Procedure [erp].[uspUpdReservaPedidos]
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Begin Transaction
			Declare @IdEstadoPedidoOk int=1
			Declare @ResUser varchar(20)='WebRosfar',@ResDate datetime=getdate()

			--RESERVA EN ERP-----------------------------------------------------------------
			Declare @DocID int,@ResID int
			Set @ResID=200000000+convert(int,[ERPRosfar].dbo.ufnStrZero((
				Select Top 1 ResID From [ERPRosfar].[dbo].[Parameters]),8))
			Update [ERPRosfar].[dbo].[Parameters] Set ResID=ResID+1
			Declare @RetRes bit,@RetPro bit,@DelRetID tinyint,@FacParc bit
			Set @RetRes=0

			Declare C_ORDERS Cursor Static For
				Select a.DocID From [igm].[Pedidos] a
					Where a.IdEstadoPedido=@IdEstadoPedidoOk and a.DocID>0 and a.ResUser=''
			Open C_ORDERS
			Fetch Next From C_ORDERS Into @DocID
			While @@Fetch_Status<>-1
				Begin	
					Exec [ERPRosfar].[Sales].[uspUpdOrderResG] @DocID,@ResID,@ResUser,@ResDate,
						@RetRes output,@DelRetID output 
					Fetch Next From C_ORDERS Into @DocID
				End
			Close C_ORDERS
			Deallocate C_ORDERS

			--MARCAR PEDIDO RESERVADO EN WEB-------------------------------------------------
			Update [igm].[Pedidos] Set ResUser=z.ResUser,ResDate=z.ResDate
				From [igm].[Pedidos] y,
				(Select a.IdPedido,ResUser=b.ResUser,ResDate=b.ResDate
					From [igm].[Pedidos] a
					Left Outer Join [ERPRosfar].[Sales].[Orders] b On a.DocID=b.DocID
					Where a.DocID>0 and a.ResUser=''
						and isnull(b.ResUser,'')<>'') z
				Where y.IdPedido=z.IdPedido
		Commit Transaction
	End Try
	Begin Catch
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
