Create Procedure [erp].[uspUpdControlStock]
As
--Exec [erp].[uspUpdControlStock]
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Begin Transaction
			Update ErpRosfar.Products.ProductBatchs
				Set Units=z.Qty
				From ErpRosfar.Products.ProductBatchs y,
				(Select a.StockID,a.ProductID,a.BatchID,a.Units,Qty=ISNULL(SUM(b.Quantity),0)
					From ErpRosfar.Products.ProductBatchs a
					Left Outer Join ErpRosfar.Products.StockBatchs b On a.StockID=b.StockID
						and a.ProductID=b.ProductID and a.BatchID=b.BatchID
					Group by a.StockID,a.ProductID,a.BatchID,a.Units
					Having a.Units<>ISNULL(SUM(b.Quantity),0)) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
					and y.BatchID=z.BatchID										
			-- QtySOrd --
			Update ErpRosfar.Products.ProductStock
				Set QtySOrd=b.QtySPed
				From ErpRosfar.Products.ProductStock a,
				(Select a.StockID,a.ProductID,a.QtySOrd,
				QtySPed=case when sum(b.QtySOrd) is null then 0 else SUM(b.qtysord) end
				From ErpRosfar.Products.ProductStock a
				Left Outer Join ErpRosfar.Sales.vOrderDetPend b On a.StockID=b.StockID and a.ProductID=b.ProductID
				Group By a.StockID,a.ProductID,a.QtySOrd
				Having a.QtySOrd<>case when sum(b.QtySOrd) is null then 0 else SUM(b.qtysord) end) b
				Where a.StockID=b.StockID and a.ProductID=b.ProductID
			-- QtySRes --
			Update ErpRosfar.Products.ProductStock
				Set QtySRes=b.QtySPed
				From ErpRosfar.Products.ProductStock a,
				(Select a.StockID,a.ProductID,a.QtySRes,
				QtySPed=case when sum(b.QtySRes) is null then 0 else SUM(b.QtySRes) end
				From ErpRosfar.Products.ProductStock a
				Left Outer Join ErpRosfar.Sales.vOrderDetPend b On a.StockID=b.StockID and a.ProductID=b.ProductID
				Group By a.StockID,a.ProductID,a.QtySRes
				Having a.QtySRes<>case when sum(b.QtySRes) is null then 0 else SUM(b.QtySRes) end) b
				Where a.StockID=b.StockID and a.ProductID=b.ProductID
			Insert Into [dbo].[Jobs] (JobName) 
				Values('[WebRosfar].[erp].[uspUpdControlStock]')
		Commit Transaction
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@ErrorMessage Nvarchar(100),
			@ErrorSeverity Int,@ErrorState Int
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Insert Into [dbo].[Jobs] (JobName,ErrorLogID) 
			Values('[WebRosfar].[erp].[uspUpdControlStock]',@ErrorID)
		Select @ErrorMessage='Error Nº: '+Right('00000000'+Convert(varchar(8),@ErrorID),8)+
			' No se pudo grabar este proceso',
			@ErrorSeverity=Error_Severity(),@ErrorState=Error_State();
		Raiserror (@ErrorMessage,@ErrorSeverity,@ErrorState)
	End Catch
End
GO
