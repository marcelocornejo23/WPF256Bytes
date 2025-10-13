Create Or Alter Procedure [pur].[uspGetPricesProdProd]
(
	@LaboratoryID int,@DrugID int,@PTypeID int,@CTempID int,@HTypeID int,@GroupID int,
	@LabListRel int,@ClipperRel int,@UpdUPrice int,@InPriceList int,@UpdReplCost int,
	@Active int,@Enabled int,@InfNote bit,@StockCri bit,
	@Discontinued bit,@TempLack bit,@AllowChg bit,@AllowDev bit,
	@Marketed bit,@QuoteReq bit,@AlfaBeta bit,@ClipperCost int,	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ProductID,a.Active,a.Enabled,a.Units,a.AlfaBetaID,a.InPriceList,
			a.Serialized,a.Labelled,a.SntInf,a.CTempID,a.CTypeID,
			a.HTypeID,a.DrugID,a.DosageID,a.Power,a.MUnitID,a.PriceUnq,
			ProductName=a.Name,Detail=a.detail,
			a.CTempID,CTempName=isnull(e.Name,''),a.CTempNote,
			a.Discontinued,a.TempLack,a.StockMin,a.StockCri,
			a.AllowChg,a.AllowDev,a.Marketed,a.QuoteReq,a.UpdReplCost,a.UpdUPrice,
			a.PAdjCost,a.PAdjPrec,a.PUtiCost,a.PDisc1,a.PDisc2,a.PDisc3,
			a.BaseCost,a.ReplCostDate,a.ReplCostUser,a.ReplCostUpdID,
			a.UPrice,a.UPriceDate,a.UPriceUser,a.UPriceUpdID,
			a.InfNote,a.InfUser,a.InfDate,a.UCostCli,a.LPrice,
			LaboratoryName=isnull(b.Name,''),DrugName=isnull(c.Name,''),
			PTypeName=isnull(d.Name,''),StockDis=isnull(z.QtyDisp,0),
			LabListRel=case when l.ProductID is null then 0 else 1 end,
			ClipperRel=case when x.ProductID is not null then 1 when a.AlfaBetaID>0 then 1 else 0 end
			From [pro].[Products] a
			Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
			Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
			Left Outer Join [pro].[ProductTypes] d On a.PTypeID=d.PTypeID
			Left Outer Join [pro].[ConservationTemps] e On a.CTempID=e.CTempID
			Left Outer Join [sto].[ProductStock] z On a.ProductID=z.ProductID
				and z.StockID=1
			Left Outer Join (Select ProductID From [pur].[LabPricesListLabProds] Group By ProductID) l On a.ProductID=l.ProductID
			Left Outer Join (Select ProductID From [pro].[ProductsErpHos] Group By ProductID) x On a.ProductID=x.productid 
			Where (@LaboratoryID=0 or @LaboratoryID=a.LaboratoryID)
			and (@DrugID=0 or @DrugID=a.DrugID)
			and (@PTypeID=0 or @PTypeID=a.PTypeID)
			and (@HTypeID=0 or @HTypeID=a.HTypeID)
			and (@GroupID=0 or a.ProductID In (Select ProductID From [pro].[ufnGetProductGroups](@GroupID)))
			and case when @LabListRel=0 then 1 
				when @LabListRel=1 and case when l.ProductID is null then 0 else 1 end=1 then 1 
				when @LabListRel=2 and case when l.ProductID is null then 0 else 1 end=0 then 1 
				else 0 end=1
			and case when @ClipperRel=0 then 1 
				when @ClipperRel=1 and case when x.ProductID is not null then 1 when a.AlfaBetaID>0 then 1 else 0 end=1 then 1 
				when @ClipperRel=2 and case when x.ProductID is not null then 1 when a.AlfaBetaID>0 then 1 else 0 end=0 then 1 
				else 0 end=1
			and case when @UpdUprice=0 then 1 when @UpdUPrice=1 and a.UpdUPrice=1 then 1 when @UpdUPrice=2 and a.UpdUPrice=0 then 1 else 0 end=1
			and case when @InPriceList=0 then 1 when @InPriceList=1 and a.InPriceList=1 then 1 when @InPriceList=2 and a.InPriceList=0 then 1 else 0 end=1
			and case when @UpdReplCost=0 then 1 when @UpdReplCost=1 and a.UpdReplCost=1 then 1 when @UpdReplCost=2 and a.UpdReplCost=0 then 1 else 0 end=1
			and case when @Active=3 then 1 when @Active=1 and a.Active=1 then 1 when @Active=2 and a.Active=0 then 1 else 0 end=1
			and case when @Enabled=3 then 1 when @Enabled=1 and a.Enabled=1 then 1 when @Enabled=2 and a.Enabled=1 then 1 else 0 end=1
			and (@InfNote=0 or a.InfNote<>'')
			and (@StockCri=0 or a.StockCri>isnull(z.QtyDisp,0))
			and (@Discontinued=0 or a.Discontinued=1)
			and (@TempLack=0 or a.TempLack=1)
			and (@AllowChg=0 or a.AllowChg=1)
			and (@AllowDev=0 or a.AllowDev=1)
			and (@Marketed=0 or a.Marketed=1)
			and (@QuoteReq=0 or a.QuoteReq=1)
			and (@AlfaBeta=0 or a.AlfaBetaID>0)
			and case when @ClipperCost=0 then 1 when @ClipperCost=1 and a.UCostcli=1 then 1 when @ClipperCost=2 and a.UCostcli=0 then 1 else 0 end=1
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

Create Or Alter Procedure [pur].[uspUpdPricesProdProd]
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
				Set BaseCost=case when y.UpdBaseCost=1 then isnull(z.ReplCost,y.BaseCost) else y.BaseCost end,
					PAdjCost=z.PAdjCost,
					Discontinued=z.Discontinued,TempLack=z.TempLack,
					AllowChg=z.AllowChg,AllowDev=z.AllowDev,
					Marketed=z.Marketed,QuoteReq=z.QuoteReq,UCostCli=z.UCostCli,
					StockMin=z.StockMin,StockCri=z.StockCri,
					InfNote=z.InfNote,InPriceList=z.InPriceList,
					Active=z.Active,Enabled=z.Enabled,
					InfUser=@UserLog,InfDate=getdate()
				From [pro].[Products] y,
				(Select ProductID=x.ProductID,ReplCost=x.ReplCost,
					PAdjCost=x.PAdjCost,Discontinued=x.Discontinued,
					Active=x.Active,Enabled=x.Enabled,InPriceList=x.InPriceList,
					TempLack=x.TempLack,AllowChg=x.AllowChg,AllowDev=x.AllowDev,
					Marketed=x.Marketed,QuoteReq=x.QuoteReq,UCostCli=x.UCostCli,
					StockMin=x.StockMin,StockCri=x.StockCri,
					InfNote=x.InfNote
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (ProductID int,PDisc1 decimal(19,7),
						PDisc2 decimal(19,7),PDisc3 smallmoney,
						Active bit,Enabled bit,InPriceList bit,
						ReplCost money,UPrice money,
						PAdjCost decimal(19,7),Discontinued bit,
						TempLack bit,AllowChg bit,AllowDev bit,
						Marketed bit,QuoteReq bit,UCostCli bit,
						StockMin int,StockCri int,
						InfNote varchar(250)) x) z
				Where y.ProductID=z.ProductID and
					(y.BaseCost<>z.ReplCost 
						or y.PAdjCost<>z.PAdjCost 
						or y.Discontinued<>z.Discontinued
						or y.Active<>z.Active
						or y.Enabled<>z.Enabled
						or y.InPriceList<>z.InPriceList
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

