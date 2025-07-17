Create View [erp].[vProductosNoComercializados]
As
	Select a.CodigoAlfaBeta
	From [igm].[Productos] a
	Left Outer Join [ERPRosfar].[MedInsurances].[AdmProdLocked] b 
		On a.CodigoAlfabeta=b.ProductID and b.AdmID=2 
		and (b.InvType=0 or b.InvType in (
		Select InvTypeID From [igm].[Convenios] Group By InvTypeID))
	Where b.ProductID is not null
GO

ALTER Procedure [erp].[uspUpdProductosDisponibilidad]
As
--Exec [erp].[uspUpdProductosDisponibilidad]
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Begin Transaction
			Update [igm].[Productos] 
				Set NoComercializado=0
				Where NoComercializado=1 and CodigoAlfaBeta Not In 
					(Select CodigoAlfaBeta From [erp].[vProductosNoComercializados])
			Update [igm].[Productos] 
				Set NoComercializado=1
				Where NoComercializado=0 and CodigoAlfaBeta In 
					(Select CodigoAlfaBeta From [erp].[vProductosNoComercializados])
			Update [igm].[Productos] 
				Set StoDate=getdate(),Stock=z.CantidadDisponible,
					IdDisponibilidad=case when z.CantidadDisponible=0 then 2
						when z.CantidadDisponible<5 then 3 else 1 end
				From [igm].[Productos] y,
				(Select CodigoAlfaBeta=a.CodigoAlfabeta,
					CantidadDisponible=case when a.NoComercializado=1 then 0
						else isnull(b.QtyDisp,0) end
					From [igm].[Productos] a
					Left Outer Join [ERPRosfar].[Products].[ProductStock] b On b.StockID=1
						and a.ProductID=b.ProductID) z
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
