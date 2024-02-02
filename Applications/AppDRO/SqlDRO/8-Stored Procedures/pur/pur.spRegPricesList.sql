Create Or Alter Procedure [pur].[uspGetPricesListProd]
(
	@LaboratoryID int,	@DrugID int,@PTypeID int,@CTempID int,@HTypeID int,@GroupID int,
	@LabListRel int,@ClipperRel int,@UpdUPrice int,@InPriceList int,@UpdReplCost int,
	@Active int,@Enabled int,@CostDes bit,@PriceDes bit, @InfNote bit,@StockCri bit,
	@Discontinued bit,@TempLack bit,@AllowChg bit,@AllowDev bit,@QuoteReq bit,
	@AlfaBeta bit,@ClipperCost int,	@UserLog varchar(20)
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
			a.AllowChg,a.AllowDev,a.QuoteReq,a.UpdReplCost,a.UpdUPrice,
			a.PAdjCost,a.PAdjPrec,a.PUtiCost,a.Discount1,a.Discount2,a.Discount3,
			a.ReplCost,a.ReplCostDate,a.ReplCostUser,a.ReplCostUpdID,
			a.UPrice,a.UPriceDate,a.UPriceUser,a.UPriceUpdID,
			a.InfDays,a.InfNote,a.InfUser,a.InfDate,a.ClipperCost,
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
			and (@CostDes=0 or datediff(dd,a.ReplCostDate,getdate())>a.InfDays)
			and (@PriceDes=0 or datediff(dd,a.UPriceDate,getdate())>a.InfDays)
			and (@InfNote=0 or a.InfNote<>'')
			and (@StockCri=0 or a.StockCri>isnull(z.QtyDisp,0))
			and (@Discontinued=0 or a.Discontinued=1)
			and (@TempLack=0 or a.TempLack=1)
			and (@AllowChg=0 or a.AllowChg=1)
			and (@AllowDev=0 or a.AllowDev=1)
			and (@QuoteReq=0 or a.QuoteReq=1)
			and (@AlfaBeta=0 or a.AlfaBetaID>0)
			and case when @ClipperCost=0 then 1 when @ClipperCost=1 and a.ClipperCost=1 then 1 when @ClipperCost=2 and a.ClipperCost=0 then 1 else 0 end=1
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



--FALTA VER QUE VOY A GRABAR
Create Or Alter Procedure [pur].[uspUpdPricesListProd]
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
				Set ReplCost=z.ReplCost,PAdjCost=z.PAdjCost,
					Discontinued=z.Discontinued,TempLack=z.TempLack,
					AllowChg=z.AllowChg,AllowDev=z.AllowDev,
					QuoteReq=z.QuoteReq,ClipperCost=z.ClipperCost,
					StockMin=z.StockMin,StockCri=z.StockCri,
					InfNote=z.InfNote,InfDays=z.InfDays,
					InfUser=@UserLog,InfDate=getdate()
				From [pro].[Products] y,
				(Select ProductID=x.ProductID,ReplCost=x.ReplCost,
					PAdjCost=x.PAdjCost,Discontinued=x.Discontinued,
					TempLack=x.TempLack,AllowChg=x.AllowChg,AllowDev=x.AllowDev,
					QuoteReq=x.QuoteReq,ClipperCost=x.ClipperCost,
					StockMin=x.StockMin,StockCri=x.StockCri,
					InfDays=x.InfDays,InfNote=x.InfNote
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (ProductID int,
						Discount1 smallmoney,Discount2 smallmoney,
						Active bit,Enabled bit,
						ReplCost money,UPrice money,
						PAdjCost decimal(19,7),Discontinued bit,
						TempLack bit,AllowChg bit,AllowDev bit,
						QuoteReq bit,ClipperCost bit,
						StockMin int,StockCri int,
						InfDays int,InfNote varchar(250)) x) z
				Where y.ProductID=z.ProductID and
					(y.ReplCost<>z.ReplCost 
						or y.PAdjCost<>z.PAdjCost 
						or y.Discontinued<>z.Discontinued
						or y.TempLack<>z.TempLack
						or y.AllowChg<>z.AllowChg
						or y.StockMin<>z.StockMin
						or y.StockCri<>z.StockCri
						or y.InfDays<>z.InfDays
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
