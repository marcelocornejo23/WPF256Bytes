Create Or Alter Procedure [pur].[uspUpdFromErpReceivings]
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
			Declare @WarehIDS tinyint=3 -- SERIALIZACION
			Declare @WarehIDD tinyint=7 -- DISTRIBUCION

			Set Identity_Insert [256DRO].[pur].[Receivings] On
			Insert Into [256DRO].[pur].[Receivings]
				(DocID,RemLet,RemPto,RemNum,InvLet,InvPto,InvNum,StockID,InvTypeID,
					FacTypeID,FacItemID,DocDate,SupplierID,SuppPayID,LaboratoryID,
					Priority,CarrierID,EventTypeID,LogAgentID,DocCauseID,Note,StdID,
					StdCauseID,StdNote,UpdUser,UpdDate,CreUser,CreDate)
				--ingresos con productos de diferentes laboratorios
				Select a.DocNo,RemLet='R',a.RemSucNo,a.RemNo,a.InvL,a.InvSucNo,a.InvNo,
					a.StockID,InvTypeID=1,FacTypeID=1,FacItemID=1,a.DocDate,
					SupplierID=[256SRV].[erp].[ufnGetSupplierID](a.SupplierID),
					SuppInvID=[256SRV].[erp].[ufnGetSupplierID](a.SuppInvID),
					LaboratoryID=0,Priority=3,CarrierID=0,EventTypeID=2,
					LogAgentID=[256SRV].[erp].[ufnGetSupplierID](a.LogAgentID),
					DocCauseID=0,a.Note,StdID=a.State,SdtCauseID=a.AnnCauseID,SdtNote=a.AnnNote,
					UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end,
					UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
					CreUser=a.UpdUser,
					CreDate=case when w.UpdDate<a.DocDate then w.UpdDate
						when a.DocDate<a.UpdDate then a.DocDate else a.UpdDate end
					From [ERPBosch].[Purchasing].[Receivings] a
					Left Outer Join [256DRO].[pur].[Receivings] z On a.DocNo=z.DocID
					Left Outer Join (Select a.DocID,a.UpdDate,row_number()
						over (partition by DocID Order By a.DocID,a.UpdDate) as rn
						From [ERPBosch].[Products].[StockItems] a Where a.Doc='IC') as w 
							On a.DocID=w.DocID
					Where z.DocID is null and a.DocID In (select z.docid
								from (Select a.DocID,c.LaboratoryID
											From [ERPBosch].[Purchasing].[Receivings] a
											Left Outer Join [ERPBosch].[Purchasing].[ReceivingDetails] b On a.DocID=b.DocID
											Left Outer Join [ERPBosch].[Products].[Products] c On b.ProductID=c.ProductID
											Group By a.DocID,c.LaboratoryID
									) z
						group by z.docid 
						having count(z.docid)>1)
						and (w.rn=1 or w.rn is null)
				Union
				--ingresos con productos de un unico laboratorio
				Select a.DocNo,RemLet='R',a.RemSucNo,a.RemNo,a.InvL,a.InvSucNo,a.InvNo,
					a.StockID,InvTypeID=1,FacTypeID=1,FacItemID=1,a.DocDate,
					SupplierID=[256SRV].[erp].[ufnGetSupplierID](a.SupplierID),
					SuppInvID=[256SRV].[erp].[ufnGetSupplierID](a.SuppInvID),
					c.LaboratoryID,Priority=3,CarrierID=0,EventTypeID=2,
					LogAgentID=[256SRV].[erp].[ufnGetSupplierID](a.LogAgentID),
					DocCauseID=0,a.Note,StdID=a.State,SdtCauseID=a.AnnCauseID,SdtNote=a.AnnNote,
					UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end,
					UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
					CreUser=a.UpdUser,
					CreDate=case when w.UpdDate<a.DocDate then w.UpdDate 
						when a.DocDate<a.UpdDate then a.DocDate else a.UpdDate end
					From [ERPBosch].[Purchasing].[Receivings] a
					Left Outer Join [ERPBosch].[Purchasing].[ReceivingDetails] b On a.DocID=b.DocID
					Left Outer Join [ERPBosch].[Products].[Products] c On b.ProductID=c.ProductID
					Left Outer Join (Select a.DocID,a.UpdDate,row_number()
						over (partition by DocID Order By a.DocID,a.UpdDate) as rn
						From [ERPBosch].[Products].[StockItems] a Where a.Doc='IC') as w 
							On a.DocID=w.DocID
					Left Outer Join [256DRO].[pur].[Receivings] z On a.DocNo=z.DocID
					Where z.DocID is null and a.DocID not In (select z.docid
								from (Select a.DocID,c.LaboratoryID
											From [ERPBosch].[Purchasing].[Receivings] a
											Left Outer Join [ERPBosch].[Purchasing].[ReceivingDetails] b On a.DocID=b.DocID
											Left Outer Join [ERPBosch].[Products].[Products] c On b.ProductID=c.ProductID
											Group By a.DocID,c.LaboratoryID
									) z
						group by z.docid 
						having count(z.docid)>1)
						and (w.rn=1 or w.rn is null)
					Group By a.DocNo,a.RemSucNo,a.RemNo,a.InvL,a.InvSucNo,a.InvNo,
						a.StockID,a.DocDate,a.SupplierID,a.SuppInvID,
						c.LaboratoryID,a.LogAgentID,a.EventID,
						a.Note,a.State,a.AnnCauseID,a.AnnNote,a.AnnUser,a.AnnDate,
						a.AppUser,a.AppDate,a.UpdDate,a.UpdUser,a.UpdDate,a.UpdUser,w.UpdDate
			Set Identity_Insert [256DRO].[pur].[Receivings] Off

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
				Select a.BatchID,b.Batch,b.Active,
					ProductID=[256SRV].[erp].[ufnGetProductID](b.ProductID),
					b.GTIN,b.BarCode,b.Troquel,b.VtoDate,b.CreUser,b.CreDate
				From [ERPBosch].[Purchasing].[ReceivingDetails] a
				Left Outer Join [256SRV].[pro].[vproBatchs] b On a.BatchID=b.BatchID
				Left Outer Join [256DRO].[pro].[Batchs] z On a.BatchID=z.BatchID
				Where z.BatchID is null
				Group By a.BatchID,b.Batch,b.Active,b.ProductID,b.GTIN,b.BarCode,
					b.Troquel,b.VtoDate,b.CreUser,b.CreDate
			Set Identity_Insert [256DRO].[pro].[Batchs] Off

			Insert Into [256DRO].[pur].[ReceivingsDetail]
				(DocID,ProductID,BatchID,WarehID,QtyRem,QtyIng,SNTInf,Serialized)
				Select a.DocNo,ProductID=[256SRV].[erp].[ufnGetProductID](b.ProductID),
					b.BatchID,
					WarehID=case when c.Anmat is not null then 3 
						when d.Serialized=0 then 7 else 3 end,
					b.QtyRem,b.QtyIng,
					SNTInf=isnull(case when c.Anmat is not null then c.Anmat
						else d.SNTInf end,0),
					Serialized=isnull(case when c.Anmat is not null then 1 
						else d.Serialized end,0)
					From [ERPBosch].[Purchasing].[Receivings] a
					Left Outer Join [ERPBosch].[Purchasing].[ReceivingDetails] b On a.DocID=b.DocID
					Left Outer Join [ERPBosch].[Products].[vStockItems] c On c.Doc='IC'
						and a.DocID=c.DocID and b.ProductID=c.ProductID and b.BatchID=c.BatchID
					Left Outer Join [256DRO].[pro].[Products] d On b.ProductID=d.ProductID
					Left Outer Join [256DRO].[pur].[ReceivingsDetail] z On a.DocNo=z.DocID
						and b.ProductID=z.ProductID and b.BatchID=z.BatchID
					Where z.DocID is null
					Group By a.DocNo,b.ProductID,b.BatchID,b.QtyRem,b.QtyIng,
						c.Anmat,d.SNTInf,d.Serialized,a.upddate

			Update [256DRO].[pur].[ReceivingsDetail]
				Set ConUser=z.ConUser,ConDate=z.ConDate,Controlled=1,Retained=z.Retained
				From [256DRO].[pur].[ReceivingsDetail] y,
				(Select DocID=b.DocNo,a.ProductID,a.BatchID,Retained=a.ConRet,
					a.ConUser,ConDate=SUBSTRING(CONVERT(varchar,a.ConDate,121),1,17)+'00.000'
					From [ERPBosch].[Purchasing].[ReceivingDetails] a
					Left Outer Join [ERPBosch].[Purchasing].[Receivings] b On a.DocID=b.DocID
					Where Control=1) z
				Where y.DocID=z.DocID and y.ProductID=z.ProductID and y.BatchID=z.BatchID
					and y.Controlled=0

			Insert Into [256DRO].[pur].[FacTypesEnt]
				(EntityID,FacTypeID,FacItemID,Active,Description)
				Select a.SupplierID,a.FacTypeID,a.FacItemID,1,''
					From [256DRO].[pur].[Receivings] a
					Left Outer Join [256DRO].[pur].[FacTypesEnt] b On a.SupplierID=b.EntityID
						and a.FacTypeID=b.FacTypeID
					Where b.EntityID is null
					Group By a.SupplierID,a.FacTypeID,a.FacItemID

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



