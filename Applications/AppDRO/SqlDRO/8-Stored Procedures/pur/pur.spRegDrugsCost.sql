Create Or Alter Procedure [pur].[uspGetDrugsCostProd]
(
	@DrugID int,@Power varchar(16),
	@MUnitID int,@DosageID int,
	@LaboratoryID int,@GroupID int,
	@HTypeID int,@Active int,@Enabled int,
	@UserLog varchar(20)
)
As
--EXEC [pur].[uspGetDrugsCostProd] 10235,'10',3,201,0,0,0,1,1,'MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ProductID,ProductName=a.Name,Detail=a.detail,
			a.Active,a.Enabled,a.Units,a.BaseCost,
			a.HTypeID,a.Power,Marketed=0,Quote=0,
			a.DrugID,DrugName=isnull(c.Name,''),
			a.MUnitID,MUnitName=isnull(d.Name,''),
			a.DosageID,DosageName=isnull(e.Name,''),e.DosageComp,
			a.LaboratoryID,LaboratoryName=isnull(b.Name,''),
			PTypeName=isnull(d.Name,''),StockDis=isnull(z.QtyDisp,0),
			ProdClipID=isnull(y.COD,0),ProdClipName=isnull(y.NOM,''),
			ClipUnits=isnull(y.UNI,0),ClipCost=isnull(y.COC,0),
			ClipStock=isnull(y.STO,0)+isnull(y.DEV,0)+isnull(y.REC,0)
				-isnull(y.REV,0)-isnull(y.DEC,0)
			From [pro].[Products] a
			Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
			Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
			Left Outer Join [alf].[UnitsOfMeasurement] d On a.MUnitID=d.MUnitID
			Left Outer Join [alf].[DosageForms] e On a.DosageID=e.DosageID
			Left Outer Join [pro].[DosageCompForms] f On a.DosageID=f.DosageID
			Left Outer Join [sto].[ProductStock] z On a.ProductID=z.ProductID
				and z.StockID=1
			Left Outer Join [pro].[ProductsErpHos] x On a.ProductID=x.ProductID
			Left Outer Join [256DBF].[dbf].[prdStoBOS] y On isnull(x.ProdCliID,case when a.ProductID<80000 then a.ProductID else 0 end)=y.COD
			Where (@DrugID=0 or @DrugID=a.DrugID)
			and (@Power='' or @Power=a.Power)
			and (@MunitID=0 or @MUnitID=a.MUnitID)
			and (@DosageID=0 or (@DosageID=a.DosageID or a.DosageID in (Select DosageID From [pro].[DosageCompForms] Where DosageCompID=isnull(f.DosageCompID,0))))
			and (@LaboratoryID=0 or @LaboratoryID=a.LaboratoryID)
			and (@HTypeID=0 or @HTypeID=a.HTypeID)
			and (@GroupID=0 or a.ProductID In (Select ProductID From [pro].[ufnGetProductGroups](@GroupID)))
			and case when @Active=0 then 1 when @Active=1 and a.Active=1 then 1 when @Active=2 and a.Active=0 then 1 else 0 end=1
			and case when @Enabled=0 then 1 when @Enabled=1 and a.Enabled=1 then 1 when @Enabled=2 and a.Enabled=0 then 1 else 0 end=1
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


Create Or Alter Procedure [pur].[uspUpdDrugsCostProd]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathProducts varchar(100),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [pro].[Products]
				Set UCostCli=z.UCostCli,UpdReplCost=z.UpdReplCost,
					LPrice=z.LPrice,BaseCost=z.BaseCost,
					LPriceDate=case 
						when isnull(y.LPriceDate,'20010101')<'20240101' 
						then getdate() else y.LPriceDate end,
					ReplCostDate=case 
						when isnull(y.ReplCostDate,'20010101')<'20240101' 
						then getdate() else y.ReplCostDate end,
					ReplCostUser=z.ReplCostUser,
					PAdjPrec=z.PAdjPrec,PUtiCost=z.PUtiCost,
					PDisc1=z.PDisc1,PDisc2=z.PDisc2,
					PDisc3=z.PDisc3,CostCtrlNote=z.CostCtrlNote,
					CostCtrlUser=z.CostCtrlUser,
					CostCtrlDate=z.CostCtrlDate,
					UPrice=case when y.UpdUPrice=1 then UPrice else
						z.BaseCost+round(z.BaseCost*z.PAdjPrec/100,2) end
				From [pro].[Products] y,
				(Select ProductID=x.ProductID,
					UCostCli=x.UCostCli,UpdReplCost=x.UpdReplCost,
					LPrice=x.LPrice,
					BaseCost=x.BaseCost,ReplCostUser=x.ReplCostUser,
					PAdjPrec=x.PAdjPrec,PUtiCost=x.PUtiCost,
					PDisc1=x.PDisc1,PDisc2=x.PDisc2,PDisc3=x.PDisc3,
					CostCtrlNote=x.CostCtrlNote,
					CostCtrlUser=x.CostCtrlUser,
					CostCtrlDate=getdate()
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (ProductID int,UpdateCost bit,
						UCostCli bit,UpdReplCost bit,
						LPrice money,BaseCost money,
						ReplCostUser varchar(20),
						PAdjPrec decimal(19,7),PUtiCost smallmoney,
						PDisc1 decimal(19,7),PDisc2 decimal(19,7),
						PDisc3 smallmoney,CostCtrlNote varchar(250),
						CostCtrlUser varchar(20)) x 
					Where x.UpdateCost=1) z
				Where y.ProductID=z.ProductID
			Update [pro].[Products]
				Set Active=z.Active,Enabled=z.Enabled,
					UpdUPrice=z.UpdUPrice,
					UpdLPrice=z.UpdLPrice,
					UpdBaseCost=z.UpdBaseCost,
					Discontinued=z.Discontinued,
					Units=z.Units
				From [pro].[Products] y,
				(Select ProductID=x.ProductID,
					Active=x.Active,Enabled=x.Enabled,
					UpdUPrice=x.UpdUPrice,
					UpdLPrice=x.UpdLPrice,
					UpdBaseCost=x.UpdBaseCost,
					Discontinued=x.Discontinued,
					Units=x.Units
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (ProductID int,Active bit,Enabled bit,
						UpdUPrice bit,UpdLPrice bit,Units int,
						UpdBaseCost bit,Discontinued bit) x) z
				Where y.ProductID=z.ProductID and
					(y.Enabled<>z.Enabled
						or y.Active<>z.Active
						or y.UpdUPrice<>z.UpdUPrice
						or y.UpdLPrice<>z.UpdLPrice
						or y.UpdBaseCost<>z.UpdBaseCost
						or y.Discontinued<>z.Discontinued
						or y.Units<>z.Units)
		    --deja de controlar el producto
			Update [pro].[Products]
				Set UCostCli=0,UpdReplCost=0
				From [pro].[Products] y,
				(Select ProductID=x.ProductID,
					Controlled=x.Controlled
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (ProductID int,UpdateCost bit,Controlled bit) x
					Where x.UpdateCost=0 and x.Controlled=0) z
				Where y.ProductID=z.ProductID 
					and y.UCostCli=1
		    --marcar como producto no controlado
			Update [pro].[Products]
				Set UpdReplCosN=z.UpdReplCosN,
					UpdReplCost=case when z.UpdReplCosN=1 then 0 else y.UpdReplCost end,
					UCostCli=case when z.UpdReplCosN=1 then 0 else y.UCostCli end
				From [pro].[Products] y,
				(Select ProductID=x.ProductID,
					UpdReplCosN=x.UpdReplCosN
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (ProductID int,UpdReplCosN bit) x) z
				Where y.ProductID=z.ProductID 
					and y.UpdReplCosN<>z.UpdReplCosN
			--CostCtrlDays---------------------------------------------------------------------
			Update [pro].[Products]
				Set ReplCostUpdDays=z.CostCtrlDays
				From [pro].[Products] y,
				(Select ProductID=x.ProductID,
					CostCtrlDays=x.CostCtrlDays
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (ProductID int,CostCtrlDays int) x
					Left Outer Join [pro].[Products] a On x.ProductID=a.ProductID
					Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
					Left Outer Join [dbo].[Parameters] p On p.ParameterID=1
					Where x.CostCtrlDays<>case when a.ReplCostUpdDays>0 then a.ReplCostUpdDays
						when a.HTypeID=1 and b.DaysUpdCostTroq>0 then b.DaysUpdCostTroq
						when a.HTypeID<>1 and b.DaysUpdCostHosp>0 then b.DaysUpdCostHosp
						when a.HTypeID=1 then p.DaysUpdCostTroq
						when a.HTypeID<>1 then p.DaysUpdCostHosp end) z
				Where y.ProductID=z.ProductID 
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO
