Create Or Alter Procedure [pur].[uspGetPricesCostProd]
(
	@LaboratoryID int,@DrugID int,@PTypeID int,
	@HTypeID int,@GroupID int,
	@CostDesc bit,@Active int,@Enabled int,
	@UCostCli bit,@RelErpCli bit,
	@UpdUPrice bit,@UpdLPrice bit,
	@UpdBaseCost bit,@UpdReplCost bit,
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ProductID,a.Active,a.Enabled,a.Units,a.AlfaBetaID,
			a.Serialized,a.Labelled,a.SntInf,a.CTempID,a.CTypeID,
			a.HTypeID,a.DrugID,a.DosageID,a.Power,a.MUnitID,a.PriceUnq,
			ProductName=a.Name,Detail=a.detail,
			a.CTempID,CTempName=isnull(e.Name,''),a.CTempNote,
			a.Discontinued,a.PDisc1,a.PDisc2,a.PDisc3,
			a.ReplCostDate,a.ReplCostUser,a.ReplCostUpdID,a.UPrice,
			a.BaseCost,a.LPrice,a.LPriceDate,a.UpdLPrice,
			a.UpdUPrice,a.UpdReplCost,a.UpdBaseCost,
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
				-isnull(y.REV,0)-isnull(y.DEC,0)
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
			and case when @Enabled=0 then 1 when @Enabled=1 and a.Enabled=1 then 1 when @Enabled=2 and a.Enabled=1 then 1 else 0 end=1
			and case when @UCostCli=0 then 1 when @UCostCli=1 and a.UCostcli=1 then 1 when @UCostCli=2 and a.UCostcli=0 then 1 else 0 end=1
			and case when @RelErpCli=0 then 1 
				when @RelErpCli=1 and case when x.ProductID is not null then 1 when a.AlfaBetaID>0 then 1 else 0 end=1 then 1 
				when @RelErpCli=2 and case when x.ProductID is not null then 1 when a.AlfaBetaID>0 then 1 else 0 end=0 then 1 
				else 0 end=1
			and case when @UpdUprice=0 then 1 when @UpdUPrice=1 and a.UpdUPrice=1 then 1 when @UpdUPrice=2 and a.UpdUPrice=0 then 1 else 0 end=1
			and case when @UpdUprice=0 then 1 when @UpdUPrice=1 and a.UpdUPrice=1 then 1 when @UpdUPrice=2 and a.UpdUPrice=0 then 1 else 0 end=1
			and case when @UpdBaseCost=0 then 1 when @UpdBaseCost=1 and a.UpdBaseCost=1 then 1 when @UpdBaseCost=2 and a.UpdBaseCost=0 then 1 else 0 end=1
			and case when @UpdReplCost=0 then 1 when @UpdReplCost=1 and a.UpdReplCost=1 then 1 when @UpdReplCost=2 and a.UpdReplCost=0 then 1 else 0 end=1
			and a.Enabled=1 and a.Active=1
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

Create Or Alter Procedure [pur].[uspUpdPricesCostProd]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathProducts varchar(100),
		@UserLog varchar(20)
)
As
--FALTA VER QUE VOY A GRABAR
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
				Set PAdjCost=z.PAdjCost,
					Discontinued=z.Discontinued,TempLack=z.TempLack,
					AllowChg=z.AllowChg,AllowDev=z.AllowDev,
					QuoteReq=z.QuoteReq,UCostCli=z.UCostCli,
					StockMin=z.StockMin,StockCri=z.StockCri,
					InfNote=z.InfNote,InfUser=@UserLog,InfDate=getdate()
				From [pro].[Products] y,
				(Select ProductID=x.ProductID,
					PAdjCost=x.PAdjCost,Discontinued=x.Discontinued,
					TempLack=x.TempLack,AllowChg=x.AllowChg,AllowDev=x.AllowDev,
					QuoteReq=x.QuoteReq,UCostCli=x.UCostCli,
					StockMin=x.StockMin,StockCri=x.StockCri,
					InfNote=x.InfNote
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (ProductID int,
						Active bit,Enabled bit,
						PAdjCost decimal(19,7),Discontinued bit,
						TempLack bit,AllowChg bit,AllowDev bit,
						QuoteReq bit,UCostCli bit,
						StockMin int,StockCri int,
						InfNote varchar(250)) x) z
				Where y.ProductID=z.ProductID and
					(y.PAdjCost<>z.PAdjCost 
						or y.Discontinued<>z.Discontinued
						or y.TempLack<>z.TempLack
						or y.AllowChg<>z.AllowChg
						or y.StockMin<>z.StockMin
						or y.StockCri<>z.StockCri
						or y.InfNote<>z.InfNote)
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

