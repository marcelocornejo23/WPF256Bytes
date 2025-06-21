ALTER Procedure [erp].[uspUpdProductosDisponibilidad]
As
--Exec [erp].[uspUpdProductosDisponibilidad]
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Begin Transaction
			Update [igm].[Productos] 
				Set StoDate=getdate(),Stock=z.CantidadDisponible,
					IdDisponibilidad=case when z.CantidadDisponible=0 then 2
						when z.CantidadDisponible<5 then 3 else 1 end
				From [igm].[Productos] y,
				(Select CodigoAlfaBeta=a.CodigoAlfabeta,
					CantidadDisponible=case when c.ProductID is not null then 0
						else isnull(b.QtyDisp,0) end
					From [igm].[Productos] a
					Left Outer Join [ERPRosfar].[Products].[ProductStock] b On b.StockID=1
						and a.ProductID=b.ProductID
					Left Outer Join [ERPRosfar].[MedInsurances].[AdmProdLocked] c On 
						c.InvType in (Select InvTypeID From [igm].[Convenios] Group By InvTypeID)
						and a.ProductID=c.ProductID) z
				Where y.CodigoAlfaBeta=z.CodigoAlfabeta
			Insert Into [dbo].[Jobs] (JobName) 
				Values('[WebRosfar].[erp].[uspUpdProductosDisponibilidad]')
		Commit Transaction
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@ErrorMessage Nvarchar(100),
			@ErrorSeverity Int,@ErrorState Int
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Insert Into [dbo].[Jobs] (JobName,ErrorLogID) 
			Values('[WebRosfar].[erp].[uspUpdProductosDisponibilidad]',@ErrorID)
		Select @ErrorMessage='Error Nº: '+Right('00000000'+Convert(varchar(8),@ErrorID),8)+
			' No se pudo grabar este proceso',
			@ErrorSeverity=Error_Severity(),@ErrorState=Error_State();
		Raiserror (@ErrorMessage,@ErrorSeverity,@ErrorState)
	End Catch
End
GO
