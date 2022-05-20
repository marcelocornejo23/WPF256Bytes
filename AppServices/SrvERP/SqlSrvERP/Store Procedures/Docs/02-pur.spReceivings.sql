Use [256SRV]
GO

ALTER Procedure [pur].[uspUpdFromErpReceivings]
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
			Declare @WStoConID tinyint=(Select WarehID From [256DRO].[sto].[Warehouses] Where ColName='WStoCon') -- DESTRUCCION
			Declare @TopDate datetime=(Select Top 1 UpdDate From [ERPBosch].[Products].[StockBatchs] 
				Where UpdDate<=getdate() Order By UpdDate Desc)
			Set @TopDate=dateadd(dd,-15,@TopDate)

			Set Identity_Insert [256DRO].[pur].[Receivings] On
			Insert Into [256DRO].[pur].[Receivings]
				(DocID,RemLet,RemPto,RemNum,InvLet,InvPto,InvNum,StockID,InvTypeID,
					FacTypeID,FacItemID,DocDate,SupplierID,SuppPayID,LaboratoryID,
					Priority,CarrierID,EventTypeID,AgentID,DocCauseID,Note,CreUser,CreDate)
				--ingresos con productos de diferentes laboratorios
				Select a.DocNo,RemLet='R',a.RemSucNo,a.RemNo,a.InvL,a.InvSucNo,a.InvNo,
					a.StockID,InvTypeID=1,FacTypeID=1,FacItemID=1,a.DocDate,
					SupplierID=[256SRV].[erp].[ufnGetSupplierID](a.SupplierID),
					SuppInvID=[256SRV].[erp].[ufnGetSupplierID](a.SuppInvID),
					LaboratoryID=0,Priority=3,CarrierID=0,EventTypeID=2,
					AgentID=isnull(y.LogAgentID,99999),
					[256SRV].[erp].[ufnGetCauseID](a.CauseID),a.Note,CreUser=a.UpdUser,
					CreDate=case when w.UpdDate<a.DocDate then dateadd(ss,-5,w.upddate)
						when a.DocDate<a.UpdDate then a.DocDate else a.UpdDate end
					From [ERPBosch].[Purchasing].[Receivings] a
					Left Outer Join [256SRV].[pur].[vLogAgentIC] y On a.DocID=y.DocID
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
					AgentID=isnull(y.LogAgentID,99999),
					[256SRV].[erp].[ufnGetCauseID](a.CauseID),a.Note,CreUser=a.UpdUser,
					CreDate=case when w.UpdDate<a.DocDate then dateadd(ss,-5,w.upddate)
						when a.DocDate<a.UpdDate then a.DocDate else a.UpdDate end
					From [ERPBosch].[Purchasing].[Receivings] a
					Left Outer Join [ERPBosch].[Purchasing].[ReceivingDetails] b On a.DocID=b.DocID
					Left Outer Join [ERPBosch].[Products].[Products] c On b.ProductID=c.ProductID
					Left Outer Join (Select a.DocID,a.UpdDate,row_number()
						over (partition by DocID Order By a.DocID,a.UpdDate) as rn
						From [ERPBosch].[Products].[StockItems] a Where a.Doc='IC') as w 
							On a.DocID=w.DocID
					Left Outer Join [256SRV].[pur].[vLogAgentIC] y On a.DocID=y.DocID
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
						a.StockID,a.DocDate,a.SupplierID,a.SuppInvID,a.CauseID,
						c.LaboratoryID,y.LogAgentID,a.EventID,
						a.Note,a.State,a.AnnCauseID,a.AnnNote,a.AnnUser,a.AnnDate,
						a.AppUser,a.AppDate,a.UpdDate,a.UpdUser,a.UpdDate,a.UpdUser,w.UpdDate
			Set Identity_Insert [256DRO].[pur].[Receivings] Off

			Insert Into [256SRV].[pro].[FoxProducts] (FoxProductID)
			Select a.ProductID
				From [ERPBosch].[Purchasing].[ReceivingDetails] a
				Left Outer Join [ERPBosch].[Products].[Products] b On a.ProductID=b.ProductID
				Left Outer Join [256SRV].[pro].[FoxProducts] x On a.ProductID=x.FoxProductID
				Left Outer Join [256DRO].[pro].[Products] y On a.ProductID=y.ProdFoxID
				Left Outer Join [256DRO].[pro].[Products] z On a.ProductID=z.ProductID and z.ProductID<80000
				Where z.ProductID is null and y.ProdFoxID is null
				Group By a.ProductID

			Set Identity_Insert [256DRO].[pro].[Products] On
			Insert Into [256DRO].[pro].[Products]
				(ProductID,Name,Detail,Active,BarCode,Gtin,Troquel,
					Certificate,LaboratoryID,DrugID,
					DosageID,AMethID,TClassID,MUnitID,CTypeID,
					STypeID,UTypeID,ZTypeID,Power,CTempID,SNTInf,
					Units,UnitPack,UnitItem,PPrice,PPriceDate,
					LastCost,LastCostDate,AverageCost,CreUser,CreDate,ProdFoxID,UnitsFox)
				Select x.ProductID,b.Name,b.Detail,b.Active,b.BarCode,b.Gtin,
					Troquel=case when b.Troquel=0 then '' else convert(char(7),b.Troquel) end,
					Certificate=case when b.Certificate=0 then '' else convert(char(7),b.Certificate) end,
					b.LaboratoryID,b.DrugID,DosageID=b.PShapeID,AMethID=b.AWayID,
					TClassID=b.PActID,MUnitID=b.PUnitID,
					CTypeID=case when b.CTypeID='A' then 9 when b.CTypeID=0 then 1
						when b.CTypeID>5 then b.CTypeID-1 else b.CTypeID end,
					b.STypeID,b.UTypeID,b.ZTypeID,b.Power,CTempID=case when b.Cold=1 then 2 else 1 end,
					SNTInf=0,b.Units,b.UnitPack,b.UnimFrac,
					PPrice=isnull(b.UnitPrice,0),PPriceDate=b.DateValidity,
					LastCost=b.LCost,LastCostDate=b.DateLCost,AverageCost=b.ACost,
					CreUser=b.UpdUser,CreDate=b.UpdDate,a.ProductID,b.Units
					From [ERPBosch].[Purchasing].[ReceivingDetails] a
					Left Outer Join [ERPBosch].[Products].[Products] b On a.ProductID=b.ProductID
					Left Outer Join [256SRV].[pro].[FoxProducts] x On a.ProductID=x.FoxProductID
					Left Outer Join [256DRO].[pro].[Products] y On a.ProductID=y.ProdFoxID
					Left Outer Join [256DRO].[pro].[Products] z On a.ProductID=z.ProductID and z.ProductID<80000
					Where z.ProductID is null and y.ProdFoxID is null
					Group By x.ProductID,a.ProductID,b.Name,b.Detail,b.Active,b.Troquel,
					b.BarCode,b.Gtin,b.Certificate,b.LaboratoryID,b.DrugID,b.PShapeID,b.AWayID,
					b.PActID,b.PUnitID,b.CTypeID,b.STypeID,b.UTypeID,b.ZTypeID,b.Power,b.Cold,
					b.Units,b.UnitPack,b.UnimFrac,b.UnitPrice,b.DateValidity,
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
				(DocID,ProductID,BatchID,WarehID,QtyRem,SNTInf,Serialized)
				Select a.DocNo,ProductID=[256SRV].[erp].[ufnGetProductID](b.ProductID),
					b.BatchID,@WStoConID,b.QtyRem,
					SNTInf=isnull(case when c.Anmat is not null then c.Anmat
						when a.upddate<@TopDate then b.printed
						else d.InfAnmat end,0),
					Serialized=isnull(case when c.Anmat is not null then 1 
						when a.upddate<@TopDate then b.printed
						else d.InfAnmat end,0)
					From [ERPBosch].[Purchasing].[Receivings] a
					Left Outer Join [ERPBosch].[Purchasing].[ReceivingDetails] b On a.DocID=b.DocID
					Left Outer Join [ERPBosch].[Products].[vStockItems] c On c.Doc='IC'
						and a.DocID=c.DocID and b.ProductID=c.ProductID and b.BatchID=c.BatchID
					Left Outer Join [ERPBosch].[Products].[Products] d On b.ProductID=d.ProductID
					Left Outer Join [256DRO].[pur].[ReceivingsDetail] z On a.DocNo=z.DocID
						and [256SRV].[erp].[ufnGetProductID](b.ProductID)=z.ProductID and b.BatchID=z.BatchID
					Where z.DocID is null
					Group By a.DocNo,b.ProductID,b.BatchID,b.QtyRem,b.QtyIng,b.QtyDev,b.Printed,
						c.Anmat,d.InfAnmat,a.upddate

			Insert Into [256DRO].[pur].[FacTypesEnt]
				(EntityID,FacTypeID,FacItemID,Active,Description)
				Select a.SupplierID,a.FacTypeID,a.FacItemID,1,''
					From [256DRO].[pur].[Receivings] a
					Left Outer Join [256DRO].[pur].[FacTypesEnt] b On a.SupplierID=b.EntityID
						and a.FacTypeID=b.FacTypeID
					Where b.EntityID is null
					Group By a.SupplierID,a.FacTypeID,a.FacItemID

			Update [256DRO].[pur].[Receivings]
				Set StdID=z.StdID,StdNote=z.StdNote,StdCauseID=z.StdCauseID,
					UpdDate=z.UpdDate,UpdUser=z.UpdUser
				From [256DRO].[pur].[Receivings] y,
				(Select b.DocID,StdID=a.State,
					StdCauseID=case when a.State='A' then [256SRV].[erp].[ufnGetCauseID](a.AnnCauseID) else 0 end,
					StdNote=case when a.State='A' then a.AnnNote else '' end,
					UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
					UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end
					From [ERPBosch].[Purchasing].[Receivings] a
					Left Outer Join [256DRO].[pur].[Receivings] b On a.DocNo=b.DocID
					Where b.StdID<>a.State and a.State='A') z
				Where y.DocID=z.DocID

			--AGENTES--------------------------------------------------------------------
			Insert Into [256DRO].[snt].[Agents]
				(Name,Active,AdmDoc,ATypeID,Gln,TaxName,Cuit,IvaID,
					AddressStreet,AddressNumber,AddressFloor,AddressNote,
					CityID,PostalCode,Email,Phone,Fax,Contact,Schedule,
					Note,CreUser,CreDate)
			Select d.Name,d.Active,d.AdmDoc,
				ATypeID=case when d.AgentID=1 then 4 when d.AgentID=2 then 2 
					when d.AgentID=3 then 6 when d.AgentID=4 then 5 
					when d.AgentID=5 then 1 when d.AgentID=6 then 7 
					when d.AgentID=7 then 3 when d.AgentID=8 then 8 else 0 end,
				d.Gln,d.Name,d.Cuit,IvaID=1,AddressStreet=d.Address,
				AddressNumber='',AddressFloor='',AddressNote='',
				d.CityID,d.PostalCode,d.Email,d.Phone,d.Fax,
				Contact='',Schedule='',d.Note,d.UpdUser,d.UpdDate
			From [256DRO].[pur].[Receivings] a
			Left Outer Join [256DRO].[snt].[Agents] b On a.AgentID=b.AgentID
			Left Outer Join [ERPBosch].[purchasing].[Receivings] c On a.DocID=c.DocNo
			Left Outer Join [ERPBosch].[Purchasing].[Suppliers] d On c.LogAgentID=d.SupplierID
			Left Outer Join [256DRO].[snt].[Agents] z On d.GLN=z.Gln
			Where b.AgentID is null and z.Gln is null
			Group By d.Name,d.Address,d.CityID,d.Gln,d.Cuit,d.AgentID,
				c.LogAgentID,d.Active,d.AdmDoc,d.PostalCode,d.EMail,d.Phone,
				d.Fax,d.Note,d.UpdUser,d.UpdDate

			Update [256DRO].[pur].[Receivings]
				Set AgentID=z.AgentIO
				From [256DRO].[pur].[Receivings] y,
				(Select DocID=a.DocID,AgentIO=b.AgentID
					From [256DRO].[pur].[Receivings] a
					Left Outer Join [ERPBosch].[purchasing].[Receivings] c On a.DocID=c.DocNo
					Left Outer Join [ERPBosch].[Purchasing].[Suppliers] d On c.LogAgentID=d.SupplierID
					Left Outer Join [256DRO].[snt].[Agents] b On d.GLN=b.Gln
					Where a.AgentID=99999
				) z
				Where y.DocID=z.DocID

			Insert Into [256DRO].[pur].[AgentsSupp]
				(SupplierID,AgentID,Active,OrdNum)
				Select a.SupplierID,a.AgentID,Active=1,OrdNum=99
				From [256DRO].[pur].[Receivings] a
				Left Outer Join [256DRO].[pur].[AgentsSupp] b On a.SupplierID=b.SupplierID
					and a.AgentID=b.AgentID
				Where b.AgentID is null
				Group By a.SupplierID,a.AgentID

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
