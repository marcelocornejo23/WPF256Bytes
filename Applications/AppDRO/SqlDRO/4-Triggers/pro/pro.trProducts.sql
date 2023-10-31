Create Or Alter Trigger [pro].[fiProducts] On [pro].[Products] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [alf].[ProductDrugs]
			(DrugID,Power,MUnitID,DosageID,AMethID)
			Select i.DrugID,i.Power,i.MUnitID,i.DosageID,i.AMethID
				From Inserted i
				Left Outer Join [alf].[ProductDrugs] z On i.DrugID=z.DrugID
					and i.Power=z.Power and i.MUnitID=z.MUnitID
					and i.DosageID=z.DosageID and i.AMethID=z.AMethID
					Where z.DrugID Is Null
				Group By i.DrugID,i.Power,i.MUnitID,i.DosageID,i.AMethID

		--CLIPPER--------------------------------------------------------------------------------------		
		Update [pro].[Products] 
			Set LastCost=z.LastCost,ReplCost=z.ReplCost,AverageCost=z.AverageCost,
				PUtiCost=z.PUtiCost
			From [pro].[Products] y,
			(Select ProductID=b.ProductID,PUtiCost=isnull(a.UTL,0),
				LastCost=isnull(a.COS,0),AverageCost=isnull(a.CPR,0),
				ReplCost=case when isnull(a.COC,0)>0 then a.COC else isnull(a.COS,0) end
				From Inserted b
				Left Outer Join [256DBF].[dbf].[prdStoBOS] a On a.COD=b.AlfaBetaID
				Where b.AlfaBetaID>0 and a.COD is not null) z
			Where y.ProductID=z.ProductID
		Update [pro].[Products] 
			Set LastCost=z.LastCost,ReplCost=z.ReplCost,AverageCost=z.AverageCost,
				PAdjPrec=z.PAdjPrec,PUtiCost=z.PUtiCost,
				UPrice=case when y.AlfaBetaID=0 and y.HTypeID>1 then 
					z.ReplCost+round(z.ReplCost*z.PAdjPrec/100,2) else UPrice end
			From [pro].[Products] y,
			(Select ProductID=b.ProductID,PAdjPrec=isnull(a.UTI,0),PUtiCost=isnull(a.UTL,0),
				LastCost=round((case when b.Units=0 then 1 else b.Units end/case when b.UnitsCli=0 then 1 else b.UnitsCli end)*isnull(a.COS,0),2),
				AverageCost=round((case when b.Units=0 then 1 else b.Units end/case when b.UnitsCli=0 then 1 else b.UnitsCli end)*isnull(a.CPR,0),2),
				ReplCost=case when round((case when b.Units=0 then 1 else b.Units end/case when b.UnitsCli=0 then 1 else b.UnitsCli end)*isnull(a.COC,0),2)>0
					then round((case when b.Units=0 then 1 else b.Units end/case when b.UnitsCli=0 then 1 else b.UnitsCli end)*isnull(a.COC,0),2)
					else round((case when b.Units=0 then 1 else b.Units end/case when b.UnitsCli=0 then 1 else b.UnitsCli end)*isnull(a.COS,0),2) end
				From Inserted b
				Left Outer Join [256DBF].[dbf].[prdStoBOS] a On a.COD=b.ProdCliID
				Where b.AlfaBetaID=0 and b.ProdCliID>0 and a.COD is not null) z
			Where y.ProductID=z.ProductID
		-----------------------------------------------------------------------------------------------

		Insert [pro].[ProductGroupsDetail]
		(GroupID,GroupName,EntityID,Include,UpdUser,UpdDate)
		Select b.GroupID,b.Name,a.ProductID,Include=1,UpdUser=a.UpdUser,UpdDate=getdate()
			From Inserted a
			Left Outer Join [sal].[PriceListTypes] b On b.PListTypeID=1
			Left Outer Join [pro].[ProductGroupsDetail] c On b.GroupID=c.GroupID  and a.ProductID=c.EntityID
			Where a.InPriceList=1 and c.EntityID is null
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

--Create Or Alter Trigger [pro].[fuProducts] On [pro].[Products] For Update
--As
--Begin
--	Set Xact_Abort, NoCount On
--	Begin Try
--		--CLIPPER-----------------------------------------------------------------------------------------
--		If Update(ProdCliID)
--			Update [pro].[Products]
--				Set LastCost=z.LastCost,ReplCost=z.ReplCost,AverageCost=z.AverageCost,
--					PAdjPrec=case when y.AlfaBetaID=0 and y.HTypeID>1 then z.PAdjPrec else 0 end,
--					PUtiCost=z.PUtiCost,
--					UPrice=case when y.AlfaBetaID=0 and y.HTypeID>1 then 
--						z.ReplCost+round(z.ReplCost*z.PAdjPrec/100,2) else y.UPrice end
--				From [pro].[Products] y,
--				(Select ProductID=i.ProductID,PAdjPrec=isnull(b.UTI,0),PUtiCost=isnull(b.UTL,0),
--					LastCost=round((case when i.Units=0 then 1 else i.Units end/case when i.UnitsCli=0 then 1 else i.UnitsCli end)*isnull(b.COS,0),2),
--					AverageCost=round((case when i.Units=0 then 1 else i.Units end/case when i.UnitsCli=0 then 1 else i.UnitsCli end)*isnull(b.CPR,0),2),
--					ReplCost=case when round((case when i.Units=0 then 1 else i.Units end/case when i.UnitsCli=0 then 1 else i.UnitsCli end)*isnull(b.COC,0),2)>0
--						then round((case when i.Units=0 then 1 else i.Units end/case when i.UnitsCli=0 then 1 else i.UnitsCli end)*isnull(b.COC,0),2)
--						else round((case when i.Units=0 then 1 else i.Units end/case when i.UnitsCli=0 then 1 else i.UnitsCli end)*isnull(b.COS,0),2) end
--					From Inserted i
--					Left Outer Join Deleted d On i.ProductID=d.ProductID
--					Left Outer Join [256DBF].[dbf].[prdStoBOS] b On i.ProdCliID=b.COD
--					Where (i.ProdCliID<>d.ProdCliID and i.ProdCliID>0)
--						and b.COD is not null) z
--				Where y.ProductID=z.ProductID

--		--PRECIO BASE Y COSTO DE REPOSICION ACTUALIZADOS DESDE ALFABETA POR PRECIO PUBLICO-----------------
--		If Update(UpdUPrice) or Update(PPrice)
--			Begin
--				Update [pro].[Products] Set
--					UPrice=z.UPrice,UPriceDate=z.UPriceDate,
--					ReplCost=z.ReplCost,ReplCostDate=z.ReplCostDate
--					From [pro].[Products] y,
--				(Select AlfaBetaID=i.AlfaBetaID,
--					UPrice=case when i.UpdUPrice=1 and i.UPriceDate<=i.PPriceDate 
--						then i.PPrice else i.UPrice end,
--					UPriceDate=case when i.UpdUPrice=1 and i.UPriceDate<=i.PPriceDate
--						then i.PPriceDate else i.UPriceDate end,
--					ReplCost=case when i.UpdReplCost=1 and i.UPriceDate<=i.PPriceDate 
--						then i.UPrice-round(i.UPrice*i.Discount1/100,2)-
--							round((i.UPrice-round(i.UPrice*i.Discount1/100,2))*i.Discount2/100,2)
--							else i.ReplCost end,
--					ReplCostDate=case when i.UpdReplCost=1 and i.UPriceDate<=i.PPriceDate
--						then i.PPriceDate else i.ReplCostDate end
--					From Inserted i
--					Where (i.UpdUPrice=1 or i.UpdReplCost=1)
--						and i.AlfaBetaID>0
--						and i.UPriceDate<=i.PPriceDate
--						and i.PPrice>0) z
--					Where y.AlfaBetaID=z.AlfaBetaID
--			End
--		If Update(Discount1) or Update(Discount2)
--			Update [pro].[Products]
--				Set ReplCost=z.UPrice-round(z.UPrice*z.Discount1/100,2)-
--					round((z.UPrice-round(z.UPrice*z.Discount1/100,2))*z.Discount2/100,2),
--					ReplCostDate=getdate()
--				From [pro].[Products] y,
--				(Select AlfaBetaID=i.AlfaBetaID,UPrice=i.UPrice,
--					Discount1=i.Discount1,Discount2=i.Discount2
--					From [Inserted] i
--					Left Outer Join [Deleted] d On i.ProductID=d.ProductID
--					Where i.UpdReplCost=1 
--						and (i.Discount1<>d.Discount1 or i.Discount2<>d.Discount2)) z
--				Where y.AlfaBetaID=z.AlfaBetaID

--		If Update(SNTInf)
--			Update [pur].[ReceivingsDetail] Set SNTInf=z.SNTInf
--				From [pur].[ReceivingsDetail] y,
--				(Select DocID=a.DocID,ProductID=b.ProductID,SNTInf=c.SNTInf
--					From [pur].[Receivings] a
--					Left Outer Join [pur].[ReceivingsDetail] b On a.DocID=b.DocID
--					Left Outer Join Inserted c On b.ProductID=c.ProductID
--					Where a.StdID='' and c.ProductID is not null) z
--				Where y.DocID=z.DocID and y.ProductID=z.ProductID

--		If Update(Serialized)
--			Update [pur].[ReceivingsDetail] Set Serialized=z.Serialized
--				From [pur].[ReceivingsDetail] y,
--				(Select DocID=a.DocID,ProductID=b.ProductID,Serialized=c.Serialized
--					From [pur].[Receivings] a
--					Left Outer Join [pur].[ReceivingsDetail] b On a.DocID=b.DocID
--					Left Outer Join Inserted c On b.ProductID=c.ProductID
--					Where a.StdID='' and c.ProductID is not null) z
--				Where y.DocID=z.DocID and y.ProductID=z.ProductID

--		If Update(Discontinued)
--			Update [pro].[Products]
--				Set Active=z.Active
--				From [pro].[Products] y,
--				(Select i.ProductID,Active=case when i.Active=1 and i.Discontinued=1 then 0 else i.Active end
--					From Inserted i 
--					Left Outer Join Deleted d On i.ProductID=d.ProductID
--					Where i.Discontinued=1 and d.Discontinued=0
--						and i.Active=1) z
--				Where y.ProductID=z.ProductID
--		If Update(DrugID) or Update(Power) or Update(MUnitID) or Update(DosageID) or Update(AMethID)
--			Insert Into [alf].[ProductDrugs]
--				(DrugID,Power,MUnitID,DosageID,AMethID)
--				Select i.DrugID,i.Power,i.MUnitID,i.DosageID,i.AMethID
--					From Inserted i
--					Left Outer Join [alf].[ProductDrugs] z On i.DrugID=z.DrugID
--						and i.Power=z.Power and i.MUnitID=z.MUnitID
--						and i.DosageID=z.DosageID and i.AMethID=z.AMethID
--						Where z.DrugID Is Null
--					Group By i.DrugID,i.Power,i.MUnitID,i.DosageID,i.AMethID		
--	End Try
--	Begin Catch
--		If @@Trancount>0 Rollback Transaction
--		Declare @ErrorID int,@RaisError bit=0
--		Exec [dbo].[uspErrorLog] @ErrorID Output
--		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
--	End Catch
--End
--GO

Create Or Alter Trigger [pro].[fuProducts] On [pro].[Products] For Update
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		--CLIPPER-----------------------------------------------------------------------------------------
		If Update(ProdCliID)
			Update [pro].[Products]
				Set LastCost=z.LastCost,ReplCost=z.ReplCost,AverageCost=z.AverageCost,
					PAdjPrec=case when y.AlfaBetaID=0 and y.HTypeID>1 then z.PAdjPrec else 0 end,
					PUtiCost=z.PUtiCost,
					UPrice=case when y.AlfaBetaID=0 and y.HTypeID>1 then 
						z.ReplCost+round(z.ReplCost*z.PAdjPrec/100,2) else y.UPrice end
				From [pro].[Products] y,
				(Select ProductID=i.ProductID,PAdjPrec=isnull(b.UTI,0),PUtiCost=isnull(b.UTL,0),
					LastCost=round((case when i.Units=0 then 1 else i.Units end/case when i.UnitsCli=0 then 1 else i.UnitsCli end)*isnull(b.COS,0),2),
					AverageCost=round((case when i.Units=0 then 1 else i.Units end/case when i.UnitsCli=0 then 1 else i.UnitsCli end)*isnull(b.CPR,0),2),
					ReplCost=case when round((case when i.Units=0 then 1 else i.Units end/case when i.UnitsCli=0 then 1 else i.UnitsCli end)*isnull(b.COC,0),2)>0
						then round((case when i.Units=0 then 1 else i.Units end/case when i.UnitsCli=0 then 1 else i.UnitsCli end)*isnull(b.COC,0),2)
						else round((case when i.Units=0 then 1 else i.Units end/case when i.UnitsCli=0 then 1 else i.UnitsCli end)*isnull(b.COS,0),2) end
					From Inserted i
					Left Outer Join Deleted d On i.ProductID=d.ProductID
					Left Outer Join [256DBF].[dbf].[prdStoBOS] b On i.ProdCliID=b.COD
					Where (i.ProdCliID<>d.ProdCliID and i.ProdCliID>0)
						and b.COD is not null) z
				Where y.ProductID=z.ProductID
		---------------------------------------------------------------------------------------------------

		If Update(SNTInf)
			Update [pur].[ReceivingsDetail] Set SNTInf=z.SNTInf
				From [pur].[ReceivingsDetail] y,
				(Select DocID=a.DocID,ProductID=b.ProductID,SNTInf=c.SNTInf
					From [pur].[Receivings] a
					Left Outer Join [pur].[ReceivingsDetail] b On a.DocID=b.DocID
					Left Outer Join Inserted c On b.ProductID=c.ProductID
					Where a.StdID='' and c.ProductID is not null) z
				Where y.DocID=z.DocID and y.ProductID=z.ProductID

		If Update(Serialized)
			Update [pur].[ReceivingsDetail] Set Serialized=z.Serialized
				From [pur].[ReceivingsDetail] y,
				(Select DocID=a.DocID,ProductID=b.ProductID,Serialized=c.Serialized
					From [pur].[Receivings] a
					Left Outer Join [pur].[ReceivingsDetail] b On a.DocID=b.DocID
					Left Outer Join Inserted c On b.ProductID=c.ProductID
					Where a.StdID='' and c.ProductID is not null) z
				Where y.DocID=z.DocID and y.ProductID=z.ProductID

		If Update(Discontinued)
			Update [pro].[Products]
				Set Active=z.Active
				From [pro].[Products] y,
				(Select i.ProductID,Active=case when i.Active=1 and i.Discontinued=1 then 0 else i.Active end
					From Inserted i 
					Left Outer Join Deleted d On i.ProductID=d.ProductID
					Where i.Discontinued=1 and d.Discontinued=0
						and i.Active=1) z
				Where y.ProductID=z.ProductID
		If Update(DrugID) or Update(Power) or Update(MUnitID) or Update(DosageID) or Update(AMethID)
			Insert Into [alf].[ProductDrugs]
				(DrugID,Power,MUnitID,DosageID,AMethID)
				Select i.DrugID,i.Power,i.MUnitID,i.DosageID,i.AMethID
					From Inserted i
					Left Outer Join [alf].[ProductDrugs] z On i.DrugID=z.DrugID
						and i.Power=z.Power and i.MUnitID=z.MUnitID
						and i.DosageID=z.DosageID and i.AMethID=z.AMethID
						Where z.DrugID Is Null
					Group By i.DrugID,i.Power,i.MUnitID,i.DosageID,i.AMethID		

		If Update(InPriceList)
			Begin
				Insert [pro].[ProductGroupsDetail]
				(GroupID,GroupName,EntityID,Include,UpdUser,UpdDate)
				Select b.GroupID,b.Name,a.ProductID,Include=1,UpdUser=a.UpdUser,UpdDate=getdate()
					From Inserted a
					Left Outer Join [sal].[PriceListTypes] b On b.PListTypeID=1
					Left Outer Join [pro].[ProductGroupsDetail] c On b.GroupID=c.GroupID  and a.ProductID=c.EntityID
					Where a.InPriceList=1 and c.EntityID is null

				Update [pro].[ProductGroupsDetail]
					Set Include=z.Include
					From [pro].[ProductGroupsDetail] y,
					(Select GroupID=c.GroupID,EntityID=c.EntityID,Include=a.InPriceList 
						From Inserted a
						Left Outer Join [sal].[PriceListTypes] b On b.PListTypeID=1
						Left Outer Join [pro].[ProductGroupsDetail] c On b.GroupID=c.GroupID  and a.ProductID=c.EntityID
						Where a.InPriceList<>c.Include and c.EntityID is not null) z
					Where y.GroupID=z.GroupID and y.EntityID=z.EntityID
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

