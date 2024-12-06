Create or Alter Trigger [pro].[fiProducts] On [pro].[Products] For Insert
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
			Set LastCost=z.LastCost,BaseCost=z.BaseCost,AverageCost=z.AverageCost,
				PUtiCost=z.PUtiCost
			From [pro].[Products] y,
			(Select ProductID=b.ProductID,PUtiCost=isnull(a.UTL,0),
				LastCost=isnull(a.COS,0),AverageCost=isnull(a.CPR,0),
				BaseCost=case when isnull(a.COC,0)>0 then a.COC else isnull(a.COS,0) end
				From Inserted b
				Left Outer Join [256DBF].[dbf].[prdStoBOS] a On a.COD=b.AlfaBetaID
				Where b.AlfaBetaID>0 and a.COD is not null) z
			Where y.ProductID=z.ProductID
		Update [pro].[Products] 
			Set LastCost=z.LastCost,BaseCost=z.BaseCost,AverageCost=z.AverageCost,
				PAdjPrec=z.PAdjPrec,PUtiCost=z.PUtiCost,
				UPrice=case when y.UpdUPrice=0 then 
					z.BaseCost+round(z.BaseCost*z.PAdjPrec/100,2) else UPrice end,
				LPrice=case when y.UpdLPrice=0 then LPrice else UPrice end
			From [pro].[Products] y,
			(Select ProductID=b.ProductID,
				PAdjPrec=case when isnull(a.UTI,0)=250 then c.PAdjPrec else isnull(a.UTI,0) end,
				PUtiCost=isnull(a.UTL,0),
				LastCost=round((case when b.Units=0 then 1 else b.Units end/case when b.UnitsCli=0 then 1 else b.UnitsCli end)*isnull(a.COS,0),2),
				AverageCost=round((case when b.Units=0 then 1 else b.Units end/case when b.UnitsCli=0 then 1 else b.UnitsCli end)*isnull(a.CPR,0),2),
				BaseCost=case when round((case when b.Units=0 then 1 else b.Units end/case when b.UnitsCli=0 then 1 else b.UnitsCli end)*isnull(a.COC,0),2)>0
					then round((case when b.Units=0 then 1 else b.Units end/case when b.UnitsCli=0 then 1 else b.UnitsCli end)*isnull(a.COC,0),2)
					else round((case when b.Units=0 then 1 else b.Units end/case when b.UnitsCli=0 then 1 else b.UnitsCli end)*isnull(a.COS,0),2) end
				From Inserted b
				Left Outer Join [256DBF].[dbf].[prdStoBOS] a On a.COD=b.ProdCliID
				Left Outer Join [dbo].[Parameters] c On c.ParameterID=1
				Where b.AlfaBetaID=0 and b.ProdCliID>0 and a.COD is not null) z
			Where y.ProductID=z.ProductID
		-----------------------------------------------------------------------------------------------

		Insert [pro].[ProductGroupsDetail]
		(GroupID,GroupName,EntityID,Include,UpdUser,UpdDate)
		Select b.GroupID,'PRODUCTOS',a.ProductID,Include=1,UpdUser=a.UpdUser,UpdDate=getdate()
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

Create or Alter Trigger [pro].[fuProducts] On [pro].[Products] For Update
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		--CLIPPER-----------------------------------------------------------------------------------------
		If Update(ProdCliID)
			Begin
				Delete [pro].[ProductsErpHos]
					Where ProdCliID in (Select d.ProdCliID From inserted i 
						Left Outer Join deleted d On i.ProductID=d.ProductID 
						Where i.ProdCliID=0 and d.ProdCliID>0)
				Delete [pro].[ProductsErpHos]
					Where ProdCliID in (Select d.ProdClnID From inserted i 
						Left Outer Join deleted d On i.ProductID=d.ProductID 
						Where i.ProdClnID=0 and d.ProdClnID>0)

				Insert Into [pro].[ProductsErpHos]
					(ProductID,ProdCliID,UnitsCli,Description,UpdUser,UpdDate)
					Select i.productid,isnull(b.cod,0),isnull(b.UNI,1),isnull(b.nom,''),i.UpdUser,GETDATE()
						From Inserted i
						Left Outer Join [256DBF].dbf.prdstobos b On b.COD=i.ProdCliID
						Left Outer Join [pro].[ProductsErpHos] c On i.ProductID=c.ProductID
							and i.ProdCliID=c.ProdCliID
						Where i.ProdCliID>0 and i.ProdCliID<>i.ProductID and c.ProdCliID is null

				Insert Into [pro].[ProductsErpHos]
					(ProductID,ProdCliID,UnitsCli,Description,UpdUser,UpdDate)
					Select i.productid,isnull(b.cod,0),isnull(b.UNI,1),isnull(b.nom,''),i.UpdUser,GETDATE()
						From Inserted i
						Left Outer Join [256DBF].dbf.prdstobos b On b.COD=i.ProdClnID
						Left Outer Join [pro].[ProductsErpHos] c On i.ProductID=c.ProductID
							and i.ProdClnID=c.ProdCliID
						Where i.ProdClnID>0 and i.ProdClnID<>i.ProductID and c.ProdCliID is null

				Update [pro].[Products]
					Set LastCost=z.LastCost,BaseCost=z.BaseCost,AverageCost=z.AverageCost,
						PAdjPrec=case when y.AlfaBetaID=0 and y.HTypeID>1 then z.PAdjPrec else 0 end,
						PUtiCost=z.PUtiCost,
						UPrice=case when y.UpdUPrice=0 then 
							z.BaseCost+round(z.BaseCost*z.PAdjPrec/100,2) else y.UPrice end,
						LPrice=case when y.UpdLPrice=0 then y.LPrice else y.UPrice end
					From [pro].[Products] y,
					(Select ProductID=i.ProductID,
						PAdjPrec=case when isnull(b.UTI,0)=250 then c.PAdjPrec else isnull(b.UTI,0) end,
						PUtiCost=isnull(b.UTL,0),
						LastCost=round((case when i.Units=0 then 1 else i.Units end/case when i.UnitsCli=0 then 1 else i.UnitsCli end)*isnull(b.COS,0),2),
						AverageCost=round((case when i.Units=0 then 1 else i.Units end/case when i.UnitsCli=0 then 1 else i.UnitsCli end)*isnull(b.CPR,0),2),
						BaseCost=case when round((case when i.Units=0 then 1 else i.Units end/case when i.UnitsCli=0 then 1 else i.UnitsCli end)*isnull(b.COC,0),2)>0
							then round((case when i.Units=0 then 1 else i.Units end/case when i.UnitsCli=0 then 1 else i.UnitsCli end)*isnull(b.COC,0),2)
							else round((case when i.Units=0 then 1 else i.Units end/case when i.UnitsCli=0 then 1 else i.UnitsCli end)*isnull(b.COS,0),2) end
						From Inserted i
						Left Outer Join Deleted d On i.ProductID=d.ProductID
						Left Outer Join [256DBF].[dbf].[prdStoBOS] b On i.ProdCliID=b.COD
						Left Outer Join [dbo].[Parameters] c On c.ParameterID=1
						Where (i.ProdCliID<>d.ProdCliID and i.ProdCliID>0)
							and b.COD is not null) z
					Where y.ProductID=z.ProductID
			End
		---------------------------------------------------------------------------------------------------
		
		If Update(Active)
			Update [pro].[Products]
				Set UpdReplCost=0,UCostCli=0,CostCtrlUser='',CostCtrlDate=null
			From [pro].[Products] y,
			(Select ProductID From Inserted i
				Where i.Active=0) z
			Where y.ProductID=z.ProductID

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
				Select b.GroupID,'PRODUCTOS',a.ProductID,Include=1,UpdUser=a.UpdUser,UpdDate=getdate()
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

		If Update(LPrice) 
			Begin
				Update [pro].[Products]
					Set BaseCost=z.BaseCost,BaseCostDate=z.BaseCostDate,
						PAdjPrec=case when z.BaseCost=0 then 0 else
							(100 * y.UPrice / z.BaseCost) - 100 end
					From [pro].[Products] y,
					(Select i.ProductID,BaseCostDate=i.LPriceDate,
						BaseCost=convert(decimal(15,2),i.LPrice-round(i.LPrice*i.PDisc1/100,2)-
							round((i.LPrice-round(i.LPrice*i.PDisc1/100,2))*i.PDisc2/100,2)-
							round((i.LPrice-round(i.LPrice*i.PDisc1/100,2)-
							round((i.LPrice-round(i.LPrice*i.PDisc1/100,2))*i.PDisc2/100,2))*i.PDisc3/100,2))
						From Inserted i
						Left Outer Join Deleted d On i.ProductID=d.ProductID
						Where i.UpdLPrice=1 and i.UpdBaseCost=1
							and i.LPrice<>d.LPrice) z
					Where y.ProductID=z.ProductID
			End

		If Update(PDisc1) or Update(PDisc2) or Update(PDisc3)
			Begin
				Update [pro].[Products]
					Set PDiscDate=z.PDiscDate,ReplCostDate=z.PDiscDate,
						BaseCostDate=case when UpdBaseCost=0 then BaseCostDate
							else z.PDiscDate end
					From [pro].[Products] y,
					(Select i.ProductID,PDiscDate=convert(date,getdate())
						From Inserted i
						Left Outer Join Deleted d On i.ProductID=d.ProductID
						Where i.PDisc1<>d.PDisc1 or i.PDisc2<>d.PDisc2 or i.PDisc3<>d.PDisc3) z
					Where y.ProductID=z.ProductID
			End

		If Update(UPrice) or Update(BaseCost)
			Begin
				Update [pro].[Products]
					Set PAdjPrec=case when y.BaseCost=0 then 0 else
							(100 * y.UPrice / y.BaseCost) - 100 end
					From [pro].[Products] y,
					(Select i.ProductID
						From Inserted i
						Left Outer Join Deleted d On i.ProductID=d.ProductID
						Where i.UpdReplCost=1 and
							(i.UPrice<>d.UPrice or i.BaseCost<>d.BaseCost)) z
					Where y.ProductID=z.ProductID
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
