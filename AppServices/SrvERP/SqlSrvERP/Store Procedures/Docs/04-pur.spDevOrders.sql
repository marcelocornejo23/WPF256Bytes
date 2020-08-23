IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdFromErpPurDevOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdFromErpPurDevOrders]
GO

Create Procedure [log].[uspUpdFromErpPurDevOrders]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set Identity_Insert [256DRO].[pur].[DevOrders] On
			Insert Into [256DRO].[pur].[DevOrders]
				(DocID,StockID,SupplierID,DocDate,DOrdTypeID,DocCauseID,
					IngDoc,IngID,Priority,Note,CreUser,CreDate)
				Select DocID=a.DocNo,a.StockID,a.SupplierID,a.DocDate,
					a.DOrdTypeID,DocCauseID=a.CauseID,IngDoc=a.Doc,a.IngID,
					Priority=3,a.Note,CreUser=a.UpdUser,CreDate=a.UpdDate
					From [ERPBosch].[Purchasing].[DevOrders] a
					Left Outer Join [256DRO].[pur].[DevOrders] z On a.DocNo=z.DocID
					Where z.DocID is null 
			Set Identity_Insert [256DRO].[pur].[DevOrders] Off
			Insert Into [256DRO].[pur].[DevOrdersDetail]
				(DocID,PackID,ProductID,BatchID,StockID,WarehID,
					SerialID,QtyDev)
				Select DocID=b.DocNo,PackID=0,a.ProductID,a.BatchID,b.StockID,
					--3 serializacion, 9 dev ventas, 4 snt ingresos, 6 revision, 7 distribucion
					WarehID=case when a.SDepID=1 then 3 when a.SDepID=6 then 9 
						when a.SDepID=15 then 4 when a.SDepID=11 then 6 else 7 end,
					SerialID=a.ItemID,a.QtyDev
					From [ERPBosch].[Purchasing].[DevOrderDetails] a
					Left Outer Join [ERPBosch].[Purchasing].[DevOrders] b On a.DocID=b.DocID
					Left Outer Join [256DRO].[pur].[DevOrdersDetail] z On b.DocNo=z.DocID
						and a.ProductID=z.ProductID and a.BatchID=z.BatchID
						and a.ItemID=z.SerialID
					Where z.DocID is null
			Update [256DRO].[pur].[DevOrders]
				Set StdID=z.StdID,StdNote=z.StdNote,UpdDate=z.UpdDate,UpdUser=z.UpdUser
				From [256DRO].[pur].[DevOrders] y,
				(Select b.DocID,StdID=a.State,
					StdNote=case when a.State='A' then a.AnnNote else '' end,
					UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
					UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end
					From [ERPBosch].[Purchasing].[DevOrders] a
					Left Outer Join [256DRO].[pur].[DevOrders] b On a.DocNo=b.DocID
					Where b.StdID<>a.State and a.State='A') z
				Where y.DocID=z.DocID
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO
