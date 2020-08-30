IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspUpdFromErpInventories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdFromErpInventories]
GO
Create Procedure [sto].[uspUpdFromErpInventories]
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
			Declare @WarehIDC tinyint=1 -- CONTROL DE INGRESOS
			Set Identity_Insert [256DRO].[sto].[Inventories] On
			Insert Into [256DRO].[sto].[Inventories]
				(DocID,DocDate,StockID,StdID,LaboratoryID,
					StdCauseID,StdNote,UpdUser,UpdDate,CreUser,CreDate)
				Select DocID=a.DocNo,a.DocDate,a.StockID,StdID=a.State,c.LaboratoryID,
					a.AnnCauseID,a.AnnNote,
					UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end,
					UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
					CreUser=a.UpdUser,
					CreDate=case when a.DocDate<a.UpdDate then a.DocDate else a.UpdDate end
					From [ERPBosch].[Products].[StockInv] a
					Left Outer Join [ERPBosch].[Products].[StockInvDetails] b On a.DocID=b.DocID
					Left Outer Join [ERPBosch].[Products].[Products] c On b.ProductID=c.ProductID
					Left Outer Join [256DRO].[sto].[Inventories] z On a.DocNo=z.DocID
					Where z.DocID is null
					Group By a.DocNo,a.DocDate,a.StockID,a.State,a.AnnUser,a.UpdUser,
						a.AnnDate,a.UpdDate,a.AnnCauseID,a.AnnNote,c.LaboratoryID
			Set Identity_Insert [256DRO].[sto].[Inventories] Off

			Set Identity_Insert [256DRO].[pro].[Products] On
			Insert Into [256DRO].[pro].[Products]
				(ProductID,Name,Detail,Active,BarCode,Gtin,Troquel,
					Certificate,LaboratoryID,DrugID,
					DosageID,AMethID,TClassID,MUnitID,CTypeID,
					STypeID,UTypeID,ZTypeID,Power,CTempID,SNTInf,
					Units,UnitFrac,UnitPack,UnitItem,PPrice,PPriceDate,
					LastCost,LastCostDate,AverageCost,CreUser,CreDate)
				Select a.ProductID,b.Name,b.Detail,b.Active,b.BarCode,b.Gtin,
					Troquel=case when b.Troquel=0 then '' else convert(char(7),b.Troquel) end,
					Certificate=case when b.Certificate=0 then '' else convert(char(7),b.Certificate) end,
					b.LaboratoryID,b.DrugID,DosageID=b.PShapeID,AMethID=b.AWayID,
					TClassID=b.PActID,MUnitID=b.PUnitID,
					CTypeID=case when b.CTypeID='A' then 9 when b.CTypeID=0 then 1
						when b.CTypeID>5 then b.CTypeID-1 else b.CTypeID end,
					b.STypeID,b.UTypeID,b.ZTypeID,b.Power,CTempID=case when b.Cold=1 then 2 else 1 end,
					SNTInf=0,b.Units,b.UnitFrac,b.UnitPack,b.UnimFrac,
					PPrice=isnull(b.UnitPrice,0),PPriceDate=b.DateValidity,
					LastCost=b.LCost,LastCostDate=b.DateLCost,AverageCost=b.ACost,
					CreUser=b.UpdUser,CreDate=b.UpdDate
					From [ERPBosch].[Purchasing].[ReceivingDetails] a
					Left Outer Join [ERPBosch].[Products].[Products] b On a.ProductID=b.ProductID
					Left Outer Join [256SRV].[erp].[Products] y On a.ProductID=y.ERPProductID
					Left Outer Join [256DRO].[pro].[Products] z On a.ProductID=z.ProductID
					Where z.ProductID is null and y.ERPProductID is null 
					Group By a.ProductID,b.Name,b.Detail,b.Active,b.Troquel,
					b.BarCode,b.Gtin,b.Certificate,b.LaboratoryID,b.DrugID,b.PShapeID,b.AWayID,
					b.PActID,b.PUnitID,b.CTypeID,b.STypeID,b.UTypeID,b.ZTypeID,b.Power,b.Cold,
					b.Units,b.UnitFrac,b.UnitPack,b.UnimFrac,b.UnitPrice,b.DateValidity,
					b.LCost,b.DateLCost,b.ACost,b.UpdUser,b.UpdDate
			Set Identity_Insert [256DRO].[pro].[Products] Off

			Set Identity_Insert [256DRO].[pro].[Batchs] On
			Insert Into [256DRO].[pro].[Batchs]
				(BatchID,Batch,Active,ProductID,Gtin,BarCode,Troquel,
					VtoDate,CreUser,CreDate)
				Select a.BatchID,b.Batch,b.Active,b.ProductID,b.GTIN,b.BarCode,
					b.Troquel,b.VtoDate,b.CreUser,b.CreDate
				From [ERPBosch].[Products].[StockInvDetails] a
				Left Outer Join [256SRV].[pro].[vproBatchs] b On a.BatchID=b.BatchID
				Left Outer Join [256DRO].[pro].[Batchs] z On a.BatchID=z.BatchID
				Where z.BatchID is null
				Group By a.BatchID,b.Batch,b.Active,b.ProductID,b.GTIN,b.BarCode,
					b.Troquel,b.VtoDate,b.CreUser,b.CreDate
			Set Identity_Insert [256DRO].[pro].[Batchs] Off

			Insert Into [256DRO].[sto].[InventoriesDetail]
				(DocID,ProductID,BatchID,WarehID,QtyInv,QtySer,SNTInf,Serialized)
				Select DocID=b.DocNo,a.ProductID,a.BatchID,@WarehIDC,a.Quantity,0,1,1
					From [ERPBosch].[Products].[StockInvDetails] a
					Left Outer Join [ERPBosch].[Products].[StockInv] b On a.DocID=b.DocID
					Left Outer Join [256DRO].[pro].[Products] c On a.ProductID=c.ProductID
					Left Outer Join [256DRO].[sto].[InventoriesDetail] z On b.DocNo=z.DocID
						and a.ProductID=z.ProductID and a.BatchID=z.BatchID
					Where z.DocID is null
			Update [256DRO].[sto].[InventoriesDetail]
				Set ConUser=z.ConUser,ConDate=z.ConDate,Controlled=1
				From [256DRO].[sto].[InventoriesDetail] y,
				(Select a.DocID,a.ProductID,a.BatchID,
					ConUser=b.CreUser,ConDate=dateadd(s,1,b.CreDate)
					From [256DRO].[sto].[InventoriesDetail] a
					Left Outer Join [256DRO].[sto].[Inventories] b On a.DocID=b.DocID) z
				Where y.DocID=z.DocID and y.ProductID=z.ProductID
					and y.BatchID=z.BatchID 
					and y.Controlled=0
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
