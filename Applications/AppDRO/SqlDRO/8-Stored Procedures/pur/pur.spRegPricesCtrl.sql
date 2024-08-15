Create Or Alter Procedure [pur].[uspGetPricesCtrlProd]
(
	@LaboratoryID int,@DrugID int,@PTypeID int,
	@HTypeID int,@GroupID int,
	@CostDesc int,@Active int,@Enabled int,
	@UCostCli int,@RelErpCli int,
	@UpdUPrice int,@UpdLPrice int,
	@UpdBaseCost int,@UpdReplCost int,
	@UpdReplCosN int,@ClipStock int,
	@InPriceList int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ProductID,a.Active,a.Enabled,a.Units,a.AlfaBetaID,
			a.Serialized,a.Labelled,a.SntInf,a.CTempID,a.CTypeID,
			a.HTypeID,a.DrugID,a.DosageID,a.Power,a.MUnitID,a.PriceUnq,
			ProductName=a.Name,Detail=a.detail,a.pprice,
			a.CTempID,CTempName=isnull(e.Name,''),a.CTempNote,
			a.Discontinued,a.PAdjPrec,a.PUtiCost,a.PDisc1,a.PDisc2,a.PDisc3,
			a.ReplCostDate,a.ReplCostUser,a.ReplCostUpdID,a.UPrice,
			a.BaseCost,a.UpdLPrice,a.InPriceList,a.LPrice,
			LPriceDate=case when a.UpdLPrice=1 and a.LPriceDate<>a.PPriceDate 
				then a.PPriceDate else a.LPriceDate end,
			a.UpdUPrice,a.UpdReplCost,a.UpdReplCosN,a.UpdBaseCost,
			a.CostCtrlNote,a.CostCtrlUser,a.CostCtrlDate,a.UCostCli,
			CostCtrlDays=case when a.ReplCostUpdDays>0 then a.ReplCostUpdDays
			when a.HTypeID=1 and b.DaysUpdCostTroq>0 then b.DaysUpdCostTroq
			when a.HTypeID<>1 and b.DaysUpdCostHosp>0 then b.DaysUpdCostHosp
			when a.HTypeID=1 then p.DaysUpdCostTroq
			when a.HTypeID<>1 then p.DaysUpdCostHosp end,
			LaboratoryName=isnull(b.Name,''),DrugName=isnull(c.Name,''),
			PTypeName=isnull(d.Name,''),StockDis=isnull(z.QtyDisp,0),
			ProdClipID=isnull(y.COD,0),ProdClipName=isnull(y.NOM,''),
			ClipUnits=isnull(y.UNI,0),ClipCost=isnull(y.COC,0),
			ClipStock=isnull(y.STO,0)+isnull(y.DEV,0)+isnull(y.REC,0)
				-isnull(y.REV,0)-isnull(y.DEC,0),
			CtrlNote=case when UpdReplCost=0 then '' else case 
				when a.UPrice=0 then 'PRECIO BASE IGUAL A CERO'
				when a.PPrice=0 and (a.UpdUPrice=1 or a.UpdLPrice=1) then 'PRECIO PUBLICO IGUAL A CERO'
				when a.UpdLPrice=1 and a.PPrice<>a.LPrice then 'PRECIO DE LISTA DIFERENTE AL PRECIO PUBLICO'
				when a.PPrice>0 and a.AlfaBetaID=0 then 'PRECIO PUBLICO SIN CODIGO DE ALFABETA'
				when a.HTypeID=1 and a.UpdUPrice=0 then 'ETICO GENERAL SIN MARCA DE PRECIO PUBLICO'
				when a.PAdjPrec<0 then 'UTILIDAD NEGATIVA' 
				when a.BaseCost=0 then 'COSTO BASE IGUAL A CERO'
				when a.UpdBaseCost=1 and (a.UpdBaseCost=1 and round(convert(decimal(15,2),a.LPrice-round(a.LPrice*a.PDisc1/100,2)-
					round((a.LPrice-round(a.LPrice*a.PDisc1/100,2))*a.PDisc2/100,2)-
					round((a.LPrice-round(a.LPrice*a.PDisc1/100,2)-
					round((a.LPrice-round(a.LPrice*a.PDisc1/100,2))*a.PDisc2/100,2))*a.PDisc3/100,2)),0)<>ROUND(a.BaseCost,0))
					then 'COSTO DE REPOSICION DIFERENTE AL COSTO BASE'
				when a.PAdjPrec=0 then 'UTILIDAD IGUAL CERO' 
				when a.UpdUPrice=1 and a.UPrice<>a.PPrice then 'PRECIO BASE DIFERENTE A PRECIO PUBLICO' 
				when isnull(y.COD,0)=0 then 'PRODUCTO NO RELACIONADO CON CLIPPER'
				else '' end end
			From [pro].[Products] a
			Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
			Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
			Left Outer Join [pro].[ProductTypes] d On a.PTypeID=d.PTypeID
			Left Outer Join [pro].[ConservationTemps] e On a.CTempID=e.CTempID
			Left Outer Join [sto].[ProductStock] z On a.ProductID=z.ProductID
				and z.StockID=1
			Left Outer Join [pro].[ProductsErpHos] x On a.ProductID=x.ProductID
			Left Outer Join [256DBF].[dbf].[prdStoBOS] y On isnull(x.ProdCliID,case when a.ProductID<70000 then a.ProductID else 0 end)=y.COD
			Left Outer Join [dbo].[Parameters] p On p.ParameterID=1
			Where (@LaboratoryID=0 or @LaboratoryID=a.LaboratoryID)
			and (@DrugID=0 or @DrugID=a.DrugID)
			and (@PTypeID=0 or @PTypeID=a.PTypeID)
			and (@HTypeID=0 or @HTypeID=a.HTypeID)
			and (@GroupID=0 or a.ProductID In (Select ProductID From [pro].[ufnGetProductGroups](@GroupID)))
			and case when @CostDesc=0 then 1 
					when @CostDesc=1 and a.UpdReplCost=0 then 0
					when @CostDesc=1 and dateadd(dd,
					case when a.ReplCostUpdDays>0 then a.ReplCostUpdDays
					when a.HTypeID=1 and b.DaysUpdCostTroq>0 then b.DaysUpdCostTroq
					when a.HTypeID<>1 and b.DaysUpdCostHosp>0 then b.DaysUpdCostHosp
					when a.HTypeID=1 then p.DaysUpdCostTroq
					when a.HTypeID<>1 then p.DaysUpdCostHosp end,a.CostCtrlDate)<convert(date,getdate()) then 1 
					when @CostDesc=2 and a.UpdReplCost=0 then 1
					when @CostDesc=2 and dateadd(dd,
					case when a.ReplCostUpdDays>0 then a.ReplCostUpdDays
					when a.HTypeID=1 and b.DaysUpdCostTroq>0 then b.DaysUpdCostTroq
					when a.HTypeID<>1 and b.DaysUpdCostHosp>0 then b.DaysUpdCostHosp
					when a.HTypeID=1 then p.DaysUpdCostTroq
					when a.HTypeID<>1 then p.DaysUpdCostHosp end,a.CostCtrlDate)>=convert(date,getdate()) then 1
				else 0 end=1
			and case when @Active=0 then 1 when @Active=1 and a.Active=1 then 1 when @Active=2 and a.Active=0 then 1 else 0 end=1
			and case when @Enabled=0 then 1 when @Enabled=1 and a.Enabled=1 then 1 when @Enabled=2 and a.Enabled=0 then 1 else 0 end=1
			and case when @UCostCli=0 then 1 when @UCostCli=1 and a.UCostcli=1 then 1 when @UCostCli=2 and a.UCostcli=0 then 1 else 0 end=1
			and case when @RelErpCli=0 then 1 
				when @RelErpCli=1 and case when x.ProductID is not null then 1 when a.AlfaBetaID>0 then 1 else 0 end=1 then 1 
				when @RelErpCli=2 and case when x.ProductID is not null then 1 when a.AlfaBetaID>0 then 1 else 0 end=0 then 1 
				else 0 end=1
			and case when @UpdUprice=0 then 1 when @UpdUPrice=1 and a.UpdUPrice=1 then 1 when @UpdUPrice=2 and a.UpdUPrice=0 then 1 else 0 end=1
			and case when @UpdUprice=0 then 1 when @UpdUPrice=1 and a.UpdUPrice=1 then 1 when @UpdUPrice=2 and a.UpdUPrice=0 then 1 else 0 end=1
			and case when @UpdBaseCost=0 then 1 when @UpdBaseCost=1 and a.UpdBaseCost=1 then 1 when @UpdBaseCost=2 and a.UpdBaseCost=0 then 1 else 0 end=1
			and case when @UpdReplCost=0 then 1 when @UpdReplCost=1 and a.UpdReplCost=1 then 1 when @UpdReplCost=2 and a.UpdReplCost=0 then 1 else 0 end=1
			and case when @UpdReplCosN=0 then 1 when @UpdReplCosN=1 and a.UpdReplCosN=1 then 1 when @UpdReplCosN=2 and a.UpdReplCosN=0 then 1 else 0 end=1
			and case when @ClipStock=0 then 1 
				when @ClipStock=1 
					and isnull(y.STO,0)+isnull(y.DEV,0)+isnull(y.REC,0)-isnull(y.REV,0)-isnull(y.DEC,0)>0 then 1 
				when @ClipStock=2 
					and isnull(y.STO,0)+isnull(y.DEV,0)+isnull(y.REC,0)-isnull(y.REV,0)-isnull(y.DEC,0)<=0 then 1 
					else 0 end=1
		    and case when @InPriceList=0 then 1 when @InPriceList=1 and a.InPriceList=1 then 1 when @InPriceList=2 and a.InPriceList=0 then 1 else 0 end=1


			and a.UpdReplCost=1 and (a.UPrice=0
				or (a.PPrice=0 and (a.UpdUPrice=1 or a.UpdLPrice=1))
				or (a.UpdLPrice=1 and a.PPrice<>a.LPrice)
				or (a.PPrice>0 and a.AlfaBetaID=0)
				or (a.HTypeID=1 and a.UpdUPrice=0)
				or a.PAdjPrec<0
				or a.PAdjPrec=0 
				or a.BaseCost=0
				or (a.UpdBaseCost=1 and round(convert(decimal(15,2),a.LPrice-round(a.LPrice*a.PDisc1/100,2)-
					round((a.LPrice-round(a.LPrice*a.PDisc1/100,2))*a.PDisc2/100,2)-
					round((a.LPrice-round(a.LPrice*a.PDisc1/100,2)-
					round((a.LPrice-round(a.LPrice*a.PDisc1/100,2))*a.PDisc2/100,2))*a.PDisc3/100,2)),0)<>ROUND(a.BaseCost,0))
				or (a.UpdUPrice=1 and a.UPrice<>a.PPrice)
				or isnull(y.COD,0)=0
				)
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


Create Or Alter Procedure [pur].[uspUpdPricesCtrlProd]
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