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
--EXEC [pur].[uspGetPricesCtrlProd] 0,0,0,0,0,0,1,1,0,0,0,0,0,1,0,0,0,'MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @PerAvg int=(Select Top 1 PerAvgCtrlProd From [dbo].[Parameters])
	--muestra costo promedio mayor a costo base y su diferencia debe superar el 5%
	Begin Try
		Select a.ProductID,a.Active,a.Enabled,a.Units,a.AlfaBetaID,
			a.Serialized,a.Labelled,a.SntInf,a.CTempID,a.CTypeID,
			a.HTypeID,a.DrugID,a.DosageID,a.Power,a.MUnitID,a.PriceUnq,
			ProductName=a.Name,Detail=a.detail,a.pprice,
			a.CTempID,a.CTempName,a.CTempNote,a.AverageCost,
			a.Discontinued,a.PAdjPrec,a.PUtiCost,a.PDisc1,a.PDisc2,a.PDisc3,
			a.ReplCostDate,a.ReplCostUser,a.ReplCostUpdID,a.UPrice,
			a.BaseCost,a.UpdLPrice,a.InPriceList,a.LPrice,a.LPriceDate,
			a.UpdUPrice,a.UpdReplCost,a.UpdReplCosN,a.UpdBaseCost,
			a.CostCtrlNote,a.CostCtrlUser,a.CostCtrlDate,a.UCostCli,
			a.CostCtrlDays,a.LaboratoryName,a.DrugName,a.PTypeName,
			StockDis=isnull(z.QtyDisp,0),
			ProdClipID=isnull(y.COD,0),ProdClipName=isnull(y.NOM,''),
			ClipUnits=isnull(y.UNI,0),ClipCost=isnull(y.COC,0),
			ClipStock=isnull(y.STO,0)+isnull(y.DEV,0)+isnull(y.REC,0)
				-isnull(y.REV,0)-isnull(y.DEC,0),
			CtrlNote=case 				
				when isnull(y.COD,0)=0 and a.UpdReplCost=1 then 'PRODUCTO NO RELACIONADO CON CLIPPER'
				when isnull(y.COD,0)=0 and a.UpdReplCost=0 then 'NO CONTROLADO Y NO RELACIONADO CON CLIPPER'
				when UpdReplCost=0 then '' else case 
				when a.AverageCost>a.BaseCost 
					and case when a.BaseCost>0 then (100*a.AverageCost/a.BaseCost)-100 end>@PerAvg then
					'COSTO PROMEDIO SUPERIOR AL COSTO BASE'
				when a.HTypeID=1 and a.UpdUPrice=0 then 'PRODUCTO ETICO GENERAL SIN MARCA DE PRECIO PUBLICO'
				when a.HTypeID=3 and a.AlfaBetaID=0 then 'PRODUCTO INSTITUCIONAL SIN CODIGO DE ALFABETA'
				when a.PPrice>0 and a.AlfaBetaID=0 and HTypeID=2 then 'HOSPITALARIO CON PRECIO PUBLICO SIN CODIGO DE ALFABETA'
				when a.PPrice>0 and a.AlfaBetaID=0 and HTypeID<>2 then 'PRECIO PUBLICO SIN CODIGO DE ALFABETA'
				when a.UpdLPrice=1 and a.PPrice<>a.LPrice then 'PRECIO DE LISTA DIFERENTE AL PRECIO PUBLICO'
				when a.UpdUPrice=1 and a.UPrice<>a.PPrice and (a.PAdjPrec=0 or a.PAdjPrec<0) then 'PRECIO BASE DIFERENTE A PUBLICO Y UTILIDAD CERO O NEGATIVA' 
				when a.UpdUPrice=1 and a.UPrice<>a.PPrice then 'PRECIO BASE DIFERENTE A PRECIO PUBLICO' 
				when a.PPrice=0 and (a.UpdUPrice=1 or a.UpdLPrice=1) then 'PRECIO PUBLICO IGUAL A CERO'
				when a.UPrice=0 then 'PRECIO BASE IGUAL A CERO'
				when round(a.PAdjPrec,2)<0 then 'UTILIDAD NEGATIVA' 
				when a.BaseCost=0 then 'COSTO BASE IGUAL A CERO'
				when a.UpdBaseCost=1 and (a.UpdBaseCost=1 and round(a.ReplCost,0)<>ROUND(a.BaseCost,0))
					then 'COSTO DE REPOSICION DIFERENTE AL COSTO BASE'
				when round(a.PAdjPrec,2)=0 then 'UTILIDAD IGUAL CERO' 
				else '' end end,
			CtrlUpdE=case 
				when a.UpdBaseCost=1 and (a.UpdBaseCost=1 and round(a.ReplCost,0)<>ROUND(a.BaseCost,0))
					then 1 --'COSTO DE REPOSICION DIFERENTE AL COSTO BASE'
				when a.PPrice>0 and a.AlfaBetaID=0 and HTypeID=2 
					then 1 --'HOSPITALARIO CON PRECIO PUBLICO SIN CODIGO DE ALFABETA'
				when a.UpdUPrice=1 and a.UPrice<>a.PPrice and (a.PAdjPrec=0 or a.PAdjPrec<0) 
					then 1 --'PRECIO BASE DIFERENTE A PUBLICO Y UTILIDAD CERO O NEGATIVA' 
				else 0 end
			From [pro].[vProducts] a
			Left Outer Join [sto].[ProductStock] z On a.ProductID=z.ProductID
				and z.StockID=1
			Left Outer Join [pro].[ProductsErpHos] x On a.ProductID=x.ProductID
			Left Outer Join [256DBF].[dbf].[prdStoBOS] y On isnull(x.ProdCliID,case when a.ProductID<80000 then a.ProductID else 0 end)=y.COD
			Left Outer Join [dbo].[Parameters] p On p.ParameterID=1
			Where (@LaboratoryID=0 or @LaboratoryID=a.LaboratoryID)
			and (@DrugID=0 or @DrugID=a.DrugID)
			and (@PTypeID=0 or @PTypeID=a.PTypeID)
			and (@HTypeID=0 or @HTypeID=a.HTypeID)
			and (@GroupID=0 or a.ProductID In (Select ProductID From [pro].[ufnGetProductGroups](@GroupID)))
			and case when @CostDesc=0 then 1 
					when @CostDesc=1 and a.UpdReplCost=0 then 0
					when @CostDesc=1 and dateadd(dd,a.CostCtrlDays,a.CostCtrlDate)<convert(date,getdate()) then 1 
					when @CostDesc=2 and a.UpdReplCost=0 then 1
					when @CostDesc=2 and dateadd(dd,a.CostCtrlDays,a.CostCtrlDate)>=convert(date,getdate()) then 1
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
			and case when @UpdReplCost=0 then 1 
				when @UpdReplCost=1 and a.UpdReplCost=1 OR (a.Active=1 and a.Productid>70000 and isnull(y.COD,0)=0)	then 1 
				when @UpdReplCost=2 and a.UpdReplCost=0 then 1 else 0 end=1
			and case when @UpdReplCosN=0 then 1 when @UpdReplCosN=1 and a.UpdReplCosN=1 then 1 when @UpdReplCosN=2 and a.UpdReplCosN=0 then 1 else 0 end=1
			and case when @ClipStock=0 then 1 
				when @ClipStock=1 
					and isnull(y.STO,0)+isnull(y.DEV,0)+isnull(y.REC,0)-isnull(y.REV,0)-isnull(y.DEC,0)>0 then 1 
				when @ClipStock=2 
					and isnull(y.STO,0)+isnull(y.DEV,0)+isnull(y.REC,0)-isnull(y.REV,0)-isnull(y.DEC,0)<=0 then 1 
					else 0 end=1
		    and case when @InPriceList=0 then 1 when @InPriceList=1 and a.InPriceList=1 then 1 when @InPriceList=2 and a.InPriceList=0 then 1 else 0 end=1

			--CONTROLES----------------------------------------------------------
			and (a.UpdReplCost=1 
			and (a.UPrice=0
				or (a.HTypeID=1 and a.UpdUPrice=0)
				or (a.HTypeID=3 and a.AlfaBetaID=0)
				or (a.PPrice>0 and a.AlfaBetaID=0)
				or (a.PPrice=0 and (a.UpdUPrice=1 or a.UpdLPrice=1))
				or (a.UpdUPrice=1 and a.UPrice<>a.PPrice and (a.PAdjPrec=0 or a.PAdjPrec<0))
				or (a.UpdLPrice=1 and a.PPrice<>a.LPrice)
				or a.PAdjPrec<0
				or a.PAdjPrec=0 
				or a.BaseCost=0
				or (a.UpdBaseCost=1 and round(a.ReplCost,0)<>ROUND(a.BaseCost,0))
				or (a.UpdUPrice=1 and a.UPrice<>a.PPrice)
				or isnull(y.COD,0)=0
				or (a.AverageCost>a.BaseCost 
					and case when a.BaseCost>0 then (100*a.AverageCost/a.BaseCost)-100 end>@PerAvg)
				) or case when a.Active=1 and a.Productid>70000 and isnull(y.COD,0)=0 then 1 else 0 end=1)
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
				Set BaseCost=z.ReplCost
				From [pro].[Products] y,
				(Select ProductID=a.ProductID,ReplCost=b.ReplCost
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (ProductID int,CtrlNote varchar(250)) a
					Left Outer Join [pro].[vProducts] b On a.ProductID=b.Productid
					Where a.CtrlNote='COSTO DE REPOSICION DIFERENTE AL COSTO BASE') z
				Where y.ProductID=z.ProductID
			Update [pro].[Products]
				Set PPrice=0,PPriceDate=null
				From [pro].[Products] y,
				(Select ProductID=a.ProductID
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (ProductID int,CtrlNote varchar(250)) a
					Where a.CtrlNote='HOSPITALARIO CON PRECIO PUBLICO SIN CODIGO DE ALFABETA') z
				Where y.ProductID=z.ProductID
			Update [pro].[Products]
				Set UPrice=PPrice,UPriceDate=PPriceDate,
					PAdjPrec=case when BaseCost>0 then (100 * PPrice/BaseCost) -100 else 0 end
				From [pro].[Products] y,
				(Select ProductID=a.ProductID
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (ProductID int,CtrlNote varchar(250)) a
					Where a.CtrlNote='PRECIO BASE DIFERENTE A PUBLICO Y UTILIDAD CERO O NEGATIVA') z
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
